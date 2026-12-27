using PoseKnight.Editor.ArtBuilder.Assets;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>Trees, bushes and stones with as few facets as possible, for the art that comes with the repository.</summary>
    public static class NatureMeshes
    {
        private static readonly Color Leaf = Palette.Hex("#5F9450");
        private static readonly Color LeafShade = Palette.Hex("#4C7F45");
        private static readonly Color LeafLight = Palette.Hex("#79A85A");
        private static readonly Color Stone = Palette.Hex("#A9A494");
        private static readonly Color StoneShade = Palette.Hex("#8C8778");

        public static Mesh Fir()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(5, Ring(0.17f, 0f, Palette.WoodShade), Ring(0.13f, 0.9f, Palette.WoodShade));
            solid.Turned(7, Ring(1.25f, 0.8f, LeafShade), Ring(0.55f, 2f, Leaf), Ring(0f, 2.3f, Leaf));
            solid.Turned(7, Ring(0.95f, 1.8f, Leaf), Ring(0.4f, 2.8f, LeafLight), Ring(0f, 3.1f, LeafLight));
            solid.Turned(7, Ring(0.65f, 2.7f, LeafLight), Ring(0f, 3.9f, LeafLight));
            return solid.Build("Fir");
        }

        public static Mesh Oak()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(6, Ring(0.42f, 0f, Palette.WoodShade), Ring(0.26f, 0.9f, Palette.Wood), Ring(0.3f, 2.4f, Palette.Wood));
            Crown(solid, new Vector3(0f, 4.1f, 0f), 2.3f);
            Crown(solid, new Vector3(1.4f, 3.1f, 0.5f), 1.35f);
            Crown(solid, new Vector3(-1.3f, 3.3f, -0.4f), 1.45f);
            return solid.Build("Oak");
        }

        public static Mesh Poplar()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(5, Ring(0.24f, 0f, Palette.WoodShade), Ring(0.2f, 1.2f, Palette.Wood));
            solid.Turned(
                7,
                Ring(0.5f, 1f, LeafShade),
                Ring(1.15f, 2.4f, Leaf),
                Ring(0.95f, 4.4f, LeafLight),
                Ring(0f, 6.4f, LeafLight));
            return solid.Build("Poplar");
        }

        public static Mesh Bush()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(6, Ring(0.6f, 0f, LeafShade), Ring(0.72f, 0.3f, Leaf), Ring(0.4f, 0.7f, LeafLight), Ring(0f, 0.82f, LeafLight));
            return solid.Build("Bush");
        }

        public static Mesh Grass()
        {
            var solid = new FacetMeshBuilder();
            for (int blade = 0; blade < 4; blade++)
            {
                solid.Place = Matrix4x4.TRS(
                    Vector3.zero, Quaternion.Euler(22f, blade * 90f, 0f), new Vector3(1f, 0.8f + (0.1f * (blade % 3)), 1f));
                solid.Turned(3, Ring(0.15f, 0f, Leaf), Ring(0f, 0.7f, LeafLight));
            }

            return solid.Build("Grass");
        }

        public static Mesh Flowers()
        {
            var solid = new FacetMeshBuilder();
            for (int flower = 0; flower < 3; flower++)
            {
                // Larger than life, otherwise the pen of the picture covers them.
                float angle = flower * 2.1f;
                Vector3 foot = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 0.34f;
                float height = 0.3f + (0.08f * flower);
                solid.Place = Matrix4x4.Translate(foot);
                solid.Bar(Vector3.zero, Vector3.up * height, 0.06f, 0.06f, Leaf);
                solid.Place = Matrix4x4.Translate(foot + (Vector3.up * height));
                Color petal = flower == 1 ? Palette.Gold : Palette.White;
                solid.Turned(5, Ring(0.05f, 0f, petal), Ring(0.24f, 0.1f, petal), Ring(0.08f, 0.16f, Palette.Gold));
            }

            return solid.Build("Flowers");
        }

        public static Mesh Boulder()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(6, Ring(0.55f, 0f, StoneShade), Ring(0.6f, 0.25f, Stone), Ring(0.32f, 0.6f, Stone));
            return solid.Build("Boulder");
        }

        public static Mesh RuinedWall()
        {
            var solid = new FacetMeshBuilder();
            float[] heights = { 1.1f, 2.6f, 3.1f, 2.2f, 2.9f, 1.4f, 0.7f };
            for (int i = 0; i < heights.Length; i++)
            {
                var foot = new Vector3((i - 3) * 0.95f, 0f, 0f);
                solid.Bar(foot, foot + (Vector3.up * heights[i]), 0.94f, 0.7f, i % 2 == 0 ? Stone : StoneShade);
            }

            solid.Place = Matrix4x4.Translate(new Vector3(0f, 1.3f, 0.36f));
            solid.Bar(new Vector3(-0.35f, 0f, 0f), new Vector3(0.35f, 0f, 0f), 0.9f, 0.04f, Palette.Ink);
            return solid.Build("RuinedWall");
        }

        public static Mesh StandingStone()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(5, Ring(0.8f, 0f, StoneShade), Ring(0.75f, 1.4f, Stone), Ring(0.45f, 2.9f, Stone));
            return solid.Build("StandingStone");
        }

        public static Mesh Stump()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(7, Ring(0.62f, 0f, Palette.WoodShade), Ring(0.46f, 0.15f, Palette.WoodShade), Ring(0.42f, 0.55f, Palette.Hex("#D9B98A")));
            return solid.Build("Stump");
        }

        private static void Crown(FacetMeshBuilder solid, Vector3 middle, float radius)
        {
            solid.Place = Matrix4x4.Translate(middle);
            solid.Turned(
                7,
                Ring(radius * 0.45f, -radius * 0.7f, LeafShade),
                Ring(radius * 0.95f, -radius * 0.25f, Leaf),
                Ring(radius * 0.85f, radius * 0.35f, LeafLight),
                Ring(radius * 0.35f, radius * 0.8f, LeafLight));
            solid.Place = Matrix4x4.identity;
        }

        private static FacetMeshBuilder.Ring Ring(float radius, float height, Color color)
        {
            return new FacetMeshBuilder.Ring(radius, height, color);
        }
    }
}
