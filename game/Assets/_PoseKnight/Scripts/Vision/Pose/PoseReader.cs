using System;
using PoseKnight.Application.Recognition;

namespace PoseKnight.Vision.Pose
{
    /// <summary>
    /// Makes sense of what the pose network answers and decides where it should look next. The first look
    /// takes the whole picture; from then on the last body shows where the next one will be.
    /// The study does the same in Python (pose/rtmpose.py).
    /// </summary>
    public sealed class PoseReader
    {
        /// <summary>The network knows the 17 body points of the COCO dataset.</summary>
        public const int PointCount = 17;

        /// <summary>Across, down and certainty of a point.</summary>
        public const int ValuesPerPoint = 3;

        private const float Margin = 1.35f;
        private const int FewestPoints = 3;
        private const int Nose = 0;
        private const int LeftEar = 3;
        private const int RightEar = 4;

        private static readonly int[] JointPoints = { 0, 5, 6, 7, 8, 9, 10 };

        private readonly float _regionAspect;
        private LookRegion? _next;

        /// <param name="regionAspect">Width divided by height of the network's input.</param>
        public PoseReader(float regionAspect)
        {
            _regionAspect = regionAspect;
        }

        /// <summary>
        /// The middle of the head in the last picture. It lies between the ears, and where the only visible ear is when the
        /// player looks aside. No move needs it, but whoever draws the player does.
        /// </summary>
        public JointPoint Head { get; private set; }

        public LookRegion RegionFor(float pictureAspect)
        {
            return _next ?? LookRegion.Whole(pictureAspect, _regionAspect);
        }

        public void Forget()
        {
            _next = null;
        }

        /// <summary>Returns false if there is nobody in the picture.</summary>
        public bool TryRead(ReadOnlySpan<float> answer, LookRegion region, Span<JointPoint> joints)
        {
            float left = float.MaxValue;
            float top = float.MaxValue;
            float right = float.MinValue;
            float bottom = float.MinValue;
            int seen = 0;
            for (int point = 0; point < PointCount; point++)
            {
                JointPoint place = Place(answer, region, point);
                if (place.IsSure)
                {
                    left = Math.Min(left, place.X);
                    right = Math.Max(right, place.X);
                    top = Math.Min(top, place.Y);
                    bottom = Math.Max(bottom, place.Y);
                    seen++;
                }
            }

            _next = seen >= FewestPoints
                ? LookRegion.Around(left, top, right, bottom, _regionAspect, Margin)
                : (LookRegion?)null;

            Head = MiddleOfHead(Place(answer, region, Nose), Place(answer, region, LeftEar), Place(answer, region, RightEar));
            bool hasBody = false;
            for (int joint = 0; joint < JointPoints.Length; joint++)
            {
                joints[joint] = Place(answer, region, JointPoints[joint]);
                hasBody |= joints[joint].IsSure;
            }

            return hasBody;
        }

        // The surer ear counts more, so the middle does not jump when the other one disappears behind the head.
        private static JointPoint MiddleOfHead(JointPoint nose, JointPoint left, JointPoint right)
        {
            float leftWeight = left.IsSure ? left.Visibility : 0f;
            float rightWeight = right.IsSure ? right.Visibility : 0f;
            float both = leftWeight + rightWeight;
            return both > 0f ? JointPoint.Lerp(left, right, rightWeight / both) : nose;
        }

        private static JointPoint Place(ReadOnlySpan<float> answer, LookRegion region, int point)
        {
            int first = point * ValuesPerPoint;
            (float x, float y) = region.ToPicture(answer[first], answer[first + 1]);
            return new JointPoint(x, y, answer[first + 2]);
        }
    }
}
