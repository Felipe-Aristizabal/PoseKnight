using PoseKnight.Presentation.Ui.Theme;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>The player's remaining hearts.</summary>
    public sealed class HeartRow : MonoBehaviour
    {
        private static readonly Color Lost = new Color(0f, 0f, 0f, 0.28f);

        [SerializeField] private UiTheme _theme;
        [SerializeField] private Image[] _hearts;

        private int _shown = -1;

        public void Show(int hearts)
        {
            for (int i = 0; i < _hearts.Length; i++)
            {
                bool isFull = i < hearts;
                bool wasFull = i < _shown;
                _hearts[i].color = isFull ? _theme.ColorOf(ThemeColor.Sword) : Lost;
                if (wasFull && !isFull)
                {
                    Tween.PunchScale(_hearts[i].transform, Vector3.one * 0.7f, 0.45f);
                }
            }

            _shown = hearts;
        }
    }
}
