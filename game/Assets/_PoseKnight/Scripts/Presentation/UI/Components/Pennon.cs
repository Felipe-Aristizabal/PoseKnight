using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Theme;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// An option on a pennon. The chosen one is longer, higher and red, so it is found by its size as well as by its
    /// colour. Pigments never fade into each other, only the cloth moves.
    /// </summary>
    public sealed class Pennon : MonoBehaviour
    {
        private const float Seconds = 0.14f;
        private const float Height = 92f;
        private const float ChosenHeight = 120f;
        private const float BeforeWords = 72f;
        private const float BehindWords = 76f;

        [SerializeField] private UiTheme _theme;
        [SerializeField] private ClothGraphic _cloth;
        [SerializeField] private TMP_Text _label;
        [Tooltip("Empty for a small flag that hangs at a fixed place.")]
        [SerializeField] private LayoutElement _place;
        [Tooltip("1 is the size in the menu.")]
        [SerializeField] private float _size = 1f;
        [Tooltip("Off for options that stand side by side, where a growing one would push the others.")]
        [SerializeField] private bool _grows = true;

        private string _fitted;
        private float _letters;
        private float _chosenLetters;
        private float _grown;
        private bool _isRaised;

        public void Raise(bool isRaised)
        {
            if (_isRaised == isRaised)
            {
                return;
            }

            _isRaised = isRaised;
            Paint();
            Tween.StopAll(this);
            float grown = isRaised && _grows ? 1f : 0f;
            if (gameObject.activeInHierarchy && !Mathf.Approximately(_grown, grown))
            {
                Tween.Custom(this, _grown, grown, Seconds, (pennon, now) => pennon.Fit(now), Ease.OutQuad, useUnscaledTime: true);
            }
            else
            {
                Fit(grown);
            }
        }

        private void Awake()
        {
            _theme.Dress(_label, Lettering.Chosen);
            _chosenLetters = _label.fontSize;
            _theme.Dress(_label, Lettering.Option);
            _letters = _label.fontSize;
            Paint();
        }

        private void LateUpdate()
        {
            // The words change with the language.
            if (!ReferenceEquals(_label.text, _fitted))
            {
                _fitted = _label.text;
                Fit(_grown);
            }
        }

        private void Paint()
        {
            _cloth.color = _theme.Of(_isRaised ? Pigment.Vermilion : Pigment.LeadWhite);
            _cloth.Second = _theme.Of(_isRaised ? Pigment.VermilionWeave : Pigment.Madder);
            _cloth.Pattern = _isRaised ? ClothPattern.HatchedRed : ClothPattern.Plain;
            _theme.Dress(_label, _isRaised ? Lettering.Chosen : Lettering.Option);
            _label.color = _theme.Of(_isRaised ? Pigment.LeadWhite : Pigment.Ink);
            Fit(_grown);
        }

        private void Fit(float grown)
        {
            _grown = grown;
            _label.fontSize = Mathf.Lerp(_letters, _chosenLetters, grown) * _size;
            if (_place != null)
            {
                _place.preferredHeight = Mathf.Lerp(Height, ChosenHeight, grown) * _size;
                _place.preferredWidth = _label.preferredWidth + ((BeforeWords + BehindWords) * _size * (1f + (0.15f * grown)));
            }
        }
    }
}
