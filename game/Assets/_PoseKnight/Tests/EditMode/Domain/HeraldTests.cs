using System;
using NUnit.Framework;
using PoseKnight.Domain.Heraldry;

namespace PoseKnight.Tests.EditMode.Domain
{
    public sealed class HeraldTests
    {
        [Test]
        public void ArmsRefuseMetalOnMetalAndColourOnColour()
        {
            Assert.Throws<ArgumentException>(() => new Arms(Tincture.Gold, Tincture.Silver, Ordinary.None, Charge.Star, 1));
            Assert.Throws<ArgumentException>(() => new Arms(Tincture.Red, Tincture.Blue, Ordinary.None, Charge.Star, 1));
        }

        [TestCase(9, 2, 1, Tincture.Red, Charge.Sword)]
        [TestCase(1, 7, 3, Tincture.Blue, Charge.Shield)]
        [TestCase(0, 2, 5, Tincture.Green, Charge.Bow)]
        [TestCase(0, 0, 0, Tincture.Black, Charge.Lozenge)]
        public void TheMoveThatBeatMostEnemiesGivesFieldAndCharge(
            int sword, int shield, int bow, Tincture field, Charge charge)
        {
            Arms arms = Herald.ForRun(sword, shield, bow, 3, false);

            Assert.That(arms.Field, Is.EqualTo(field));
            Assert.That(arms.Charge, Is.EqualTo(charge));
        }

        [TestCase(4, Ordinary.None, 1)]
        [TestCase(5, Ordinary.None, 3)]
        [TestCase(10, Ordinary.Chevron, 3)]
        [TestCase(20, Ordinary.Cross, 4)]
        public void TheBestComboGivesTheArrangement(int combo, Ordinary ordinary, int count)
        {
            Arms arms = Herald.ForRun(6, 0, 0, combo, false);

            Assert.That(arms.Ordinary, Is.EqualTo(ordinary));
            Assert.That(arms.ChargeCount, Is.EqualTo(count));
        }

        [Test]
        public void OnlyARecordIsWrittenInGold()
        {
            Assert.That(Herald.ForRun(1, 0, 0, 1, true).Figures, Is.EqualTo(Tincture.Gold));
            Assert.That(Herald.ForRun(1, 0, 0, 1, false).Figures, Is.EqualTo(Tincture.Silver));
        }

        [Test]
        public void EveryNameGetsLawfulArmsThatNeverChange()
        {
            for (int i = 0; i < 500; i++)
            {
                Arms arms = Herald.ForName($"Name {i}");
                Assert.That(arms.Figures.CanLieOn(arms.Field));
            }

            Arms first = Herald.ForName("Omnibus-Type");
            Arms second = Herald.ForName("Omnibus-Type");
            Assert.That(
                (first.Field, first.Figures, first.Ordinary, first.Charge),
                Is.EqualTo((second.Field, second.Figures, second.Ordinary, second.Charge)));
        }
    }
}
