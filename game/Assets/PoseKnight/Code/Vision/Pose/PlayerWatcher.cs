using PoseKnight.Application.Recognition;
using PoseKnight.Vision.Webcam;
using UnityEngine;

namespace PoseKnight.Vision.Pose
{
    /// <summary>Leads every camera picture through the pose network to the recogniser.</summary>
    public sealed class PlayerWatcher
    {
        private readonly PlayerCamera _camera;
        private readonly PoseNetwork _network;
        private readonly PoseReader _reader;
        private readonly BodyActionSource _body;
        private readonly float[] _answer = new float[PoseReader.PointCount * PoseReader.ValuesPerPoint];
        private readonly JointPoint[] _joints = new JointPoint[MotionWindow.JointCount];

        private bool _hasUnseenPicture;
        private double _arrival;

        public PlayerWatcher(PlayerCamera camera, PoseNetwork network, BodyActionSource body)
        {
            _camera = camera;
            _network = network;
            _reader = new PoseReader(network.Aspect);
            _body = body;
        }

        /// <summary>Seconds from the arrival of a picture to the finished decision about it.</summary>
        public double Delay { get; private set; }

        public void Tick()
        {
            if (_camera.HasNewPicture)
            {
                _hasUnseenPicture = true;
                _arrival = Time.realtimeSinceStartupAsDouble;
            }

            if (_hasUnseenPicture && !_network.IsBusy)
            {
                _hasUnseenPicture = false;
                Look(_camera.Picture, _arrival);
            }
        }

        private async void Look(Texture picture, double time)
        {
            float pictureAspect = (float)picture.width / picture.height;
            LookRegion region = _reader.RegionFor(pictureAspect);
            if (!await _network.LookAsync(picture, _camera.IsUpsideDown, region, _answer))
            {
                return;
            }

            if (_reader.TryRead(_answer, region, _joints))
            {
                _body.See(time, _joints);
            }
            else
            {
                _body.SeeNobody(time);
            }

            Delay = Time.realtimeSinceStartupAsDouble - time;
        }
    }
}
