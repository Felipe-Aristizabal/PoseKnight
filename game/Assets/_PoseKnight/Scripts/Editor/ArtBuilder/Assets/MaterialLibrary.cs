using UnityEditor;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>The few materials that our own models share.</summary>
    public sealed class MaterialLibrary
    {
        private const string ShaderName = "PoseKnight/Painted";

        public MaterialLibrary(AssetFolder folder)
        {
            Solid = folder.Save(Mix(), "Painted.mat");
            Flat = folder.Save(Mix(shade: Color.white, isTwoSided: true), "PaintedFlat.mat");
            Glowing = folder.Save(
                Mix(shade: new Color(0.85f, 0.82f, 0.95f), glow: new Color(0.35f, 0.3f, 0.75f, 0.35f)), "PaintedSpell.mat");
        }

        /// <summary>Has a light and a shaded side.</summary>
        public Material Solid { get; }

        /// <summary>The same tone everywhere, for sparks and for the sweep of the sword.</summary>
        public Material Flat { get; }

        public Material Glowing { get; }

        /// <summary>Our paint for a model that brings its own texture, whatever pipeline it was made for.</summary>
        public static Material For(Material original)
        {
            var paint = new Material(Shader.Find(ShaderName)) { name = original.name };
            string picture = original.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";
            string tint = original.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
            if (original.HasProperty(picture))
            {
                paint.mainTexture = original.GetTexture(picture);
            }

            if (original.HasProperty(tint))
            {
                paint.color = original.GetColor(tint);
            }

            return paint;
        }

        private static Material Mix(Color? shade = null, Color? glow = null, bool isTwoSided = false)
        {
            var paint = new Material(Shader.Find(ShaderName)) { enableInstancing = true };
            paint.SetFloat("_Facets", 1f);
            if (shade != null)
            {
                paint.SetColor("_ShadeColor", shade.Value);
            }

            if (glow != null)
            {
                paint.SetColor("_GlowColor", glow.Value);
            }

            if (isTwoSided)
            {
                paint.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
            }

            return paint;
        }
    }
}
