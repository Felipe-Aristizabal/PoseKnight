using PoseKnight.Application.Ports;
using PoseKnight.Application.Settings;

namespace PoseKnight.Tests.EditMode.Support
{
    /// <summary>Forgets everything when the test is over.</summary>
    public sealed class FakeSettingsStore : ISettingsStore
    {
        private GameSettings _settings = GameSettings.Default;

        public GameSettings Load()
        {
            return _settings;
        }

        public void Save(GameSettings settings)
        {
            _settings = settings;
        }
    }
}
