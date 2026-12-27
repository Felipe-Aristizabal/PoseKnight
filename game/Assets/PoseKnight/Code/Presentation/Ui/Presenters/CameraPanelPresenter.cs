using System;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;
using PoseKnight.Application.Settings;
using PoseKnight.Presentation.Ui.Panels;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Keeps the camera panel in step with the camera and the recogniser.</summary>
    public sealed class CameraPanelPresenter
    {
        private const float SecondsPerCount = 1f;

        private readonly CameraPanel _panel;
        private readonly ICameraSwitch _camera;
        private readonly BodyActionSource _body;
        private readonly SettingsKeeper _settings;
        private readonly ITranslator _texts;
        private readonly Func<Texture> _picture;

        private float _counting;
        private int _seenAtLastCount;
        private int _rate;
        private bool _sawPlayer;

        public CameraPanelPresenter(
            CameraPanel panel,
            ICameraSwitch camera,
            BodyActionSource body,
            SettingsKeeper settings,
            ITranslator texts,
            Func<Texture> picture)
        {
            _panel = panel;
            _camera = camera;
            _body = body;
            _settings = settings;
            _texts = texts;
            _picture = picture;

            panel.TurnOnClicked += () => camera.TurnOn(settings.Current.CameraName);
            panel.TurnOffClicked += camera.TurnOff;
            camera.StateChanged += ShowState;
            texts.LanguageChanged += () => ShowState(camera.State);
            ShowState(camera.State);
        }

        public void Tick(float deltaSeconds)
        {
            if (_camera.State != CameraState.On)
            {
                return;
            }

            Texture picture = _picture();
            _panel.ShowPicture(picture, _settings.Current.MirrorView);
            _panel.ShowProbabilities(_body.Probabilities);
            if (_body.SeesPlayer)
            {
                _panel.ShowBody(_body.Body, (float)picture.width / picture.height);
            }
            else
            {
                _panel.HideBody();
            }

            Count(deltaSeconds);
        }

        private void Count(float deltaSeconds)
        {
            _counting += deltaSeconds;
            bool changed = _body.SeesPlayer != _sawPlayer;
            if (_counting >= SecondsPerCount)
            {
                _rate = Mathf.RoundToInt((_body.BodiesSeen - _seenAtLastCount) / _counting);
                _seenAtLastCount = _body.BodiesSeen;
                _counting = 0f;
                changed = true;
            }

            if (changed)
            {
                _sawPlayer = _body.SeesPlayer;
                _panel.ShowStatus(_sawPlayer
                    ? _texts.Text("camera.rate", _rate)
                    : _texts.Text("camera.nobody"));
            }
        }

        private void ShowState(CameraState state)
        {
            switch (state)
            {
                case CameraState.On:
                    _panel.ShowOn();
                    break;
                case CameraState.Starting:
                    _panel.ShowOff(_texts.Text("camera.starting"), false);
                    break;
                case CameraState.NotFound:
                    _panel.ShowOff(_texts.Text("camera.missing"), true);
                    break;
                default:
                    _panel.ShowOff(_texts.Text("camera.off"), true);
                    break;
            }
        }
    }
}
