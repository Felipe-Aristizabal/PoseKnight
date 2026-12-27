using System;

namespace PoseKnight.Domain.Heraldry
{
    /// <summary>
    /// Grants coats of arms. Those of a run tell what happened in it: the field and the charge show which move beat most
    /// enemies, the arrangement shows the best combo, and gold stands for a new record.
    /// </summary>
    public static class Herald
    {
        public static Arms ForRun(int bySword, int byShield, int byBow, int bestCombo, bool isNewRecord)
        {
            Tincture metal = isNewRecord ? Tincture.Gold : Tincture.Silver;
            int most = Math.Max(bySword, Math.Max(byShield, byBow));
            if (most == 0)
            {
                return new Arms(Tincture.Black, metal, Ordinary.None, Charge.Lozenge, 1);
            }

            (Tincture field, Charge charge) = most == bySword ? (Tincture.Red, Charge.Sword)
                : most == byShield ? (Tincture.Blue, Charge.Shield)
                : (Tincture.Green, Charge.Bow);
            (Ordinary ordinary, int count) = bestCombo >= 20 ? (Ordinary.Cross, 4)
                : bestCombo >= 10 ? (Ordinary.Chevron, 3)
                : bestCombo >= 5 ? (Ordinary.None, 3)
                : (Ordinary.None, 1);
            return new Arms(field, metal, ordinary, charge, count);
        }

        /// <summary>The same name always gets the same arms.</summary>
        public static Arms ForName(string name)
        {
            uint hash = Hash(name);
            var field = (Tincture)Take(ref hash, 6);
            Tincture figures = field.IsMetal()
                ? (Tincture)(2 + Take(ref hash, 4))
                : (Tincture)Take(ref hash, 2);
            var ordinary = (Ordinary)Take(ref hash, 4);
            int count = ordinary == Ordinary.Cross ? 4 : ordinary == Ordinary.None && Take(ref hash, 2) == 0 ? 1 : 3;
            return new Arms(field, figures, ordinary, (Charge)Take(ref hash, 6), count);
        }

        private static int Take(ref uint hash, uint choices)
        {
            uint taken = hash % choices;
            hash /= choices;
            return (int)taken;
        }

        // FNV-1a with a final mix. String.GetHashCode changes with every start of the game.
        private static uint Hash(string text)
        {
            uint hash = 2166136261;
            foreach (char letter in text)
            {
                hash = unchecked((hash ^ letter) * 16777619);
            }

            hash ^= hash >> 15;
            hash = unchecked(hash * 2246822519);
            return hash ^ (hash >> 13);
        }
    }
}
