using PoseKnight.Presentation.UI.Components;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Screens;
using UnityEngine;

namespace PoseKnight.Presentation.UI
{
    /// <summary>The whole interface as one prefab. It hands its parts to the game and stays unseen until the game is ready.</summary>
    [RequireComponent(typeof(Canvas))]
    public sealed class GameInterface : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private MenuScreen _menu;
        [SerializeField] private TutorialScreen _tutorial;
        [SerializeField] private RunScreen _run;
        [SerializeField] private PauseScreen _pause;
        [SerializeField] private ResultsScreen _results;
        [SerializeField] private SettingsScreen _settings;
        [SerializeField] private CreditsScreen _credits;
        [SerializeField] private CameraPanel _standard;
        [SerializeField] private Lance _lance;
        [SerializeField] private Wind _wind;

        public MenuScreen Menu => _menu;

        public TutorialScreen Tutorial => _tutorial;

        public RunScreen Run => _run;

        public PauseScreen Pause => _pause;

        public ResultsScreen Results => _results;

        public SettingsScreen Settings => _settings;

        public CreditsScreen Credits => _credits;

        /// <summary>The flag beside the game that shows the player.</summary>
        public CameraPanel Standard => _standard;

        public Lance Lance => _lance;

        public Wind Wind => _wind;

        public void Open()
        {
            _canvas.enabled = true;
        }

        private void Awake()
        {
            _canvas.enabled = false;
        }
    }
}
