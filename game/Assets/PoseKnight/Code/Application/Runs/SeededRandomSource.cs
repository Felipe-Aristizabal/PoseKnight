using PoseKnight.Application.Ports;

namespace PoseKnight.Application.Runs
{
    /// <summary>Gives the same numbers for a seed on every runtime, which System.Random does not promise.</summary>
    public sealed class SeededRandomSource : IRandomSource
    {
        private uint _state;

        public SeededRandomSource(int seed)
        {
            // Scrambles the seed so that neighbouring seeds differ; xorshift cannot start at zero.
            uint mixed = unchecked(((uint)seed + 0x9E3779B9u) * 0x85EBCA6Bu);
            mixed ^= mixed >> 16;
            _state = mixed == 0u ? 1u : mixed;
        }

        public float NextValue()
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;

            // 24 bits fit a float exactly, so the result never rounds up to 1.
            return (_state >> 8) * (1f / 16777216f);
        }
    }
}
