using System;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Actions;
using PoseKnight.Infrastructure.Controls;
using PoseKnight.Presentation.Flow;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Presentation.World;
using UnityEngine;
using VContainer.Unity;

namespace PoseKnight.Bootstrap
{
    /// <summary>The heartbeat of the game: every frame it reads the player and moves the part that is on.</summary>
    public sealed class GameLoop : IStartable, ITickable, IPostLateTickable, IDisposable
    {
        // The last swing of a run must not press the button of the page that follows.
        private const float CalmSeconds = 1.5f;

        private readonly GameFlow _flow;
        private readonly PlayerSight _sight;
        private readonly KeyboardActionSource _keys;
        private readonly BackKey _back;
        private readonly ShyPointer _pointer;
        private readonly TimeFlow _time;
        private readonly RunDirector _run;
        private readonly TutorialDirector _lessons;
        private readonly PageNavigation _navigation;
        private readonly ResultsPresenter _results;
        private readonly GameInterface _pages;
        private readonly RunWorld _world;
        private float _sinceChange;

        public GameLoop(
            GameFlow flow,
            PlayerSight sight,
            KeyboardActionSource keys,
            BackKey back,
            ShyPointer pointer,
            TimeFlow time,
            RunDirector run,
            TutorialDirector lessons,
            PageNavigation navigation,
            ResultsPresenter results,
            GameInterface pages,
            RunWorld world)
        {
            _flow = flow;
            _sight = sight;
            _keys = keys;
            _back = back;
            _pointer = pointer;
            _time = time;
            _run = run;
            _lessons = lessons;
            _navigation = navigation;
            _results = results;
            _pages = pages;
            _world = world;
        }

        public void Start()
        {
            _flow.Changed += Enter;
            _run.Finished += ShowResult;
            _lessons.Finished += StartRunning;
            UnityEngine.Application.focusChanged += PauseWhenLeft;
            _world.Welcome();
            _pages.Open();
        }

        public void Tick()
        {
            float realSeconds = Time.unscaledDeltaTime;
            _sinceChange += realSeconds;
            _pointer.Tick(realSeconds);
            _time.Tick(realSeconds);
            _sight.Look(realSeconds);
            _navigation.ShowBodyShortcuts(_sight.IsOpen);
            _sight.Show(realSeconds, MoveOn(_sight.Read()));
            if (_back.WasPressed)
            {
                _navigation.GoBack();
            }
        }

        public void PostLateTick()
        {
            if (_flow.State == GameState.Running)
            {
                _run.PlaceSigns();
            }
        }

        public void Dispose()
        {
            UnityEngine.Application.focusChanged -= PauseWhenLeft;
        }

        private ActionReading MoveOn(ActionReading body)
        {
            // The keys fight only where nothing has to be chosen, because the arrows are among them.
            bool isFighting = _flow.State == GameState.Running || _flow.State == GameState.Tutorial;
            ActionReading reading = isFighting ? body.Or(_keys.Read()) : body;
            switch (_flow.State)
            {
                case GameState.Running:
                    _run.Tick(Time.deltaTime, reading);
                    break;
                case GameState.Tutorial:
                    _lessons.Tick(Time.deltaTime, reading, _sight.SeesPlayer);
                    break;
                case GameState.Menu:
                    _world.Show(reading);
                    break;
            }

            if (reading.Started == PlayerAction.Slash && _sinceChange > CalmSeconds)
            {
                _navigation.Strike();
            }

            return reading;
        }

        private void Enter(GameState from, GameState to)
        {
            _sinceChange = 0f;
            _pages.Standard.ShowSwitch(to != GameState.Running);
            if (to == GameState.Paused)
            {
                _time.Stop();
                return;
            }

            _time.Go();
            switch (to)
            {
                case GameState.Menu:
                    _run.Leave();
                    _world.Welcome();
                    break;
                case GameState.Tutorial:
                    _lessons.Begin();
                    break;
                case GameState.Running when from != GameState.Paused:
                    _run.Begin(_sight.Delay);
                    break;
            }
        }

        private void ShowResult(RunResult result)
        {
            if (_flow.TryGoTo(GameState.Results))
            {
                _results.Show(result);
            }
        }

        private void StartRunning()
        {
            _flow.TryGoTo(GameState.Running);
        }

        // The editor loses the focus all the time while somebody works on the game.
        private void PauseWhenLeft(bool hasFocus)
        {
            if (!hasFocus && !UnityEngine.Application.isEditor && _flow.State == GameState.Running)
            {
                _flow.TryGoTo(GameState.Paused);
            }
        }
    }
}
