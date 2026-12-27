using System.Collections.Generic;
using NUnit.Framework;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;

namespace PoseKnight.Tests.EditMode.Domain
{
    /// <summary>Checks that no seed can produce an unfair run.</summary>
    public sealed class ThreatPlannerTests
    {
        [Test]
        public void EverySeedIsFair()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                List<Threat> plan = Plan(seed, 2000);
                string problem = FirstUnfairness(plan);
                Assert.That(problem, Is.Null, "seed " + seed);
            }
        }

        [Test]
        public void EnemiesJoinOneAtATime()
        {
            for (int seed = 0; seed < 20; seed++)
            {
                List<Threat> plan = Plan(seed, 60);

                for (int i = 0; i < 3; i++)
                {
                    Assert.That(plan[i].Kind, Is.EqualTo(ThreatKind.Raider));
                }

                Assert.That(plan[3].Kind, Is.EqualTo(ThreatKind.Mage));
                Assert.That(plan.FindIndex(t => t.Kind == ThreatKind.Flyer), Is.GreaterThanOrEqualTo(6));
            }
        }

        [Test]
        public void SameSeedSamePlan()
        {
            List<Threat> first = Plan(42, 300);
            List<Threat> second = Plan(42, 300);
            List<Threat> other = Plan(43, 300);

            Assert.That(second, Is.EqualTo(first));
            Assert.That(other, Is.Not.EqualTo(first));
        }

        private static List<Threat> Plan(int seed, int count)
        {
            var planner = new ThreatPlanner(new SeededRandomSource(seed).NextValue, new DifficultyCurve());
            var plan = new List<Threat>(count);
            for (int i = 0; i < count; i++)
            {
                plan.Add(planner.Next());
            }

            return plan;
        }

        private static string FirstUnfairness(List<Threat> plan)
        {
            int sameKind = 1;
            for (int i = 1; i < plan.Count; i++)
            {
                bool changed = plan[i].Kind != plan[i - 1].Kind;
                float gap = plan[i].ArrivalTime - plan[i - 1].ArrivalTime;
                sameKind = changed ? 1 : sameKind + 1;

                if (sameKind > 3)
                {
                    return "four of a kind at " + i;
                }

                // The tolerance is the float rounding of arrival times late in a very long run.
                float minimum = plan[i].Kind == ThreatKind.Flyer ? 1.5f : changed ? 1.2f : 1.29f;
                if (gap < minimum - 0.001f || gap > 2.801f)
                {
                    return "gap of " + gap + " at " + i;
                }

                if (plan[i].LaneOffset < -1f || plan[i].LaneOffset > 1f)
                {
                    return "lane at " + i;
                }
            }

            return null;
        }
    }
}
