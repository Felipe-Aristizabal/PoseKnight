namespace PoseKnight.Domain.Heraldry
{
    /// <summary>
    /// The oldest contrast rule there is: metal never lies on metal, and colour never on colour. Arms had to be
    /// recognised from far away.
    /// </summary>
    public static class TinctureRules
    {
        public static bool IsMetal(this Tincture tincture)
        {
            return tincture == Tincture.Gold || tincture == Tincture.Silver;
        }

        public static bool CanLieOn(this Tincture tincture, Tincture field)
        {
            return tincture.IsMetal() != field.IsMetal();
        }
    }
}
