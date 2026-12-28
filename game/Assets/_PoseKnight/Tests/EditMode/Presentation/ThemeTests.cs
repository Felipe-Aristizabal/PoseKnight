using System;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.UI.Theme;
using PoseKnight.Tests.EditMode.Support;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace PoseKnight.Tests.EditMode.Presentation
{
    /// <summary>The theme of the game says the same as DESIGN.md.</summary>
    public sealed class ThemeTests
    {
        private static readonly Pigment[] Pigments = (Pigment[])Enum.GetValues(typeof(Pigment));
        private static readonly Lettering[] Letterings = (Lettering[])Enum.GetValues(typeof(Lettering));

        private UiTheme _theme;

        [OneTimeSetUp]
        public void LoadTheme()
        {
            _theme = AssetDatabase.LoadAssetAtPath<UiTheme>("Assets/_PoseKnight/Data/UiTheme.asset");
        }

        [TestCaseSource(nameof(Pigments))]
        public void PigmentIsThatOfTheDesign(Pigment pigment)
        {
            Color expected = DesignDocument.Color(DesignDocument.WordFor(pigment));

            Assert.That(ColorUtility.ToHtmlStringRGB(_theme.Of(pigment)), Is.EqualTo(ColorUtility.ToHtmlStringRGB(expected)));
        }

        [TestCaseSource(nameof(Letterings))]
        public void LettersHaveTheSizeOfTheDesign(Lettering lettering)
        {
            var label = new GameObject("Label").AddComponent<TextMeshProUGUI>();
            _theme.Dress(label, lettering);
            float size = label.fontSize;
            UnityEngine.Object.DestroyImmediate(label.gameObject);

            Assert.That(size, Is.EqualTo(DesignDocument.Pixels($"typography.{DesignDocument.WordFor(lettering)}.fontSize")));
        }

        [Test]
        public void MovesDifferInColourLinesAndSign()
        {
            ActionLook[] looks =
            {
                _theme.LookOf(PlayerAction.Slash), _theme.LookOf(PlayerAction.Block), _theme.LookOf(PlayerAction.Shoot)
            };

            Assert.That(looks.Select(look => look.Field), Is.Unique);
            Assert.That(looks.Select(look => look.Pattern), Is.Unique);
            Assert.That(looks.Select(look => look.Sign), Is.Unique);
            Assert.That(looks.Select(look => look.Engraving), Is.Unique);
        }
    }
}
