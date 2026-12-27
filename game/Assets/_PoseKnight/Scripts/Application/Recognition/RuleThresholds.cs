namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// The numbers behind the hand-written rules, found by the study's search. Lengths are in body scales
    /// (about one shoulder width), speeds in body scales per second.
    /// </summary>
    public sealed class RuleThresholds
    {
        /// <summary>A hand must be this fast on average...</summary>
        public float SwingSpeed { get; set; } = 5f;

        /// <summary>...get this far from where it was...</summary>
        public float SwingLength { get; set; } = 1.3f;

        /// <summary>...and not go up much: at most this share of its way.</summary>
        public float SwingRise { get; set; } = 0.6f;

        /// <summary>Both hands are this close to the height of the shoulders...</summary>
        public float GuardHeight { get; set; } = 0.45f;

        /// <summary>...this close to each other...</summary>
        public float GuardWidth { get; set; } = 0.6f;

        /// <summary>...this far above their elbows...</summary>
        public float GuardForearm { get; set; } = 0.25f;

        /// <summary>...and move no further than this while the guard is held.</summary>
        public float GuardTravel { get; set; } = 0.35f;

        /// <summary>One hand is this far from its shoulder...</summary>
        public float BowReach { get; set; } = 1.1f;

        /// <summary>...at about shoulder height...</summary>
        public float BowHeight { get; set; } = 0.45f;

        /// <summary>...while the other hand is this close to the chin.</summary>
        public float ChinDistance { get; set; } = 0.6f;
    }
}
