using System;
using PoseKnight.Presentation.Ui.Parts;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Screens
{
    /// <summary>The few things a player needs to see while running.</summary>
    public sealed class RunScreen : ScreenView
    {
        [SerializeField] private HeartRow _hearts;
        [SerializeField] private TMP_Text _score;
        [SerializeField] private TMP_Text _distance;
        [SerializeField] private TMP_Text _multiplier;
        [SerializeField] private FloatingWord _word;
        [SerializeField] private RectTransform _markerArea;
        [SerializeField] private ThreatMarker _markerPrefab;
        [SerializeField] private GameButton _pause;

        public event Action PauseClicked;

        /// <summary>The part of the screen that shows the world.</summary>
        public RectTransform MarkerArea => _markerArea;

        public void ShowHearts(int hearts)
        {
            _hearts.Show(hearts);
        }

        public void ShowScore(string score)
        {
            _score.text = score;
        }

        public void ShowDistance(string distance)
        {
            _distance.text = distance;
        }

        /// <summary>An empty text hides the multiplier.</summary>
        public void ShowMultiplier(string multiplier)
        {
            if (_multiplier.text == multiplier)
            {
                return;
            }

            _multiplier.text = multiplier;
            Tween.StopAll(_multiplier.transform);
            _multiplier.transform.localScale = Vector3.one;
            Tween.PunchScale(_multiplier.transform, Vector3.one * 0.5f, 0.35f);
        }

        public void Say(string word, Color color)
        {
            _word.Say(word, color);
        }

        public ThreatMarker CreateMarker()
        {
            return Instantiate(_markerPrefab, _markerArea);
        }

        private void Awake()
        {
            _pause.Clicked += () => PauseClicked?.Invoke();
        }
    }
}
