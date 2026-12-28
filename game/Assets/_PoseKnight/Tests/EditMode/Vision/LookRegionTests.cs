using NUnit.Framework;
using PoseKnight.Vision.Pose;

namespace PoseKnight.Tests.EditMode.Vision
{
    public sealed class LookRegionTests
    {
        private const float Webcam = 4f / 3f;
        private const float Portrait = 3f / 4f;

        [Test]
        public void TheWholePictureFitsIntoARegionOfAnotherShape()
        {
            LookRegion region = LookRegion.Whole(Webcam, Portrait);

            Assert.That(region.Width / region.Height, Is.EqualTo(Portrait).Within(1e-5f));
            Assert.That(region.Width, Is.EqualTo(Webcam).Within(1e-5f));
            Assert.That(region.ToPicture(0.5f, 0.5f), Is.EqualTo((Webcam / 2f, 0.5f)));
        }

        [Test]
        public void ThereIsRoomAroundABody()
        {
            LookRegion region = LookRegion.Around(0.4f, 0.2f, 0.6f, 0.8f, Portrait, 1.5f);

            Assert.That(region.Height, Is.EqualTo(0.9f).Within(1e-5f));
            Assert.That(region.Width, Is.EqualTo(0.9f * Portrait).Within(1e-5f));
            Assert.That(region.ToPicture(0.5f, 0.5f).Y, Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void PlacesInTheRegionBecomePlacesOnThePicture()
        {
            var region = new LookRegion(0.6f, 0.4f, 0.3f, 0.4f);

            (float left, float top) = region.ToPicture(0f, 0f);
            (float right, float bottom) = region.ToPicture(1f, 1f);

            Assert.That(left, Is.EqualTo(0.45f).Within(1e-5f));
            Assert.That(top, Is.EqualTo(0.2f).Within(1e-5f));
            Assert.That(right, Is.EqualTo(0.75f).Within(1e-5f));
            Assert.That(bottom, Is.EqualTo(0.6f).Within(1e-5f));
        }
    }
}
