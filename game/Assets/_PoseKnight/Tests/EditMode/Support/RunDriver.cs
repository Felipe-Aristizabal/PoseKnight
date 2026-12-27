using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;

namespace PoseKnight.Tests.EditMode.Support
{
    /// <summary>Plays a run at exact moments and records what it reports.</summary>
    public sealed class RunDriver
    {
        private const float Step = 1f / 60f;

        public RunDriver(float delay = 0.2f, int seed = 1)
        {
            Delay = delay;
            var difficulty = new DifficultyCurve();
            var planner = new ThreatPlanner(new SeededRandomSource(seed).NextValue, difficulty);
            Session = new RunSession(planner, HitJudge.CreateDefault(), difficulty, Records, delay);
            Session.ThreatAppeared += Appeared.Add;
            Session.ThreatResolved += (threat, grade) => Grades.Add(grade);
            Session.Ended += result => Results.Add(result);
        }

        public float Delay { get; }

        public RunSession Session { get; }

        public FakeRecordStore Records { get; } = new FakeRecordStore();

        public List<Threat> Appeared { get; } = new List<Threat>();

        public List<TimingGrade> Grades { get; } = new List<TimingGrade>();

        public List<RunResult> Results { get; } = new List<RunResult>();

        public void AdvanceTo(float time, bool blocking = false)
        {
            while (!Session.IsOver && Session.ElapsedSeconds < time - 0.0001f)
            {
                float delta = Math.Min(Step, time - Session.ElapsedSeconds);
                Session.Tick(delta, new ActionReading(PlayerAction.Idle, blocking));
            }
        }

        public void Act(PlayerAction action)
        {
            Session.Tick(0f, new ActionReading(action, action == PlayerAction.Block));
        }

        public Threat ThreatNumber(int index)
        {
            while (Appeared.Count <= index)
            {
                AdvanceTo(Session.ElapsedSeconds + Step);
            }

            return Appeared[index];
        }

        /// <summary>Answers a threat with the right movement, timed as the body would make it.</summary>
        public void Beat(Threat threat)
        {
            if (threat.Kind == ThreatKind.Mage)
            {
                AdvanceTo(threat.ArrivalTime + Delay - 0.3f);
                AdvanceTo(threat.ArrivalTime + Delay + 0.03f, true);
                return;
            }

            AdvanceTo(threat.ArrivalTime + Delay - 0.05f);
            Act(CounterRules.CounterTo(threat.Kind));
        }
    }
}
