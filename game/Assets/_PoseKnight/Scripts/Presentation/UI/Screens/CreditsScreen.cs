using System;
using PoseKnight.Presentation.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>
    /// The roll of arms: everybody whose work is in this game. It rolls on by itself until somebody takes hold of it.
    /// </summary>
    public sealed class CreditsScreen : ScreenView, IScrollHandler, IBeginDragHandler
    {
        private const float RollSpeed = 46f;
        private const float RestSeconds = 1.6f;

        [SerializeField] private RectTransform _list;
        [SerializeField] private ScrollRect _scroll;
        [SerializeField] private TMP_Text _headingPrefab;
        [SerializeField] private CreditRow _rowPrefab;
        [SerializeField] private GameButton _close;

        private float _rest;
        private bool _isHeld;

        public event Action CloseClicked;

        public void Clear()
        {
            for (int i = _list.childCount - 1; i >= 0; i--)
            {
                Destroy(_list.GetChild(i).gameObject);
            }
        }

        public void AddHeading(string text)
        {
            Instantiate(_headingPrefab, _list).text = text;
        }

        public void AddRow(string work, string author, string licence)
        {
            Instantiate(_rowPrefab, _list).Show(work, author, licence);
        }

        public void OnScroll(PointerEventData eventData)
        {
            _isHeld = true;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _isHeld = true;
        }

        private void Awake()
        {
            _close.Clicked += () => CloseClicked?.Invoke();
        }

        private void OnEnable()
        {
            _isHeld = false;
            _rest = RestSeconds;
            _scroll.verticalNormalizedPosition = 1f;
        }

        private void Update()
        {
            _rest -= Time.unscaledDeltaTime;
            float hidden = _list.rect.height - _scroll.viewport.rect.height;
            if (!_isHeld && _rest <= 0f && _list.anchoredPosition.y < hidden)
            {
                _list.anchoredPosition += Vector2.up * (RollSpeed * Time.unscaledDeltaTime);
            }
        }
    }
}
