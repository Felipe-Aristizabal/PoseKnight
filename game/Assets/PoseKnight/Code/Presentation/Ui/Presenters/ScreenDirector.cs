using System.Collections.Generic;
using PoseKnight.Application.Navigation;
using PoseKnight.Presentation.Ui.Screens;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Shows the screen that belongs to the state of the game, and pages such as settings on top.</summary>
    public sealed class ScreenDirector
    {
        private readonly GameFlow _flow;
        private readonly IReadOnlyDictionary<GameState, ScreenView> _screens;
        private ScreenView _page;

        public ScreenDirector(
            GameFlow flow,
            IReadOnlyDictionary<GameState, ScreenView> screens,
            IEnumerable<ScreenView> pages)
        {
            _flow = flow;
            _screens = screens;
            foreach (ScreenView screen in screens.Values)
            {
                screen.Prepare();
            }

            foreach (ScreenView page in pages)
            {
                page.Prepare();
            }

            flow.Changed += (from, to) => Move(from, to);
            screens[flow.State].Show();
        }

        public bool HasOpenPage => _page != null;

        public void OpenPage(ScreenView page)
        {
            ClosePage();
            _screens[_flow.State].Hide();
            _page = page;
            _page.Show();
        }

        public void ClosePage()
        {
            if (_page != null)
            {
                _page.Hide();
                _page = null;
                _screens[_flow.State].Show();
            }
        }

        private void Move(GameState from, GameState to)
        {
            if (_page != null)
            {
                _page.Hide();
                _page = null;
            }

            _screens[from].Hide();
            _screens[to].Show();
        }
    }
}
