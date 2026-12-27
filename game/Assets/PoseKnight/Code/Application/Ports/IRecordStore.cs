namespace PoseKnight.Application.Ports
{
    /// <summary>Remembers the best results between sessions.</summary>
    public interface IRecordStore
    {
        int BestScore { get; }

        /// <summary>Metres.</summary>
        float LongestRun { get; }

        void Save(int bestScore, float longestRun);
    }
}
