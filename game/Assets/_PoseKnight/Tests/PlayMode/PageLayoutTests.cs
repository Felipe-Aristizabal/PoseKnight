using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Application.Settings;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Presentation.UI.Screens;
using PoseKnight.Tests.PlayMode.Support;
using UnityEngine.TestTools;
using VContainer;

namespace PoseKnight.Tests.PlayMode
{
    /// <summary>Opens every page in every language and measures it.</summary>
    public sealed class PageLayoutTests : RunningGame
    {
        private static readonly string[] Lessons = { "camera", "body", "slash", "block", "shoot" };

        private readonly List<string> _faults = new List<string>();

        [UnityTest]
        public IEnumerator WordsHaveRoomOnEveryPage([Values("en", "es")] string language)
        {
            _faults.Clear();
            Game.Resolve<SettingsKeeper>().Change(settings => settings.WithLanguageCode(language));
            yield return Measure(Pages.Menu);
            _faults.AddRange(new PageRuler(Pages.Menu.transform).FaultsOfWords(Pages.Standard.transform));

            var screens = Game.Resolve<ScreenDirector>();
            screens.OpenPage(Pages.Settings);
            yield return Measure(Pages.Settings);
            screens.OpenPage(Pages.Credits);
            yield return Measure(Pages.Credits);
            screens.ClosePage();

            Flow.TryGoTo(GameState.Tutorial);
            yield return MeasureLessons();
            Flow.TryGoTo(GameState.Menu);

            Flow.TryGoTo(GameState.Running);
            Flow.TryGoTo(GameState.Paused);
            yield return Measure(Pages.Pause);
            Flow.TryGoTo(GameState.Running);
            Flow.TryGoTo(GameState.Results);
            Game.Resolve<ResultsPresenter>().Show(new RunResult(128450, 12345f, 128, 140, 120, 99, true));
            yield return Measure(Pages.Results);

            Assert.That(_faults, Is.Empty, string.Join("\n", _faults));
        }

        private IEnumerator MeasureLessons()
        {
            var texts = Game.Resolve<ITranslator>();
            foreach (string lesson in Lessons)
            {
                Pages.Tutorial.ShowLesson(
                    texts.Text("tutorial.step", 2, 3),
                    texts.Text($"tutorial.{lesson}.title"),
                    texts.Text($"tutorial.{lesson}.detail"),
                    null);
                yield return Measure(Pages.Tutorial);
            }
        }

        private IEnumerator Measure(ScreenView page)
        {
            yield return Unfurled(page);
            var ruler = new PageRuler(page.transform);
            _faults.AddRange(ruler.FaultsOfWords(page.transform).Concat(ruler.FaultsOfPlaces(page.transform, Pages.Standard.transform)));
        }
    }
}
