using System;
using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>
    /// Collects flat triangles and turns them into a mesh with hard edges and one colour per facet. The material
    /// "Painted" shows these colours, so a model made this way needs no texture.
    /// </summary>
    public sealed class FacetMeshBuilder
    {
        private readonly List<Vector3> _corners = new List<Vector3>();

        // Particles read the colours of a mesh as bytes, whatever the mesh says.
        private readonly List<Color32> _colors = new List<Color32>();

        /// <summary>Where the next shapes go.</summary>
        public Matrix4x4 Place { get; set; } = Matrix4x4.identity;

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            if (Vector3.Cross(b - a, c - a).sqrMagnitude < 1e-12f)
            {
                return;
            }

            _corners.Add(Place.MultiplyPoint3x4(a));
            _corners.Add(Place.MultiplyPoint3x4(b));
            _corners.Add(Place.MultiplyPoint3x4(c));
            for (int i = 0; i < 3; i++)
            {
                _colors.Add(color.linear);
            }
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            Triangle(a, b, c, color);
            Triangle(a, c, d, color);
        }

        /// <summary>A solid as it comes from a lathe, only with sides. The rings go from the bottom to the top.</summary>
        public void Turned(int sides, params Ring[] rings)
        {
            Vector3 Corner(Ring ring, int side)
            {
                float angle = (side + 0.5f) * 2f * Mathf.PI / sides;
                return new Vector3(Mathf.Cos(angle) * ring.Radius, ring.Height, Mathf.Sin(angle) * ring.Radius);
            }

            Ring bottom = rings[0];
            Ring top = rings[rings.Length - 1];
            for (int side = 0; side < sides; side++)
            {
                for (int i = 0; i < rings.Length - 1; i++)
                {
                    Quad(
                        Corner(rings[i], side),
                        Corner(rings[i + 1], side),
                        Corner(rings[i + 1], side + 1),
                        Corner(rings[i], side + 1),
                        rings[i].Color);
                }

                Triangle(Vector3.up * bottom.Height, Corner(bottom, side), Corner(bottom, side + 1), bottom.Color);
                Triangle(Vector3.up * top.Height, Corner(top, side + 1), Corner(top, side), top.Color);
            }
        }

        /// <summary>
        /// A plate cut along an outline that goes clockwise around the origin. It bends back at both sides, like a
        /// shield, when bend is more than zero.
        /// </summary>
        public void Plate(IReadOnlyList<Vector2> outline, float front, float back, float bend, Func<Vector2, Color> color)
        {
            Vector3 Bent(Vector2 point, float depth) => new Vector3(point.x, point.y, depth - (bend * Mathf.Abs(point.x)));

            Vector2 middle = Vector2.zero;
            foreach (Vector2 point in outline)
            {
                middle += point / outline.Count;
            }

            for (int i = 0; i < outline.Count; i++)
            {
                Vector2 from = outline[i];
                Vector2 to = outline[(i + 1) % outline.Count];
                Color tone = color(((from + to) * 0.35f) + (middle * 0.3f));
                Triangle(Bent(middle, front), Bent(to, front), Bent(from, front), tone);
                Triangle(Bent(middle, back), Bent(from, back), Bent(to, back), tone);
                Quad(Bent(from, back), Bent(from, front), Bent(to, front), Bent(to, back), tone);
            }
        }

        /// <summary>A straight bar with four sides between two points.</summary>
        public void Bar(Vector3 from, Vector3 to, float width, float depth, Color color)
        {
            Matrix4x4 place = Place;
            Vector3 way = to - from;
            Vector3 sideways = Mathf.Abs(way.normalized.x) > 0.99f ? Vector3.up : Vector3.right;
            Quaternion turn = Quaternion.LookRotation(way, Vector3.Cross(way, sideways));
            Place = place * Matrix4x4.TRS(from, turn, Vector3.one);
            float x = width / 2f;
            float y = depth / 2f;
            float length = way.magnitude;
            Vector3[] near = { new Vector3(-x, -y), new Vector3(-x, y), new Vector3(x, y), new Vector3(x, -y) };
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = near[i];
                Vector3 b = near[(i + 1) % 4];
                Quad(a, a + (Vector3.forward * length), b + (Vector3.forward * length), b, color);
            }

            Quad(near[0], near[1], near[2], near[3], color);
            Quad(
                near[3] + (Vector3.forward * length),
                near[2] + (Vector3.forward * length),
                near[1] + (Vector3.forward * length),
                near[0] + (Vector3.forward * length),
                color);
            Place = place;
        }

        /// <summary>A flat piece with any number of corners that turns its face away from a point inside the solid.</summary>
        public void Facet(Vector3 inside, Color color, params Vector3[] corners)
        {
            Vector3 normal = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]);
            bool isOutward = Vector3.Dot(normal, corners[0] - inside) >= 0f;
            for (int i = 1; i < corners.Length - 1; i++)
            {
                Triangle(corners[0], corners[isOutward ? i : i + 1], corners[isOutward ? i + 1 : i], color);
            }
        }

        /// <summary>A lozenge with a ridge on both sides: the smallest solid of the game.</summary>
        public void Lozenge(float width, float height, float depth, Color light, Color dark)
        {
            Vector3 left = Vector3.left * (width / 2f);
            Vector3 right = Vector3.right * (width / 2f);
            Vector3 top = Vector3.up * (height / 2f);
            Vector3 bottom = Vector3.down * (height / 2f);
            foreach (float side in new[] { 0.5f, -0.5f })
            {
                Vector3 ridge = Vector3.forward * (side * depth);
                Facet(Vector3.zero, light, ridge, left, top);
                Facet(Vector3.zero, light, ridge, left, bottom);
                Facet(Vector3.zero, dark, ridge, right, top);
                Facet(Vector3.zero, dark, ridge, right, bottom);
            }
        }

        public Mesh Build(string name)
        {
            var corners = new int[_corners.Count];
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = i;
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(_corners);
            mesh.SetColors(_colors);
            mesh.SetTriangles(corners, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>One step of a turned solid. The colour is that of the band that starts here.</summary>
        public readonly struct Ring
        {
            public readonly float Radius;
            public readonly float Height;
            public readonly Color Color;

            public Ring(float radius, float height, Color color)
            {
                Radius = radius;
                Height = height;
                Color = color;
            }
        }
    }
}
