using System;
using PoseKnight.Domain.Combat;

namespace PoseKnight.Domain.Runs
{
    /// <summary>Adds up points from hits and from the distance run.</summary>
    public sealed class Score
    {
        private const int GoodPoints = 100;
        private const int PerfectPoints = 150;

        private int _hitPoints;
        private double _distance;

        public float Distance => (float)_distance;

        public int Total => _hitPoints + (int)_distance;

        public void AddHit(TimingGrade grade, int multiplier)
        {
            if (multiplier < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(multiplier));
            }

            if (grade == TimingGrade.Good)
            {
                _hitPoints += GoodPoints * multiplier;
            }
            else if (grade == TimingGrade.Perfect)
            {
                _hitPoints += PerfectPoints * multiplier;
            }
        }

        public void AddDistance(float metres)
        {
            if (!(metres >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(metres));
            }

            _distance += metres;
        }
    }
}
