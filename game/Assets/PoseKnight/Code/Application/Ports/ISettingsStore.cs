using PoseKnight.Application.Settings;

namespace PoseKnight.Application.Ports
{
    /// <summary>Keeps the player's choices between sessions.</summary>
    public interface ISettingsStore
    {
        GameSettings Load();

        void Save(GameSettings settings);
    }
}
