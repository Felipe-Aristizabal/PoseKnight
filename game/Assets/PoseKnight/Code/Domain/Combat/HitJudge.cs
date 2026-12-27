using System;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Domain.Combat
{
    /// <summary>Turns an action and its moment into a grade, the single rule of what counts as a hit.</summary>
    public sealed class HitJudge
    {
        private readonly TimingWindow _raider;
        private readonly TimingWindow _mage;
        private readonly TimingWindow _flyer;

        public HitJudge(TimingWindow raider, TimingWindow mage, TimingWindow flyer)
        {
            _raider = raider ?? throw new ArgumentNullException(nameof(raider));
            _mage = mage ?? throw new ArgumentNullException(nameof(mage));
            _flyer = flyer ?? throw new ArgumentNullException(nameof(flyer));
        }

        public static HitJudge CreateDefault()
        {
            return new HitJudge(
                new TimingWindow(-0.45f, 0.20f, -0.15f, 0.15f),
                // The shield may go up at any time before the bolt, as long as it stays up.
                new TimingWindow(float.NegativeInfinity, 0.15f, -0.6f, 0f),
                new TimingWindow(-1.5f, 0f, -1.5f, -0.8f));
        }

        public TimingWindow WindowFor(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Raider:
                    return _raider;
                case ThreatKind.Mage:
                    return _mage;
                case ThreatKind.Flyer:
                    return _flyer;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }

        /// <summary>
        /// For a swing or a shot the action time is when it was made. For a block it is when the shield went up,
        /// and the caller only asks while the shield is still up at the arrival.
        /// </summary>
        public TimingGrade Judge(Threat threat, PlayerAction action, float actionTime)
        {
            if (!CounterRules.Beats(action, threat.Kind))
            {
                return TimingGrade.Miss;
            }

            return WindowFor(threat.Kind).Grade(actionTime - threat.ArrivalTime);
        }
    }
}
