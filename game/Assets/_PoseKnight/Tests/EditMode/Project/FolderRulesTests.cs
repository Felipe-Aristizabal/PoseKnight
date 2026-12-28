using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace PoseKnight.Tests.EditMode.Project
{
    /// <summary>Keeps the project tidy without anybody having to remember the rules. The README explains them.</summary>
    public sealed class FolderRulesTests
    {
        private const string Root = "Assets/_PoseKnight";

        // First the kind, then the purpose: every kind of file has its own shelves.
        private static readonly Dictionary<string, string[]> Shelves = new Dictionary<string, string[]>
        {
            [".cs"] = new[] { "Scripts", "Tests" },
            [".asmdef"] = new[] { "Scripts", "Tests" },
            [".rsp"] = new[] { "Scripts", "Tests" },
            [".shader"] = new[] { "Shaders" },
            [".hlsl"] = new[] { "Shaders" },
            [".prefab"] = new[] { "Prefabs" },
            [".unity"] = new[] { "Scenes" },
            [".mat"] = new[] { "Art" },
            [".png"] = new[] { "Art" },
            [".ttf"] = new[] { "Art" },
            [".anim"] = new[] { "Art" },
            [".mask"] = new[] { "Art" },
            [".controller"] = new[] { "Art" },
            [".onnx"] = new[] { "NeuralNetworks" },
            [".json"] = new[] { "NeuralNetworks" },
            [".asset"] = new[] { "Art", "Data", "Localization", "Settings" },
            [".txt"] = new[] { "Art", "NeuralNetworks", "Tests" },
            [".jpg"] = new[] { "Tests" }
        };

        [Test]
        public void EveryFileIsOnTheShelfOfItsKind()
        {
            string[] misplaced = Files().Where(file =>
                !Shelves.TryGetValue(Path.GetExtension(file), out string[] shelves)
                || !shelves.Contains(PartsOf(file).First())).ToArray();

            Assert.That(misplaced, Is.Empty);
        }

        [Test]
        public void NamesHaveNoSpaces()
        {
            Assert.That(Files().Where(file => file.Contains(' ')), Is.Empty);
        }

        [Test]
        public void NoFolderIsEmpty()
        {
            string[] empty = Directory.GetDirectories(Root, "*", SearchOption.AllDirectories)
                .Where(folder => !Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                    .Any(file => !file.EndsWith(".meta")))
                .ToArray();

            Assert.That(empty, Is.Empty);
        }

        [Test]
        public void NamespacesFollowTheFolders()
        {
            var wrong = new List<string>();
            foreach (string file in Files().Where(file => file.EndsWith(".cs")))
            {
                IEnumerable<string> folders = PartsOf(file).SkipLast(1).Where(folder => folder != "Scripts");
                string expected = string.Join(".", folders.Prepend("PoseKnight"));
                string actual = Regex.Match(File.ReadAllText(file), @"^namespace ([\w.]+)", RegexOptions.Multiline).Groups[1].Value;
                if (actual != expected)
                {
                    wrong.Add($"{file}: {actual}, expected {expected}");
                }
            }

            Assert.That(wrong, Is.Empty);
        }

        private static IEnumerable<string> Files()
        {
            return Directory.GetFiles(Root, "*", SearchOption.AllDirectories)
                .Select(file => file.Replace('\\', '/'))
                .Where(file => !file.EndsWith(".meta"));
        }

        private static string[] PartsOf(string file)
        {
            return file.Substring(Root.Length + 1).Split('/');
        }
    }
}
