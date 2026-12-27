using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.Ui.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>Shows how sure the recogniser is about one action, so players see what the camera understands.</summary>
    public sealed class ActionMeter : MonoBehaviour
    {
        private const float FollowSpeed = 14f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private PlayerAction _action;
        [SerializeField] private RectTransform _fill;
        [SerializeField] private Image _fillImage;
        [SerializeField] private Image _icon;

        private float _target;
        private float _shown;

        public PlayerAction Action => _action;

        public void Show(float probability)
        {
            _target = Mathf.Clamp01(probability);
        }

        private void Awake()
        {
            Color color = _theme.ColorOf(_action);
            _fillImage.color = color;
            _icon.color = color;
            _icon.sprite = _theme.IconOf(_action);
            Draw();
        }

        private void Update()
        {
            _shown = Mathf.Lerp(_shown, _target, 1f - Mathf.Exp(-FollowSpeed * Time.unscaledDeltaTime));
            Draw();
        }

        private void Draw()
        {
            _fill.anchorMax = new Vector2(_shown, 1f);
            _fillImage.enabled = _shown > 0.02f;
        }
    }
}
