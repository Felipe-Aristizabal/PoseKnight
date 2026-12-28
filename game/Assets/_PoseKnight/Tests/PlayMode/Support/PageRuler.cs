using System.Collections.Generic;
using System.Linq;
using PoseKnight.Presentation.UI.Heraldry;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Tests.PlayMode.Support
{
    /// <summary>
    /// Measures a page that is open against the rules for space in DESIGN.md: words have air around them, there is as much
    /// of it above as below, and nothing touches anything else. All numbers are units of the canvas.
    /// </summary>
    public sealed class PageRuler
    {
        private const float Frame = 40f;
        private const float Stitch = 16f;
        private const float Unevenness = 4f;
        private const float SmallestShare = 0.75f;
        private const float Rounding = 0.5f;

        private readonly RectTransform _canvas;

        public PageRuler(Transform page)
        {
            _canvas = (RectTransform)page.GetComponentInParent<Canvas>().rootCanvas.transform;
        }

        /// <summary>What is wrong with the words on a page or on the standard.</summary>
        public IEnumerable<string> FaultsOfWords(Transform page)
        {
            foreach (TMP_Text label in page.GetComponentsInChildren<TMP_Text>())
            {
                if (label.text.Length == 0)
                {
                    continue;
                }

                string name = $"{page.name}/{label.transform.parent.name}/{label.name} \"{label.text}\"";
                if (label.textBounds.size.x > label.rectTransform.rect.width + Rounding)
                {
                    yield return $"{name} is wider than its box.";
                }

                if (label.enableAutoSizing && label.fontSize < label.fontSizeMax * SmallestShare)
                {
                    yield return $"{name} is written too small.";
                }

                MaskableGraphic surface = SurfaceBelow(label.transform);
                if (surface != null)
                {
                    foreach (string fault in FaultsOfAir(label, surface))
                    {
                        yield return $"{name} {fault}";
                    }
                }
            }
        }

        /// <summary>Which cloths and scrolls of a page touch each other or leave the page.</summary>
        public IEnumerable<string> FaultsOfPlaces(Transform page, Transform standard)
        {
            MaskableGraphic[] surfaces = page.GetComponentsInChildren<MaskableGraphic>()
                .Where(graphic => IsSurface(graphic) && SurfaceBelow(graphic.transform.parent) == null).ToArray();
            Rect free = _canvas.rect;
            free.min += Vector2.one * Frame;
            free.xMax = On(standard.GetComponentInChildren<ClothGraphic>()).xMin;
            foreach (MaskableGraphic surface in surfaces)
            {
                Rect place = On(surface);
                if (place.xMin < free.xMin - Rounding || place.xMax > free.xMax || place.yMin < free.yMin)
                {
                    yield return $"{NameOf(surface)} leaves the page.";
                }
            }

            for (int i = 0; i < surfaces.Length; i++)
            {
                for (int k = i + 1; k < surfaces.Length; k++)
                {
                    float gap = Gap(On(surfaces[i]), On(surfaces[k]));
                    if (gap < Stitch - Rounding)
                    {
                        yield return $"{NameOf(surfaces[i])} and {NameOf(surfaces[k])} are {gap:0} apart.";
                    }
                }
            }
        }

        private IEnumerable<string> FaultsOfAir(TMP_Text label, MaskableGraphic surface)
        {
            Rect cloth = On(surface);
            Rect words = On(label.rectTransform, label.textBounds.min, label.textBounds.max);
            float cut = surface is ClothGraphic banner && cloth.width > cloth.height ? banner.Cut : 0f;
            if (words.xMin - cloth.xMin < Stitch - Rounding || cloth.xMax - cut - words.xMax < Stitch - Rounding)
            {
                yield return $"has {words.xMin - cloth.xMin:0} before and {cloth.xMax - cut - words.xMax:0} behind it.";
            }

            // Only where the words are alone on a flag: on a page they stand in rows.
            bool isAlone = label.transform.parent == surface.transform && label.textInfo.lineCount == 1
                && surface.GetComponentsInChildren<TMP_Text>().Length == 1 && cloth.width > cloth.height;
            bool isCentredOnInk = label.verticalAlignment == VerticalAlignmentOptions.Geometry;
            if (!isAlone || isCentredOnInk)
            {
                yield break;
            }

            TMP_CharacterInfo first = label.textInfo.characterInfo[label.textInfo.lineInfo[0].firstVisibleCharacterIndex];
            float capitals = first.baseLine + (first.fontAsset.faceInfo.capLine * first.scale);
            Rect letters = On(label.rectTransform, new Vector2(0f, first.baseLine), new Vector2(0f, capitals));
            float above = cloth.yMax - letters.yMax;
            float below = letters.yMin - cloth.yMin;
            if (Mathf.Abs(above - below) > Unevenness)
            {
                yield return $"has {above:0} above and {below:0} below it.";
            }
        }

        private static MaskableGraphic SurfaceBelow(Transform part)
        {
            return part.GetComponentsInParent<MaskableGraphic>().FirstOrDefault(IsSurface);
        }

        private static bool IsSurface(MaskableGraphic graphic)
        {
            return graphic is ClothGraphic || graphic is Banderole || graphic is CoatOfArms;
        }

        private static string NameOf(MaskableGraphic surface)
        {
            return $"{surface.transform.parent.name}/{surface.name}";
        }

        private static float Gap(Rect one, Rect other)
        {
            float across = Mathf.Max(other.xMin - one.xMax, one.xMin - other.xMax);
            float along = Mathf.Max(other.yMin - one.yMax, one.yMin - other.yMax);
            return Mathf.Max(across, along);
        }

        private Rect On(MaskableGraphic graphic)
        {
            Rect rect = graphic.rectTransform.rect;
            return On(graphic.rectTransform, rect.min, rect.max);
        }

        private Rect On(Transform part, Vector2 min, Vector2 max)
        {
            Vector2 low = _canvas.InverseTransformPoint(part.TransformPoint(min));
            Vector2 high = _canvas.InverseTransformPoint(part.TransformPoint(max));
            return Rect.MinMaxRect(Mathf.Min(low.x, high.x), Mathf.Min(low.y, high.y), Mathf.Max(low.x, high.x), Mathf.Max(low.y, high.y));
        }
    }
}
