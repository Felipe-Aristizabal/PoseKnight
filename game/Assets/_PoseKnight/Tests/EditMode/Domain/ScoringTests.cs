using NUnit.Framework;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;

namespace PoseKnight.Tests.EditMode.Domain
{
    /// <summary>Protects the rewards and the price of a miss.</summary>
    public sealed class ScoringTests
    {
        [TestCase(0, 1)]
        [TestCase(4, 1)]
        [TestCase(5, 2)]
        [TestCase(9, 2)]
        [TestCase(10, 3)]
        [TestCase(19, 3)]
        [TestCase(20, 4)]
        [TestCase(50, 4)]
        public void MultiplierGrowsInSteps(int hits, int expected)
        {
            var combo = new Combo();
            for (int i = 0; i < hits; i++)
            {
                combo.RegisterHit();
            }

            Assert.That(combo.Multiplier, Is.EqualTo(expected));
        }

        [Test]
        public void MissResetsTheStreakButNotTheBest()
        {
            var combo = new Combo();
            for (int i = 0; i < 6; i++)
            {
                combo.RegisterHit();
            }

            combo.RegisterMiss();

            Assert.That(combo.Streak, Is.Zero);
            Assert.That(combo.Multiplier, Is.EqualTo(1));
            Assert.That(combo.Best, Is.EqualTo(6));
        }

        [Test]
        public void HitsAreMultipliedAndMetresAddOnePointEach()
        {
            var score = new Score();

            score.AddHit(TimingGrade.Good, 1);
            score.AddHit(TimingGrade.Perfect, 3);
            score.AddHit(TimingGrade.Miss, 4);
            score.AddDistance(12.6f);

            Assert.That(score.Total, Is.EqualTo(100 + 450 + 12));
        }

        [Test]
        public void HealthStaysBetweenEmptyAndFull()
        {
            var health = new Health();

            health.Heal();
            Assert.That(health.Current, Is.EqualTo(3));
            health.Damage(5);
            Assert.That(health.IsEmpty, Is.True);
            health.Heal(10);
            Assert.That(health.Current, Is.EqualTo(3));
        }

        [Test]
        public void DifficultyRisesSmoothlyUntilTheLimit()
        {
            var curve = new DifficultyCurve();

            Assert.That(curve.SpeedAt(0f), Is.EqualTo(8f));
            Assert.That(curve.PauseAt(0f), Is.EqualTo(2.8f));
            for (float t = 0f; t < 130f; t += 0.5f)
            {
                Assert.That(curve.SpeedAt(t + 0.5f) - curve.SpeedAt(t), Is.InRange(0f, 0.05f));
                Assert.That(curve.PauseAt(t) - curve.PauseAt(t + 0.5f), Is.InRange(0f, 0.01f));
            }

            Assert.That(curve.SpeedAt(500f), Is.EqualTo(15f).Within(0.001f));
            Assert.That(curve.PauseAt(500f), Is.EqualTo(1.3f).Within(0.001f));
        }
    }
}
