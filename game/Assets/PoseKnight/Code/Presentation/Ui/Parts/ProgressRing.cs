using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>A ring around an icon that fills up while the player does the right thing.</summary>
    public sealed class ProgressRing : MonoBehaviour
    {
        private const float Seconds = 0.2f;

        [SerializeField] private Image _ring;
        [SerializeField] private Image _icon;

        public void Dress(Sprite icon, Color color)
        {
            _icon.sprite = icon;
            _icon.color = color;
            _ring.color = color;
        }

        public void Show(float progress)
        {
            Tween.StopAll(_ring);
            Tween.UIFillAmount(_ring, Mathf.Clamp01(progress), Seconds, Ease.OutQuad, useUnscaledTime: true);
        }

        public void Clear()
        {
            Tween.StopAll(_ring);
            _ring.fillAmount = 0f;
        }
    }
}
