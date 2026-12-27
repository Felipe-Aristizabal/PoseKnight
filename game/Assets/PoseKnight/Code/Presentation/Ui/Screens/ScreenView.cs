using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Screens
{
    /// <summary>What all screens share: they fade and slide in, and only the visible one takes clicks.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class ScreenView : MonoBehaviour
    {
        private const float InSeconds = 0.28f;
        private const float OutSeconds = 0.14f;
        private const float Slide = 40f;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _content;
        [SerializeField] private GameObject _firstSelected;

        private Vector2 _home;

        public bool IsVisible { get; private set; }

        public void Show()
        {
            if (IsVisible)
            {
                return;
            }

            IsVisible = true;
            gameObject.SetActive(true);
            _group.blocksRaycasts = true;
            _group.interactable = true;
            Stop();
            _content.anchoredPosition = _home + (Vector2.down * Slide);
            Tween.Alpha(_group, 1f, InSeconds, Ease.OutQuad, useUnscaledTime: true);
            Tween.UIAnchoredPosition(_content, _home, InSeconds, Ease.OutCubic, useUnscaledTime: true);
            if (_firstSelected != null && UnityEngine.EventSystems.EventSystem.current != null)
            {
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(_firstSelected);
            }
        }

        public void Hide()
        {
            if (!IsVisible)
            {
                return;
            }

            IsVisible = false;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            Stop();
            Tween.Alpha(_group, 0f, OutSeconds, Ease.InQuad, useUnscaledTime: true)
                .OnComplete(this, screen => screen.gameObject.SetActive(false));
        }

        /// <summary>Call once at the start, before anything is shown.</summary>
        public void Prepare()
        {
            _home = _content.anchoredPosition;
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            gameObject.SetActive(false);
        }

        private void Stop()
        {
            Tween.StopAll(_group);
            Tween.StopAll(_content);
        }
    }
}
