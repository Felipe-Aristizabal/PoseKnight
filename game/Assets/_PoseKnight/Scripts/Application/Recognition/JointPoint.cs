namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// Where a joint is in the camera picture, in picture heights from the top left corner, and how
    /// sure the pose model is about it.
    /// </summary>
    public readonly struct JointPoint
    {
        private const float Guess = 0.3f;

        public JointPoint(float x, float y, float visibility)
        {
            X = x;
            Y = y;
            Visibility = visibility;
        }

        public float X { get; }

        /// <summary>Grows downwards.</summary>
        public float Y { get; }

        /// <summary>From 0 to 1.</summary>
        public float Visibility { get; }

        /// <summary>False if the pose model is only guessing. The study draws the line at the same place.</summary>
        public bool IsSure => Visibility > Guess;

        public static JointPoint Lerp(JointPoint from, JointPoint to, float weight)
        {
            return new JointPoint(
                from.X + ((to.X - from.X) * weight),
                from.Y + ((to.Y - from.Y) * weight),
                from.Visibility + ((to.Visibility - from.Visibility) * weight));
        }
    }
}
