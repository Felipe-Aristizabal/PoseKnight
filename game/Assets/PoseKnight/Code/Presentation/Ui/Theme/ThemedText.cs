using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Writes a label in one of the letterings of the theme, also while a prefab is being edited.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ThemedText : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Lettering _lettering;
        [SerializeField] private Pigment _pigment;

        private void Awake()
        {
            Apply();
        }

        private void OnValidate()
        {
            Apply();
        }

        private void Apply()
        {
            if (_theme != null && TryGetComponent(out TMP_Text label))
            {
                _theme.Dress(label, _lettering);
                label.color = _theme.Of(_pigment);
            }
        }
    }
}
