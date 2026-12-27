using System;
using PoseKnight.Presentation.UI.Components;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>A moment to breathe.</summary>
    public sealed class PauseScreen : ScreenView
    {
        [SerializeField] private GameButton _resume;
        [SerializeField] private GameButton _settings;
        [SerializeField] private GameButton _menu;

        public event Action ResumeClicked;

        public event Action SettingsClicked;

        public event Action MenuClicked;

        private void Awake()
        {
            _resume.Clicked += () => ResumeClicked?.Invoke();
            _settings.Clicked += () => SettingsClicked?.Invoke();
            _menu.Clicked += () => MenuClicked?.Invoke();
        }
    }
}
