namespace PoseKnight.Application.Recognition
{
    /// <summary>How sure a recogniser has to be before the knight acts. Values come from the study.</summary>
    public readonly struct TriggerSettings
    {
        public static readonly TriggerSettings Default = new TriggerSettings(0.6f, 0.4f, 2, 0.35f);

        public TriggerSettings(float enter, float exit, int confirm, float rearm)
        {
            Enter = enter;
            Exit = exit;
            Confirm = confirm;
            Rearm = rearm;
        }

        /// <summary>Probability at which an action may start.</summary>
        public float Enter { get; }

        /// <summary>Probability below which it is over.</summary>
        public float Exit { get; }

        /// <summary>Samples in a row that must agree before it starts.</summary>
        public int Confirm { get; }

        /// <summary>Seconds before another action may start.</summary>
        public float Rearm { get; }
    }
}
