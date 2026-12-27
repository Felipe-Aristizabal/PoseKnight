using System;

namespace PoseKnight.Domain.Runs
{
    /// <summary>Counts the hearts that decide when a run is over.</summary>
    public sealed class Health
    {
        public Health(int maximum = 3)
        {
            if (maximum <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maximum));
            }

            Maximum = maximum;
            Current = maximum;
        }

        public int Maximum { get; }

        public int Current { get; private set; }

        public bool IsEmpty => Current == 0;

        public void Damage(int amount = 1)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Current = Math.Max(0, Current - amount);
        }

        public void Heal(int amount = 1)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Current += Math.Min(amount, Maximum - Current);
        }
    }
}
