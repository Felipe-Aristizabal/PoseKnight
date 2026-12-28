using System;
using PoseKnight.Application.Recognition;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// Leaves a joint where it was when the camera loses it, for a moment. Most of these gaps last only a few pictures,
    /// and the armour would flicker in every one of them.
    /// </summary>
    public sealed class SteadyBody
    {
        private const float PatienceSeconds = 0.3f;

        // The head is kept behind the joints.
        private readonly JointPoint[] _points = new JointPoint[MotionWindow.JointCount + 1];
        private readonly float[] _lostSeconds = new float[MotionWindow.JointCount + 1];

        public ReadOnlySpan<JointPoint> Joints => _points.AsSpan(0, MotionWindow.JointCount);

        public JointPoint Head => _points[MotionWindow.JointCount];

        public void Follow(ReadOnlySpan<JointPoint> joints, JointPoint head, float deltaSeconds)
        {
            for (int i = 0; i < _points.Length; i++)
            {
                JointPoint seen = i < joints.Length ? joints[i] : head;
                _lostSeconds[i] = seen.IsSure ? 0f : _lostSeconds[i] + deltaSeconds;
                if (seen.IsSure || _lostSeconds[i] > PatienceSeconds)
                {
                    _points[i] = seen;
                }
            }
        }

        public void Forget()
        {
            Array.Clear(_points, 0, _points.Length);
            Array.Clear(_lostSeconds, 0, _lostSeconds.Length);
        }
    }
}
