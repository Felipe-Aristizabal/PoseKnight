using PoseKnight.Application.Ports;
using PoseKnight.Application.Tutorials;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.Ui.Screens;
using PoseKnight.Presentation.Ui.Theme;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Puts the lessons of the tutorial into words and pictures.</summary>
    public sealed class TutorialPresenter
    {
        private const int Lessons = 3;

        private readonly TutorialScreen _screen;
        private readonly ITranslator _texts;
        private readonly UiTheme _theme;
        private readonly Sprite _bodyIcon;

        private TutorialSession _session;
        private float _shownProgress;

        public TutorialPresenter(TutorialScreen screen, ITranslator texts, UiTheme theme, Sprite bodyIcon)
        {
            _screen = screen;
            _texts = texts;
            _theme = theme;
            _bodyIcon = bodyIcon;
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
            session.StepChanged += ShowLesson;
            ShowLesson(session.Step);
        }

        public void Tick()
        {
            if (_session != null && !Mathf.Approximately(_session.Progress, _shownProgress))
            {
                _shownProgress = _session.Progress;
                _screen.ShowProgress(_shownProgress);
            }
        }

        private void ShowLesson(TutorialStep step)
        {
            _shownProgress = 0f;
            switch (step)
            {
                case TutorialStep.FindBody:
                    _screen.ShowLesson(
                        _texts.Text("tutorial.welcome"),
                        _texts.Text("tutorial.body.title"),
                        _texts.Text("tutorial.body.detail"),
                        _bodyIcon,
                        _theme.ColorOf(ThemeColor.Gold));
                    break;
                case TutorialStep.Slash:
                    ShowAction(1, "slash", PlayerAction.Slash);
                    break;
                case TutorialStep.Block:
                    ShowAction(2, "block", PlayerAction.Block);
                    break;
                case TutorialStep.Shoot:
                    ShowAction(3, "shoot", PlayerAction.Shoot);
                    break;
            }
        }

        private void ShowAction(int number, string key, PlayerAction action)
        {
            _screen.ShowLesson(
                _texts.Text("tutorial.step", number, Lessons),
                _texts.Text($"tutorial.{key}.title"),
                _texts.Text($"tutorial.{key}.detail"),
                _theme.IconOf(action),
                _theme.ColorOf(action));
        }
    }
}
