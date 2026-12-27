using NUnit.Framework;
using PoseKnight.Application.Recognition;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Tests.EditMode.Application
{
    public sealed class ActionTriggerTests
    {
        private const double Sample = 1.0 / 30.0;

        private ActionTrigger _trigger;
        private double _time;

        [SetUp]
        public void SetUp()
        {
            _trigger = new ActionTrigger(TriggerSettings.Default);
            _time = 0.0;
        }

        [Test]
        public void OneFlickerDoesNothing()
        {
            Assert.That(See(PlayerAction.Slash, 0.9f), Is.EqualTo(PlayerAction.Idle));
            Assert.That(See(PlayerAction.Idle, 0.9f), Is.EqualTo(PlayerAction.Idle));
            Assert.That(See(PlayerAction.Slash, 0.9f), Is.EqualTo(PlayerAction.Idle));
        }

        [Test]
        public void TwoSamplesInARowStartTheAction()
        {
            See(PlayerAction.Slash, 0.7f);
            Assert.That(See(PlayerAction.Slash, 0.7f), Is.EqualTo(PlayerAction.Slash));
        }

        [Test]
        public void ALongActionStartsOnce()
        {
            int starts = 0;
            for (int i = 0; i < 60; i++)
            {
                starts += See(PlayerAction.Shoot, 0.8f) == PlayerAction.Shoot ? 1 : 0;
            }

            Assert.That(starts, Is.EqualTo(1));
        }

        [Test]
        public void ShieldStaysUpUntilTheProbabilityIsReallyLow()
        {
            See(PlayerAction.Block, 0.7f);
            See(PlayerAction.Block, 0.7f);
            Assert.That(_trigger.IsBlocking, Is.True);
            See(PlayerAction.Block, 0.45f);
            Assert.That(_trigger.IsBlocking, Is.True);
            See(PlayerAction.Block, 0.3f);
            Assert.That(_trigger.IsBlocking, Is.False);
        }

        [Test]
        public void TheNextActionHasToWaitAMoment()
        {
            See(PlayerAction.Slash, 0.9f);
            See(PlayerAction.Slash, 0.9f);
            See(PlayerAction.Idle, 0.9f);
            int samples = 0;
            while (See(PlayerAction.Slash, 0.9f) != PlayerAction.Slash)
            {
                samples++;
            }

            Assert.That((samples + 2) * Sample, Is.EqualTo(TriggerSettings.Default.Rearm).Within(2 * Sample));
        }

        private PlayerAction See(PlayerAction action, float probability)
        {
            float[] probabilities = { 0f, 0f, 0f, 0f };
            probabilities[(int)action] = probability;
            probabilities[action == PlayerAction.Idle ? 1 : 0] = 1f - probability;
            _time += Sample;
            return _trigger.Update(_time, probabilities);
        }
    }
}
