using System;
using PoseKnight.Application.Recognition;
using Unity.InferenceEngine;

namespace PoseKnight.Vision.Recognition
{
    /// <summary>
    /// The network that the study trained. It is so small that the processor answers faster than the way to
    /// the graphics card and back would take.
    /// </summary>
    public sealed class NetworkRecogniser : IRecogniser, IDisposable
    {
        private readonly Worker _worker;
        private readonly float[] _window = new float[MotionWindow.Length];
        private readonly Tensor<float> _input =
            new Tensor<float>(new TensorShape(1, MotionWindow.Channels, MotionWindow.Samples));

        public NetworkRecogniser(ModelAsset network)
        {
            _worker = new Worker(ModelLoader.Load(network), BackendType.CPU);
        }

        public void Recognise(ReadOnlySpan<float> window, Span<float> probabilities)
        {
            window.CopyTo(_window);
            _input.Upload(_window);
            _worker.Schedule(_input);
            var output = (Tensor<float>)_worker.PeekOutput();
            output.CompleteAllPendingOperations();
            output.AsReadOnlySpan().CopyTo(probabilities);
        }

        public void Dispose()
        {
            _worker.Dispose();
            _input.Dispose();
        }
    }
}
