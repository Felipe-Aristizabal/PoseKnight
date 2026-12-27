using System;

namespace PoseKnight.Application.Recognition
{
    /// <summary>Names the movement at the end of a motion window. Rules and networks are interchangeable.</summary>
    public interface IRecogniser
    {
        /// <summary>Writes one probability per player action, in the order of the enum.</summary>
        void Recognise(ReadOnlySpan<float> window, Span<float> probabilities);
    }
}
