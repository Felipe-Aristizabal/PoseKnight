using System;
using PoseKnight.Presentation.Ui.Parts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Screens
{
    /// <summary>Everybody whose work is in this game.</summary>
    public sealed class CreditsScreen : ScreenView
    {
        [SerializeField] private RectTransform _list;
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] private TMP_Text _headingPrefab;
        [SerializeField] private CreditRow _rowPrefab;
        [SerializeField] private GameButton _close;

        public event Action CloseClicked;

        public void Clear()
        {
            for (int i = _list.childCount - 1; i >= 0; i--)
            {
                Destroy(_list.GetChild(i).gameObject);
            }

            _scroll.verticalNormalizedPosition = 1f;
        }

        public void AddHeading(string text)
        {
            Instantiate(_headingPrefab, _list).text = text;
        }

        public void AddRow(string work, string author, string licence)
        {
            Instantiate(_rowPrefab, _list).Show(work, author, licence);
        }

        private void Awake()
        {
            _close.Clicked += () => CloseClicked?.Invoke();
        }
    }
}
