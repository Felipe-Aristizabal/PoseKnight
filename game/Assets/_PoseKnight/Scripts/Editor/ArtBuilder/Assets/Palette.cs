using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>The colours of the painted world. They come from the same page as those of the interface.</summary>
    public static class Palette
    {
        public static readonly Color White = Hex("#F2ECDC");
        public static readonly Color Silver = Hex("#C2B9A2");
        public static readonly Color Gold = Hex("#EDBB35");
        public static readonly Color GoldShade = Hex("#C48F1F");
        public static readonly Color Vermilion = Hex("#C4381F");
        public static readonly Color VermilionShade = Hex("#A12C16");
        public static readonly Color Azurite = Hex("#1F5F9E");
        public static readonly Color AzuriteShade = Hex("#1A5288");
        public static readonly Color Malachite = Hex("#2D7843");
        public static readonly Color MalachiteShade = Hex("#226036");
        public static readonly Color Night = Hex("#4A3A50");
        public static readonly Color Madder = Hex("#8C4350");
        public static readonly Color Steel = Hex("#A6AAA6");
        public static readonly Color SteelShade = Hex("#7E827F");
        public static readonly Color Wood = Hex("#9A6A43");
        public static readonly Color WoodShade = Hex("#74503A");
        public static readonly Color Skin = Hex("#E8C39A");
        public static readonly Color Goblin = Hex("#8FAE5A");
        public static readonly Color Spell = Hex("#7B5BD6");
        public static readonly Color SpellShade = Hex("#5E41B4");
        public static readonly Color Ink = Hex("#1D130E");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
