using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Environment
{
    /// <summary>The things that stand beside the road.</summary>
    public sealed class EnvironmentKit
    {
        /// <summary>Low trees that may stand close to the road.</summary>
        public IReadOnlyList<GameObject> NearTrees { get; set; }

        public IReadOnlyList<GameObject> FarTrees { get; set; }

        /// <summary>Grass, flowers, bushes and stones.</summary>
        public IReadOnlyList<GameObject> SmallThings { get; set; }

        /// <summary>One for each piece of the road, where the piece should have one.</summary>
        public IReadOnlyList<Landmark> Landmarks { get; set; }

        public sealed class Landmark
        {
            public Landmark(GameObject thing, float x, float turn = 0f, float size = 1f)
            {
                Thing = thing;
                X = x;
                Turn = turn;
                Size = size;
            }

            public GameObject Thing { get; }

            public float X { get; }

            public float Turn { get; }

            public float Size { get; }
        }
    }
}
