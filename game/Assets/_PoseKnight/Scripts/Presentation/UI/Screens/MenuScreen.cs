using System;
using PoseKnight.Presentation.UI.Components;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>The first thing a player sees.</summary>
    public sealed class MenuScreen : ScreenView
    {
        [SerializeField] private GameButton _play;
        [SerializeField] private GameButton _tutorial;
        [SerializeField] private GameButton _settings;
        [SerializeField] private GameButton _credits;
        [SerializeField] private GameButton _quit;

        public event Action PlayClicked;

        public event Action TutorialClicked;

        public event Action SettingsClicked;

        public event Action CreditsClicked;

        public event Action QuitClicked;

        public GameButton Play => _play;

        private void Awake()
        {
            _play.Clicked += () => PlayClicked?.Invoke();
            _tutorial.Clicked += () => TutorialClicked?.Invoke();
            _settings.Clicked += () => SettingsClicked?.Invoke();
            _credits.Clicked += () => CreditsClicked?.Invoke();
            _quit.Clicked += () => QuitClicked?.Invoke();
        }
    }
}
