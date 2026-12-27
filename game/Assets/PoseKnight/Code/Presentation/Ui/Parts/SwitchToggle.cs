using System;
using PoseKnight.Presentation.Ui.Theme;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>An on and off switch whose knob slides.</summary>
    [RequireComponent(typeof(Toggle))]
    public sealed class SwitchToggle : MonoBehaviour
    {
        private const float Seconds = 0.15f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private Image _knobImage;
        [SerializeField] private float _travel = 24f;

        private Toggle _toggle;

        public event Action<bool> Changed;

        private Toggle Toggle => _toggle != null ? _toggle : _toggle = GetComponent<Toggle>();

        public void Show(bool isOn)
        {
            Toggle.SetIsOnWithoutNotify(isOn);
            Draw(isOn);
        }

        private void Awake()
        {
            Toggle.onValueChanged.AddListener(isOn =>
            {
                Draw(isOn);
                Changed?.Invoke(isOn);
            });
        }

        private void Draw(bool isOn)
        {
            _knobImage.color = _theme.ColorOf(isOn ? ThemeColor.Gold : ThemeColor.Muted);
            Tween.StopAll(_knob);
            Tween.UIAnchoredPositionX(_knob, isOn ? _travel : -_travel, Seconds, Ease.OutQuad, useUnscaledTime: true);
        }
    }
}
