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
        private readonly Tensor<float> _input =
            new Tensor<float>(new TensorShape(1, MotionWindow.Channels, MotionWindow.Samples));

        public NetworkRecogniser(ModelAsset network, TriggerSettings trigger)
        {
            _worker = new Worker(ModelLoader.Load(network), BackendType.CPU);
            Trigger = trigger;

            // The first answer takes much longer than all others. No player should wait for it.
            Recognise(stackalloc float[MotionWindow.Length], stackalloc float[BodyActionSource.ActionCount]);
        }

        public TriggerSettings Trigger { get; }

        public void Recognise(ReadOnlySpan<float> window, Span<float> probabilities)
        {
            // One by one, because Burst does not know the job behind Upload and would warn about it.
            for (int i = 0; i < window.Length; i++)
            {
                _input[i] = window[i];
            }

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
