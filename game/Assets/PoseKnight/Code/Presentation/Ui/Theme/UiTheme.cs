using System;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Heraldry;
using PoseKnight.Presentation.Ui.Heraldry;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Theme
{
    /// <summary>Every colour, letter and sign of the interface in one asset. DESIGN.md explains the choices.</summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "PoseKnight/UI theme")]
    public sealed class UiTheme : ScriptableObject
    {
        [SerializeField] private PigmentValue[] _pigments = Array.Empty<PigmentValue>();
        [SerializeField] private LetteringStyle[] _letterings = Array.Empty<LetteringStyle>();
        [SerializeField] private ActionLook _nothing;
        [SerializeField] private ActionLook _sword;
        [SerializeField] private ActionLook _shield;
        [SerializeField] private ActionLook _bow;

        public Color Of(Pigment pigment)
        {
            foreach (PigmentValue entry in _pigments)
            {
                if (entry.Pigment == pigment)
                {
                    return entry.Color;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(pigment), pigment, "The theme has no such pigment.");
        }

        public Color Of(Tincture tincture)
        {
            switch (tincture)
            {
                case Tincture.Gold:
                    return Of(Pigment.Gold);
                case Tincture.Silver:
                    return Of(Pigment.LeadWhite);
                case Tincture.Red:
                    return Of(Pigment.Vermilion);
                case Tincture.Blue:
                    return Of(Pigment.Azurite);
                case Tincture.Green:
                    return Of(Pigment.Malachite);
                default:
                    return Of(Pigment.Night);
            }
        }

        public ActionLook LookOf(PlayerAction action)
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
                    return _nothing;
            }
        }

        public void Dress(TMP_Text label, Lettering lettering)
        {
            foreach (LetteringStyle style in _letterings)
            {
                if (style.Lettering == lettering)
                {
                    label.font = style.Font;
                    label.fontSharedMaterial = style.Ink;
                    label.fontSize = style.Size;
                    return;
                }
            }
        }

        public void Dress(ClothGraphic cloth, PlayerAction action)
        {
            ActionLook look = LookOf(action);
            cloth.color = Of(look.Field);
            cloth.Second = Of(look.Weave);
            cloth.Pattern = look.Pattern;
        }

        [Serializable]
        private struct PigmentValue
        {
            public Pigment Pigment;
            public Color Color;
        }

        [Serializable]
        private struct LetteringStyle
        {
            public Lettering Lettering;
            public TMP_FontAsset Font;
            public Material Ink;
            public float Size;
        }
    }
}
