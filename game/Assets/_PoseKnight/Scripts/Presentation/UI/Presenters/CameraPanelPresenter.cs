using System;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;
using PoseKnight.Application.Settings;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.UI.Components;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Presenters
{
    /// <summary>Keeps the standard in step with the camera and with the moves of the player.</summary>
    public sealed class CameraPanelPresenter
    {
        // A swing or a shot is over in a moment. Its colour stays long enough to be noticed.
        private const float ColorSeconds = 0.6f;

        private readonly CameraPanel _panel;
        private readonly ICameraSwitch _camera;
        private readonly BodyActionSource _body;
        private readonly SettingsKeeper _settings;
        private readonly ITranslator _texts;
        private readonly Func<Texture> _picture;
        private readonly Func<Texture> _silhouette;
        private readonly Func<JointPoint> _head;

        private PlayerAction _shown;
        private float _left;
        private string _word;

        public CameraPanelPresenter(
            CameraPanel panel,
            ICameraSwitch camera,
            BodyActionSource body,
            SettingsKeeper settings,
            ITranslator texts,
            Func<Texture> picture,
            Func<Texture> silhouette,
            Func<JointPoint> head)
        {
            _panel = panel;
            _camera = camera;
            _body = body;
            _settings = settings;
            _texts = texts;
            _picture = picture;
            _silhouette = silhouette;
            _head = head;
            panel.TurnOnClicked += () => camera.TurnOn(settings.Current.CameraName);
            panel.TurnOffClicked += camera.TurnOff;
            camera.StateChanged += ShowState;
            texts.LanguageChanged += () => ShowState(camera.State);
            ShowState(camera.State);
        }

        public void Tick(float deltaSeconds, ActionReading reading)
        {
            Follow(deltaSeconds, reading);
            if (_camera.State != CameraState.On)
            {
                ShowMove(NoteOf(_camera.State));
                return;
            }

            _panel.ShowProbabilities(_body.Probabilities);
            if (_body.SeesPlayer)
            {
                _panel.ShowPlayer(_picture(), _silhouette(), _body.Body, _head(), _settings.Current.MirrorView);
                ShowMove("camera.ready");
            }
            else
            {
                _panel.ShowNobody();
                ShowMove("camera.nobody");
            }
        }

        private void Follow(float deltaSeconds, ActionReading reading)
        {
            _left -= deltaSeconds;
            if (reading.Started != PlayerAction.Idle)
            {
                _shown = reading.Started;
                _left = ColorSeconds;
            }
            else if (reading.IsBlocking)
            {
                _shown = PlayerAction.Block;
                _left = 0f;
            }
            else if (_left <= 0f)
            {
                _shown = PlayerAction.Idle;
            }
        }

        private void ShowMove(string wordWithoutMove)
        {
            string word = _shown == PlayerAction.Idle ? wordWithoutMove : $"action.{_shown.ToString().ToLowerInvariant()}";
            if (word != _word)
            {
                _word = word;
                _panel.ShowAction(_shown, _texts.Text(word));
            }
        }

        private void ShowState(CameraState state)
        {
            _word = null;
            if (state == CameraState.On)
            {
                _panel.ShowOn();
            }
            else
            {
                _panel.ShowOff(state != CameraState.Starting);
            }

            ShowMove(state == CameraState.On ? "camera.nobody" : NoteOf(state));
        }

        private static string NoteOf(CameraState state)
        {
            switch (state)
            {
                case CameraState.Starting:
                    return "camera.starting";
                case CameraState.NotFound:
                    return "camera.missing";
                default:
                    return "camera.off";
            }
        }
    }
}
