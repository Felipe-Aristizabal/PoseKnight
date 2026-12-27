using System;
using PoseKnight.Application.Recognition;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>Draws the body points that the camera found on top of its picture.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SkeletonGraphic : MaskableGraphic
    {
        private const float Seen = 0.3f;
        private const int CircleCorners = 14;

        private static readonly (BodyJoint From, BodyJoint To)[] Bones =
        {
            (BodyJoint.LeftShoulder, BodyJoint.RightShoulder),
            (BodyJoint.LeftShoulder, BodyJoint.LeftElbow),
            (BodyJoint.LeftElbow, BodyJoint.LeftWrist),
            (BodyJoint.RightShoulder, BodyJoint.RightElbow),
            (BodyJoint.RightElbow, BodyJoint.RightWrist)
        };

        [SerializeField] private float _thickness = 7f;

        private readonly JointPoint[] _joints = new JointPoint[MotionWindow.JointCount];
        private float _pictureAspect = 4f / 3f;
        private bool _isVisible;

        /// <param name="joints">In picture heights, as the recognisers use them.</param>
        public void Show(ReadOnlySpan<JointPoint> joints, float pictureAspect)
        {
            joints.CopyTo(_joints);
            _pictureAspect = pictureAspect;
            _isVisible = true;
            SetVerticesDirty();
        }

        public void Clear()
        {
            _isVisible = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!_isVisible)
            {
                return;
            }

            foreach ((BodyJoint from, BodyJoint to) in Bones)
            {
                JointPoint start = _joints[(int)from];
                JointPoint end = _joints[(int)to];
                if (start.Visibility > Seen && end.Visibility > Seen)
                {
                    AddLine(mesh, Place(start), Place(end));
                }
            }

            foreach (JointPoint joint in _joints)
            {
                if (joint.Visibility > Seen)
                {
                    AddCircle(mesh, Place(joint), _thickness * 1.15f);
                }
            }
        }

        private Vector2 Place(JointPoint joint)
        {
            Rect area = rectTransform.rect;
            return new Vector2(
                area.xMin + (joint.X / _pictureAspect * area.width),
                area.yMax - (joint.Y * area.height));
        }

        private void AddLine(VertexHelper mesh, Vector2 from, Vector2 to)
        {
            Vector2 side = Vector2.Perpendicular((to - from).normalized) * (_thickness / 2f);
            int first = mesh.currentVertCount;
            mesh.AddVert(from - side, color, Vector4.zero);
            mesh.AddVert(from + side, color, Vector4.zero);
            mesh.AddVert(to + side, color, Vector4.zero);
            mesh.AddVert(to - side, color, Vector4.zero);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }

        private void AddCircle(VertexHelper mesh, Vector2 centre, float radius)
        {
            int first = mesh.currentVertCount;
            mesh.AddVert(centre, color, Vector4.zero);
            for (int i = 0; i <= CircleCorners; i++)
            {
                float angle = i * 2f * Mathf.PI / CircleCorners;
                mesh.AddVert(centre + (new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius), color, Vector4.zero);
                if (i > 0)
                {
                    mesh.AddTriangle(first, first + i, first + i + 1);
                }
            }
        }
    }
}
