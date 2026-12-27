using System;
using System.Collections.Generic;
using PoseKnight.Domain.Heraldry;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>Paints a coat of arms from its description, at any size and without a single picture file.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CoatOfArms : MaskableGraphic
    {
        private const float InShade = 0.84f;
        private const float FarAway = 3f;

        private static readonly Vector2[] Shield =
        {
            new Vector2(-1f, 1f), new Vector2(1f, 1f), new Vector2(1.01f, 0.1f), new Vector2(0.78f, -0.42f), new Vector2(0f, -1.02f),
            new Vector2(-0.78f, -0.42f), new Vector2(-1.01f, 0.1f),
        };

        private static readonly Vector2[] Fess = Box(-FarAway, FarAway, -0.12f, 0.26f);
        private static readonly Vector2[] Pale = Box(-0.19f, 0.19f, -FarAway, FarAway);
        private static readonly Vector2[] CrossArm = Box(-FarAway, FarAway, 0.02f, 0.40f);

        [SerializeField] private Color _ink = new Color(0.114f, 0.075f, 0.055f);
        [SerializeField] private Color _rim = new Color(0.95f, 0.93f, 0.86f);
        [SerializeField] private float _pen = 5f;

        private readonly InkMesh _drawing = new InkMesh();
        private readonly List<Vector2> _field = new List<Vector2>();
        private readonly List<Vector2> _shape = new List<Vector2>();
        private readonly List<Vector2> _shaded = new List<Vector2>();
        private readonly List<Vector2> _half = new List<Vector2>();
        private Arms _arms;
        private Color _fieldColor;
        private Color _figureColor;
        private Vector2 _middle;
        private float _unit;

        public void Show(Arms arms, Func<Tincture, Color> colorOf)
        {
            _arms = arms;
            _fieldColor = colorOf(arms.Field);
            _figureColor = colorOf(arms.Figures);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            _drawing.Begin(mesh);
            if (_arms == null)
            {
                return;
            }

            Rect area = GetPixelAdjustedRect();
            _middle = area.center;
            _unit = Mathf.Min(area.width, area.height) * 0.5f - _pen;
            _drawing.Ink = _ink;
            _drawing.Pen = _pen;
            Place(Shield, Vector2.zero, 1f, _shape);
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, _rim);
            Place(Shield, new Vector2(0f, 0.01f), 0.88f, _field);
            _drawing.Contour(_field);
            Paint(_field, _fieldColor, _middle.x);
            PaintOrdinary();
            PaintCharges();
        }

        private void PaintOrdinary()
        {
            switch (_arms.Ordinary)
            {
                case Ordinary.Fess:
                    Lay(Fess);
                    break;
                case Ordinary.Cross:
                    Lay(Pale);
                    Lay(CrossArm);
                    Paint(Clipped(Pale), _figureColor, _middle.x);
                    break;
                case Ordinary.Chevron:
                    Lay(Rafter(-1f));
                    Lay(Rafter(1f));
                    break;
            }
        }

        private void PaintCharges()
        {
            switch (_arms.Ordinary)
            {
                case Ordinary.Cross:
                    Figure(-0.53f, 0.66f, 0.27f);
                    Figure(0.53f, 0.66f, 0.27f);
                    Figure(-0.46f, -0.28f, 0.27f);
                    Figure(0.46f, -0.28f, 0.27f);
                    break;
                case Ordinary.Chevron:
                    Figure(-0.50f, 0.56f, 0.30f);
                    Figure(0.50f, 0.56f, 0.30f);
                    Figure(0f, -0.52f, 0.30f);
                    break;
                case Ordinary.Fess:
                    Figure(-0.46f, 0.59f, 0.27f);
                    Figure(0.46f, 0.59f, 0.27f);
                    Figure(0f, -0.50f, 0.30f);
                    break;
                default:
                    if (_arms.ChargeCount == 1)
                    {
                        Figure(0f, 0.08f, 0.72f);
                        break;
                    }

                    Figure(-0.43f, 0.44f, 0.38f);
                    Figure(0.43f, 0.44f, 0.38f);
                    Figure(0f, -0.42f, 0.38f);
                    break;
            }
        }

        private void Lay(Vector2[] shape)
        {
            Place(shape, Vector2.zero, 1f, _shape);
            _drawing.Inlay(_shape, _field, _figureColor);
            Paint(Clipped(shape), _figureColor, _middle.x);
        }

        private List<Vector2> Clipped(Vector2[] shape)
        {
            Place(shape, Vector2.zero, 1f, _shape);
            InkMesh.Clip(_shape, _field, _shaded);
            return _shaded;
        }

        private void Figure(float x, float y, float size)
        {
            var at = new Vector2(x, y);
            IReadOnlyList<Vector2[]> pieces = ChargeShapes.Of(_arms.Charge);
            _drawing.Pen = _pen * 0.8f;
            for (int i = 0; i < pieces.Count; i++)
            {
                Place(pieces[i], at, size, _shape);
                _drawing.Contour(_shape);
            }

            for (int i = 0; i < pieces.Count; i++)
            {
                Place(pieces[i], at, size, _shape);
                Paint(_shape, _figureColor, _middle.x + x * _unit);
            }

            _drawing.Pen = _pen;
        }

        // The light comes from the left, so everything right of its own middle is darker.
        private void Paint(IReadOnlyList<Vector2> shape, Color paint, float ridge)
        {
            _drawing.Fill(shape, paint);
            var window = new[]
            {
                new Vector2(ridge, _middle.y - (_unit * FarAway)), new Vector2(ridge + (_unit * FarAway), _middle.y - (_unit * FarAway)),
                new Vector2(ridge + (_unit * FarAway), _middle.y + (_unit * FarAway)), new Vector2(ridge, _middle.y + (_unit * FarAway)),
            };
            InkMesh.Clip(shape, window, _half);
            _drawing.Fill(_half, new Color(paint.r * InShade, paint.g * InShade, paint.b * InShade, paint.a));
        }

        private void Place(IReadOnlyList<Vector2> shape, Vector2 at, float size, List<Vector2> result)
        {
            result.Clear();
            for (int i = 0; i < shape.Count; i++)
            {
                result.Add(_middle + ((at + (shape[i] * size)) * _unit));
            }
        }

        private static Vector2[] Rafter(float side)
        {
            return new[]
            {
                new Vector2(0f, 0.44f), new Vector2(0f, 0f), new Vector2(side * 1.4f, -1.12f), new Vector2(side * 1.4f, -0.68f),
            };
        }

        private static Vector2[] Box(float left, float right, float bottom, float top)
        {
            return new[] { new Vector2(left, bottom), new Vector2(right, bottom), new Vector2(right, top), new Vector2(left, top) };
        }
    }
}
