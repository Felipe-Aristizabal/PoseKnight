using PoseKnight.Application.Ports;
using PoseKnight.Application.Tutorials;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.UI.Screens;
using PoseKnight.Presentation.UI.Theme;

namespace PoseKnight.Presentation.UI.Presenters
{
    /// <summary>Puts the lessons of the tutorial into words and signs.</summary>
    public sealed class TutorialPresenter
    {
        private const int Lessons = 3;

        private readonly TutorialScreen _screen;
        private readonly ITranslator _texts;
        private readonly UiTheme _theme;
        private readonly ICameraSwitch _camera;

        private TutorialSession _session;

        public TutorialPresenter(TutorialScreen screen, ITranslator texts, UiTheme theme, ICameraSwitch camera)
        {
            _screen = screen;
            _texts = texts;
            _theme = theme;
            _camera = camera;
            screen.SkipClicked += () => _session?.Skip();
            texts.LanguageChanged += Repeat;
            camera.StateChanged += _ => Repeat();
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

        private void Repeat()
        {
            if (_session != null)
            {
                ShowLesson(_session.Step);
            }
        }

        private void ShowLesson(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.FindBody:
                    ShowWelcome(UsesCamera ? "tutorial.body" : "tutorial.camera");
                    break;
                case TutorialStep.Slash:
                    ShowMove(1, "slash", PlayerAction.Slash);
                    break;
                case TutorialStep.Block:
                    ShowMove(2, "block", PlayerAction.Block);
                    break;
                case TutorialStep.Shoot:
                    ShowMove(3, "shoot", PlayerAction.Shoot);
                    break;
            }
        }

        private void ShowWelcome(string lesson)
        {
            _screen.ShowLesson(
                _texts.Text("tutorial.welcome"),
                _texts.Text($"{lesson}.title"),
                _texts.Text($"{lesson}.detail"),
                _theme.LookOf(PlayerAction.Idle).Sign);
        }

        // Whoever plays without the camera reads the name of the move and its key.
        private void ShowMove(int number, string move, PlayerAction action)
        {
            _screen.ShowLesson(
                _texts.Text("tutorial.step", number, Lessons),
                _texts.Text(UsesCamera ? $"tutorial.{move}.title" : $"action.{move}"),
                _texts.Text(UsesCamera ? $"tutorial.{move}.detail" : $"tutorial.{move}.keys"),
                _theme.LookOf(action).Sign);
        }

        private bool UsesCamera => _camera.State == CameraState.On || _camera.State == CameraState.Starting;
    }
}
