using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>
    /// Draws flat shapes with an ink contour into the mesh of a canvas graphic. The outermost unit of a contour fades
    /// out, because a canvas is drawn without anti-aliasing.
    /// </summary>
    public sealed class InkMesh
    {
        private const float Feather = 1.4f;

        private readonly List<Vector2> _outer = new List<Vector2>();
        private readonly List<Vector2> _faded = new List<Vector2>();
        private VertexHelper _mesh;

        public Color Ink { get; set; } = Color.black;

        public float Pen { get; set; } = 5f;

        public void Begin(VertexHelper mesh)
        {
            _mesh = mesh;
            _mesh.Clear();
        }

        /// <summary>The contour of a convex shape, drawn first and wider than the shape itself.</summary>
        public void Contour(IReadOnlyList<Vector2> shape)
        {
            Grow(shape, Pen, _outer);
            Grow(shape, Pen + Feather, _faded);
            Fill(_outer, Ink);
            Color none = Ink;
            none.a = 0f;
            int first = _mesh.currentVertCount;
            for (int i = 0; i < _outer.Count; i++)
            {
                _mesh.AddVert(_outer[i], Ink, Vector4.zero);
                _mesh.AddVert(_faded[i], none, Vector4.zero);
            }

            for (int i = 0; i < _outer.Count; i++)
            {
                int a = first + i * 2;
                int b = first + (i + 1) % _outer.Count * 2;
                _mesh.AddTriangle(a, a + 1, b + 1);
                _mesh.AddTriangle(a, b + 1, b);
            }
        }

        public void Fill(IReadOnlyList<Vector2> shape, Color color)
        {
            int first = _mesh.currentVertCount;
            for (int i = 0; i < shape.Count; i++)
            {
                _mesh.AddVert(shape[i], color, Vector4.zero);
            }

            for (int i = 2; i < shape.Count; i++)
            {
                _mesh.AddTriangle(first, first + i - 1, first + i);
            }
        }

        private static void Grow(IReadOnlyList<Vector2> shape, float distance, List<Vector2> result)
        {
            result.Clear();
            float area = 0f;
            for (int i = 0; i < shape.Count; i++)
            {
                Vector2 a = shape[i];
                Vector2 b = shape[(i + 1) % shape.Count];
                area += a.x * b.y - b.x * a.y;
            }

            float turn = area >= 0f ? 1f : -1f;
            for (int i = 0; i < shape.Count; i++)
            {
                Vector2 before = (shape[i] - shape[(i + shape.Count - 1) % shape.Count]).normalized;
                Vector2 after = (shape[(i + 1) % shape.Count] - shape[i]).normalized;
                var first = new Vector2(before.y, -before.x) * turn;
                var second = new Vector2(after.y, -after.x) * turn;
                Vector2 middle = first + second;
                float square = middle.sqrMagnitude;
                Vector2 outward = square < 0.2f ? first : middle * (2f / square);
                result.Add(shape[i] + Vector2.ClampMagnitude(outward, 2.2f) * distance);
            }
        }
    }
}
