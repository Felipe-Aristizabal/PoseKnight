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

        private readonly JointPoint[] _joints = new JointPoint[MotionWindow.JointCount];
        private readonly float[] _lostSeconds = new float[MotionWindow.JointCount];

        public ReadOnlySpan<JointPoint> Joints => _joints;

        public void Follow(ReadOnlySpan<JointPoint> body, float deltaSeconds)
        {
            for (int i = 0; i < _joints.Length; i++)
            {
                _lostSeconds[i] = body[i].IsSure ? 0f : _lostSeconds[i] + deltaSeconds;
                if (body[i].IsSure || _lostSeconds[i] > PatienceSeconds)
                {
                    _joints[i] = body[i];
                }
            }
        }

        public void Forget()
        {
            Array.Clear(_joints, 0, _joints.Length);
            Array.Clear(_lostSeconds, 0, _lostSeconds.Length);
        }
    }
}
