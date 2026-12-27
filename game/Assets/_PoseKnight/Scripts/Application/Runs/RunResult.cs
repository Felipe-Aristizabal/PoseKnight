using System;
using PoseKnight.Domain.Combat;

namespace PoseKnight.Application.Runs
{
    /// <summary>Carries the summary of a finished run to whoever shows or stores it.</summary>
    public sealed class RunResult
    {
        private readonly int _raiders;
        private readonly int _mages;
        private readonly int _flyers;

        public RunResult(
            int score,
            float distance,
            int bestCombo,
            int raidersBeaten,
            int magesBeaten,
            int flyersBeaten,
            bool isNewRecord)
        {
            Score = score;
            Distance = distance;
            BestCombo = bestCombo;
            _raiders = raidersBeaten;
            _mages = magesBeaten;
            _flyers = flyersBeaten;
            IsNewRecord = isNewRecord;
        }

        public int Score { get; }

        /// <summary>Metres.</summary>
        public float Distance { get; }

        public int BestCombo { get; }

        public bool IsNewRecord { get; }

        public int Beaten(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Raider:
                    return _raiders;
                case ThreatKind.Mage:
                    return _mages;
                case ThreatKind.Flyer:
                    return _flyers;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }
    }
}
