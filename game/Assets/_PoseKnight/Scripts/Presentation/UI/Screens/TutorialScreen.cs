using System;
using PoseKnight.Presentation.UI.Components;
using PoseKnight.Presentation.UI.Heraldry;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>One scroll per lesson at the bottom of the page, so that the knight who shows the move stays in sight.</summary>
    public sealed class TutorialScreen : ScreenView
    {
        [SerializeField] private Unfurling _scroll;
        [SerializeField] private TMP_Text _step;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _detail;
        [SerializeField] private Image _sign;
        [SerializeField] private LozengeBand _progress;
        [SerializeField] private GameButton _skip;

        public event Action SkipClicked;

        public void ShowLesson(string step, string title, string detail, Sprite sign)
        {
            _step.text = step;
            _title.text = title;
            _detail.text = detail;
            _sign.sprite = sign;
            _progress.Share = 0f;
        }

        /// <summary>Rolls the next lesson out.</summary>
        public void TurnPage()
        {
            _scroll.Open();
        }

        public void ShowProgress(float progress)
        {
            _progress.Share = progress;
        }

        private void Awake()
        {
            _skip.Clicked += () => SkipClicked?.Invoke();
        }
    }
}
