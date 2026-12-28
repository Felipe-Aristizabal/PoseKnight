using System.IO;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Presentation.UI;
using UnityEditor;

namespace PoseKnight.Tests.EditMode.Project
{
    /// <summary>Whoever is thanked in the game is also named in the repository.</summary>
    public sealed class NoticesTests
    {
        private static readonly CreditsList.Entry[] Works =
            AssetDatabase.LoadAssetAtPath<CreditsList>("Assets/_PoseKnight/Data/Credits.asset")
                .Sections.SelectMany(section => section.Entries).ToArray();

        [Test]
        public void TheNoticesNameEveryWorkOfOthers()
        {
            string[] lines = File.ReadAllLines("../THIRD_PARTY_NOTICES.md");

            Assert.That(Works.Skip(1).Where(work => !lines.Any(line => Names(line, work))).Select(work => work.Work), Is.Empty);
        }

        [Test]
        public void EveryAssetStorePackageCanBeFoundAgain()
        {
            string[] lines = File.ReadAllLines("Assets/ThirdParty/README.md");

            CreditsList.Entry[] packages = Works.Where(work => work.Licence.Contains("Asset Store")).ToArray();
            Assert.That(packages, Is.Not.Empty);
            Assert.That(packages.Where(work => !lines.Any(line => Names(line, work))).Select(work => work.Work), Is.Empty);
        }

        private static bool Names(string line, CreditsList.Entry work)
        {
            return line.Contains($"[{work.Work}]({work.Link})") && line.Contains(work.Author);
        }
    }
}
