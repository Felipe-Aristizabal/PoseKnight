using System;

namespace PoseKnight.Application.Recognition
{
    /// <summary>Names the movement at the end of a motion window. Rules and networks are interchangeable.</summary>
    public interface IRecogniser
    {
        /// <summary>How sure it has to be before the knight acts. Every recogniser is calibrated on its own.</summary>
        TriggerSettings Trigger { get; }

        /// <summary>Writes one probability per player action, in the order of the enum.</summary>
        void Recognise(ReadOnlySpan<float> window, Span<float> probabilities);
    }
}
