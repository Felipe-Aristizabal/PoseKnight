using System.Linq;
using NUnit.Framework;
using PoseKnight.Application.Recognition;
using PoseKnight.Presentation.UI.Components;

namespace PoseKnight.Tests.EditMode.Presentation
{
    public sealed class SteadyBodyTests
    {
        private const float Picture = 1f / 30f;

        [Test]
        public void FollowsWhatTheCameraSees()
        {
            var steady = new SteadyBody();

            steady.Follow(Body(0.2f, 0.9f), Picture);
            steady.Follow(Body(0.4f, 0.9f), Picture);

            Assert.That(steady.Joints[0].X, Is.EqualTo(0.4f));
        }

        [Test]
        public void KeepsAJointThroughAShortGap()
        {
            var steady = new SteadyBody();
            steady.Follow(Body(0.2f, 0.9f), Picture);

            steady.Follow(Body(0.8f, 0.1f), Picture);
            steady.Follow(Body(0.8f, 0.1f), Picture);

            Assert.That(steady.Joints[0].X, Is.EqualTo(0.2f));
            Assert.That(steady.Joints[0].IsSure);
        }

        [Test]
        public void GivesUpAJointThatStaysAway()
        {
            var steady = new SteadyBody();
            steady.Follow(Body(0.2f, 0.9f), Picture);

            for (int i = 0; i < 12; i++)
            {
                steady.Follow(Body(0.8f, 0.1f), Picture);
            }

            Assert.That(steady.Joints[0].IsSure, Is.False);
        }

        [Test]
        public void ShowsNothingOfTheLastPlayerToTheNextOne()
        {
            var steady = new SteadyBody();
            steady.Follow(Body(0.2f, 0.9f), Picture);

            steady.Forget();
            steady.Follow(Body(0.8f, 0.1f), Picture);

            Assert.That(steady.Joints[0].IsSure, Is.False);
        }

        private static JointPoint[] Body(float x, float certainty)
        {
            return Enumerable.Repeat(new JointPoint(x, 0.5f, certainty), MotionWindow.JointCount).ToArray();
        }
    }
}
