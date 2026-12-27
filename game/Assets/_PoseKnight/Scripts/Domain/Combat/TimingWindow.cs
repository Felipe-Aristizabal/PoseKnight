using System;

namespace PoseKnight.Domain.Combat
{
    /// <summary>Holds the timing tolerance of one enemy as data, so it can be tuned without new code.</summary>
    public sealed class TimingWindow
    {
        // Absorbs float rounding, so that an action exactly on an edge counts.
        private const float Tolerance = 0.0001f;

        /// <summary>All values are seconds relative to the arrival; negative means before it.</summary>
        public TimingWindow(float earliest, float latest, float perfectEarliest, float perfectLatest)
        {
            if (!(earliest <= perfectEarliest && perfectEarliest <= perfectLatest && perfectLatest <= latest))
            {
                throw new ArgumentException("The perfect part must lie inside the window.");
            }

            Earliest = earliest;
            Latest = latest;
            PerfectEarliest = perfectEarliest;
            PerfectLatest = perfectLatest;
        }

        public float Earliest { get; }

        public float Latest { get; }

        public float PerfectEarliest { get; }

        public float PerfectLatest { get; }

        public TimingGrade Grade(float offset)
        {
            if (!Contains(offset, Earliest, Latest))
            {
                return TimingGrade.Miss;
            }

            return Contains(offset, PerfectEarliest, PerfectLatest) ? TimingGrade.Perfect : TimingGrade.Good;
        }

        /// <summary>True once no later action can still count.</summary>
        public bool IsOver(float offset)
        {
            return offset > Latest + Tolerance;
        }

        private static bool Contains(float offset, float from, float to)
        {
            return offset >= from - Tolerance && offset <= to + Tolerance;
        }
    }
}
