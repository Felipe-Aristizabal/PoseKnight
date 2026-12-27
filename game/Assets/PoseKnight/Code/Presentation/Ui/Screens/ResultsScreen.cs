using System;
using PoseKnight.Presentation.Ui.Parts;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Screens
{
    /// <summary>What the player achieved, and the way back into the next run.</summary>
    public sealed class ResultsScreen : ScreenView
    {
        [SerializeField] private TMP_Text _score;
        [SerializeField] private GameObject _record;
        [SerializeField] private TMP_Text _distance;
        [SerializeField] private TMP_Text _combo;
        [SerializeField] private TMP_Text _raiders;
        [SerializeField] private TMP_Text _mages;
        [SerializeField] private TMP_Text _flyers;
        [SerializeField] private GameButton _again;
        [SerializeField] private GameButton _menu;

        public event Action AgainClicked;

        public event Action MenuClicked;

        public GameButton Again => _again;

        public GameButton Menu => _menu;

        public void ShowScore(string score)
        {
            _score.text = score;
        }

        public void ShowRecord(bool isRecord)
        {
            _record.SetActive(isRecord);
            if (isRecord)
            {
                Tween.PunchScale(_record.transform, Vector3.one * 0.4f, 0.6f, startDelay: 1f);
            }
        }

        public void ShowDetails(string distance, string combo, string raiders, string mages, string flyers)
        {
            _distance.text = distance;
            _combo.text = combo;
            _raiders.text = raiders;
            _mages.text = mages;
            _flyers.text = flyers;
        }

        private void Awake()
        {
            _again.Clicked += () => AgainClicked?.Invoke();
            _menu.Clicked += () => MenuClicked?.Invoke();
        }
    }
}
