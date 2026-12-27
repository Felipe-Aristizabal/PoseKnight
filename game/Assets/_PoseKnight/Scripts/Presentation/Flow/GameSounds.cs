using PoseKnight.Application.Navigation;
using PoseKnight.Application.Settings;
using PoseKnight.Presentation.Audio;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Components;
using UnityEngine;

namespace PoseKnight.Presentation.Flow
{
    /// <summary>Which music belongs to which part of the game, and what the interface sounds like.</summary>
    public sealed class GameSounds
    {
        // A slider changes with every frame, but it should tick and not buzz.
        private const float TickPauseSeconds = 0.12f;

        private readonly SoundPlayer _sounds;
        private readonly MusicPlayer _music;
        private readonly SoundSet _set;
        private float _nextTick;

        public GameSounds(
            GameInterface pages,
            GameFlow flow,
            SettingsKeeper settings,
            SoundPlayer sounds,
            MusicPlayer music,
            SoundSet set)
        {
            _sounds = sounds;
            _music = music;
            _set = set;

            foreach (GameButton button in pages.GetComponentsInChildren<GameButton>(true))
            {
                button.Clicked += Click;
            }

            pages.Run.PauseClicked += Click;
            pages.Results.ArmsGranted += () => sounds.Play(SoundCue.Record);
            settings.Changed += _ => Click();
            flow.Changed += (_, state) => Follow(state);
            Follow(flow.State);
        }

        private void Follow(GameState state)
        {
            _music.Duck(state == GameState.Paused);
            switch (state)
            {
                case GameState.Running:
                    _music.Play(_set.RunMusic);
                    break;
                case GameState.Menu:
                case GameState.Results:
                    _music.Play(_set.MenuMusic);
                    break;
            }
        }

        private void Click()
        {
            if (Time.unscaledTime >= _nextTick)
            {
                _nextTick = Time.unscaledTime + TickPauseSeconds;
                _sounds.Play(SoundCue.Click);
            }
        }
    }
}
