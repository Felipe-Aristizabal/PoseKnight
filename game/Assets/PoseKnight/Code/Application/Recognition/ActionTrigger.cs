using System;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// Turns flickering probabilities into clear game events. The study measures every recogniser through the
    /// same logic (recognition/trigger.py).
    /// </summary>
    public sealed class ActionTrigger
    {
        private readonly TriggerSettings _settings;

        private PlayerAction _active;
        private PlayerAction _candidate;
        private int _agreeing;
        private double _lastStart = double.NegativeInfinity;

        public ActionTrigger(TriggerSettings settings)
        {
            _settings = settings;
        }

        public bool IsBlocking => _active == PlayerAction.Block;

        public void Reset()
        {
            _active = PlayerAction.Idle;
            _candidate = PlayerAction.Idle;
            _agreeing = 0;
            _lastStart = double.NegativeInfinity;
        }

        /// <summary>Returns the action that starts at this sample, or Idle when nothing starts.</summary>
        public PlayerAction Update(double time, ReadOnlySpan<float> probabilities)
        {
            if (_active != PlayerAction.Idle)
            {
                if (probabilities[(int)_active] >= _settings.Exit)
                {
                    return PlayerAction.Idle;
                }

                _active = PlayerAction.Idle;
            }

            PlayerAction likeliest = Likeliest(probabilities);
            if (likeliest == PlayerAction.Idle || probabilities[(int)likeliest] < _settings.Enter)
            {
                _candidate = PlayerAction.Idle;
                _agreeing = 0;
                return PlayerAction.Idle;
            }

            _agreeing = likeliest == _candidate ? _agreeing + 1 : 1;
            _candidate = likeliest;
            if (_agreeing < _settings.Confirm || time - _lastStart < _settings.Rearm)
            {
                return PlayerAction.Idle;
            }

            _active = likeliest;
            _lastStart = time;
            _candidate = PlayerAction.Idle;
            _agreeing = 0;
            return likeliest;
        }

        private static PlayerAction Likeliest(ReadOnlySpan<float> probabilities)
        {
            int best = 0;
            for (int i = 1; i < probabilities.Length; i++)
            {
                if (probabilities[i] > probabilities[best])
                {
                    best = i;
                }
            }

            return (PlayerAction)best;
        }
    }
}
