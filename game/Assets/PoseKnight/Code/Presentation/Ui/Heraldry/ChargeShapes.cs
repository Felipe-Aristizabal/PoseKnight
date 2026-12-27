using System.Collections.Generic;
using PoseKnight.Domain.Heraldry;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>The figures on a shield as convex pieces, in a box from -1 to 1.</summary>
    public static class ChargeShapes
    {
        private static readonly Dictionary<Charge, Vector2[][]> Shapes = new Dictionary<Charge, Vector2[][]>
        {
            [Charge.Sword] = new[]
            {
                Points(0f, 0.94f, 0.14f, 0.62f, 0.12f, -0.30f, -0.12f, -0.30f, -0.14f, 0.62f),
                Points(-0.42f, -0.26f, 0.42f, -0.26f, 0.46f, -0.36f, 0.38f, -0.46f, -0.38f, -0.46f, -0.46f, -0.36f),
                Points(-0.07f, -0.44f, 0.07f, -0.44f, 0.06f, -0.74f, -0.06f, -0.74f),
                Points(0f, -0.68f, 0.13f, -0.81f, 0f, -0.95f, -0.13f, -0.81f),
            },
            [Charge.Shield] = new[]
            {
                Points(-0.72f, 0.82f, 0.72f, 0.82f, 0.74f, 0.08f, 0.56f, -0.36f, 0f, -0.90f, -0.56f, -0.36f, -0.74f, 0.08f),
            },
            [Charge.Bow] = new[]
            {
                Points(0.24f, 0.62f, -0.44f, 0.02f, -0.40f, -0.02f, 0.28f, 0.58f),
                Points(-0.44f, -0.02f, 0.24f, -0.62f, 0.28f, -0.58f, -0.40f, 0.02f),
                Points(0.26f, 0.70f, 0.42f, 0.52f, 0.32f, 0.44f, 0.18f, 0.60f),
                Points(0.42f, 0.52f, 0.54f, 0.26f, 0.42f, 0.22f, 0.32f, 0.44f),
                Points(0.54f, 0.26f, 0.58f, 0f, 0.45f, 0f, 0.42f, 0.22f),
                Points(0.58f, 0f, 0.54f, -0.26f, 0.42f, -0.22f, 0.45f, 0f),
                Points(0.54f, -0.26f, 0.42f, -0.52f, 0.32f, -0.44f, 0.42f, -0.22f),
                Points(0.42f, -0.52f, 0.26f, -0.70f, 0.18f, -0.60f, 0.32f, -0.44f),
                Points(-0.58f, 0.045f, 0.60f, 0.045f, 0.60f, -0.045f, -0.58f, -0.045f),
                Points(0.58f, 0.17f, 0.88f, 0f, 0.58f, -0.17f),
                Points(-0.74f, 0.15f, -0.56f, 0.15f, -0.42f, 0f, -0.60f, 0f),
                Points(-0.60f, 0f, -0.42f, 0f, -0.56f, -0.15f, -0.74f, -0.15f),
            },
            [Charge.Lozenge] = new[] { Points(0f, 0.95f, 0.66f, 0f, 0f, -0.95f, -0.66f, 0f) },
            [Charge.Roundel] = new[] { Ring(12, 0.76f) },
            [Charge.Star] = Star(),
        };

        public static IReadOnlyList<Vector2[]> Of(Charge charge)
        {
            return Shapes[charge];
        }

        private static Vector2[] Points(params float[] values)
        {
            var points = new Vector2[values.Length / 2];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new Vector2(values[i * 2], values[(i * 2) + 1]);
            }

            return points;
        }

        private static Vector2[] Ring(int corners, float radius)
        {
            var points = new Vector2[corners];
            for (int i = 0; i < corners; i++)
            {
                points[i] = Turned((i + 0.5f) / corners, radius);
            }

            return points;
        }

        private static Vector2[][] Star()
        {
            const int rays = 6;
            var pieces = new Vector2[rays][];
            for (int i = 0; i < rays; i++)
            {
                pieces[i] = new[]
                {
                    Vector2.zero,
                    Turned((i - 0.5f) / rays, 0.44f),
                    Turned((float)i / rays, 0.95f),
                    Turned((i + 0.5f) / rays, 0.44f),
                };
            }

            return pieces;
        }

        private static Vector2 Turned(float share, float radius)
        {
            float angle = share * 2f * Mathf.PI;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }
    }
}
