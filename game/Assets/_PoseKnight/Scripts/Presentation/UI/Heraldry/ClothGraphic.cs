using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// A banner on the canvas. It only lays out the facets, the shader "PoseKnight/Interface/Cloth" moves and paints them.
    /// The colour of the graphic is the field, the first tincture.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ClothGraphic : MaskableGraphic
    {
        private const float FacetLength = 46f;

        [SerializeField] private ClothFastening _fastening = ClothFastening.Pole;
        [SerializeField] private ClothEnd _end = ClothEnd.Swallowtail;
        [SerializeField] private float _cut = 46f;
        [SerializeField] private ClothPattern _pattern = ClothPattern.Plain;
        [SerializeField] private Color _second = Color.white;
        [SerializeField] private float _border;
        [SerializeField] private float _waves = 9f;
        [SerializeField] private float _shift;

        /// <summary>The second tincture, used by the pattern and the border.</summary>
        public Color Second
        {
            get => _second;
            set
            {
                if (_second != value)
                {
                    _second = value;
                    SetVerticesDirty();
                }
            }
        }

        public ClothPattern Pattern
        {
            get => _pattern;
            set
            {
                if (_pattern != value)
                {
                    _pattern = value;
                    SetVerticesDirty();
                }
            }
        }

        /// <summary>How deep the loose end is cut. No words fit there.</summary>
        public float Cut => _cut;

        /// <summary>How far the waves have moved a point, given in the space of this cloth.</summary>
        public Vector2 Sway(Vector2 point)
        {
            float sideways = Wind.Sideways(Along(point), _waves, _shift);
            return _fastening == ClothFastening.Pole ? new Vector2(0f, sideways) : new Vector2(sideways, 0f);
        }

        /// <summary>By how many degrees the waves have turned a point.</summary>
        public float Tilt(Vector2 point)
        {
            float along = Along(point);
            float slope = (Wind.Sideways(along + 10f, _waves, _shift) - Wind.Sideways(along - 10f, _waves, _shift)) / 20f;
            return Mathf.Atan(slope) * Mathf.Rad2Deg;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            bool flies = _fastening == ClothFastening.Pole;
            float length = flies ? rect.width : rect.height;
            float width = flies ? rect.height : rect.width;
            Vector2 start = flies ? new Vector2(rect.xMin, rect.yMin) : new Vector2(rect.xMin, rect.yMax);
            Vector2 along = flies ? Vector2.right : Vector2.down;
            Vector2 across = flies ? Vector2.up : Vector2.right;
            int columns = Mathf.Max(2, Mathf.RoundToInt(length / FacetLength));
            Color second = QualitySettings.activeColorSpace == ColorSpace.Linear ? _second.linear : _second;

            var corner = UIVertex.simpleVert;
            corner.color = color;
            corner.uv1 = new Vector4((float)_end, _cut, (float)(flies ? _pattern : Turned(_pattern)), _shift);
            corner.uv2 = second;
            corner.uv3 = new Vector4(along.x, along.y, _waves, _border);
            for (int i = 0; i <= columns; i++)
            {
                for (int side = 0; side < 2; side++)
                {
                    // Every second fold leans a little, so that the facets are not a row of equal rectangles.
                    float lean = i == 0 || i == columns ? 0f : ((i + side) % 2 == 0 ? 0.16f : -0.16f) * length / columns;
                    var at = new Vector2(length * i / columns + lean, side * width);
                    corner.position = start + along * at.x + across * at.y;
                    corner.uv0 = new Vector4(at.x, at.y, length, width);
                    mesh.AddVert(corner);
                }

                if (i > 0)
                {
                    int last = i * 2;
                    mesh.AddTriangle(last - 2, last - 1, last + 1);
                    mesh.AddTriangle(last - 2, last + 1, last);
                }
            }
        }

        // The shader counts along the cloth, but upright lines stay upright when a cloth hangs from a rail.
        private static ClothPattern Turned(ClothPattern pattern)
        {
            switch (pattern)
            {
                case ClothPattern.HatchedRed:
                    return ClothPattern.HatchedBlue;
                case ClothPattern.HatchedBlue:
                    return ClothPattern.HatchedRed;
                default:
                    return pattern;
            }
        }

        private float Along(Vector2 point)
        {
            Rect rect = rectTransform.rect;
            return _fastening == ClothFastening.Pole ? point.x - rect.xMin : rect.yMax - point.y;
        }
    }
}
