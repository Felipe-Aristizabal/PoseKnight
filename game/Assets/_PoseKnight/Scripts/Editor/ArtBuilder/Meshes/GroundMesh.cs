using PoseKnight.Editor.ArtBuilder.Assets;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>
    /// The land on both sides of the road and the road itself, made of large flat facets. Both ends of every piece
    /// have the same outline, so the pieces fit together in any order.
    /// </summary>
    public static class GroundMesh
    {
        private const int Rows = 7;
        private const int Stones = 16;
        private const float RoadEdge = 2.25f;

        private static readonly float[] HalfColumns =
        {
            0.8f, 2.2f, 2.45f, 3.4f, 5.5f, 8.5f, 12.5f, 18f, 25f, 34f, 46f, 60f
        };

        private static readonly Color[] Meadow = Colors("#86AE62", "#7BA55B", "#90B66C", "#80A95F");
        private static readonly Color[] Dirt = Colors("#DDBD80", "#D5B273", "#E2C58C");
        private static readonly Color[] StoneTops = Colors("#EAD9B4", "#CDB48A");
        private static readonly Color Bank = Palette.Hex("#8A6A3E");
        private static readonly Color Verge = Palette.Hex("#5C8F4C");

        /// <summary>How high the land is at a distance from the middle of the road.</summary>
        public static float Height(float x)
        {
            float beside = Mathf.Max(0f, Mathf.Abs(x) - 2.3f);
            float bank = Mathf.Min(0.16f, beside * 0.9f);
            float hills = Mathf.Pow(Mathf.Max(0f, beside - 5f), 1.45f) * 0.06f;
            return bank + (beside * 0.03f) + hills;
        }

        public static Mesh Build(string name, int seed, float length)
        {
            var random = new System.Random(seed);
            var solid = new FacetMeshBuilder();
            float[] columns = Columns();
            Vector3[,] points = Points(columns, length, random);
            for (int i = 0; i < columns.Length - 1; i++)
            {
                float middle = Mathf.Abs(columns[i] + columns[i + 1]) / 2f;
                for (int j = 0; j < Rows; j++)
                {
                    Vector3 a = points[i, j];
                    Vector3 b = points[i, j + 1];
                    Vector3 c = points[i + 1, j + 1];
                    Vector3 d = points[i + 1, j];

                    // The diagonals change direction, otherwise the eye finds stripes.
                    if ((i + j) % 2 == 0)
                    {
                        solid.Triangle(a, b, c, ColorAt(middle, random));
                        solid.Triangle(a, c, d, ColorAt(middle, random));
                    }
                    else
                    {
                        solid.Triangle(a, b, d, ColorAt(middle, random));
                        solid.Triangle(b, c, d, ColorAt(middle, random));
                    }
                }
            }

            for (int i = 0; i < Stones; i++)
            {
                LayStone(solid, length, random);
            }

            return solid.Build(name);
        }

        private static float[] Columns()
        {
            int half = HalfColumns.Length;
            var columns = new float[half * 2];
            for (int i = 0; i < half; i++)
            {
                columns[half - 1 - i] = -HalfColumns[i];
                columns[half + i] = HalfColumns[i];
            }

            return columns;
        }

        private static Vector3[,] Points(float[] columns, float length, System.Random random)
        {
            var points = new Vector3[columns.Length, Rows + 1];
            for (int i = 0; i < columns.Length; i++)
            {
                float x = columns[i];
                float distance = Mathf.Abs(x);
                bool isOutermost = i == 0 || i == columns.Length - 1;
                float room = isOutermost ? 0f : Mathf.Min(x - columns[i - 1], columns[i + 1] - x);
                for (int j = 0; j <= Rows; j++)
                {
                    if (j == 0 || j == Rows)
                    {
                        float wave = Mathf.Sin(i * 2.4f) * 0.2f * Mathf.Clamp01((distance - 5f) / 8f);
                        points[i, j] = new Vector3(x, Height(x) + wave, length * j / Rows);
                        continue;
                    }

                    float bump = distance < 2.5f ? 0f : random.Range(-0.06f, 0.10f) * Mathf.Clamp(distance - 3f, 0f, 14f);
                    points[i, j] = new Vector3(
                        x + (random.Range(-0.28f, 0.28f) * room),
                        Height(x) + bump,
                        length * (j + random.Range(-0.25f, 0.25f)) / Rows);
                }
            }

            return points;
        }

        private static Color ColorAt(float distance, System.Random random)
        {
            if (distance < RoadEdge)
            {
                return random.Pick(Dirt);
            }

            if (distance < 2.5f)
            {
                return Bank;
            }

            return distance < 3.2f ? Verge : random.Pick(Meadow);
        }

        private static void LayStone(FacetMeshBuilder solid, float length, System.Random random)
        {
            float size = random.Range(0.16f, 0.36f);
            Color top = random.Pick(StoneTops);
            solid.Place = Matrix4x4.TRS(
                new Vector3(random.Range(-1.9f, 1.9f), 0f, random.Range(0.5f, length - 0.5f)),
                Quaternion.Euler(0f, random.Range(0f, 360f), 0f),
                new Vector3(1.25f, 1f, 1f));
            solid.Turned(
                5 + random.Next(2),
                new FacetMeshBuilder.Ring(size, -0.01f, top),
                new FacetMeshBuilder.Ring(size * 0.8f, 0.055f, top));
            solid.Place = Matrix4x4.identity;
        }

        private static Color[] Colors(params string[] hex)
        {
            return System.Array.ConvertAll(hex, Palette.Hex);
        }
    }
}
