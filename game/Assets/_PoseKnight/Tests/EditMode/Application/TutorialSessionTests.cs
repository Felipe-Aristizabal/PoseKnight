using System.Collections.Generic;
using NUnit.Framework;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Tutorials;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Tests.EditMode.Application
{
    /// <summary>Walks the tutorial as a player would.</summary>
    public sealed class TutorialSessionTests
    {
        private TutorialSession _tutorial;
        private List<TutorialStep> _steps;
        private int _finished;

        [SetUp]
        public void Start()
        {
            _tutorial = new TutorialSession();
            _steps = new List<TutorialStep>();
            _finished = 0;
            _tutorial.StepChanged += _steps.Add;
            _tutorial.Finished += () => _finished++;
        }

        [Test]
        public void HappyPath()
        {
            Tick(0.5f, visible: true);
            Assert.That(_tutorial.Progress, Is.EqualTo(0.5f));
            Tick(0.5f, visible: true);

            Tick(0.1f, PlayerAction.Shoot);
            Tick(0.1f, PlayerAction.Slash);
            Assert.That(_tutorial.Progress, Is.EqualTo(0.5f));
            Tick(0.1f, PlayerAction.Slash);

            Tick(0.5f, blocking: true);
            Tick(0.5f, blocking: true);

            Tick(0.1f, PlayerAction.Shoot);
            Tick(0.1f, PlayerAction.Shoot);
            Tick(0.1f, PlayerAction.Shoot);

            Assert.That(_steps, Is.EqualTo(new[]
                { TutorialStep.Slash, TutorialStep.Block, TutorialStep.Shoot, TutorialStep.Done }));
            Assert.That(_finished, Is.EqualTo(1));
            Assert.That(_tutorial.Progress, Is.EqualTo(1f));
        }

        [Test]
        public void LosingTheBodyOrTheShieldStartsTheHoldAgain()
        {
            Tick(0.9f, visible: true);
            Tick(0.1f, visible: false);
            Tick(0.9f, visible: true);
            Assert.That(_tutorial.Step, Is.EqualTo(TutorialStep.FindBody));
            Tick(0.1f, visible: true);
            Tick(0f, PlayerAction.Slash);
            Tick(0f, PlayerAction.Slash);

            Tick(0.9f, blocking: true);
            Tick(0.1f);
            Tick(0.9f, blocking: true);

            Assert.That(_tutorial.Step, Is.EqualTo(TutorialStep.Block));
        }

        [Test]
        public void SkipFinishesOnce()
        {
            _tutorial.Skip();
            _tutorial.Skip();
            Tick(1f, visible: true);

            Assert.That(_steps, Is.EqualTo(new[] { TutorialStep.Done }));
            Assert.That(_finished, Is.EqualTo(1));
        }

        private void Tick(
            float delta,
            PlayerAction started = PlayerAction.Idle,
            bool blocking = false,
            bool visible = true)
        {
            _tutorial.Tick(delta, new ActionReading(started, blocking), visible);
        }
    }
}
