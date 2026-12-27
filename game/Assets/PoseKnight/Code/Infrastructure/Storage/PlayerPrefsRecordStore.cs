using PoseKnight.Application.Ports;
using UnityEngine;

namespace PoseKnight.Infrastructure.Storage
{
    /// <summary>Keeps the best results in Unity's player preferences.</summary>
    public sealed class PlayerPrefsRecordStore : IRecordStore
    {
        private const string ScoreKey = "record.score";
        private const string DistanceKey = "record.distance";

        public int BestScore => PlayerPrefs.GetInt(ScoreKey, 0);

        public float LongestRun => PlayerPrefs.GetFloat(DistanceKey, 0f);

        public void Save(int bestScore, float longestRun)
        {
            PlayerPrefs.SetInt(ScoreKey, bestScore);
            PlayerPrefs.SetFloat(DistanceKey, longestRun);
            PlayerPrefs.Save();
        }
    }
}
