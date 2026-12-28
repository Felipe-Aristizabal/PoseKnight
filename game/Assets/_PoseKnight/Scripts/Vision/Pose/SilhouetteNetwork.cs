using System;
using Unity.InferenceEngine;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>
    /// Finds out which parts of a picture show the player, so that the game never has to show the room behind. The
    /// answer is a picture too and never leaves the graphics card.
    /// </summary>
    public sealed class SilhouetteNetwork : IDisposable
    {
        private readonly PictureCutter _cutter;
        private readonly Worker _worker;
        private readonly Tensor<float> _input;
        private readonly RenderTexture _small;

        public SilhouetteNetwork(ModelAsset network, PictureCutter cutter)
        {
            _cutter = cutter;
            Model model = ModelLoader.Load(network);
            TensorShape shape = model.inputs[0].shape.ToTensorShape();
            _input = new Tensor<float>(shape);
            _small = new RenderTexture(shape[3], shape[2], 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            _worker = new Worker(model, SystemInfo.supportsComputeShaders ? BackendType.GPUCompute : BackendType.CPU);

            // The first run is slow, because the graphics card prepares the network for it. No player should wait for that.
            _worker.Schedule(_input);
        }

        /// <summary>An empty picture in the shape of the answer: 1 where the player is, 0 elsewhere.</summary>
        public RenderTexture CreatePicture()
        {
            return new RenderTexture(
                _small.width, _small.height, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        }

        public void Look(Texture picture, RenderTexture silhouette)
        {
            _cutter.Copy(picture, false, _small);
            TextureConverter.ToTensor(_small, _input);
            _worker.Schedule(_input);
            TextureConverter.RenderToTexture((Tensor<float>)_worker.PeekOutput(), silhouette);
        }

        public void Dispose()
        {
            _worker.Dispose();
            _input.Dispose();
            UnityEngine.Object.Destroy(_small);
        }
    }
}
