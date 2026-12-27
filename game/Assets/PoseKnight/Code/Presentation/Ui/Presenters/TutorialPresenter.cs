using PoseKnight.Application.Ports;
using PoseKnight.Application.Tutorials;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.Ui.Screens;
using PoseKnight.Presentation.Ui.Theme;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Puts the lessons of the tutorial into words and signs.</summary>
    public sealed class TutorialPresenter
    {
        private const int Lessons = 3;

        private readonly TutorialScreen _screen;
        private readonly ITranslator _texts;
        private readonly UiTheme _theme;

        private TutorialSession _session;

        public TutorialPresenter(TutorialScreen screen, ITranslator texts, UiTheme theme)
        {
            _screen = screen;
            _texts = texts;
            _theme = theme;
            screen.SkipClicked += () => _session?.Skip();
            texts.LanguageChanged += () =>
            {
                if (_session != null)
                {
                    ShowLesson(_session.Step);
                }
            };
        }

        public void Follow(TutorialSession session)
        {
            _session = session;
            session.StepChanged += step =>
            {
                if (step != TutorialStep.Done)
                {
                    ShowLesson(step);
                    _screen.TurnPage();
                }
            };
            ShowLesson(session.Step);
        }

        public void Tick()
        {
            if (_session != null)
            {
                _screen.ShowProgress(_session.Progress);
            }
        }

        private void ShowLesson(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.FindBody:
                    Show(_texts.Text("tutorial.welcome"), "body", PlayerAction.Idle);
                    break;
                case TutorialStep.Slash:
                    Show(_texts.Text("tutorial.step", 1, Lessons), "slash", PlayerAction.Slash);
                    break;
                case TutorialStep.Block:
                    Show(_texts.Text("tutorial.step", 2, Lessons), "block", PlayerAction.Block);
                    break;
                case TutorialStep.Shoot:
                    Show(_texts.Text("tutorial.step", 3, Lessons), "shoot", PlayerAction.Shoot);
                    break;
            }
        }

        private void Show(string step, string lesson, PlayerAction action)
        {
            _screen.ShowLesson(
                step,
                _texts.Text($"tutorial.{lesson}.title"),
                _texts.Text($"tutorial.{lesson}.detail"),
                _theme.LookOf(action).Sign);
        }
    }
}
