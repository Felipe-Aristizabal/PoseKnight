using System.Linq;
using NUnit.Framework;
using PoseKnight.Application.Recognition;
using PoseKnight.Vision.Pose;

namespace PoseKnight.Tests.EditMode.Vision
{
    public sealed class PoseReaderTests
    {
        private const float Webcam = 4f / 3f;
        private const float Portrait = 3f / 4f;
        private const int Nose = 0;
        private const int LeftEar = 3;
        private const int RightEar = 4;
        private const int LeftWrist = 9;

        private readonly JointPoint[] _joints = new JointPoint[MotionWindow.JointCount];
        private PoseReader _reader;

        [SetUp]
        public void Start()
        {
            _reader = new PoseReader(Portrait);
        }

        [Test]
        public void TheFirstLookTakesTheWholePicture()
        {
            Assert.That(_reader.RegionFor(Webcam), Is.EqualTo(LookRegion.Whole(Webcam, Portrait)));
        }

        [Test]
        public void TheNextLookGoesWhereTheBodyWas()
        {
            LookRegion first = _reader.RegionFor(Webcam);

            bool found = _reader.TryRead(Answer(certainty: 0.9f), first, _joints);

            LookRegion next = _reader.RegionFor(Webcam);
            Assert.That(found);
            Assert.That(next.Height, Is.LessThan(first.Height));
            Assert.That(next.CentreX, Is.EqualTo(first.CentreX).Within(1e-5f));
            Assert.That(next.CentreY, Is.EqualTo(first.CentreY).Within(1e-5f));
        }

        [Test]
        public void WhenTheBodyIsGoneTheWholePictureIsSearchedAgain()
        {
            _reader.TryRead(Answer(certainty: 0.9f), _reader.RegionFor(Webcam), _joints);

            bool found = _reader.TryRead(Answer(certainty: 0.1f), _reader.RegionFor(Webcam), _joints);

            Assert.That(found, Is.False);
            Assert.That(_reader.RegionFor(Webcam), Is.EqualTo(LookRegion.Whole(Webcam, Portrait)));
        }

        [Test]
        public void TheGameGetsTheJointsItKnows()
        {
            float[] answer = Answer(certainty: 0.9f);
            answer[LeftWrist * PoseReader.ValuesPerPoint] = 0.25f;
            LookRegion region = _reader.RegionFor(Webcam);

            _reader.TryRead(answer, region, _joints);

            Assert.That(_joints[(int)BodyJoint.LeftWrist].X, Is.EqualTo(region.ToPicture(0.25f, 0f).X).Within(1e-5f));
        }

        [Test]
        public void TheHeadIsBetweenTheEars()
        {
            float[] answer = Answer(certainty: 0.9f);
            Put(answer, LeftEar, 0.6f, 0.9f);
            Put(answer, RightEar, 0.4f, 0.9f);
            LookRegion region = _reader.RegionFor(Webcam);

            _reader.TryRead(answer, region, _joints);

            Assert.That(_reader.Head.X, Is.EqualTo(region.ToPicture(0.5f, 0f).X).Within(1e-5f));
        }

        [Test]
        public void WhoLooksAsideShowsOneEar()
        {
            float[] answer = Answer(certainty: 0.9f);
            Put(answer, Nose, 0.3f, 0.9f);
            Put(answer, LeftEar, 0.6f, 0.9f);
            Put(answer, RightEar, 0.3f, 0.1f);
            LookRegion region = _reader.RegionFor(Webcam);

            _reader.TryRead(answer, region, _joints);

            Assert.That(_reader.Head.X, Is.EqualTo(region.ToPicture(0.6f, 0f).X).Within(1e-5f));
        }

        [Test]
        public void WithoutEarsTheNoseHasToDo()
        {
            float[] answer = Answer(certainty: 0.9f);
            Put(answer, Nose, 0.3f, 0.9f);
            Put(answer, LeftEar, 0.6f, 0.1f);
            Put(answer, RightEar, 0.6f, 0.1f);
            LookRegion region = _reader.RegionFor(Webcam);

            _reader.TryRead(answer, region, _joints);

            Assert.That(_reader.Head.X, Is.EqualTo(region.ToPicture(0.3f, 0f).X).Within(1e-5f));
        }

        private static void Put(float[] answer, int point, float across, float certainty)
        {
            answer[point * PoseReader.ValuesPerPoint] = across;
            answer[(point * PoseReader.ValuesPerPoint) + 2] = certainty;
        }

        // Points in a square around the middle of the region, all equally certain.
        private static float[] Answer(float certainty)
        {
            return Enumerable.Range(0, PoseReader.PointCount)
                .SelectMany(point => new[] { point % 2 == 0 ? 0.4f : 0.6f, point % 3 == 0 ? 0.4f : 0.6f, certainty })
                .ToArray();
        }
    }
}
