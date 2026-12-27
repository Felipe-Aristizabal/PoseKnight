using System;
using System.Collections.Generic;
using System.Linq;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Settings;
using PoseKnight.Presentation.Ui.Screens;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Connects the settings page with the settings. What a change does is not its business.</summary>
    public sealed class SettingsPresenter
    {
        private static readonly RecogniserChoice[] Recognisers = { RecogniserChoice.Network, RecogniserChoice.Rules };
        private static readonly bool[] YesAndNo = { true, false };

        private readonly SettingsScreen _screen;
        private readonly SettingsKeeper _settings;
        private readonly ILanguageSwitch _languages;
        private readonly ICameraSwitch _camera;
        private readonly ITranslator _texts;

        public SettingsPresenter(
            SettingsScreen screen,
            SettingsKeeper settings,
            ILanguageSwitch languages,
            ICameraSwitch camera,
            ITranslator texts)
        {
            _screen = screen;
            _settings = settings;
            _languages = languages;
            _camera = camera;
            _texts = texts;

            screen.Language.Chosen += index => settings.Change(s => s.WithLanguageCode(languages.Codes[index]));
            screen.Music.Changed += volume => settings.Change(s => s.WithMusicVolume(volume));
            screen.Effects.Changed += volume => settings.Change(s => s.WithEffectsVolume(volume));
            screen.Camera.Chosen += index => settings.Change(s => s.WithCameraName(camera.Names[index]));
            screen.Mirror.Chosen += index => settings.Change(s => s.WithMirrorView(YesAndNo[index]));
            screen.Recogniser.Chosen += index => settings.Change(s => s.WithRecogniser(Recognisers[index]));
            settings.Changed += _ => Refresh();
            texts.LanguageChanged += Refresh;
            Refresh();
        }

        public void Refresh()
        {
            GameSettings current = _settings.Current;
            List<string> languages = _languages.Codes.Select(_languages.NameOf).ToList();
            _screen.Language.Show(languages, IndexOf(_languages.Codes, current.LanguageCode));
            _screen.Music.Show(current.MusicVolume);
            _screen.Effects.Show(current.EffectsVolume);
            string[] answers = { _texts.Text("settings.yes"), _texts.Text("settings.no") };
            _screen.Mirror.Show(answers, Array.IndexOf(YesAndNo, current.MirrorView));

            IReadOnlyList<string> cameras = _camera.Names.Count > 0
                ? _camera.Names
                : new[] { _texts.Text("camera.missing") };
            _screen.Camera.Show(cameras, IndexOf(cameras, current.CameraName));

            string[] recognisers = { _texts.Text("settings.trained"), _texts.Text("settings.rules") };
            _screen.Recogniser.Show(recognisers, Array.IndexOf(Recognisers, current.Recogniser));
        }

        private static int IndexOf(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return i;
                }
            }

            return 0;
        }
    }
}
