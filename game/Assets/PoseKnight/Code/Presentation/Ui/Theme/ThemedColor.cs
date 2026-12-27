using PoseKnight.Presentation.Ui.Heraldry;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Paints a graphic with a pigment of the theme, also while a prefab is being edited.</summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemedColor : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Pigment _pigment;
        [Tooltip("Only a cloth has a second colour: its pattern and its border.")]
        [SerializeField] private Pigment _second;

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
                graphic.color = _theme.Of(_pigment);
                if (graphic is ClothGraphic cloth)
                {
                    cloth.Second = _theme.Of(_second);
                }
            }
        }
    }
}
