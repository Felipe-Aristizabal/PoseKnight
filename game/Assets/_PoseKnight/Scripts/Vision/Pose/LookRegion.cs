using System;

namespace PoseKnight.Vision.Pose
{
    /// <summary>
    /// The part of the camera picture that the pose network looks at. Everything is measured in picture
    /// heights from the top left corner, and the region may reach over the edges of the picture.
    /// </summary>
    public readonly struct LookRegion
    {
        public LookRegion(float centreX, float centreY, float width, float height)
        {
            CentreX = centreX;
            CentreY = centreY;
            Width = width;
            Height = height;
        }

        public float CentreX { get; }

        public float CentreY { get; }

        public float Width { get; }

        public float Height { get; }

        /// <summary>The smallest region of the given shape around the whole picture.</summary>
        public static LookRegion Whole(float pictureAspect, float aspect)
        {
            return Around(0f, 0f, pictureAspect, 1f, aspect, 1f);
        }

        /// <param name="aspect">Width divided by height of the region.</param>
        /// <param name="margin">1 for a tight region, more for room around it.</param>
        public static LookRegion Around(
            float left, float top, float right, float bottom, float aspect, float margin)
        {
            float width = (right - left) * margin;
            float height = (bottom - top) * margin;
            return new LookRegion(
                (left + right) / 2f,
                (top + bottom) / 2f,
                Math.Max(width, height * aspect),
                Math.Max(height, width / aspect));
        }

        /// <summary>From a place inside the region, 0 to 1 in both directions, to a place on the picture.</summary>
        public (float X, float Y) ToPicture(float across, float down)
        {
            return (CentreX + ((across - 0.5f) * Width), CentreY + ((down - 0.5f) * Height));
        }
    }
}
