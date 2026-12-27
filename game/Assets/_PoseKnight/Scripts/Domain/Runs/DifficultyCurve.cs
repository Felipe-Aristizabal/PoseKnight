using System;

namespace PoseKnight.Domain.Runs
{
    /// <summary>Makes a run harder over time, smoothly, so the player never feels a jump.</summary>
    public sealed class DifficultyCurve
    {
        private readonly float _startSpeed;
        private readonly float _endSpeed;
        private readonly float _startPause;
        private readonly float _endPause;
        private readonly float _rampSeconds;

        public DifficultyCurve(
            float startSpeed = 8f,
            float endSpeed = 15f,
            float startPause = 2.8f,
            float endPause = 1.3f,
            float rampSeconds = 120f)
        {
            if (!(startSpeed > 0f && endSpeed >= startSpeed))
            {
                throw new ArgumentOutOfRangeException(nameof(endSpeed));
            }

            if (!(endPause > 0f && startPause >= endPause))
            {
                throw new ArgumentOutOfRangeException(nameof(endPause));
            }

            if (!(rampSeconds > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(rampSeconds));
            }

            _startSpeed = startSpeed;
            _endSpeed = endSpeed;
            _startPause = startPause;
            _endPause = endPause;
            _rampSeconds = rampSeconds;
        }

        /// <summary>Metres per second.</summary>
        public float SpeedAt(float elapsedSeconds)
        {
            return _startSpeed + (_endSpeed - _startSpeed) * Ramp(elapsedSeconds);
        }

        /// <summary>Seconds between the arrivals of two threats.</summary>
        public float PauseAt(float elapsedSeconds)
        {
            return _startPause + (_endPause - _startPause) * Ramp(elapsedSeconds);
        }

        private float Ramp(float elapsedSeconds)
        {
            float t = Math.Max(0f, Math.Min(1f, elapsedSeconds / _rampSeconds));
            return t * t * (3f - 2f * t);
        }
    }
}
