using System;
using PoseKnight.Application.Recognition;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// The player as a painted figure, cut out of the camera picture. The room behind is never shown.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PaintedPlayer : MaskableGraphic
    {
        private const int MeasuredWidth = 512;
        private const int MeasuredHeight = 384;

        private static readonly int SilhouetteId = Shader.PropertyToID("_Silhouette");
        private static readonly int MeasuredId = Shader.PropertyToID("_Measured");
        private static readonly int JointsId = Shader.PropertyToID("_Joints");
        private static readonly int PictureId = Shader.PropertyToID("_Picture");

        [SerializeField] private Shader _measure;

        private readonly Vector4[] _joints = new Vector4[MotionWindow.JointCount];
        private RenderTexture _measured;
        private Material _own;
        private Material _measuring;
        private Texture _camera;
        private bool _mirrored;

        public override Texture mainTexture => _camera != null ? _camera : s_WhiteTexture;

        /// <param name="picture">The upright camera picture.</param>
        /// <param name="silhouette">The share of the player in every point of the same picture.</param>
        /// <param name="joints">In picture heights, as the recognisers use them. Empty when nobody is tracked.</param>
        public void Show(Texture picture, Texture silhouette, ReadOnlySpan<JointPoint> joints, bool mirrored)
        {
            if (_own == null)
            {
                _own = new Material(material);
                material = _own;
                _measuring = new Material(_measure);
                _measured = new RenderTexture(MeasuredWidth, MeasuredHeight, 0, RenderTextureFormat.ARGBHalf)
                {
                    useMipMap = true,
                    autoGenerateMips = true,
                    filterMode = FilterMode.Trilinear,
                    wrapMode = TextureWrapMode.Clamp,
                };
            }

            float shape = (float)picture.width / picture.height;
            for (int i = 0; i < joints.Length; i++)
            {
                _joints[i] = new Vector4(joints[i].X / shape, 1f - joints[i].Y, joints[i].Visibility);
            }

            bool known = joints.Length > 0
                && joints[(int)BodyJoint.LeftShoulder].Visibility > 0.3f
                && joints[(int)BodyJoint.RightShoulder].Visibility > 0.3f;
            var layout = new Vector4(shape, known ? 1f : 0f);
            Tell(_measuring, silhouette, layout);
            Tell(_own, silhouette, layout);
            Graphics.Blit(picture, _measured, _measuring);
            _own.SetTexture(MeasuredId, _measured);
            if (_camera != picture || _mirrored != mirrored)
            {
                _camera = picture;
                _mirrored = mirrored;
                SetMaterialDirty();
                SetVerticesDirty();
            }
        }

        public void Hide()
        {
            _camera = null;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (_camera == null)
            {
                return;
            }

            Rect area = GetPixelAdjustedRect();
            var corner = UIVertex.simpleVert;
            corner.color = color;
            for (int i = 0; i < 4; i++)
            {
                int right = i & 1;
                int top = i >> 1;
                corner.position = new Vector2(right == 0 ? area.xMin : area.xMax, top == 0 ? area.yMin : area.yMax);
                corner.uv0 = new Vector4(_mirrored ? 1 - right : right, top);
                mesh.AddVert(corner);
            }

            mesh.AddTriangle(0, 2, 3);
            mesh.AddTriangle(0, 3, 1);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_own != null)
            {
                Leftovers.Remove(_own);
                Leftovers.Remove(_measuring);
                _measured.Release();
                Leftovers.Remove(_measured);
            }
        }

        private void Tell(Material step, Texture silhouette, Vector4 layout)
        {
            step.SetTexture(SilhouetteId, silhouette);
            step.SetVectorArray(JointsId, _joints);
            step.SetVector(PictureId, layout);
        }
    }
}
