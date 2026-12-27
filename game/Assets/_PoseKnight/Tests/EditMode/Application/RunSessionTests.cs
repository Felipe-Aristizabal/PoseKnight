using System.Collections.Generic;
using NUnit.Framework;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;
using PoseKnight.Tests.EditMode.Support;

namespace PoseKnight.Tests.EditMode.Application
{
    /// <summary>Plays whole runs to check what the player experiences.</summary>
    public sealed class RunSessionTests
    {
        [Test]
        public void ThreatsAreAnnouncedFourSecondsAhead()
        {
            var run = new RunDriver();

            var notices = new List<float>();
            run.Session.ThreatAppeared += threat =>
                notices.Add(threat.ArrivalTime - run.Session.ElapsedSeconds);

            for (int i = 0; i < 6; i++)
            {
                run.Beat(run.ThreatNumber(i));
            }

            Assert.That(notices, Has.Count.GreaterThanOrEqualTo(6));
            Assert.That(notices, Has.All.InRange(3.95f, 4.001f));
        }

        [Test]
        public void ThreeMissesEndTheRunOnce()
        {
            var run = new RunDriver();
            var hearts = new List<int>();
            run.Session.HeartsChanged += hearts.Add;

            run.AdvanceTo(60f);
            float end = run.Session.ElapsedSeconds;
            run.Session.Tick(1f, default);

            Assert.That(hearts, Is.EqualTo(new[] { 2, 1, 0 }));
            Assert.That(run.Session.IsOver, Is.True);
            Assert.That(run.Session.ElapsedSeconds, Is.EqualTo(end));
            Assert.That(run.Results, Has.Count.EqualTo(1));
            Assert.That(run.Results[0].Score, Is.EqualTo((int)run.Results[0].Distance));
            Assert.That(run.Results[0].IsNewRecord, Is.True);
            Assert.That(run.Records.BestScore, Is.EqualTo(run.Results[0].Score));
        }

        [Test]
        public void ALowerResultDoesNotReplaceTheRecord()
        {
            var run = new RunDriver();
            run.Records.BestScore = 100000;
            run.Records.LongestRun = 100000f;

            run.AdvanceTo(60f);

            Assert.That(run.Results[0].IsNewRecord, Is.False);
            Assert.That(run.Records.Saves, Is.Zero);
        }

        [Test]
        public void EveryKindCanBeBeatenAndIsCounted()
        {
            var run = new RunDriver();
            int score = 0;
            run.Session.ScoreChanged += value => score = value;

            for (int i = 0; i < 25; i++)
            {
                run.Beat(run.ThreatNumber(i));
            }

            Assert.That(run.Session.Hearts, Is.EqualTo(3));
            Assert.That(run.Grades, Has.Count.EqualTo(25));
            Assert.That(run.Grades, Has.None.EqualTo(TimingGrade.Miss));
            Assert.That(run.Session.Multiplier, Is.EqualTo(4));
            Assert.That(score, Is.EqualTo(run.Session.Score));

            run.AdvanceTo(run.Session.ElapsedSeconds + 30f);

            int beaten = run.Results[0].Beaten(ThreatKind.Raider)
                         + run.Results[0].Beaten(ThreatKind.Mage)
                         + run.Results[0].Beaten(ThreatKind.Flyer);
            Assert.That(beaten, Is.EqualTo(25));
            Assert.That(run.Results[0].Beaten(ThreatKind.Flyer), Is.GreaterThan(0));
            Assert.That(run.Results[0].BestCombo, Is.EqualTo(25));
        }

        [Test]
        public void WrongAndEarlyActionsCostNothing()
        {
            var run = new RunDriver();
            Threat raider = run.ThreatNumber(0);

            run.Act(PlayerAction.Slash);
            run.AdvanceTo(raider.ArrivalTime);
            run.Act(PlayerAction.Shoot);
            run.Act(PlayerAction.Block);

            Assert.That(run.Grades, Is.Empty);
            Assert.That(run.Session.Hearts, Is.EqualTo(3));

            run.Beat(raider);

            Assert.That(run.Grades, Is.EqualTo(new[] { TimingGrade.Perfect }));
        }

        [TestCase(0.2f, TimingGrade.Perfect)]
        [TestCase(0f, TimingGrade.Miss)]
        public void RecognitionDelayIsCompensated(float delay, TimingGrade expected)
        {
            var run = new RunDriver(delay);
            Threat raider = run.ThreatNumber(0);

            run.AdvanceTo(raider.ArrivalTime + 0.3f);
            run.Act(PlayerAction.Slash);

            Assert.That(run.Grades, Is.EqualTo(new[] { expected }));
        }

        [TestCase(-3f, -0.1f, TimingGrade.Miss)]
        [TestCase(-3f, 1f, TimingGrade.Good)]
        [TestCase(-0.3f, 1f, TimingGrade.Perfect)]
        [TestCase(0.08f, 1f, TimingGrade.Good)]
        [TestCase(0.3f, 1f, TimingGrade.Miss)]
        public void ShieldMustBeUpWhenTheBoltArrives(float raised, float lowered, TimingGrade expected)
        {
            var run = new RunDriver();
            for (int i = 0; i < 3; i++)
            {
                run.Beat(run.ThreatNumber(i));
            }

            Threat mage = run.ThreatNumber(3);
            float arrival = mage.ArrivalTime + run.Delay;
            run.AdvanceTo(arrival + raised);
            run.AdvanceTo(arrival + lowered, true);
            run.AdvanceTo(arrival + 1f);

            Assert.That(mage.Kind, Is.EqualTo(ThreatKind.Mage));
            Assert.That(run.Grades[3], Is.EqualTo(expected));
        }
    }
}
