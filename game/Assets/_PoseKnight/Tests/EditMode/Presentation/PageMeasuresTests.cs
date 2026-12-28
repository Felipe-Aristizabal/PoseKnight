using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Presentation.UI.Components;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Tests.EditMode.Presentation
{
    /// <summary>The rules for space in DESIGN.md that can be read from the prefabs, before the game has started.</summary>
    public sealed class PageMeasuresTests
    {
        private const string Folder = "Assets/_PoseKnight/Prefabs/UI";
        private const float Grid = 4f;

        private static readonly string[] Prefabs = Directory.GetFiles(Folder, "*.prefab", SearchOption.AllDirectories)
            .Select(file => file.Substring(Folder.Length + 1).Replace('\\', '/')).ToArray();

        private static readonly string[] Pages = Prefabs.Where(prefab => prefab.StartsWith("Pages/")).ToArray();

        [TestCaseSource(nameof(Prefabs))]
        public void EveryMeasureIsAMultipleOfFour(string prefab)
        {
            var wrong = new List<string>();
            foreach (RectTransform part in Load(prefab).GetComponentsInChildren<RectTransform>(true))
            {
                if (part.TryGetComponent(out HorizontalOrVerticalLayoutGroup group))
                {
                    RectOffset space = group.padding;
                    Check(wrong, part, group.spacing, space.left, space.right, space.top, space.bottom);
                }

                // A group places what is in it, and some boxes are as large as their words.
                bool isFree = !part.TryGetComponent(out ContentSizeFitter _)
                    && (part.parent == null || !part.parent.TryGetComponent(out LayoutGroup _));
                if (isFree && part.anchorMin == part.anchorMax)
                {
                    float width = part.TryGetComponent(out Pennon _) ? 0f : part.sizeDelta.x;
                    Check(wrong, part, width, part.sizeDelta.y, part.anchoredPosition.x, part.anchoredPosition.y);
                }
            }

            Assert.That(wrong, Is.Empty);
        }

        [TestCaseSource(nameof(Pages))]
        public void OneThingIsWrittenLargerThanEverythingElse(string page)
        {
            // The raised pennon is measured by the game itself, it grows and shrinks.
            float[] sizes = Load(page).GetComponentsInChildren<TMP_Text>(true)
                .Select(label => label.enableAutoSizing ? label.fontSizeMax : label.fontSize)
                .OrderByDescending(size => size).ToArray();

            Assert.That(sizes[0], Is.GreaterThan(sizes.Skip(1).DefaultIfEmpty(0f).First()));
        }

        private static GameObject Load(string prefab)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>($"{Folder}/{prefab}");
        }

        private static void Check(List<string> wrong, Transform part, params float[] measures)
        {
            foreach (float measure in measures)
            {
                if (Mathf.Abs(measure - (Mathf.Round(measure / Grid) * Grid)) > 0.01f)
                {
                    wrong.Add($"{part.name}: {measure}");
                }
            }
        }
    }
}
