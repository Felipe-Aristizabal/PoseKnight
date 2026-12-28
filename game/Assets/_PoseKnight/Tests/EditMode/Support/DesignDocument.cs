using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PoseKnight.Tests.EditMode.Support
{
    /// <summary>
    /// The values at the top of DESIGN.md, such as "colors.gold" or "typography.title.fontSize". The document decides how
    /// the game looks, and the tests make the game follow it.
    /// </summary>
    public static class DesignDocument
    {
        private const string Fence = "---";

        private static readonly Lazy<Dictionary<string, string>> Values = new Lazy<Dictionary<string, string>>(Read);

        public static Color Color(string name)
        {
            if (ColorUtility.TryParseHtmlString(Values.Value["colors." + name], out Color color))
            {
                return color;
            }

            throw new FormatException(name);
        }

        public static float Pixels(string name)
        {
            return float.Parse(Values.Value[name].Replace("px", string.Empty), CultureInfo.InvariantCulture);
        }

        /// <summary>The word that the document uses for a name in the code: LeadWhite is lead-white.</summary>
        public static string WordFor(Enum name)
        {
            return Regex.Replace(name.ToString(), "(?<=[a-z])(?=[A-Z])", "-").ToLowerInvariant();
        }

        private static Dictionary<string, string> Read()
        {
            var values = new Dictionary<string, string>();
            var path = new List<string>();
            string file = Path.Combine(UnityEngine.Application.dataPath, "..", "..", "DESIGN.md");
            foreach (string line in File.ReadLines(file).Skip(1).TakeWhile(line => line != Fence))
            {
                string[] parts = line.Split(new[] { ':' }, 2);
                int depth = (line.Length - line.TrimStart().Length) / 2;
                path.RemoveRange(depth, Mathf.Max(0, path.Count - depth));
                path.Add(parts[0].Trim());
                if (parts.Length == 2)
                {
                    values[string.Join(".", path)] = parts[1].Trim().Trim('"');
                }
            }

            return values;
        }
    }
}
