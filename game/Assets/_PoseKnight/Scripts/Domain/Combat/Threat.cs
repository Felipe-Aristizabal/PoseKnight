namespace PoseKnight.Domain.Combat
{
    /// <summary>Describes one incoming attack; a value, so that planning it allocates nothing.</summary>
    public readonly struct Threat
    {
        public Threat(int id, ThreatKind kind, float arrivalTime, float laneOffset)
        {
            Id = id;
            Kind = kind;
            ArrivalTime = arrivalTime;
            LaneOffset = laneOffset;
        }

        public int Id { get; }

        public ThreatKind Kind { get; }

        /// <summary>Seconds since the run started.</summary>
        public float ArrivalTime { get; }

        /// <summary>-1 to 1, used only to draw the threat.</summary>
        public float LaneOffset { get; }
    }
}
