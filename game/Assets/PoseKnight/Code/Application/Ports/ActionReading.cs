using PoseKnight.Domain.Actions;

namespace PoseKnight.Application.Ports
{
    /// <summary>What the controller saw in one tick, independent of camera or keyboard.</summary>
    public readonly struct ActionReading
    {
        public ActionReading(PlayerAction started, bool isBlocking)
        {
            Started = started;
            IsBlocking = isBlocking;
        }

        /// <summary>The action that began in this tick, Idle if none.</summary>
        public PlayerAction Started { get; }

        public bool IsBlocking { get; }
    }
}
