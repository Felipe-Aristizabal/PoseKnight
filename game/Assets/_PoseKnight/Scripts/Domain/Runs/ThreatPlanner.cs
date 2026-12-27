using System;
using PoseKnight.Domain.Combat;

namespace PoseKnight.Domain.Runs
{
    /// <summary>Chooses the threats of a run so that each one can physically be answered in time.</summary>
    public sealed class ThreatPlanner
    {
        private const int ThreatsBeforeMages = 3;
        private const int ThreatsBeforeFlyers = 6;
        private const int LongestSameKind = 3;
        private const float ChangeActionGap = 1.2f;
        private const float FlyerGap = 1.5f;

        private readonly Func<float> _nextValue;
        private readonly DifficultyCurve _difficulty;
        private readonly float _firstArrival;

        private int _count;
        private int _sameKind;
        private ThreatKind _lastKind;
        private float _lastArrival;

        /// <param name="nextValue">Seeded source of numbers from 0 (included) to 1 (excluded).</param>
        public ThreatPlanner(Func<float> nextValue, DifficultyCurve difficulty, float firstArrival = 4f)
        {
            _nextValue = nextValue ?? throw new ArgumentNullException(nameof(nextValue));
            _difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
            if (!(firstArrival >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(firstArrival));
            }

            _firstArrival = firstArrival;
        }

        public Threat Next()
        {
            ThreatKind kind = ChooseKind();
            float arrival = _count == 0 ? _firstArrival : _lastArrival + GapBefore(kind);
            float lane = _nextValue() * 2f - 1f;

            _sameKind = _count > 0 && kind == _lastKind ? _sameKind + 1 : 1;
            _lastKind = kind;
            _lastArrival = arrival;

            return new Threat(_count++, kind, arrival, lane);
        }

        // Kinds join in enum order, so the first "available" values are the ones in play.
        private ThreatKind ChooseKind()
        {
            int available = _count < ThreatsBeforeMages ? 1 : _count < ThreatsBeforeFlyers ? 2 : 3;
            bool mustChange = available > 1 && _sameKind >= LongestSameKind;
            int choices = mustChange ? available - 1 : available;
            int pick = Math.Min((int)(_nextValue() * choices), choices - 1);

            if (mustChange && pick >= (int)_lastKind)
            {
                pick++;
            }

            return (ThreatKind)pick;
        }

        private float GapBefore(ThreatKind kind)
        {
            float gap = _difficulty.PauseAt(_lastArrival);

            if (kind != _lastKind)
            {
                gap = Math.Max(gap, ChangeActionGap);
            }

            if (kind == ThreatKind.Flyer)
            {
                gap = Math.Max(gap, FlyerGap);
            }

            return gap;
        }
    }
}
