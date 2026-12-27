using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;

namespace PoseKnight.Application.Runs
{
    /// <summary>Plays one run from the first step to the last heart, with no knowledge of the engine.</summary>
    public sealed class RunSession
    {
        private const float LookAheadSeconds = 4f;

        private readonly ThreatPlanner _planner;
        private readonly HitJudge _judge;
        private readonly DifficultyCurve _difficulty;
        private readonly IRecordStore _records;

        private readonly Health _health = new Health();
        private readonly Combo _combo = new Combo();
        private readonly Score _score = new Score();
        private readonly List<Threat> _pending = new List<Threat>(16);
        private readonly int[] _beaten = new int[3];

        private Threat _upcoming;
        private double _elapsed;
        private bool _wasBlocking;
        private float _shieldRaisedAt;
        private int _publishedScore;

        public RunSession(
            ThreatPlanner planner,
            HitJudge judge,
            DifficultyCurve difficulty,
            IRecordStore records,
            float recognitionDelay)
        {
            _planner = planner ?? throw new ArgumentNullException(nameof(planner));
            _judge = judge ?? throw new ArgumentNullException(nameof(judge));
            _difficulty = difficulty ?? throw new ArgumentNullException(nameof(difficulty));
            _records = records ?? throw new ArgumentNullException(nameof(records));
            if (!(recognitionDelay >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(recognitionDelay));
            }

            RecognitionDelay = recognitionDelay;
            _upcoming = _planner.Next();
        }

        public event Action<Threat> ThreatAppeared;

        public event Action<Threat, TimingGrade> ThreatResolved;

        public event Action<int> HeartsChanged;

        public event Action<int> ScoreChanged;

        public event Action<RunResult> Ended;

        /// <summary>Seconds between a move of the player and the moment in which the game knows about it.</summary>
        public float RecognitionDelay { get; }

        public float ElapsedSeconds => (float)_elapsed;

        public float Speed => _difficulty.SpeedAt(ElapsedSeconds);

        public float Distance => _score.Distance;

        public int Score => _score.Total;

        public int Hearts => _health.Current;

        public int Multiplier => _combo.Multiplier;

        /// <summary>Hits in a row without a miss.</summary>
        public int Streak => _combo.Streak;

        public bool IsOver => _health.IsEmpty;

        public void Tick(float deltaSeconds, ActionReading reading)
        {
            if (!(deltaSeconds >= 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            }

            if (IsOver)
            {
                return;
            }

            _elapsed += deltaSeconds;
            _score.AddDistance(Speed * deltaSeconds);
            AnnounceThreats();

            // The reading shows the body as it was one recognition delay ago.
            float seenAt = (float)(_elapsed - RecognitionDelay);

            if (reading.IsBlocking && !_wasBlocking)
            {
                _shieldRaisedAt = seenAt;
            }

            _wasBlocking = reading.IsBlocking;

            if (reading.Started == PlayerAction.Slash || reading.Started == PlayerAction.Shoot)
            {
                Strike(reading.Started, seenAt);
            }

            ResolveArrivals(reading.IsBlocking, seenAt);
            PublishScore();

            if (IsOver)
            {
                End();
            }
        }

        private void AnnounceThreats()
        {
            while (_upcoming.ArrivalTime <= _elapsed + LookAheadSeconds)
            {
                Threat threat = _upcoming;
                _upcoming = _planner.Next();
                _pending.Add(threat);
                ThreatAppeared?.Invoke(threat);
            }
        }

        // One swing or shot beats at most one threat, the closest it can reach.
        private void Strike(PlayerAction action, float seenAt)
        {
            for (int i = 0; i < _pending.Count; i++)
            {
                TimingGrade grade = _judge.Judge(_pending[i], action, seenAt);
                if (grade != TimingGrade.Miss)
                {
                    Resolve(i, grade);
                    return;
                }
            }
        }

        private void ResolveArrivals(bool isBlocking, float seenAt)
        {
            int i = 0;
            while (i < _pending.Count && !IsOver)
            {
                Threat threat = _pending[i];
                float offset = seenAt - threat.ArrivalTime;
                TimingGrade grade = isBlocking && offset >= 0f
                    ? _judge.Judge(threat, PlayerAction.Block, _shieldRaisedAt)
                    : TimingGrade.Miss;

                if (grade != TimingGrade.Miss || _judge.WindowFor(threat.Kind).IsOver(offset))
                {
                    Resolve(i, grade);
                }
                else
                {
                    i++;
                }
            }
        }

        private void Resolve(int index, TimingGrade grade)
        {
            Threat threat = _pending[index];
            _pending.RemoveAt(index);

            if (grade == TimingGrade.Miss)
            {
                _combo.RegisterMiss();
                _health.Damage();
                ThreatResolved?.Invoke(threat, grade);
                HeartsChanged?.Invoke(_health.Current);
                return;
            }

            _combo.RegisterHit();
            _score.AddHit(grade, _combo.Multiplier);
            _beaten[(int)threat.Kind]++;
            ThreatResolved?.Invoke(threat, grade);
        }

        private void PublishScore()
        {
            if (_score.Total != _publishedScore)
            {
                _publishedScore = _score.Total;
                ScoreChanged?.Invoke(_publishedScore);
            }
        }

        private void End()
        {
            _pending.Clear();

            int score = _score.Total;
            float distance = _score.Distance;
            bool isNewRecord = score > _records.BestScore;

            if (isNewRecord || distance > _records.LongestRun)
            {
                _records.Save(Math.Max(score, _records.BestScore), Math.Max(distance, _records.LongestRun));
            }

            Ended?.Invoke(new RunResult(
                score,
                distance,
                _combo.Best,
                _beaten[(int)ThreatKind.Raider],
                _beaten[(int)ThreatKind.Mage],
                _beaten[(int)ThreatKind.Flyer],
                isNewRecord));
        }
    }
}
