using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// The engraved sign of a move. It fills with pigment and grows the surer the recogniser is, so players see what the
    /// camera makes of them before it decides.
    /// </summary>
    public sealed class SignMeter : MonoBehaviour
    {
        private const float FollowSpeed = 14f;
        private const float Growth = 0.63f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private PlayerAction _action;
        [SerializeField] private RectTransform _sign;
        [SerializeField] private Image _engraving;
        [SerializeField] private Image _pigment;

        private float _target;
        private float _shown;

        public PlayerAction Action => _action;

        public void Show(float probability)
        {
            _target = Mathf.Clamp01(probability);
        }

        private void Awake()
        {
            ActionLook look = _theme.LookOf(_action);
            _engraving.sprite = look.Engraving;
            _pigment.sprite = look.Sign;
            Draw();
        }

        private void Update()
        {
            _shown = Mathf.Lerp(_shown, _target, 1f - Mathf.Exp(-FollowSpeed * Time.unscaledDeltaTime));
            Draw();
        }

        private void Draw()
        {
            _pigment.fillAmount = _shown;
            _sign.localScale = Vector3.one * (1f + (Growth * _shown));
        }
    }
}
