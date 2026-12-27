using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using PoseKnight.Application.Recognition;
using PoseKnight.Domain.Actions;
using PoseKnight.Infrastructure.Storage;
using PoseKnight.Vision.Recognition;
using Unity.InferenceEngine;
using UnityEditor;
using UnityEngine;

namespace PoseKnight.Tests.EditMode.Application
{
    /// <summary>
    /// Recognition exists twice, in Python for the study and in C# for the game. The study writes examples of
    /// everything it computes (export/parity.py), and the game has to get the same results.
    /// </summary>
    public sealed class StudyParityTests
    {
        private const string Networks = "Assets/_PoseKnight/NeuralNetworks/";
        private const float Tolerance = 2e-3f;

        private readonly float[] _window = new float[MotionWindow.Length];
        private readonly float[] _probabilities = new float[BodyActionSource.ActionCount];

        private Calibration _calibration;

        [OneTimeSetUp]
        public void ReadWhatTheGameReads()
        {
            _calibration = CalibrationFile.Read(
                AssetDatabase.LoadAssetAtPath<TextAsset>(Networks + "calibration.json").text);
        }

        [Test]
        public void TheGamePlaysWithTheNumbersTheStudyFound()
        {
            RuleThresholds rules = _calibration.Rules;
            float[] thresholds =
            {
                rules.SwingSpeed, rules.SwingLength, rules.SwingRise, rules.GuardHeight, rules.GuardWidth,
                rules.GuardForearm, rules.GuardTravel, rules.BowReach, rules.BowHeight, rules.ChinDistance
            };
            TriggerSettings used = _calibration.Trigger;
            float[] trigger = { used.Enter, used.Exit, used.Confirm, used.Rearm };

            Assert.That(thresholds, Is.EqualTo(Rows("thresholds")[0].Numbers).Within(1e-4f));
            Assert.That(trigger, Is.EqualTo(Rows("trigger")[0].Numbers).Within(1e-4f));
        }

        [Test]
        public void MotionWindowsAreTheSame()
        {
            var movement = new MotionWindow();
            int compared = 0;
            foreach (Row row in Rows())
            {
                switch (row.Word)
                {
                    case "clip":
                        movement.Clear();
                        break;
                    case "frame":
                        movement.Add(row.Time, row.Joints());
                        break;
                    case "window":
                        movement.Write(row.Time, _window);
                        Assert.That(_window, Is.EqualTo(row.Numbers[1..]).Within(Tolerance));
                        compared++;
                        break;
                }
            }

            Assert.That(compared, Is.GreaterThan(20));
        }

        [Test]
        public void RulesGiveTheSameAnswers()
        {
            CompareAnswers(new RuleRecogniser(_calibration.Rules, TriggerSettings.Default), "rules", 1e-5f);
        }

        [Test]
        public void TheNetworkGivesTheSameAnswers()
        {
            var file = AssetDatabase.LoadAssetAtPath<ModelAsset>(Networks + "gesture.onnx");
            using var network = new NetworkRecogniser(file, _calibration.Trigger);
            CompareAnswers(network, "network", 1e-3f);
        }

        [Test]
        public void ThePlayerWouldSeeTheSameActions()
        {
            var rules = new RuleRecogniser(_calibration.Rules, _calibration.Trigger);
            var expected = new List<PlayerAction>();
            var seen = new List<PlayerAction>();
            BodyActionSource body = null;

            foreach (Row row in Rows())
            {
                switch (row.Word)
                {
                    case "clip":
                        body = new BodyActionSource(rules);
                        break;
                    case "frame":
                        body.See(row.Time, row.Joints());
                        PlayerAction started = body.Read().Started;
                        if (started != PlayerAction.Idle)
                        {
                            seen.Add(started);
                        }

                        break;
                    case "fired":
                        expected.Add((PlayerAction)row.Numbers[1]);
                        break;
                }
            }

            Assert.That(expected, Is.Not.Empty);
            Assert.That(seen, Is.EqualTo(expected));
        }

        private void CompareAnswers(IRecogniser recogniser, string word, float tolerance)
        {
            int compared = 0;
            foreach (Row row in Rows())
            {
                if (row.Word == "window")
                {
                    recogniser.Recognise(row.Numbers.AsSpan(1), _probabilities);
                }
                else if (row.Word == word)
                {
                    Assert.That(_probabilities, Is.EqualTo(row.Numbers).Within(tolerance));
                    compared++;
                }
            }

            Assert.That(compared, Is.GreaterThan(20));
        }

        private static List<Row> Rows(string word = null, [CallerFilePath] string thisFile = "")
        {
            var rows = new List<Row>();
            string path = Path.Combine(Path.GetDirectoryName(thisFile), "..", "Fixtures", "recognition.txt");
            foreach (string line in File.ReadLines(path))
            {
                string[] parts = line.Split(' ');
                if (word == null || parts[0] == word)
                {
                    rows.Add(new Row(parts));
                }
            }

            return rows;
        }

        private sealed class Row
        {
            public Row(string[] parts)
            {
                Word = parts[0];
                Numbers = new float[parts.Length - 1];
                for (int i = 1; i < parts.Length; i++)
                {
                    Numbers[i - 1] = float.Parse(parts[i], CultureInfo.InvariantCulture);
                }

                Time = parts.Length > 1 ? double.Parse(parts[1], CultureInfo.InvariantCulture) : 0.0;
            }

            public string Word { get; }

            public float[] Numbers { get; }

            public double Time { get; }

            public JointPoint[] Joints()
            {
                var joints = new JointPoint[MotionWindow.JointCount];
                for (int i = 0; i < joints.Length; i++)
                {
                    int at = 1 + (3 * i);
                    joints[i] = new JointPoint(Numbers[at], Numbers[at + 1], Numbers[at + 2]);
                }

                return joints;
            }
        }
    }
}
