using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>
    /// The painted border around the page. Its lozenges are gilded from the bottom up while the player keeps a combo,
    /// which can be seen without looking away from the road.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PageFrame : MaskableGraphic
    {
        private static readonly int GildingId = Shader.PropertyToID("_Gilding");
        private static readonly int BandId = Shader.PropertyToID("_Band");

        [SerializeField] private float _width = 40f;
        [SerializeField] private float _lozenge = 46f;

        private Material _own;

        /// <summary>0 = plain, 1 = every lozenge is gold.</summary>
        public void Gild(float share)
        {
            Own().SetFloat(GildingId, share);
        }

        public void Tint(Color band)
        {
            Own().SetColor(BandId, band);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect page = GetPixelAdjustedRect();
            float w = _width;
            var inner = new Rect(page.xMin + w, page.yMin + w, page.width - 2f * w, page.height - 2f * w);

            // The way from the middle of the bottom to the middle of the top is 1 long.
            float way = inner.width + inner.height;
            float corner = inner.width * 0.5f / way;
            var bottom = new Vector3(0f, 1f / way, 0f);
            var side = new Vector3(corner + inner.height * 0.5f / way, 0f, 1f / way);
            var top = new Vector3(1f, -1f / way, 0f);
            Side(mesh, new Vector2(inner.xMin, page.yMin), Vector2.right, Vector2.up, inner.width, bottom);
            Side(mesh, new Vector2(inner.xMin, page.yMax), Vector2.right, Vector2.down, inner.width, top);
            Side(mesh, new Vector2(page.xMin, inner.yMin), Vector2.up, Vector2.right, inner.height, side);
            Side(mesh, new Vector2(page.xMax, inner.yMin), Vector2.up, Vector2.left, inner.height, side);
            Corner(mesh, new Vector2(page.xMin, page.yMin));
            Corner(mesh, new Vector2(page.xMax - w, page.yMin));
            Corner(mesh, new Vector2(page.xMin, page.yMax - w));
            Corner(mesh, new Vector2(page.xMax - w, page.yMax - w));
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_own != null)
            {
                Leftovers.Remove(_own);
            }
        }

        private void Side(VertexHelper mesh, Vector2 from, Vector2 along, Vector2 inward, float length, Vector3 rise)
        {
            float lozenge = length / Mathf.Max(2f, Mathf.Round(length / _lozenge / 2f) * 2f);
            Quad(mesh, from, along * length, inward * _width, new Vector2(-length * 0.5f, length * 0.5f), lozenge, false, rise);
        }

        private void Corner(VertexHelper mesh, Vector2 from)
        {
            Quad(mesh, from, Vector2.right * _width, Vector2.up * _width, new Vector2(0f, 1f), 1f, true, Vector3.zero);
        }

        private void Quad(
            VertexHelper mesh, Vector2 from, Vector2 along, Vector2 inward, Vector2 range, float lozenge, bool block, Vector3 rise)
        {
            int first = mesh.currentVertCount;
            var vertex = UIVertex.simpleVert;
            vertex.color = color;
            vertex.uv1 = rise;
            for (int i = 0; i < 4; i++)
            {
                int end = i & 1;
                int depth = i >> 1;
                vertex.position = from + along * end + inward * depth;
                vertex.uv0 = new Vector4(end == 0 ? range.x : range.y, depth, lozenge, block ? 1f : 0f);
                mesh.AddVert(vertex);
            }

            mesh.AddTriangle(first, first + 2, first + 3);
            mesh.AddTriangle(first, first + 3, first + 1);
        }

        private Material Own()
        {
            if (_own == null)
            {
                _own = new Material(material);
                material = _own;
            }

            return _own;
        }
    }
}
