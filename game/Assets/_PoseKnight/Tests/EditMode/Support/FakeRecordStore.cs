using PoseKnight.Application.Ports;

namespace PoseKnight.Tests.EditMode.Support
{
    /// <summary>Keeps records in memory so that tests touch no disk.</summary>
    public sealed class FakeRecordStore : IRecordStore
    {
        public int BestScore { get; set; }

        public float LongestRun { get; set; }

        public int Saves { get; private set; }

        public void Save(int bestScore, float longestRun)
        {
            BestScore = bestScore;
            LongestRun = longestRun;
            Saves++;
        }
    }
}
