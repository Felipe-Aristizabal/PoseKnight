using PoseKnight.Application.Navigation;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Presenters;

namespace PoseKnight.Presentation.Flow
{
    /// <summary>Where every button leads.</summary>
    public sealed class PageNavigation
    {
        private readonly GameInterface _pages;
        private readonly GameFlow _flow;
        private readonly ScreenDirector _screens;

        public PageNavigation(GameInterface pages, GameFlow flow, ScreenDirector screens)
        {
            _pages = pages;
            _flow = flow;
            _screens = screens;

            pages.Menu.PlayClicked += () => flow.TryGoTo(GameState.Running);
            pages.Menu.TutorialClicked += () => flow.TryGoTo(GameState.Tutorial);
            pages.Menu.SettingsClicked += () => screens.OpenPage(pages.Settings);
            pages.Menu.CreditsClicked += () => screens.OpenPage(pages.Credits);
            pages.Menu.QuitClicked += UnityEngine.Application.Quit;
            pages.Run.PauseClicked += () => flow.TryGoTo(GameState.Paused);
            pages.Pause.ResumeClicked += () => flow.TryGoTo(GameState.Running);
            pages.Pause.SettingsClicked += () => screens.OpenPage(pages.Settings);
            pages.Pause.MenuClicked += () => flow.TryGoTo(GameState.Menu);
            pages.Results.AgainClicked += () => flow.TryGoTo(GameState.Running);
            pages.Results.MenuClicked += () => flow.TryGoTo(GameState.Menu);
            pages.Settings.CloseClicked += screens.ClosePage;
            pages.Credits.CloseClicked += screens.ClosePage;
        }

        /// <summary>One step back, as Escape does in most games.</summary>
        public void GoBack()
        {
            if (_screens.HasOpenPage)
            {
                _screens.ClosePage();
                return;
            }

            switch (_flow.State)
            {
                case GameState.Running:
                    _flow.TryGoTo(GameState.Paused);
                    break;
                case GameState.Paused:
                    _flow.TryGoTo(GameState.Running);
                    break;
                case GameState.Tutorial:
                case GameState.Results:
                    _flow.TryGoTo(GameState.Menu);
                    break;
            }
        }

        /// <summary>A swing of the sword presses the main button, so nobody has to walk back to the keyboard.</summary>
        public void Strike()
        {
            if (_screens.HasOpenPage)
            {
                return;
            }

            switch (_flow.State)
            {
                case GameState.Menu:
                    _pages.Menu.Play.Press();
                    break;
                case GameState.Results:
                    _pages.Results.Again.Press();
                    break;
            }
        }

        /// <summary>Shows on the main buttons that a swing presses them.</summary>
        public void ShowBodyShortcuts(bool isVisible)
        {
            _pages.Menu.Play.ShowBodyShortcut(isVisible);
            _pages.Results.Again.ShowBodyShortcut(isVisible);
        }
    }
}
