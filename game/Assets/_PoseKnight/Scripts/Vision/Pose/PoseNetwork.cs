using System;
using Unity.InferenceEngine;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>Finds the body points on the graphics card, one picture at a time.</summary>
    public sealed class PoseNetwork : IDisposable
    {
        private readonly PictureCutter _cutter;
        private readonly Worker _worker;
        private readonly Tensor<float> _input;
        private readonly RenderTexture _cutOut;
        private bool _isDisposed;

        public PoseNetwork(ModelAsset network, PictureCutter cutter)
        {
            _cutter = cutter;
            Model model = ModelLoader.Load(network);
            TensorShape shape = model.inputs[0].shape.ToTensorShape();
            int height = shape[2];
            int width = shape[3];
            Aspect = (float)width / height;
            _input = new Tensor<float>(shape);
            _cutOut = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            _worker = new Worker(model, SystemInfo.supportsComputeShaders ? BackendType.GPUCompute : BackendType.CPU);

            // The first run is slow, because the graphics card prepares the network for it. No player should wait for that.
            _worker.Schedule(_input);
        }

        /// <summary>Width divided by height of what the network looks at.</summary>
        public float Aspect { get; }

        public bool IsBusy { get; private set; }

        /// <summary>Writes across, down and certainty of every body point. Returns false if it was shut down.</summary>
        public async Awaitable<bool> LookAsync(Texture picture, LookRegion region, float[] answer)
        {
            IsBusy = true;
            try
            {
                _cutter.Cut(picture, region, _cutOut);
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
            UnityEngine.Object.Destroy(_cutOut);
            if (!IsBusy)
            {
                Release();
            }
        }

        // Waits for the last answer, which can arrive after the game was stopped.
        private void Release()
        {
            _worker.Dispose();
            _input.Dispose();
        }
    }
}
