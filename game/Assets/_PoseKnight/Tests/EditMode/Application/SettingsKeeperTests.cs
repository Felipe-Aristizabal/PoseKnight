using NUnit.Framework;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Settings;

namespace PoseKnight.Tests.EditMode.Application
{
    public sealed class SettingsKeeperTests
    {
        [Test]
        public void AChangeIsStoredAndAnnounced()
        {
            var store = new MemoryStore();
            var keeper = new SettingsKeeper(store);
            GameSettings announced = null;
            keeper.Changed += settings => announced = settings;

            keeper.Change(settings => settings.WithLanguageCode("es"));

            Assert.That(keeper.Current.LanguageCode, Is.EqualTo("es"));
            Assert.That(store.Load(), Is.SameAs(keeper.Current));
            Assert.That(announced, Is.SameAs(keeper.Current));
        }

        [Test]
        public void TheLastChoicesAreThereAtTheNextStart()
        {
            var store = new MemoryStore();
            new SettingsKeeper(store).Change(settings => settings.WithMusicVolume(0.2f));
            Assert.That(new SettingsKeeper(store).Current.MusicVolume, Is.EqualTo(0.2f));
        }

        private sealed class MemoryStore : ISettingsStore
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
}
