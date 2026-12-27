using System;
using PoseKnight.Domain.Actions;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Every colour and text style of the interface in one asset.</summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "PoseKnight/UI theme")]
    public sealed class UiTheme : ScriptableObject
    {
        [SerializeField] private ColorRole[] _colors = Array.Empty<ColorRole>();
        [SerializeField] private TextRole[] _texts = Array.Empty<TextRole>();
        [SerializeField] private Sprite _sword;
        [SerializeField] private Sprite _shield;
        [SerializeField] private Sprite _bow;

        public Color ColorOf(ThemeColor role)
        {
            foreach (ColorRole entry in _colors)
            {
                if (entry.Role == role)
                {
                    return entry.Color;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(role), role, "The theme has no such colour.");
        }

        public Color ColorOf(PlayerAction action)
        {
            switch (action)
            {
                case PlayerAction.Slash:
                    return ColorOf(ThemeColor.Sword);
                case PlayerAction.Block:
                    return ColorOf(ThemeColor.Shield);
                case PlayerAction.Shoot:
                    return ColorOf(ThemeColor.Bow);
                default:
                    return ColorOf(ThemeColor.Gold);
            }
        }

        public Sprite IconOf(PlayerAction action)
        {
            switch (action)
            {
                case PlayerAction.Slash:
                    return _sword;
                case PlayerAction.Block:
                    return _shield;
                case PlayerAction.Shoot:
                    return _bow;
                default:
                    throw new ArgumentOutOfRangeException(nameof(action), action, "Idle has no icon.");
            }
        }

        public void Dress(TMP_Text label, ThemeText role)
        {
            foreach (TextRole entry in _texts)
            {
                if (entry.Role == role)
                {
                    label.font = entry.Font;
                    label.fontSize = entry.Size;
                    label.fontSizeMax = entry.Size;
                    label.fontSizeMin = entry.Size * 0.6f;
                    label.enableAutoSizing = true;
                    return;
                }
            }
        }

        [Serializable]
        public struct ColorRole
        {
            public ThemeColor Role;
            public Color Color;
        }

        [Serializable]
        public struct TextRole
        {
            public ThemeText Role;
            public TMP_FontAsset Font;
            public float Size;
        }
    }
}
