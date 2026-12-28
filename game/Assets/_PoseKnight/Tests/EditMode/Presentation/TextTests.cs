using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using PoseKnight.Application.Ports;
using PoseKnight.Domain.Heraldry;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Presenters;
using UnityEditor;
using UnityEngine.Localization.Tables;

namespace PoseKnight.Tests.EditMode.Presentation
{
    /// <summary>Nobody should ever read a key instead of a text, in whatever language they play.</summary>
    [TestFixture("en")]
    [TestFixture("es")]
    public sealed class TextTests : ITranslator
    {
        private const string Tables = "Assets/_PoseKnight/Localization/StringTables";
        private const string Scripts = "Assets/_PoseKnight/Scripts/Presentation";

        private readonly StringTable _table;
        private readonly StringTable _english;

        public TextTests(string language)
        {
            _table = AssetDatabase.LoadAssetAtPath<StringTable>($"{Tables}/Game_{language}.asset");
            _english = AssetDatabase.LoadAssetAtPath<StringTable>($"{Tables}/Game_en.asset");
        }

        event Action ITranslator.LanguageChanged
        {
            add { }
            remove { }
        }

        private IEnumerable<string> Keys => _table.SharedData.Entries.Select(entry => entry.Key);

        [Test]
        public void EveryTextIsTranslated()
        {
            Assert.That(Keys.Where(key => string.IsNullOrWhiteSpace(_table.GetEntry(key)?.Value)), Is.Empty);
        }

        [Test]
        public void ATranslationFillsInTheSameValues()
        {
            Assert.That(Keys.Where(key => !Gaps(_table, key).SetEquals(Gaps(_english, key))), Is.Empty);
        }

        [Test]
        public void EveryTextThatTheCodeAsksForExists()
        {
            string[] unknown = Directory.GetFiles(Scripts, "*.cs", SearchOption.AllDirectories)
                .SelectMany(file => Regex.Matches(File.ReadAllText(file), "\"([a-z]+\\.[a-z_.]+)\"").Select(match => match.Groups[1].Value))
                .Where(asked => !Keys.Any(key => key == asked || key.StartsWith(asked + ".")))
                .ToArray();

            Assert.That(unknown, Is.Empty);
        }

        [Test]
        public void EveryHeadingOfTheCreditsExists()
        {
            var credits = AssetDatabase.LoadAssetAtPath<CreditsList>("Assets/_PoseKnight/Data/Credits.asset");

            Assert.That(credits.Sections.Select(section => section.HeadingKey), Is.SubsetOf(Keys.ToArray()));
        }

        [Test]
        public void EveryCoatOfArmsHasItsWords(
            [Values(0, 1)] int bySword,
            [Values(0, 2)] int byShield,
            [Values(0, 3)] int byBow,
            [Values(0, 5, 10, 20)] int bestCombo,
            [Values] bool isNewRecord)
        {
            Arms arms = Herald.ForRun(bySword, byShield, byBow, bestCombo, isNewRecord);

            Assert.That(new Blazon(this).Of(arms), Is.Not.Empty.And.Not.Contain("{"));
        }

        string ITranslator.Text(string key, params object[] values)
        {
            string text = _table.GetEntry(key)?.Value;
            Assert.That(text, Is.Not.Null, $"There is no text for {key}.");
            return string.Format(text, values);
        }

        private static HashSet<string> Gaps(StringTable table, string key)
        {
            return Regex.Matches(table.GetEntry(key)?.Value ?? string.Empty, @"\{\d").Select(match => match.Value).ToHashSet();
        }
    }
}
