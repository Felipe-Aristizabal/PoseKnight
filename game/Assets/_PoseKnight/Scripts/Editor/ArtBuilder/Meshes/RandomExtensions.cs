using System;
using System.Collections.Generic;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>Seeded chance, so that building the art again gives the same art.</summary>
    internal static class RandomExtensions
    {
        public static float Range(this Random random, float from, float to)
        {
            return from + ((float)random.NextDouble() * (to - from));
        }

        public static T Pick<T>(this Random random, IReadOnlyList<T> choices)
        {
            return choices[random.Next(choices.Count)];
        }
    }
}
