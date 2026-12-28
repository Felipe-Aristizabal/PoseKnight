using System.Collections;
using NUnit.Framework;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Settings;
using PoseKnight.Tests.PlayMode.Support;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using VContainer;

namespace PoseKnight.Tests.PlayMode
{
    /// <summary>Plays the game from the first page to the last, with nothing but a keyboard.</summary>
    public sealed class WholeGameTests : RunningGame
    {
        [UnityTest]
        public IEnumerator LessonsLeadToARunAndARunToANewRecord()
        {
            yield return Keyboard.Tap(Key.DownArrow);
            yield return Keyboard.Tap(Key.Enter);
            Assert.That(Flow.State, Is.EqualTo(GameState.Tutorial));

            yield return TakeLessons();
            yield return Until(() => Flow.State == GameState.Running, "the run after the lessons", 5f);

            var fighter = new KeyboardFighter(Keyboard, World);
            yield return Until(() => fighter.Answers == 6, "six enemies", 40f, fighter.Fight);
            yield return StopAndGoOn();
            fighter.Rest();

            yield return Until(() => Flow.State == GameState.Results, "the end of the run", 40f);
            Assert.That(Records.BestScore, Is.GreaterThan(600));
            Assert.That(Records.LongestRun, Is.GreaterThan(100f));

            yield return Seconds(2.5f);
            yield return Keyboard.Tap(Key.Enter);
            Assert.That(Flow.State, Is.EqualTo(GameState.Running));
        }

        [UnityTest]
        public IEnumerator SettingsAreKeptWhenThePageIsClosed()
        {
            yield return Keyboard.Tap(Key.DownArrow);
            yield return Keyboard.Tap(Key.DownArrow);
            yield return Keyboard.Tap(Key.Enter);
            Assert.That(Pages.Settings.IsVisible, Is.True);
            yield return Seconds(0.5f);

            yield return Keyboard.Tap(Key.RightArrow);
            yield return Keyboard.Tap(Key.DownArrow);
            yield return Keyboard.Tap(Key.LeftArrow);
            yield return Keyboard.Tap(Key.Escape);
            yield return Seconds(0.5f);

            GameSettings settings = Game.Resolve<SettingsKeeper>().Current;
            Assert.That(settings.LanguageCode, Is.EqualTo("es"));
            Assert.That(settings.MusicVolume, Is.LessThan(GameSettings.Default.MusicVolume));
            Assert.That(Pages.Menu.IsVisible, Is.True);
        }

        private IEnumerator TakeLessons()
        {
            // The first key tells the game that nobody needs the camera.
            yield return Keyboard.Tap(Key.J);
            yield return Seconds(1.5f);
            yield return Keyboard.Tap(Key.J);
            yield return Keyboard.Tap(Key.J);
            Keyboard.Press(Key.K);
            yield return Seconds(1.5f);
            Keyboard.Release(Key.K);
            yield return Keyboard.Tap(Key.L);
            yield return Keyboard.Tap(Key.L);
        }

        private IEnumerator StopAndGoOn()
        {
            yield return Keyboard.Tap(Key.Escape);
            Assert.That(Flow.State, Is.EqualTo(GameState.Paused));
            float before = World.Threats.Count > 0 ? World.Threats[0].SecondsLeft : 0f;
            yield return Seconds(1f);
            float after = World.Threats.Count > 0 ? World.Threats[0].SecondsLeft : 0f;
            Assert.That(after, Is.EqualTo(before), "The enemies wait during a pause.");
            yield return Keyboard.Tap(Key.Enter);
            Assert.That(Flow.State, Is.EqualTo(GameState.Running));
        }
    }
}
