using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Paints a graphic in a colour of the theme, also while editing a prefab.</summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemedColor : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private ThemeColor _role;
        [SerializeField, Range(0f, 1f)] private float _opacity = 1f;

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
            if (_theme != null && TryGetComponent(out Graphic graphic))
            {
                Color color = _theme.ColorOf(_role);
                color.a = _opacity;
                graphic.color = color;
            }
        }
    }
}
