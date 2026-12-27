using PoseKnight.Presentation.UI.Theme;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// The sign above an enemy: which move beats it. A second outline closes in on the sign and meets it at the right
    /// moment.
    /// </summary>
    public sealed class ThreatMarker : MonoBehaviour
    {
        private const float FarSize = 72f;
        private const float NearSize = 150f;
        private const float WidestOutline = 2.1f;

        [SerializeField] private RectTransform _body;
        [SerializeField] private Image _sign;
        [SerializeField] private Image _outline;

        private bool _isReady;

        public void Dress(ActionLook look)
        {
            Tween.StopAll(_body);
            _body.localScale = Vector3.one;
            _sign.sprite = look.Sign;
            _outline.sprite = look.Sign;
            _isReady = false;
        }

        /// <param name="closed">From 0, far away, to 1, now.</param>
        /// <param name="grown">From 0, not there yet, to 1. Signs grow, they never fade.</param>
        public void Show(Vector2 position, float closed, bool isReady, float grown)
        {
            var place = (RectTransform)transform;
            place.anchoredPosition = position;
            place.sizeDelta = Vector2.one * (Mathf.Lerp(FarSize, NearSize, closed) * grown);
            _outline.transform.localScale = Vector3.one * Mathf.Lerp(WidestOutline, 1f, closed);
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
