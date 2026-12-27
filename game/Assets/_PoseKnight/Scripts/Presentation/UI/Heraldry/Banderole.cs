using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// A strip of parchment between two rolls. The people in old pictures speak on such scrolls, and so does this game.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Banderole : MaskableGraphic
    {
        private const float InShade = 0.82f;
        private const float InDeepShade = 0.62f;

        [SerializeField] private Color _ink = new Color(0.114f, 0.075f, 0.055f);
        [SerializeField] private float _pen = 5f;
        [Tooltip("How thick the rolled ends are.")]
        [SerializeField] private float _roll = 34f;
        [Tooltip("How far the rolls stand out above and below the strip.")]
        [SerializeField] private float _rise = 10f;

        private readonly InkMesh _drawing = new InkMesh();
        private readonly List<Vector2> _shape = new List<Vector2>();

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            Rect area = GetPixelAdjustedRect();
            var strip = Rect.MinMaxRect(
                area.xMin + (_roll * 0.5f), area.yMin + _rise + _pen, area.xMax - (_roll * 0.5f), area.yMax - _rise - _pen);
            _drawing.Begin(mesh);
            _drawing.Ink = _ink;
            _drawing.Pen = _pen;
            Box(strip);
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, color);

            // Where the strip goes into a roll it is already bent away from the light.
            float bend = _roll * 0.9f;
            Box(Rect.MinMaxRect(strip.xMin, strip.yMin, strip.xMin + bend, strip.yMax));
            _drawing.Fill(_shape, Shaded(InShade));
            Box(Rect.MinMaxRect(strip.xMax - bend, strip.yMin, strip.xMax, strip.yMax));
            _drawing.Fill(_shape, Shaded(InShade));
            Roll(area.xMin + _pen, area);
            Roll(area.xMax - _pen - _roll, area);
        }

        private void Roll(float left, Rect area)
        {
            float bottom = area.yMin + _pen;
            float top = area.yMax - _pen;
            float bevel = _roll * 0.28f;
            _shape.Clear();
            _shape.Add(new Vector2(left + bevel, top));
            _shape.Add(new Vector2(left + _roll - bevel, top));
            _shape.Add(new Vector2(left + _roll, top - bevel));
            _shape.Add(new Vector2(left + _roll, bottom + bevel));
            _shape.Add(new Vector2(left + _roll - bevel, bottom));
            _shape.Add(new Vector2(left + bevel, bottom));
            _shape.Add(new Vector2(left, bottom + bevel));
            _shape.Add(new Vector2(left, top - bevel));
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, color);
            _shape.Clear();
            _shape.Add(new Vector2(left + (_roll * 0.55f), top));
            _shape.Add(new Vector2(left + _roll - bevel, top));
            _shape.Add(new Vector2(left + _roll, top - bevel));
            _shape.Add(new Vector2(left + _roll, bottom + bevel));
            _shape.Add(new Vector2(left + _roll - bevel, bottom));
            _shape.Add(new Vector2(left + (_roll * 0.55f), bottom));
            _drawing.Fill(_shape, Shaded(InDeepShade));
        }

        private void Box(Rect box)
        {
            _shape.Clear();
            _shape.Add(new Vector2(box.xMin, box.yMin));
            _shape.Add(new Vector2(box.xMax, box.yMin));
            _shape.Add(new Vector2(box.xMax, box.yMax));
            _shape.Add(new Vector2(box.xMin, box.yMax));
        }

        private Color Shaded(float light)
        {
            Color parchment = color;
            return new Color(parchment.r * light, parchment.g * light, parchment.b * light, parchment.a);
        }
    }
}
