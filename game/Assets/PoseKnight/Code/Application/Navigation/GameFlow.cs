using System;

namespace PoseKnight.Application.Navigation
{
    /// <summary>Guards the moves between screens, so no button can reach an impossible state.</summary>
    public sealed class GameFlow
    {
        public event Action<GameState, GameState> Changed;

        public GameState State { get; private set; } = GameState.Menu;

        public bool CanGoTo(GameState state)
        {
            switch (State)
            {
                case GameState.Menu:
                    return state == GameState.Tutorial || state == GameState.Running;
                case GameState.Tutorial:
                    return state == GameState.Running || state == GameState.Menu;
                case GameState.Running:
                    return state == GameState.Paused || state == GameState.Results;
                case GameState.Paused:
                case GameState.Results:
                    return state == GameState.Running || state == GameState.Menu;
                default:
                    return false;
            }
        }

        public bool TryGoTo(GameState state)
        {
            if (!CanGoTo(state))
            {
                return false;
            }

            GameState from = State;
            State = state;
            Changed?.Invoke(from, state);
            return true;
        }
    }
}
