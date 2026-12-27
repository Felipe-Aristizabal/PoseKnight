using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Gives a label one of the text styles of the theme, also while editing a prefab.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ThemedText : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private ThemeText _role;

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
                _theme.Dress(label, _role);
            }
        }
    }
}
