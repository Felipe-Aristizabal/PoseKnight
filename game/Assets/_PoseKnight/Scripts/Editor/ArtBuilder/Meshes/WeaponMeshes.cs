using System;
using PoseKnight.Editor.ArtBuilder.Assets;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>
    /// The things in the knight's hands and in the air. They have the same outlines and colours as the signs of the
    /// interface, so a player who knows the sign knows the weapon.
    /// </summary>
    public static class WeaponMeshes
    {
        private static readonly Vector2[] Heater =
        {
            new Vector2(-0.46f, 0.47f), new Vector2(0f, 0.44f), new Vector2(0.46f, 0.47f), new Vector2(0.46f, 0.03f),
            new Vector2(0.36f, -0.23f), new Vector2(0f, -0.53f), new Vector2(-0.36f, -0.23f), new Vector2(-0.46f, 0.03f)
        };

        /// <summary>The blade points up and the hand is at the origin.</summary>
        public static Mesh Sword()
        {
            var solid = new FacetMeshBuilder();
            var inside = new Vector3(0f, 0.5f, 0f);
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 low = new Vector3(0f, 0.18f, 0.035f * side);
                Vector3 high = new Vector3(0f, 0.95f, 0.035f * side);
                Vector3 tip = new Vector3(0f, 1.2f, 0f);
                foreach (float half in new[] { -1f, 1f })
                {
                    Color tone = half < 0f ? Palette.White : Palette.Silver;
                    var edgeLow = new Vector3(0.085f * half, 0.18f, 0f);
                    var edgeHigh = new Vector3(0.085f * half, 0.95f, 0f);
                    solid.Facet(inside, tone, low, edgeLow, edgeHigh, high);
                    solid.Facet(inside, tone, high, edgeHigh, tip);
                }
            }

            solid.Bar(new Vector3(-0.21f, 0.15f, 0f), new Vector3(0.21f, 0.15f, 0f), 0.08f, 0.08f, Palette.Gold);
            solid.Bar(new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.13f, 0f), 0.055f, 0.055f, Palette.Wood);
            solid.Place = Matrix4x4.Translate(new Vector3(0f, -0.14f, 0f));
            solid.Lozenge(0.12f, 0.14f, 0.1f, Palette.Gold, Palette.GoldShade);
            return solid.Build("Sword");
        }

        /// <summary>The painted face looks forward. The back has the same arms, because the player sees it from behind.</summary>
        public static Mesh Shield()
        {
            const float bend = 0.32f;
            var solid = new FacetMeshBuilder();
            solid.Plate(Heater, 0.03f, -0.03f, bend, _ => Palette.White);
            Vector2[] field = Array.ConvertAll(Heater, corner => (corner * 0.86f) + new Vector2(0f, -0.004f));
            solid.Plate(field, 0.045f, -0.045f, bend, Halves(Palette.Azurite, Palette.AzuriteShade));
            foreach (float half in new[] { -1f, 1f })
            {
                var peak = new Vector2(0f, 0.17f);
                var foot = new Vector2(0.31f * half, -0.11f);
                var notch = new Vector2(0f, 0.02f);
                var end = new Vector2(0.31f * half, -0.26f);
                Vector2[] arm = half > 0f ? new[] { peak, foot, end, notch } : new[] { peak, notch, end, foot };
                solid.Plate(arm, 0.06f, -0.06f, bend, _ => half < 0f ? Palette.White : Palette.Silver);
            }

            return solid.Build("Shield");
        }

        /// <summary>The hand is at the origin and the string is on the side of the archer.</summary>
        public static Mesh Bow()
        {
            const float half = 0.69f;
            const int steps = 5;
            var solid = new FacetMeshBuilder();
            Vector3 Limb(float share) => new Vector3(
                0f, share * half, (-0.3f * share * share) + (0.12f * Mathf.Pow(Mathf.Abs(share), 6f)));
            foreach (int side in new[] { 1, -1 })
            {
                Color tone = side > 0 ? Palette.Gold : Palette.GoldShade;
                for (int i = 0; i < steps; i++)
                {
                    float width = Mathf.Lerp(0.085f, 0.045f, (float)i / steps);
                    Vector3 from = Limb(side * (float)i / steps);
                    solid.Bar(from, Limb(side * (i + 1f) / steps), width, width, tone);
                }
            }

            solid.Bar(Vector3.down * 0.11f, Vector3.up * 0.11f, 0.11f, 0.11f, Palette.WoodShade);
            solid.Bar(Limb(-1f), Limb(1f), 0.018f, 0.018f, Palette.White);
            return solid.Build("Bow");
        }

        /// <summary>Flies forward.</summary>
        public static Mesh Arrow()
        {
            var solid = new FacetMeshBuilder();
            solid.Bar(Vector3.back * 0.6f, Vector3.forward * 0.45f, 0.05f, 0.05f, Palette.Wood);
            var inside = Vector3.forward * 0.5f;
            Vector3 point = Vector3.forward * 0.78f;
            Vector3[] rim =
            {
                new Vector3(-0.11f, 0f, 0.42f), new Vector3(0f, 0.11f, 0.42f),
                new Vector3(0.11f, 0f, 0.42f), new Vector3(0f, -0.11f, 0.42f)
            };
            for (int i = 0; i < 4; i++)
            {
                solid.Facet(inside, i % 2 == 0 ? Palette.White : Palette.Silver, point, rim[i], rim[(i + 1) % 4]);
                solid.Facet(inside, Palette.Silver, Vector3.forward * 0.4f, rim[i], rim[(i + 1) % 4]);
            }

            foreach (float roll in new[] { 45f, 135f })
            {
                solid.Place = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, roll));
                solid.Bar(new Vector3(0f, 0f, -0.62f), new Vector3(0f, 0f, -0.3f), 0.26f, 0.02f, Palette.White);
            }

            return solid.Build("Arrow");
        }

        /// <summary>A solid star with eight spikes, the spell of a mage.</summary>
        public static Mesh Bolt()
        {
            var solid = new FacetMeshBuilder();
            Color[] tones = { Palette.Spell, Palette.SpellShade, Palette.Hex("#A98BF0") };
            foreach (int x in new[] { -1, 1 })
            {
                foreach (int y in new[] { -1, 1 })
                {
                    foreach (int z in new[] { -1, 1 })
                    {
                        Vector3 spike = new Vector3(x, y, z).normalized * 0.46f;
                        Vector3[] foot =
                        {
                            Vector3.right * (0.24f * x), Vector3.up * (0.24f * y), Vector3.forward * (0.24f * z)
                        };
                        for (int i = 0; i < 3; i++)
                        {
                            solid.Facet(spike * 0.3f, tones[i], spike, foot[i], foot[(i + 1) % 3]);
                        }
                    }
                }
            }

            return solid.Build("Bolt");
        }

        /// <summary>What flies away when something is hit. The particle gives it its colour.</summary>
        public static Mesh Splinter()
        {
            var solid = new FacetMeshBuilder();
            solid.Lozenge(0.7f, 1f, 0.35f, Color.white, new Color(0.8f, 0.8f, 0.8f));
            return solid.Build("Splinter");
        }

        /// <summary>The flat star of an impact, as the painters of comics draw it.</summary>
        public static Mesh Star()
        {
            const int spikes = 9;
            var solid = new FacetMeshBuilder();
            Vector3 middle = Vector3.back * 0.12f;
            Vector3 Corner(float position, float radius) => new Vector3(
                Mathf.Sin(position * 2f * Mathf.PI / spikes) * radius,
                Mathf.Cos(position * 2f * Mathf.PI / spikes) * radius,
                0f);
            for (int i = 0; i < spikes; i++)
            {
                float reach = i % 2 == 0 ? 1f : 0.78f;
                Vector3 spike = Corner(i, reach);
                solid.Facet(Vector3.forward, Color.white, middle, Corner(i - 0.5f, 0.45f), spike);
                solid.Facet(Vector3.forward, new Color(0.82f, 0.82f, 0.82f), middle, spike, Corner(i + 0.5f, 0.45f));
            }

            return solid.Build("Star");
        }

        private static Func<Vector2, Color> Halves(Color left, Color right)
        {
            return point => point.x < 0f ? left : right;
        }
    }
}
