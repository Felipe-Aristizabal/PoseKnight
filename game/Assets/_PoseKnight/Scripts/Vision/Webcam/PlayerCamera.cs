using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using UnityEngine;

namespace PoseKnight.Vision.Webcam
{
    /// <summary>The webcam. It stays off until the player turns it on, and nothing is ever saved or sent.</summary>
    public sealed class PlayerCamera : ICameraSwitch, IPictureSource, IDisposable
    {
        private const int Width = 640;
        private const int Height = 480;
        private const int PicturesPerSecond = 30;
        private const float PatienceSeconds = 6f;

        // Until the first real picture arrives, Unity pretends that the camera delivers 16 x 16 pixels.
        private const int PlaceholderSize = 16;

        private WebCamTexture _picture;
        private float _secondsWithoutPicture;

        public event Action<CameraState> StateChanged;

        public CameraState State { get; private set; } = CameraState.Off;

        public IReadOnlyList<string> Names => Array.ConvertAll(WebCamTexture.devices, device => device.name);

        /// <summary>The newest picture. Only while the camera is on.</summary>
        public Texture Picture => _picture;

        public bool IsUpsideDown => _picture.videoVerticallyMirrored;

        public bool HasNewPicture => State == CameraState.On && _picture.didUpdateThisFrame;

        public void TurnOn(string name)
        {
            Release();
            IReadOnlyList<string> names = Names;
            if (names.Count == 0)
            {
                ChangeTo(CameraState.NotFound);
                return;
            }

            string chosen = Array.IndexOf((string[])names, name) >= 0 ? name : names[0];
            _picture = new WebCamTexture(chosen, Width, Height, PicturesPerSecond);
            _picture.Play();
            _secondsWithoutPicture = 0f;
            ChangeTo(CameraState.Starting);
        }

        public void TurnOff()
        {
            Release();
            ChangeTo(CameraState.Off);
        }

        /// <summary>Notices the first picture, and a camera that another program holds or that was unplugged.</summary>
        public void Tick(float deltaSeconds)
        {
            if (_picture == null)
            {
                return;
            }

            if (_picture.didUpdateThisFrame && _picture.width > PlaceholderSize)
            {
                _secondsWithoutPicture = 0f;
                ChangeTo(CameraState.On);
                return;
            }

            _secondsWithoutPicture += deltaSeconds;
            if (_secondsWithoutPicture > PatienceSeconds)
            {
                Release();
                ChangeTo(CameraState.NotFound);
            }
        }

        public void Dispose()
        {
            Release();
        }

        private void ChangeTo(CameraState state)
        {
            if (state != State)
            {
                State = state;
                StateChanged?.Invoke(state);
            }
        }

        private void Release()
        {
            if (_picture != null)
            {
                _picture.Stop();
                UnityEngine.Object.Destroy(_picture);
                _picture = null;
            }
        }
    }
}
