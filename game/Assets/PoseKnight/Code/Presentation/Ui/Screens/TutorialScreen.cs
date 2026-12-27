using System;
using PoseKnight.Presentation.Ui.Parts;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Screens
{
    /// <summary>One card per lesson, at the bottom, so that the knight stays in sight.</summary>
    public sealed class TutorialScreen : ScreenView
    {
        [SerializeField] private ProgressRing _ring;
        [SerializeField] private TMP_Text _step;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _detail;
        [SerializeField] private GameButton _skip;

        public event Action SkipClicked;

        public void ShowLesson(string step, string title, string detail, Sprite icon, Color color)
        {
            _step.text = step;
            _title.text = title;
            _detail.text = detail;
            _ring.Dress(icon, color);
            _ring.Clear();
        }

        public void ShowProgress(float progress)
        {
            _ring.Show(progress);
        }

        private void Awake()
        {
            _skip.Clicked += () => SkipClicked?.Invoke();
        }
    }
}
