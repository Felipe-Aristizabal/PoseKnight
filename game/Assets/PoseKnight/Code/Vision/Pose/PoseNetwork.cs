using System;
using Unity.InferenceEngine;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>Runs the pose network on the graphics card, one picture at a time.</summary>
    public sealed class PoseNetwork : IDisposable
    {
        private static readonly int Region = Shader.PropertyToID("_Region");
        private static readonly int IsUpsideDown = Shader.PropertyToID("_IsUpsideDown");

        private readonly Worker _worker;
        private readonly Tensor<float> _input;
        private readonly RenderTexture _cutOut;
        private readonly Material _material;
        private bool _isDisposed;

        public PoseNetwork(ModelAsset network, Shader cutOutShader)
        {
            Model model = ModelLoader.Load(network);
            TensorShape shape = model.inputs[0].shape.ToTensorShape();
            int height = shape[2];
            int width = shape[3];
            Aspect = (float)width / height;

            _input = new Tensor<float>(shape);
            _cutOut = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            _material = new Material(cutOutShader);
            _worker = new Worker(model, SystemInfo.supportsComputeShaders ? BackendType.GPUCompute : BackendType.CPU);
        }

        /// <summary>Width divided by height of what the network looks at.</summary>
        public float Aspect { get; }

        public bool IsBusy { get; private set; }

        /// <summary>Writes across, down and certainty of every body point. Returns false if it was shut down.</summary>
        public async Awaitable<bool> LookAsync(Texture picture, bool isUpsideDown, LookRegion region, float[] answer)
        {
            IsBusy = true;
            try
            {
                CutOut(picture, isUpsideDown, region);
                TextureConverter.ToTensor(_cutOut, _input);
                _worker.Schedule(_input);
                using Tensor<float> output = await ((Tensor<float>)_worker.PeekOutput()).ReadbackAndCloneAsync();
                output.AsReadOnlySpan().CopyTo(answer);
                return !_isDisposed;
            }
            finally
            {
                IsBusy = false;
                if (_isDisposed)
                {
                    Release();
                }
            }
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            if (!IsBusy)
            {
                Release();
            }
        }

        private void CutOut(Texture picture, bool isUpsideDown, LookRegion region)
        {
            float pictureAspect = (float)picture.width / picture.height;
            _material.SetVector(Region, new Vector4(
                (region.CentreX - (region.Width / 2f)) / pictureAspect,
                region.CentreY - (region.Height / 2f),
                region.Width / pictureAspect,
                region.Height));
            _material.SetFloat(IsUpsideDown, isUpsideDown ? 1f : 0f);
            Graphics.Blit(picture, _cutOut, _material);
        }

        private void Release()
        {
            _worker.Dispose();
            _input.Dispose();
            UnityEngine.Object.Destroy(_cutOut);
            UnityEngine.Object.Destroy(_material);
        }
    }
}
