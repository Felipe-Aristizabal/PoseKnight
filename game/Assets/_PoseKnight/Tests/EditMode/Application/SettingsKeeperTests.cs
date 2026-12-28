using NUnit.Framework;
using PoseKnight.Application.Settings;
using PoseKnight.Tests.EditMode.Support;

namespace PoseKnight.Tests.EditMode.Application
{
    public sealed class SettingsKeeperTests
    {
        [Test]
        public void AChangeIsStoredAndAnnounced()
        {
            var store = new FakeSettingsStore();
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
            var store = new FakeSettingsStore();
            new SettingsKeeper(store).Change(settings => settings.WithMusicVolume(0.2f));
            Assert.That(new SettingsKeeper(store).Current.MusicVolume, Is.EqualTo(0.2f));
        }
    }
}
