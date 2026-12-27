using System;
using NUnit.Framework;
using PoseKnight.Application.Recognition;

namespace PoseKnight.Tests.EditMode.Application
{
    public sealed class MotionWindowTests
    {
        [Test]
        public void TheSameMovementLooksTheSameFromAnywhereAtAnySize()
        {
            float[] near = WindowOfAWave(0.5f, 0.4f, 1f);
            float[] far = WindowOfAWave(0.9f, 0.7f, 0.3f);
            Assert.That(far, Is.EqualTo(near).Within(1e-3f));
        }

        [Test]
        public void ShouldersAreTheOrigin()
        {
            float[] window = WindowOfAWave(0.5f, 0.4f, 1f);
            (float leftX, float leftY) = MotionWindow.At(window, BodyJoint.LeftShoulder, 20);
            (float rightX, float rightY) = MotionWindow.At(window, BodyJoint.RightShoulder, 20);
            Assert.That(leftX + rightX, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(leftY + rightY, Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void TheFirstPictureHoldsForTheTimeBeforeIt()
        {
            var movement = new MotionWindow();
            var window = new float[MotionWindow.Length];
            movement.Add(3.0, Body(0.5f, 0.4f, 1f, 0.2f));
            movement.Write(3.0, window);
            Assert.That(
                MotionWindow.At(window, BodyJoint.RightWrist, 0),
                Is.EqualTo(MotionWindow.At(window, BodyJoint.RightWrist, MotionWindow.Samples - 1)));
        }

        [Test]
        public void OldPicturesAreForgottenWithoutTrouble()
        {
            var movement = new MotionWindow();
            var window = new float[MotionWindow.Length];
            for (int i = 0; i < 2000; i++)
            {
                movement.Add(i / 60.0, Body(0.5f, 0.4f, 1f, 0.1f));
            }

            Assert.DoesNotThrow(() => movement.Write(1999 / 60.0, window));
        }

        [Test]
        public void NothingSeenIsAnError()
        {
            Assert.Throws<InvalidOperationException>(() => new MotionWindow().Write(0.0, new float[MotionWindow.Length]));
        }

        private static float[] WindowOfAWave(float x, float y, float size)
        {
            var movement = new MotionWindow();
            var window = new float[MotionWindow.Length];
            for (int i = 0; i < 60; i++)
            {
                movement.Add(i / 30.0, Body(x, y, size, 0.1f * (float)Math.Sin(i * 0.4)));
            }

            movement.Write(59 / 30.0, window);
            return window;
        }

        private static JointPoint[] Body(float x, float y, float size, float hand)
        {
            JointPoint At(float dx, float dy) => new JointPoint(x + (dx * size), y + (dy * size), 1f);
            return new[]
            {
                At(0f, -0.15f), At(0.1f, 0f), At(-0.1f, 0f), At(0.12f, 0.15f), At(-0.12f, 0.15f),
                At(0.12f, 0.3f), At(-0.12f + hand, 0.1f)
            };
        }
    }
}
