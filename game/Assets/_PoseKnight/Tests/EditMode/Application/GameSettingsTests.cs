using System;
using NUnit.Framework;
using PoseKnight.Application.Settings;

namespace PoseKnight.Tests.EditMode.Application
{
    /// <summary>Checks that settings stay valid and immutable.</summary>
    public sealed class GameSettingsTests
    {
        [Test]
        public void ChangingOneChoiceKeepsTheRestAndTheOriginal()
        {
            GameSettings original = GameSettings.Default;

            GameSettings changed = original.WithLanguageCode("es").WithRecogniser(RecogniserChoice.Rules);

            Assert.That(changed.LanguageCode, Is.EqualTo("es"));
            Assert.That(changed.Recogniser, Is.EqualTo(RecogniserChoice.Rules));
            Assert.That(changed.MusicVolume, Is.EqualTo(original.MusicVolume));
            Assert.That(original.LanguageCode, Is.EqualTo("en"));
        }

        [TestCase(-0.1f)]
        [TestCase(1.1f)]
        [TestCase(float.NaN)]
        public void VolumeOutsideZeroToOneIsRejected(float volume)
        {
            Assert.That(
                () => GameSettings.Default.WithMusicVolume(volume),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
