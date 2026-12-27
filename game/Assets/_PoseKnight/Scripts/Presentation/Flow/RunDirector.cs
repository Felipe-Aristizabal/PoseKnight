using System;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;
using PoseKnight.Presentation.UI.Heraldry;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Presentation.World;
using UnityEngine;

namespace PoseKnight.Presentation.Flow
{
    /// <summary>Leads one run after the other: rules, world and page always go through the same session.</summary>
    public sealed class RunDirector
    {
        private const float FallSeconds = 1.6f;
        private const float WindAtStart = 0.35f;

        private readonly RunWorld _world;
        private readonly RunPresenter _page;
        private readonly Wind _wind;
        private readonly TimeFlow _time;
        private readonly HitJudge _judge;
        private readonly DifficultyCurve _difficulty;
        private readonly IRecordStore _records;
        private readonly IRandomSource _chance;
        private RunSession _session;
        private RunResult _result;
        private float _sinceFall;

        public RunDirector(
            RunWorld world,
            RunPresenter page,
            Wind wind,
            TimeFlow time,
            HitJudge judge,
            DifficultyCurve difficulty,
            IRecordStore records,
            IRandomSource chance)
        {
            _world = world;
            _page = page;
            _wind = wind;
            _time = time;
            _judge = judge;
            _difficulty = difficulty;
            _records = records;
            _chance = chance;
        }

        /// <summary>The knight lies on the road and the player has seen it.</summary>
        public event Action<RunResult> Finished;

        /// <param name="recognitionDelay">Seconds between a move of the player and the moment the game knows of it.</param>
        public void Begin(float recognitionDelay)
        {
            var planner = new ThreatPlanner(_chance.NextValue, _difficulty);
            _session = new RunSession(planner, _judge, _difficulty, _records, recognitionDelay);
            _session.ThreatResolved += GiveWeight;
            _session.Ended += result => _result = result;
            _sinceFall = 0f;
            _world.Begin(_session);
            _page.Follow(_session);
        }

        public void Tick(float deltaSeconds, ActionReading reading)
        {
            if (_session.IsOver)
            {
                WaitForFall(deltaSeconds);
                return;
            }

            _world.Show(reading);
            _session.Tick(deltaSeconds, reading);
            _world.Tick(deltaSeconds);
            _wind.Speed = Mathf.Lerp(WindAtStart, 1f, Mathf.InverseLerp(
                _difficulty.SpeedAt(0f), _difficulty.SpeedAt(float.MaxValue), _session.Speed));
        }

        /// <summary>After the cameras have moved, because the signs hang above the enemies.</summary>
        public void PlaceSigns()
        {
            _page.Tick();
        }

        public void Leave()
        {
            _wind.Speed = 0f;
            _page.Clear();
        }

        private void WaitForFall(float deltaSeconds)
        {
            _world.Tick(deltaSeconds);
            _wind.Speed = 0f;
            _sinceFall += deltaSeconds;
            if (_sinceFall >= FallSeconds)
            {
                Finished?.Invoke(_result);
            }
        }

        private void GiveWeight(Threat threat, TimingGrade grade)
        {
            if (grade == TimingGrade.Perfect)
            {
                _time.Stumble();
            }
        }
    }
}
