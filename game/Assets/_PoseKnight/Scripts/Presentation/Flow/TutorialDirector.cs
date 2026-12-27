using System;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Tutorials;
using PoseKnight.Domain.Actions;
using PoseKnight.Presentation.Audio;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Presentation.World;

namespace PoseKnight.Presentation.Flow
{
    /// <summary>Leads through the lessons. The knight shows every move again and again until the player makes it.</summary>
    public sealed class TutorialDirector
    {
        private const float FirstShowSeconds = 0.9f;
        private const float ShowEverySeconds = 2.6f;
        private const float ShieldSeconds = 1.2f;
        private const float CheerSeconds = 1.6f;

        private readonly RunWorld _world;
        private readonly TutorialPresenter _page;
        private readonly SoundPlayer _sounds;
        private TutorialSession _session;
        private float _untilShow;
        private float _shieldLeft;
        private float _cheerLeft;
        private bool _usesKeys;

        public TutorialDirector(RunWorld world, TutorialPresenter page, SoundPlayer sounds)
        {
            _world = world;
            _page = page;
            _sounds = sounds;
        }

        public event Action Finished;

        public void Begin()
        {
            _session = new TutorialSession();
            _session.StepChanged += Praise;
            _untilShow = FirstShowSeconds;
            _shieldLeft = 0f;
            _cheerLeft = CheerSeconds;
            _usesKeys = false;
            _page.Follow(_session);
        }

        /// <param name="seesPlayer">True while the camera finds a body.</param>
        public void Tick(float deltaSeconds, ActionReading reading, bool seesPlayer)
        {
            if (_session.Step == TutorialStep.Done)
            {
                _cheerLeft -= deltaSeconds;
                if (_session.WasSkipped || _cheerLeft <= 0f)
                {
                    Finished?.Invoke();
                }

                return;
            }

            // Whoever uses the keys needs no camera to begin.
            bool moves = reading.Started != PlayerAction.Idle || reading.IsBlocking;
            _usesKeys |= moves && !seesPlayer;
            if (moves)
            {
                _world.Show(reading);
                _untilShow = ShowEverySeconds;
                _shieldLeft = 0f;
            }
            else
            {
                Demonstrate(deltaSeconds);
            }

            _session.Tick(deltaSeconds, reading, seesPlayer || _usesKeys);
            _page.Tick();
        }

        private void Demonstrate(float deltaSeconds)
        {
            PlayerAction move = MoveOf(_session.Step);
            _untilShow -= deltaSeconds;
            _shieldLeft -= deltaSeconds;
            bool starts = move != PlayerAction.Idle && _untilShow <= 0f;
            if (starts)
            {
                _untilShow = ShowEverySeconds;
                _shieldLeft = move == PlayerAction.Block ? ShieldSeconds : 0f;
            }

            _world.Knight.Follow(new ActionReading(starts ? move : PlayerAction.Idle, _shieldLeft > 0f));
        }

        private void Praise(TutorialStep step)
        {
            _untilShow = FirstShowSeconds;
            _shieldLeft = 0f;
            if (_session.WasSkipped)
            {
                return;
            }

            _sounds.Play(SoundCue.LessonDone);
            if (step == TutorialStep.Done)
            {
                _world.Knight.Cheer();
            }
        }

        private static PlayerAction MoveOf(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Slash:
                    return PlayerAction.Slash;
                case TutorialStep.Block:
                    return PlayerAction.Block;
                case TutorialStep.Shoot:
                    return PlayerAction.Shoot;
                default:
                    return PlayerAction.Idle;
            }
        }
    }
}
