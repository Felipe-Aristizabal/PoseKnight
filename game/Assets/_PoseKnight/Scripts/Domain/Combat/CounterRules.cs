using System;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Domain.Combat
{
    /// <summary>Keeps in one place which movement beats which enemy.</summary>
    public static class CounterRules
    {
        public static PlayerAction CounterTo(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Raider:
                    return PlayerAction.Slash;
                case ThreatKind.Mage:
                    return PlayerAction.Block;
                case ThreatKind.Flyer:
                    return PlayerAction.Shoot;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }

        public static bool Beats(PlayerAction action, ThreatKind kind)
        {
            return action == CounterTo(kind);
        }
    }
}
