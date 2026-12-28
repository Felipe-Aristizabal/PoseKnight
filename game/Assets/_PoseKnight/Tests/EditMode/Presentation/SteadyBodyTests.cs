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

            Follow(steady, 0.2f, 0.9f);
            Follow(steady, 0.4f, 0.9f);

            Assert.That(steady.Joints[0].X, Is.EqualTo(0.4f));
            Assert.That(steady.Head.X, Is.EqualTo(0.4f));
        }

        [Test]
        public void KeepsAJointThroughAShortGap()
        {
            var steady = new SteadyBody();
            Follow(steady, 0.2f, 0.9f);

            Follow(steady, 0.8f, 0.1f);
            Follow(steady, 0.8f, 0.1f);

            Assert.That(steady.Joints[0].X, Is.EqualTo(0.2f));
            Assert.That(steady.Joints[0].IsSure);
        }

        [Test]
        public void GivesUpAJointThatStaysAway()
        {
            var steady = new SteadyBody();
            Follow(steady, 0.2f, 0.9f);

            for (int i = 0; i < 12; i++)
            {
                Follow(steady, 0.8f, 0.1f);
            }

            Assert.That(steady.Joints[0].IsSure, Is.False);
        }

        [Test]
        public void ShowsNothingOfTheLastPlayerToTheNextOne()
        {
            var steady = new SteadyBody();
            Follow(steady, 0.2f, 0.9f);

            steady.Forget();
            Follow(steady, 0.8f, 0.1f);

            Assert.That(steady.Joints[0].IsSure, Is.False);
        }

        private static void Follow(SteadyBody steady, float x, float certainty)
        {
            var point = new JointPoint(x, 0.5f, certainty);
            steady.Follow(Enumerable.Repeat(point, MotionWindow.JointCount).ToArray(), point, Picture);
        }
    }
}
