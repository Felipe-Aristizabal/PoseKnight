using System;

namespace PoseKnight.Domain.Heraldry
{
    /// <summary>A coat of arms that keeps the rule of tincture. Ordinary and charges share one tincture.</summary>
    public sealed class Arms
    {
        public Arms(Tincture field, Tincture figures, Ordinary ordinary, Charge charge, int chargeCount)
        {
            if (!figures.CanLieOn(field))
            {
                throw new ArgumentException($"{figures} may not lie on {field}.", nameof(figures));
            }

            if (chargeCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(chargeCount));
            }

            Field = field;
            Figures = figures;
            Ordinary = ordinary;
            Charge = charge;
            ChargeCount = chargeCount;
        }

        public Tincture Field { get; }

        public Tincture Figures { get; }

        public Ordinary Ordinary { get; }

        public Charge Charge { get; }

        public int ChargeCount { get; }
    }
}
