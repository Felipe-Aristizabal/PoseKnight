using System;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>Copies a picture, or a region of it, into a texture of another shape.</summary>
    public sealed class PictureCutter : IDisposable
    {
        private static readonly int Region = Shader.PropertyToID("_Region");
        private static readonly int IsUpsideDown = Shader.PropertyToID("_IsUpsideDown");
        private static readonly Vector4 Whole = new Vector4(0f, 0f, 1f, 1f);

        private readonly Material _material;

        public PictureCutter(Shader shader)
        {
            _material = new Material(shader);
        }

        /// <summary>The whole picture, stretched if the shapes differ.</summary>
        public void Copy(Texture picture, bool isUpsideDown, RenderTexture target)
        {
            Draw(picture, isUpsideDown, Whole, target);
        }

        public void Cut(Texture picture, LookRegion region, RenderTexture target)
        {
            float aspect = (float)picture.width / picture.height;
            var shares = new Vector4(
                (region.CentreX - (region.Width / 2f)) / aspect,
                region.CentreY - (region.Height / 2f),
                region.Width / aspect,
                region.Height);
            Draw(picture, false, shares, target);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_material);
        }

        private void Draw(Texture picture, bool isUpsideDown, Vector4 region, RenderTexture target)
        {
            _material.SetVector(Region, region);
            _material.SetFloat(IsUpsideDown, isUpsideDown ? 1f : 0f);
            Graphics.Blit(picture, target, _material);
        }
    }
}
