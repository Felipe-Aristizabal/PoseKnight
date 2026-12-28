using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Settings;
using PoseKnight.Bootstrap;
using PoseKnight.Infrastructure.Storage;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Screens;
using PoseKnight.Presentation.World;
using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;
using VContainer.Unity;

namespace PoseKnight.Tests.PlayMode.Support
{
    /// <summary>
    /// Starts the real game for every test, with settings and records of its own, and ends it again. A single warning in
    /// the console is enough to fail.
    /// </summary>
    public abstract class RunningGame
    {
        private const float FrameSeconds = 1f / 60f;

        private readonly List<string> _troubles = new List<string>();
        private readonly PlayerPrefsSettingsStore _settings = new PlayerPrefsSettingsStore("en");
        private GameSettings _settingsBefore;
        private int _scoreBefore;
        private float _distanceBefore;

        protected VirtualKeyboard Keyboard { get; private set; }

        protected IObjectResolver Game { get; private set; }

        protected GameFlow Flow => Game.Resolve<GameFlow>();

        protected GameInterface Pages => Game.Resolve<GameInterface>();

        protected RunWorld World => Game.Resolve<RunWorld>();

        protected PlayerPrefsRecordStore Records { get; } = new PlayerPrefsRecordStore();

        [UnitySetUp]
        public IEnumerator Open()
        {
            UnityEngine.Application.logMessageReceived += Listen;
            _troubles.Clear();
            _settingsBefore = _settings.Load();
            _scoreBefore = Records.BestScore;
            _distanceBefore = Records.LongestRun;
            _settings.Save(GameSettings.Default);
            Records.Save(0, 0f);

            // Every frame is as long as the one before, however fast this computer is, and nobody nearby has to listen.
            Time.captureDeltaTime = FrameSeconds;
            AudioListener.volume = 0f;
            Keyboard = new VirtualKeyboard();
            using (LifetimeScope.Enqueue(Replace))
            {
                yield return SceneManager.LoadSceneAsync("Game");
                yield return Until(() => UnityEngine.Object.FindFirstObjectByType<GameScope>().Container != null, "the game to start");
            }

            Game = UnityEngine.Object.FindFirstObjectByType<GameScope>().Container;
            yield return Seconds(1f);
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            Tween.StopAll();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Nothing " + Guid.NewGuid()));
            yield return SceneManager.UnloadSceneAsync("Game");
            Keyboard.Unplug();
            AudioListener.volume = 1f;
            Time.captureDeltaTime = 0f;
            Records.Save(_scoreBefore, _distanceBefore);
            _settings.Save(_settingsBefore);
            UnityEngine.Application.logMessageReceived -= Listen;
            Assert.That(_troubles, Is.Empty);
        }

        /// <summary>Lets a test put its own parts in the place of the real ones, before the game starts.</summary>
        protected virtual void Replace(IContainerBuilder parts)
        {
        }

        /// <summary>Waits in the time of the player, which goes on during a pause.</summary>
        protected static IEnumerator Seconds(float seconds)
        {
            for (float waited = 0f; waited < seconds; waited += FrameSeconds)
            {
                yield return null;
            }
        }

        /// <summary>Waits until all cloths of a page have unfurled, which they do in real time.</summary>
        protected static IEnumerator Unfurled(ScreenView page)
        {
            yield return Until(() => page.GetComponentsInChildren<Unfurling>().All(IsOpen), $"{page.name} to unfurl", 60f);
        }

        protected static IEnumerator Until(Func<bool> condition, string what, float atMost = 20f, Action everyFrame = null)
        {
            for (float waited = 0f; !condition(); waited += FrameSeconds)
            {
                Assert.That(waited, Is.LessThan(atMost), $"Waited too long for {what}.");
                everyFrame?.Invoke();
                yield return null;
            }
        }

        private static bool IsOpen(Unfurling cloth)
        {
            return Vector3.Distance(cloth.transform.localScale, Vector3.one) < 0.001f;
        }

        private void Listen(string message, string place, LogType type)
        {
            if (type != LogType.Log)
            {
                _troubles.Add($"{type}: {message}");
            }
        }
    }
}
