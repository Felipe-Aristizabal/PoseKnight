using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.Ui.Theme;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>Floats above an enemy: which movement beats it, and a ring that closes as the moment comes.</summary>
    public sealed class ThreatMarker : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _ring;
        [SerializeField] private RectTransform _body;

        private bool _isReady;

        public void Dress(PlayerAction action)
        {
            Color color = _theme.ColorOf(action);
            _icon.sprite = _theme.IconOf(action);
            _icon.color = color;
            _ring.color = color;
            _ring.fillAmount = 0f;
            _isReady = false;
            _body.localScale = Vector3.one;
        }

        /// <param name="closed">From 0, far away, to 1, now.</param>
        public void Show(Vector2 position, float closed, bool isReady, float opacity)
        {
            ((RectTransform)transform).anchoredPosition = position;
            _ring.fillAmount = closed;
            _group.alpha = opacity;
            if (isReady && !_isReady)
            {
                Tween.PunchScale(_body, Vector3.one * 0.35f, 0.35f);
            }

            _isReady = isReady;
        }

        private void OnDisable()
        {
            Tween.StopAll(_body);
        }
    }
}
