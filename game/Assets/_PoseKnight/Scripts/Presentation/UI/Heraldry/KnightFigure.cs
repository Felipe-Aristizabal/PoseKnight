using System;
using System.Collections.Generic;
using PoseKnight.Application.Recognition;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// Draws the seven joints of a body as a knight: a closed helm where the head is and golden plates on both arms.
    /// The face stays hidden, as it did under a real helm, and what counts in this game shines: the arms.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class KnightFigure : MaskableGraphic
    {
        private const float Unsure = 0.3f;

        [SerializeField] private Color _gold = new Color(0.93f, 0.73f, 0.21f);
        [SerializeField] private Color _steel = new Color(0.62f, 0.64f, 0.62f);
        [SerializeField] private Color _ink = new Color(0.114f, 0.075f, 0.055f);
        [SerializeField] private Color _cloth = new Color(0.8f, 0.24f, 0.13f);
        [SerializeField] private float _pen = 5f;

        // Arms hanging down, as seen in a mirror.
        private static readonly Vector2[] Resting =
        {
            new Vector2(0f, 0.30f), new Vector2(-0.135f, 0.115f), new Vector2(0.135f, 0.115f), new Vector2(-0.18f, -0.06f),
            new Vector2(0.18f, -0.06f), new Vector2(-0.165f, -0.23f), new Vector2(0.165f, -0.23f),
        };

        private bool _isEmpty;
        private readonly Vector2[] _joints = new Vector2[7];
        private readonly bool[] _seen = new bool[7];
        private readonly InkMesh _drawing = new InkMesh();
        private readonly List<Vector2> _shape = new List<Vector2>();

        /// <summary>
        /// Shows a body. The points are measured in heights of the picture with y pointing down, the graphic is as high
        /// as the picture and its middle is the middle of the picture.
        /// </summary>
        public void Show(ReadOnlySpan<JointPoint> body, float shape, bool mirrored)
        {
            _isEmpty = false;
            for (int i = 0; i < _joints.Length; i++)
            {
                _seen[i] = i < body.Length && body[i].Visibility >= Unsure;
                if (_seen[i])
                {
                    float x = (body[i].X - shape * 0.5f) * (mirrored ? -1f : 1f);
                    _joints[i] = new Vector2(x, 0.5f - body[i].Y);
                }
            }

            SetVerticesDirty();
        }

        /// <summary>The armour alone, waiting for somebody to put it on.</summary>
        public void ShowEmpty()
        {
            _isEmpty = true;
            Resting.CopyTo(_joints, 0);
            Array.Fill(_seen, true);
            SetVerticesDirty();
        }

        public void Hide()
        {
            Array.Clear(_seen, 0, _seen.Length);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            _drawing.Begin(mesh);
            _drawing.Ink = _ink;
            _drawing.Pen = _pen;
            Vector2 left = At(BodyJoint.LeftShoulder);
            Vector2 right = At(BodyJoint.RightShoulder);
            if (!Sees(BodyJoint.LeftShoulder) || !Sees(BodyJoint.RightShoulder))
            {
                return;
            }

            float width = Mathf.Max(Vector2.Distance(left, right), rectTransform.rect.height * 0.08f);
            if (_isEmpty)
            {
                Tabard(left, right, width);
            }

            if (Sees(BodyJoint.Nose))
            {
                Helm(At(BodyJoint.Nose), left, right, width);
            }

            Arm(BodyJoint.LeftShoulder, BodyJoint.LeftElbow, BodyJoint.LeftWrist, width);
            Arm(BodyJoint.RightShoulder, BodyJoint.RightElbow, BodyJoint.RightWrist, width);
        }

        private bool Sees(BodyJoint joint)
        {
            return _seen[(int)joint];
        }

        private Vector2 At(BodyJoint joint)
        {
            Rect picture = rectTransform.rect;
            return picture.center + (_joints[(int)joint] * picture.height);
        }

        private void Arm(BodyJoint shoulder, BodyJoint elbow, BodyJoint wrist, float width)
        {
            if (Sees(elbow))
            {
                Plate(At(shoulder), At(elbow), width * 0.17f, width * 0.125f);
                if (Sees(wrist))
                {
                    Plate(At(elbow), At(wrist), width * 0.135f, width * 0.10f);
                    Glove(At(elbow), At(wrist), width * 0.13f);
                }

                Lozenge(At(elbow), At(elbow) - At(shoulder), width * 0.155f, _gold);
            }

            Lozenge(At(shoulder), Sees(elbow) ? At(elbow) - At(shoulder) : Vector2.down, width * 0.23f, _gold);
        }

        private void Plate(Vector2 from, Vector2 to, float start, float end)
        {
            Vector2 along = (to - from).normalized;
            var side = new Vector2(-along.y, along.x);
            Two(from + side * start, to + side * end, to - side * end, from - side * start, from, to, _gold);
        }

        private void Glove(Vector2 elbow, Vector2 wrist, float size)
        {
            Vector2 along = (wrist - elbow).normalized;
            var side = new Vector2(-along.y, along.x);
            Vector2 tip = wrist + along * (size * 1.5f);
            _shape.Clear();
            _shape.Add(wrist + side * (size * 0.8f));
            _shape.Add(wrist + side * size + along * (size * 0.9f));
            _shape.Add(tip + side * (size * 0.45f));
            _shape.Add(tip - side * (size * 0.45f));
            _shape.Add(wrist - side * size + along * (size * 0.9f));
            _shape.Add(wrist - side * (size * 0.8f));
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, _steel);
        }

        private void Lozenge(Vector2 at, Vector2 along, float size, Color metal)
        {
            along = along.normalized;
            var side = new Vector2(-along.y, along.x);
            Two(at - along * size, at + side * size, at + along * size, at - side * size, at - side * size, at + side * size, metal);
        }

        // A convex shape of four corners with a light and a dark half, divided by the line from "ridge" to "end".
        private void Two(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 ridge, Vector2 end, Color metal)
        {
            _shape.Clear();
            _shape.Add(a);
            _shape.Add(b);
            _shape.Add(c);
            _shape.Add(d);
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, metal);
            Vector2 cut = end - ridge;
            float sideOfA = cut.x * (a.y - ridge.y) - cut.y * (a.x - ridge.x);
            _shape.Clear();
            bool ofFour = Mathf.Abs(sideOfA) > 0.01f && (d - ridge).sqrMagnitude < 0.01f;
            if (ofFour)
            {
                _shape.Add(b);
                _shape.Add(c);
                _shape.Add(d);
            }
            else
            {
                _shape.Add(end);
                _shape.Add(c);
                _shape.Add(d);
                _shape.Add(ridge);
            }

            _drawing.Fill(_shape, Shade(metal, 0.74f));
        }

        private void Helm(Vector2 nose, Vector2 left, Vector2 right, float width)
        {
            Vector2 neck = (left + right) * 0.5f;
            Vector2 up = (nose - neck).normalized;
            up = Vector2.Lerp(up, Vector2.up, 0.35f).normalized;
            var side = new Vector2(up.y, -up.x);
            float s = width * 0.36f;
            Vector2 P(float x, float y) => nose + side * (x * s) + up * (y * s);

            _shape.Clear();
            _shape.Add(P(-0.95f, 1.25f));
            _shape.Add(P(-0.55f, 1.62f));
            _shape.Add(P(0.55f, 1.62f));
            _shape.Add(P(0.95f, 1.25f));
            _shape.Add(P(1.02f, -0.55f));
            _shape.Add(P(0.62f, -1.25f));
            _shape.Add(P(0f, -1.5f));
            _shape.Add(P(-0.62f, -1.25f));
            _shape.Add(P(-1.02f, -0.55f));
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, _steel);

            // The side away from the light, then the sights: a slit for each eye and holes to breathe.
            _shape.Clear();
            _shape.Add(P(0f, 1.62f));
            _shape.Add(P(0.55f, 1.62f));
            _shape.Add(P(0.95f, 1.25f));
            _shape.Add(P(1.02f, -0.55f));
            _shape.Add(P(0.62f, -1.25f));
            _shape.Add(P(0f, -1.5f));
            _drawing.Fill(_shape, Shade(_steel, 0.76f));
            Box(P, -0.16f, 0.16f, -1.38f, 1.60f, _gold);
            Box(P, -0.97f, 0.97f, 0.12f, 0.62f, _gold);
            Box(P, -0.84f, -0.12f, 0.24f, 0.46f, _ink);
            Box(P, 0.12f, 0.84f, 0.24f, 0.46f, _ink);
            for (int row = 0; row < 3; row++)
            {
                for (int hole = 0; hole < 2; hole++)
                {
                    float x = 0.36f + hole * 0.28f;
                    float y = -0.22f - row * 0.3f;
                    Box(P, x - 0.06f, x + 0.06f, y - 0.06f, y + 0.06f, _ink);
                    Box(P, -x - 0.06f, -x + 0.06f, y - 0.06f, y + 0.06f, _ink);
                }
            }
        }

        private void Tabard(Vector2 left, Vector2 right, float width)
        {
            Vector2 neck = (left + right) * 0.5f;
            Vector2 across = (left - right).normalized;
            Vector2 down = across.x >= 0f ? new Vector2(across.y, -across.x) : new Vector2(-across.y, across.x);
            Vector2 P(float x, float y) => neck + across * (x * width) + down * (y * width);
            _shape.Clear();
            _shape.Add(P(-0.5f, -0.06f));
            _shape.Add(P(0.5f, -0.06f));
            _shape.Add(P(0.44f, 0.9f));
            _shape.Add(P(0.56f, 1.9f));
            _shape.Add(P(-0.56f, 1.9f));
            _shape.Add(P(-0.44f, 0.9f));
            _drawing.Contour(_shape);
            _drawing.Fill(_shape, _cloth);
        }

        private void Box(Func<float, float, Vector2> place, float x0, float x1, float y0, float y1, Color fill)
        {
            _shape.Clear();
            _shape.Add(place(x0, y0));
            _shape.Add(place(x1, y0));
            _shape.Add(place(x1, y1));
            _shape.Add(place(x0, y1));
            _drawing.Fill(_shape, fill);
        }

        private static Color Shade(Color color, float light)
        {
            return new Color(color.r * light, color.g * light, color.b * light, color.a);
        }
    }
}
