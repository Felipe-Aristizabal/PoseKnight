using NUnit.Framework;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;

namespace PoseKnight.Tests.EditMode.Domain
{
    /// <summary>Pins every edge of the timing windows.</summary>
    public sealed class HitJudgeTests
    {
        [TestCase(-0.46f, TimingGrade.Miss)]
        [TestCase(-0.45f, TimingGrade.Good)]
        [TestCase(-0.16f, TimingGrade.Good)]
        [TestCase(-0.15f, TimingGrade.Perfect)]
        [TestCase(0.15f, TimingGrade.Perfect)]
        [TestCase(0.16f, TimingGrade.Good)]
        [TestCase(0.20f, TimingGrade.Good)]
        [TestCase(0.21f, TimingGrade.Miss)]
        public void SwingAtTheRaider(float offset, TimingGrade expected)
        {
            Assert.That(Judge(ThreatKind.Raider, PlayerAction.Slash, offset), Is.EqualTo(expected));
        }

        [TestCase(-5f, TimingGrade.Good)]
        [TestCase(-0.61f, TimingGrade.Good)]
        [TestCase(-0.6f, TimingGrade.Perfect)]
        [TestCase(0f, TimingGrade.Perfect)]
        [TestCase(0.01f, TimingGrade.Good)]
        [TestCase(0.15f, TimingGrade.Good)]
        [TestCase(0.16f, TimingGrade.Miss)]
        public void ShieldAgainstTheMage(float offset, TimingGrade expected)
        {
            Assert.That(Judge(ThreatKind.Mage, PlayerAction.Block, offset), Is.EqualTo(expected));
        }

        [TestCase(-1.51f, TimingGrade.Miss)]
        [TestCase(-1.5f, TimingGrade.Perfect)]
        [TestCase(-0.8f, TimingGrade.Perfect)]
        [TestCase(-0.79f, TimingGrade.Good)]
        [TestCase(0f, TimingGrade.Good)]
        [TestCase(0.01f, TimingGrade.Miss)]
        public void ShotAtTheFlyer(float offset, TimingGrade expected)
        {
            Assert.That(Judge(ThreatKind.Flyer, PlayerAction.Shoot, offset), Is.EqualTo(expected));
        }

        [TestCase(ThreatKind.Raider, PlayerAction.Slash)]
        [TestCase(ThreatKind.Mage, PlayerAction.Block)]
        [TestCase(ThreatKind.Flyer, PlayerAction.Shoot)]
        public void OnlyTheCounterCanHit(ThreatKind kind, PlayerAction counter)
        {
            foreach (PlayerAction action in new[]
                     { PlayerAction.Idle, PlayerAction.Slash, PlayerAction.Block, PlayerAction.Shoot })
            {
                Assert.That(Judge(kind, action, 0f) != TimingGrade.Miss, Is.EqualTo(action == counter));
            }
        }

        private static TimingGrade Judge(ThreatKind kind, PlayerAction action, float offset)
        {
            const float arrival = 100f;
            var threat = new Threat(0, kind, arrival, 0f);
            return HitJudge.CreateDefault().Judge(threat, action, arrival + offset);
        }
    }
}
