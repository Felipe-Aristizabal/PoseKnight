using System;
using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Application.Tutorials
{
    /// <summary>Teaches the movements one by one and proves the camera sees each of them.</summary>
    public sealed class TutorialSession
    {
        private const float FindBodySeconds = 1f;
        private const float BlockSeconds = 1f;
        private const int Repetitions = 2;
        private const float Tolerance = 0.0001f;

        private float _held;
        private int _count;

        public event Action<TutorialStep> StepChanged;

        public event Action Finished;

        public TutorialStep Step { get; private set; } = TutorialStep.FindBody;

        public bool WasSkipped { get; private set; }

        /// <summary>0 to 1 for the current step.</summary>
        public float Progress
        {
            get
            {
                switch (Step)
                {
                    case TutorialStep.FindBody:
                        return Math.Min(1f, _held / FindBodySeconds);
                    case TutorialStep.Block:
                        return Math.Min(1f, _held / BlockSeconds);
                    case TutorialStep.Slash:
                    case TutorialStep.Shoot:
                        return (float)_count / Repetitions;
                    default:
                        return 1f;
                }
            }
        }

        public void Tick(float deltaSeconds, ActionReading reading, bool bodyVisible)
        {
            if (!(deltaSeconds >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            }

            switch (Step)
            {
                case TutorialStep.FindBody:
                    Hold(bodyVisible, deltaSeconds, FindBodySeconds, TutorialStep.Slash);
                    break;
                case TutorialStep.Slash:
                    Repeat(reading.Started == PlayerAction.Slash, TutorialStep.Block);
                    break;
                case TutorialStep.Block:
                    Hold(reading.IsBlocking, deltaSeconds, BlockSeconds, TutorialStep.Shoot);
                    break;
                case TutorialStep.Shoot:
                    Repeat(reading.Started == PlayerAction.Shoot, TutorialStep.Done);
                    break;
            }
        }

        public void Skip()
        {
            if (Step != TutorialStep.Done)
            {
                WasSkipped = true;
                MoveTo(TutorialStep.Done);
            }
        }

        private void Hold(bool isHeld, float deltaSeconds, float required, TutorialStep next)
        {
            _held = isHeld ? _held + deltaSeconds : 0f;
            if (_held >= required - Tolerance)
            {
                MoveTo(next);
            }
        }

        private void Repeat(bool happened, TutorialStep next)
        {
            if (happened && ++_count >= Repetitions)
            {
                MoveTo(next);
            }
        }

        private void MoveTo(TutorialStep step)
        {
            Step = step;
            _held = 0f;
            _count = 0;
            StepChanged?.Invoke(step);

            if (step == TutorialStep.Done)
            {
                Finished?.Invoke();
            }
        }
    }
}
