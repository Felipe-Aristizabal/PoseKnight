using System;
using Coffee.UIExtensions;
using PoseKnight.Presentation.UI.Components;
using PoseKnight.Presentation.UI.Heraldry;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>The few things a player needs to see while running, big enough to be read from two metres away.</summary>
    public sealed class RunScreen : ScreenView
    {
        private const float GildSeconds = 0.3f;

        [SerializeField] private LifePennons _lives;
        [SerializeField] private TMP_Text _score;
        [SerializeField] private TMP_Text _multiplier;
        [SerializeField] private UIParticle _flecks;
        [SerializeField] private FloatingWord _word;
        [SerializeField] private RectTransform _markerArea;
        [SerializeField] private ThreatMarker _markerPrefab;
        [SerializeField] private Button _pause;
        [SerializeField] private PageFrame _frame;

        private float _gilding;

        public event Action PauseClicked;

        /// <summary>The part of the screen that shows the world.</summary>
        public RectTransform MarkerArea => _markerArea;

        public void ShowLives(int lives)
        {
            _lives.Show(lives);
        }

        public void ShowScore(string score)
        {
            _score.text = score;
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
            if (multiplier.Length > 0)
            {
                _flecks.Play();
            }
        }

        /// <summary>Gilds the frame of the page.</summary>
        /// <param name="share">From 0 to 1, the highest combo.</param>
        public void ShowCombo(float share)
        {
            Tween.StopAll(this);
            if (!Mathf.Approximately(_gilding, share))
            {
                Tween.Custom(this, _gilding, share, GildSeconds, (screen, gilding) => screen.Gild(gilding), Ease.OutQuad);
            }
        }

        public void Say(string word, Color color)
        {
            _word.Say(word, color);
        }

        public void Hush()
        {
            _word.Hush();
        }

        public ThreatMarker CreateMarker()
        {
            return Instantiate(_markerPrefab, _markerArea);
        }

        private void Awake()
        {
            _pause.onClick.AddListener(() => PauseClicked?.Invoke());
        }

        private void Gild(float share)
        {
            _gilding = share;
            _frame.Gild(share);
        }
    }
}
