using System;
using PoseKnight.Presentation.UI.Components;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>All choices of the player. Which options exist is decided by the presenter.</summary>
    public sealed class SettingsScreen : ScreenView
    {
        [SerializeField] private SegmentedChoice _language;
        [SerializeField] private VolumeSlider _music;
        [SerializeField] private VolumeSlider _effects;
        [SerializeField] private OptionStepper _camera;
        [SerializeField] private SegmentedChoice _mirror;
        [SerializeField] private SegmentedChoice _recogniser;
        [SerializeField] private GameButton _close;

        public event Action CloseClicked;

        public SegmentedChoice Language => _language;

        public VolumeSlider Music => _music;

        public VolumeSlider Effects => _effects;

        public OptionStepper Camera => _camera;

        public SegmentedChoice Mirror => _mirror;

        public SegmentedChoice Recogniser => _recogniser;

        private void Awake()
        {
            _close.Clicked += () => CloseClicked?.Invoke();
        }
    }
}
