using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>
    /// A row of lozenges of which some are gilded. It is the same sign as the frame of the page: gold means achieved.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LozengeBand : MaskableGraphic
    {
        private const float InShade = 0.8f;

        [SerializeField] private int _count = 10;
        [SerializeField, Range(0f, 1f)] private float _share;
        [SerializeField] private Color _gold = new Color(0.93f, 0.73f, 0.21f);
        [SerializeField] private Color _ink = new Color(0.114f, 0.075f, 0.055f);
        [SerializeField] private float _pen = 4f;

        private readonly InkMesh _drawing = new InkMesh();
        private readonly List<Vector2> _shape = new List<Vector2>();

        /// <summary>From 0, none is gilded, to 1, all of them are.</summary>
        public float Share
        {
            get => _share;
            set
            {
                if (GildedOf(value) != GildedOf(_share))
                {
                    SetVerticesDirty();
                }

                _share = value;
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            Rect area = GetPixelAdjustedRect();
            float step = area.width / _count;
            var half = new Vector2(Mathf.Min(step * 0.5f, area.height * 0.62f) - _pen, (area.height * 0.5f) - _pen);
            int gilded = GildedOf(_share);
            _drawing.Begin(mesh);
            _drawing.Ink = _ink;
            _drawing.Pen = _pen;
            for (int i = 0; i < _count; i++)
            {
                var middle = new Vector2(area.xMin + ((i + 0.5f) * step), area.center.y);
                Color paint = i < gilded ? _gold : color;
                Corners(middle, half, -half.x);
                _drawing.Contour(_shape);
                _drawing.Fill(_shape, paint);
                Corners(middle, half, 0f);
                _drawing.Fill(_shape, new Color(paint.r * InShade, paint.g * InShade, paint.b * InShade, paint.a));
            }
        }

        private int GildedOf(float share)
        {
            return Mathf.RoundToInt(share * _count);
        }

        private void Corners(Vector2 middle, Vector2 half, float left)
        {
            _shape.Clear();
            _shape.Add(middle + new Vector2(0f, half.y));
            _shape.Add(middle + new Vector2(half.x, 0f));
            _shape.Add(middle + new Vector2(0f, -half.y));
            if (left < 0f)
            {
                _shape.Add(middle + new Vector2(left, 0f));
            }
        }
    }
}
