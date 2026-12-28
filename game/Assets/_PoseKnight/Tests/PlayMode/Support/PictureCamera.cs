using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Vision.Webcam;
using UnityEngine;

namespace PoseKnight.Tests.PlayMode.Support
{
    /// <summary>Looks at a picture instead of through a webcam, so a test decides what the game sees.</summary>
    public sealed class PictureCamera : IPlayerCamera
    {
        private const float SecondsPerPicture = 1f / 30f;

        private float _age;

        public event Action<CameraState> StateChanged;

        public CameraState State { get; private set; } = CameraState.Off;

        public IReadOnlyList<string> Names { get; } = new[] { "Picture" };

        public bool HasNewPicture { get; private set; }

        /// <summary>What is in front of the camera.</summary>
        public Texture Picture { get; set; }

        public bool IsUpsideDown => false;

        public void TurnOn(string name)
        {
            ChangeTo(CameraState.On);
        }

        public void TurnOff()
        {
            HasNewPicture = false;
            ChangeTo(CameraState.Off);
        }

        public void Tick(float deltaSeconds)
        {
            _age += deltaSeconds;
            HasNewPicture = State == CameraState.On && _age >= SecondsPerPicture;
            if (HasNewPicture)
            {
                _age = 0f;
            }
        }

        private void ChangeTo(CameraState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
