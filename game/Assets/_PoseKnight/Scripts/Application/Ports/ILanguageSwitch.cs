using System.Collections.Generic;

namespace PoseKnight.Application.Ports
{
    /// <summary>Changes the language of the whole game.</summary>
    public interface ILanguageSwitch
    {
        /// <summary>Codes like "en" or "es".</summary>
        IReadOnlyList<string> Codes { get; }

        /// <summary>The language's own name, so that a player who is lost in a foreign one can find it.</summary>
        string NameOf(string code);

        void Use(string code);
    }
}
