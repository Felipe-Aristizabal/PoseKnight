namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// The numbers behind the hand-written rules, found by the study's search. Lengths are in body scales
    /// (about one shoulder width), speeds in body scales per second.
    /// </summary>
    public sealed class RuleThresholds
    {
        /// <summary>A hand must be this fast on average...</summary>
        public float SwingSpeed { get; set; }

        /// <summary>...get this far from where it was...</summary>
        public float SwingLength { get; set; }

        /// <summary>...and not go up much: at most this share of its way.</summary>
        public float SwingRise { get; set; }

        /// <summary>Both hands are this close to the height of the shoulders...</summary>
        public float GuardHeight { get; set; }

        /// <summary>...this close to each other...</summary>
        public float GuardWidth { get; set; }

        /// <summary>...this far above their elbows...</summary>
        public float GuardForearm { get; set; }

        /// <summary>...and move no further than this while the guard is held.</summary>
        public float GuardTravel { get; set; }

        /// <summary>One hand is this far from its shoulder...</summary>
        public float BowReach { get; set; }

        /// <summary>...at about shoulder height...</summary>
        public float BowHeight { get; set; }

        /// <summary>...while the other hand is this close to the chin.</summary>
        public float ChinDistance { get; set; }
    }
}
