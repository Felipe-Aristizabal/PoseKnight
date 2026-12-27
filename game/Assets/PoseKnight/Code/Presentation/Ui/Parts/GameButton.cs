using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>Every button of the game: reacts to mouse, keyboard and gamepad in the same way.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class GameButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        private const float Seconds = 0.12f;
        private const float Hovered = 1.04f;
        private const float Pressed = 0.96f;

        [SerializeField] private RectTransform _face;
        [SerializeField] private GameObject _bodyShortcut;

        public event Action Clicked;

        /// <summary>Shows the small sign that a movement can press this button too.</summary>
        public void ShowBodyShortcut(bool isVisible)
        {
            if (_bodyShortcut != null)
            {
                _bodyShortcut.SetActive(isVisible);
            }
        }

        public void Press()
        {
            Tween.PunchScale(_face, Vector3.one * -0.08f, 0.2f, useUnscaledTime: true);
            Clicked?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData) => ScaleTo(Hovered);

        public void OnPointerExit(PointerEventData eventData) => ScaleTo(1f);

        public void OnPointerDown(PointerEventData eventData) => ScaleTo(Pressed);

        public void OnPointerUp(PointerEventData eventData) => ScaleTo(1f);

        public void OnSelect(BaseEventData eventData) => ScaleTo(Hovered);

        public void OnDeselect(BaseEventData eventData) => ScaleTo(1f);

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => Clicked?.Invoke());
        }

        private void OnDisable()
        {
            Tween.StopAll(_face);
            _face.localScale = Vector3.one;
        }

        private void ScaleTo(float scale)
        {
            Tween.StopAll(_face);
            Tween.Scale(_face, scale, Seconds, Ease.OutQuad, useUnscaledTime: true);
        }
    }
}
