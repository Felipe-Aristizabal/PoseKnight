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

        private const float Visible = 0.3f;
        private const float Margin = 1.35f;
        private const int FewestPoints = 3;

        private static readonly int[] JointPoints = { 0, 5, 6, 7, 8, 9, 10 };

        private readonly float _regionAspect;
        private LookRegion? _next;

        /// <param name="regionAspect">Width divided by height of the network's input.</param>
        public PoseReader(float regionAspect)
        {
            _regionAspect = regionAspect;
        }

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
                if (place.Visibility > Visible)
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

            bool hasBody = false;
            for (int joint = 0; joint < JointPoints.Length; joint++)
            {
                joints[joint] = Place(answer, region, JointPoints[joint]);
                hasBody |= joints[joint].Visibility > Visible;
            }

            return hasBody;
        }

        private static JointPoint Place(ReadOnlySpan<float> answer, LookRegion region, int point)
        {
            int first = point * ValuesPerPoint;
            (float x, float y) = region.ToPicture(answer[first], answer[first + 1]);
            return new JointPoint(x, y, answer[first + 2]);
        }
    }
}
