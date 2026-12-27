using PrimeTween;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>A word of praise that pops up, rises and fades.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class FloatingWord : MonoBehaviour
    {
        private const float PopSeconds = 0.18f;
        private const float RiseSeconds = 0.7f;
        private const float Rise = 60f;

        [SerializeField] private TMP_Text _label;
        [SerializeField] private CanvasGroup _group;

        private Vector2 _home;
        private bool _knowsHome;

        public void Say(string word, Color color)
        {
            var place = (RectTransform)transform;
            if (!_knowsHome)
            {
                _home = place.anchoredPosition;
                _knowsHome = true;
            }

            Tween.StopAll(place);
            Tween.StopAll(_group);
            _label.text = word;
            _label.color = color;
            _group.alpha = 1f;
            place.anchoredPosition = _home;
            place.localScale = Vector3.one * 0.5f;
            Tween.Scale(place, 1f, PopSeconds, Ease.OutBack);
            Tween.UIAnchoredPositionY(place, _home.y + Rise, RiseSeconds, Ease.OutQuad);
            Tween.Alpha(_group, 0f, RiseSeconds * 0.5f, Ease.InQuad, startDelay: RiseSeconds * 0.5f);
        }

        private void Awake()
        {
            _group.alpha = 0f;
        }
    }
}
