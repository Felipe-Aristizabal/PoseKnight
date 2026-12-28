using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Vision.Pose;
using PoseKnight.Vision.Webcam;
using UnityEngine;

namespace PoseKnight.Bootstrap
{
    /// <summary>The way from the camera to the standard: look at the player, name the move, show what was seen.</summary>
    public sealed class PlayerSight
    {
        // From a movement to the arrival of its picture. A webcam does not tell, this is a usual value.
        private const float CameraSeconds = 0.07f;

        private readonly IPlayerCamera _camera;
        private readonly PlayerWatcher _watcher;
        private readonly BodyActionSource _body;
        private readonly CameraPanelPresenter _standard;

        public PlayerSight(
            IPlayerCamera camera, PlayerWatcher watcher, BodyActionSource body, CameraPanelPresenter standard)
        {
            _camera = camera;
            _watcher = watcher;
            _body = body;
            _standard = standard;
        }

        public bool IsOpen => _camera.State == CameraState.On;

        public bool SeesPlayer => IsOpen && _body.SeesPlayer;

        /// <summary>Seconds between a movement of the player and the moment in which the game knows about it.</summary>
        public float Delay => SeesPlayer ? CameraSeconds + (float)_watcher.Delay : 0f;

        public void Look(float seconds)
        {
            _camera.Tick(seconds);
            if (IsOpen)
            {
                _watcher.Tick();
            }
            else
            {
                _body.SeeNobody(Time.realtimeSinceStartupAsDouble);
            }
        }

        public ActionReading Read()
        {
            return _body.Read();
        }

        public void Show(float seconds, ActionReading reading)
        {
            _standard.Tick(seconds, reading);
        }
    }
}
