using System.Collections.Generic;
using PoseKnight.Application.Navigation;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Screens;

namespace PoseKnight.Presentation.UI.Presenters
{
    /// <summary>
    /// Shows the page that belongs to the state of the game, or one such as the settings in its place, and holds the lance
    /// the way that page needs it.
    /// </summary>
    public sealed class ScreenDirector
    {
        private readonly GameFlow _flow;
        private readonly IReadOnlyDictionary<GameState, ScreenView> _screens;
        private readonly Lance _lance;
        private ScreenView _page;

        public ScreenDirector(
            GameFlow flow,
            IReadOnlyDictionary<GameState, ScreenView> screens,
            IEnumerable<ScreenView> pages,
            Lance lance)
        {
            _flow = flow;
            _screens = screens;
            _lance = lance;
            foreach (ScreenView screen in screens.Values)
            {
                screen.Prepare();
            }

            foreach (ScreenView page in pages)
            {
                page.Prepare();
            }

            flow.Changed += (from, to) => Move(from, to);
            lance.Hold(screens[flow.State].Lance);
            screens[flow.State].Show();
        }

        public bool HasOpenPage => _page != null;

        public void OpenPage(ScreenView page)
        {
            ClosePage();
            _screens[_flow.State].Hide();
            _page = page;
            Open(page);
        }

        public void ClosePage()
        {
            if (_page != null)
            {
                _page.Hide();
                _page = null;
                Open(_screens[_flow.State]);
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
            Open(_screens[to]);
        }

        private void Open(ScreenView screen)
        {
            _lance.Swing(screen.Lance);
            screen.Show();
        }
    }
}
