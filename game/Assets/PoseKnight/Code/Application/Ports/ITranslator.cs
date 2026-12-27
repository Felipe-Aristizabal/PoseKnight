using System;

namespace PoseKnight.Application.Ports
{
    /// <summary>Finds words in the player's language, for texts that contain numbers or change while playing.</summary>
    public interface ITranslator
    {
        event Action LanguageChanged;

        string Text(string key, params object[] values);
    }
}
