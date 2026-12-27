using PoseKnight.Editor.ArtBuilder.Assets;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>
    /// The parts of wooden figures like those of a puppet theatre. Bodies stand on the ground, heads and arms have
    /// their origin where they are fixed, and everybody looks forward.
    /// </summary>
    public static class DollMeshes
    {
        public static Mesh KnightBody()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                8,
                Ring(0.3f, 0f, Palette.WoodShade),
                Ring(0.3f, 0.08f, Palette.Azurite),
                Ring(0.24f, 0.55f, Palette.Gold),
                Ring(0.25f, 0.64f, Palette.Azurite),
                Ring(0.32f, 1f, Palette.Steel),
                Ring(0.15f, 1.16f, Palette.Steel));
            return solid.Build("KnightBody");
        }

        public static Mesh KnightHead()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                8,
                Ring(0.17f, 0f, Palette.SteelShade),
                Ring(0.22f, 0.08f, Palette.Steel),
                Ring(0.22f, 0.34f, Palette.Steel),
                Ring(0.12f, 0.48f, Palette.Steel));
            solid.Bar(new Vector3(-0.17f, 0.24f, 0.18f), new Vector3(0.17f, 0.24f, 0.18f), 0.06f, 0.06f, Palette.Ink);
            solid.Bar(new Vector3(0f, 0.03f, 0.2f), new Vector3(0f, 0.46f, 0.15f), 0.05f, 0.04f, Palette.Gold);
            solid.Place = Matrix4x4.TRS(new Vector3(0f, 0.6f, -0.06f), Quaternion.Euler(-25f, 90f, 0f), Vector3.one);
            solid.Lozenge(0.2f, 0.42f, 0.1f, Palette.Vermilion, Palette.VermilionShade);
            return solid.Build("KnightHead");
        }

        public static Mesh RaiderBody()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                7,
                Ring(0.38f, 0f, Palette.WoodShade),
                Ring(0.42f, 0.1f, Palette.Vermilion),
                Ring(0.46f, 0.55f, Palette.WoodShade),
                Ring(0.47f, 0.66f, Palette.Vermilion),
                Ring(0.4f, 1.05f, Palette.Goblin),
                Ring(0.18f, 1.2f, Palette.Goblin));
            return solid.Build("RaiderBody");
        }

        public static Mesh RaiderHead()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                7,
                Ring(0.2f, 0f, Palette.Goblin),
                Ring(0.3f, 0.14f, Palette.Goblin),
                Ring(0.26f, 0.36f, Palette.Goblin),
                Ring(0.12f, 0.46f, Palette.Goblin));
            foreach (float side in new[] { -1f, 1f })
            {
                solid.Bar(new Vector3(0.2f * side, 0.36f, 0f), new Vector3(0.38f * side, 0.6f, 0.04f), 0.09f, 0.09f, Palette.White);
                solid.Bar(new Vector3(0.07f * side, 0.26f, 0.24f), new Vector3(0.16f * side, 0.3f, 0.22f), 0.06f, 0.05f, Palette.Ink);
                solid.Bar(new Vector3(0.08f * side, 0.08f, 0.27f), new Vector3(0.09f * side, 0.17f, 0.29f), 0.05f, 0.05f, Palette.White);
            }

            return solid.Build("RaiderHead");
        }

        public static Mesh MageBody()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                8,
                Ring(0.5f, 0f, Palette.SpellShade),
                Ring(0.42f, 0.3f, Palette.Gold),
                Ring(0.4f, 0.38f, Palette.SpellShade),
                Ring(0.24f, 0.95f, Palette.Spell),
                Ring(0.32f, 1.15f, Palette.Spell),
                Ring(0.14f, 1.3f, Palette.Spell));
            return solid.Build("MageBody");
        }

        public static Mesh MageHead()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                7,
                Ring(0.13f, 0f, Palette.White),
                Ring(0.2f, 0.1f, Palette.White),
                Ring(0.2f, 0.26f, Palette.White));
            solid.Turned(8, Ring(0.46f, 0.26f, Palette.Night), Ring(0.24f, 0.32f, Palette.Night), Ring(0.12f, 0.66f, Palette.Night), Ring(0f, 1f, Palette.Night));
            foreach (float side in new[] { -1f, 1f })
            {
                solid.Bar(new Vector3(0.05f * side, 0.18f, 0.17f), new Vector3(0.13f * side, 0.18f, 0.16f), 0.07f, 0.05f, Palette.Spell);
            }

            return solid.Build("MageHead");
        }

        public static Mesh FlyerBody()
        {
            var solid = new FacetMeshBuilder();
            solid.Turned(
                8,
                Ring(0.16f, 0f, Palette.Madder),
                Ring(0.42f, 0.2f, Palette.Madder),
                Ring(0.46f, 0.5f, Palette.Madder),
                Ring(0.34f, 0.8f, Palette.Night),
                Ring(0.12f, 0.95f, Palette.Night));
            foreach (float side in new[] { -1f, 1f })
            {
                solid.Bar(new Vector3(0.16f * side, 0.85f, 0f), new Vector3(0.34f * side, 1.12f, 0f), 0.09f, 0.09f, Palette.White);
            }

            solid.Place = Matrix4x4.TRS(new Vector3(0f, 0.48f, 0.3f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            solid.Turned(8, Ring(0.27f, 0f, Palette.White), Ring(0.2f, 0.16f, Palette.White));
            solid.Turned(6, Ring(0.11f, 0.15f, Palette.Ink), Ring(0.09f, 0.2f, Palette.Ink));
            return solid.Build("FlyerBody");
        }

        /// <summary>An arm that hangs down, with its hand.</summary>
        public static Mesh Arm(string name, Color sleeve, Color hand, float length, float width)
        {
            var solid = new FacetMeshBuilder();
            solid.Bar(Vector3.zero, Vector3.down * length, width, width, sleeve);
            solid.Place = Matrix4x4.Translate(Vector3.down * (length + (width * 0.4f)));
            solid.Lozenge(width * 1.7f, width * 1.7f, width * 1.7f, hand, hand);
            return solid.Build(name);
        }

        /// <summary>A wing that points to the right.</summary>
        public static Mesh Wing()
        {
            var solid = new FacetMeshBuilder();
            solid.Place = Matrix4x4.Translate(new Vector3(0.55f, 0.1f, 0f));
            solid.Plate(
                new[]
                {
                    new Vector2(-0.55f, 0.05f), new Vector2(0f, 0.42f), new Vector2(0.6f, 0.36f), new Vector2(0.45f, -0.05f),
                    new Vector2(0.2f, -0.12f), new Vector2(0.05f, -0.34f), new Vector2(-0.2f, -0.18f), new Vector2(-0.5f, -0.2f)
                },
                0.03f,
                -0.03f,
                0f,
                point => point.y > 0.1f ? Palette.Night : Palette.Madder);
            return solid.Build("Wing");
        }

        public static Mesh Axe()
        {
            var solid = new FacetMeshBuilder();
            solid.Bar(Vector3.down * 0.25f, Vector3.up * 0.95f, 0.07f, 0.07f, Palette.Wood);
            solid.Place = Matrix4x4.TRS(new Vector3(0f, 0.72f, 0.2f), Quaternion.Euler(0f, 90f, 0f), Vector3.one);
            solid.Plate(
                new[]
                {
                    new Vector2(0.2f, 0.12f), new Vector2(0.2f, -0.12f), new Vector2(-0.14f, -0.32f), new Vector2(-0.22f, 0f),
                    new Vector2(-0.14f, 0.32f)
                },
                0.04f,
                -0.04f,
                0f,
                point => point.y > 0f ? Palette.White : Palette.Silver);
            return solid.Build("Axe");
        }

        public static Mesh Staff()
        {
            var solid = new FacetMeshBuilder();
            solid.Bar(Vector3.down * 0.7f, Vector3.up * 0.95f, 0.06f, 0.06f, Palette.WoodShade);
            solid.Place = Matrix4x4.Translate(Vector3.up * 1.12f);
            solid.Lozenge(0.26f, 0.38f, 0.26f, Palette.Gold, Palette.GoldShade);
            return solid.Build("Staff");
        }

        private static FacetMeshBuilder.Ring Ring(float radius, float height, Color color)
        {
            return new FacetMeshBuilder.Ring(radius, height, color);
        }
    }
}
