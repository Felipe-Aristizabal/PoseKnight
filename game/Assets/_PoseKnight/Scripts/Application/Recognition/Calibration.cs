using System;

namespace PoseKnight.Application.Recognition
{
    /// <summary>The numbers that the study found for its two recognisers.</summary>
    public sealed class Calibration
    {
        public Calibration(TriggerSettings trigger, RuleThresholds rules)
        {
            Trigger = trigger;
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        /// <summary>Chosen together with the network, on films it had not learned from.</summary>
        public TriggerSettings Trigger { get; }

        public RuleThresholds Rules { get; }
    }
}
