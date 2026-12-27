using System;
using UnityEngine;

namespace PoseKnight.Presentation.Flow
{
    /// <summary>The only one who changes the speed of time, so a pause and a hit can never get in each other's way.</summary>
    public sealed class TimeFlow : IDisposable
    {
        // Players need a moment to get back into their stance after a pause.
        private const float StartSeconds = 1.4f;
        private const float StumbleSpeed = 0.05f;
        private const float StumbleSeconds = 0.06f;

        private bool _isStopped;
        private float _speed = 1f;
        private float _stumble;

        public void Stop()
        {
            _isStopped = true;
            _speed = 0f;
            _stumble = 0f;
            Apply();
        }

        /// <summary>After a stop, time starts slowly.</summary>
        public void Go()
        {
            _isStopped = false;
        }

        /// <summary>Time holds its breath for a moment, which gives a perfect hit its weight.</summary>
        public void Stumble()
        {
            _stumble = StumbleSeconds;
        }

        public void Tick(float realSeconds)
        {
            if (!_isStopped)
            {
                _speed = Mathf.MoveTowards(_speed, 1f, realSeconds / StartSeconds);
                _stumble -= realSeconds;
            }

            Apply();
        }

        public void Dispose()
        {
            Time.timeScale = 1f;
        }

        private void Apply()
        {
            Time.timeScale = _stumble > 0f ? StumbleSpeed : _speed;
        }
    }
}
