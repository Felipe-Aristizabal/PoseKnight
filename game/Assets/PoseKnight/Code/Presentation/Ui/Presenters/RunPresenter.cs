using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;
using PoseKnight.Presentation.Ui.Panels;
using PoseKnight.Presentation.Ui.Parts;
using PoseKnight.Presentation.Ui.Screens;
using PoseKnight.Presentation.Ui.Theme;
using PoseKnight.Presentation.World;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Turns the events of a run into hearts, numbers, praise and signs above the enemies.</summary>
    public sealed class RunPresenter
    {
        private const float SignSeconds = 2.6f;
        private const float FadeSeconds = 0.4f;
        private const float SignHeight = 0.55f;
        private const int SignCount = 3;

        private readonly RunScreen _screen;
        private readonly CameraPanel _panel;
        private readonly RunWorld _world;
        private readonly Camera _camera;
        private readonly HitJudge _judge;
        private readonly ITranslator _texts;
        private readonly UiTheme _theme;
        private readonly ThreatMarker[] _signs = new ThreatMarker[SignCount];
        private readonly int[] _signOwners = new int[SignCount];

        private RunSession _session;
        private int _shownMetres;
        private PlayerAction _hinted;

        public RunPresenter(
            RunScreen screen,
            CameraPanel panel,
            RunWorld world,
            Camera camera,
            HitJudge judge,
            ITranslator texts,
            UiTheme theme)
        {
            _screen = screen;
            _panel = panel;
            _world = world;
            _camera = camera;
            _judge = judge;
            _texts = texts;
            _theme = theme;
            for (int i = 0; i < SignCount; i++)
            {
                _signs[i] = screen.CreateMarker();
                _signs[i].gameObject.SetActive(false);
            }
        }

        public void Follow(RunSession session)
        {
            _session = session;
            session.HeartsChanged += _screen.ShowHearts;
            session.ScoreChanged += score => _screen.ShowScore(_texts.Text("run.number", score));
            session.ThreatResolved += Praise;
            session.Ended += _ => Clear();

            _screen.ShowHearts(session.Hearts);
            _screen.ShowScore(_texts.Text("run.number", 0));
            _screen.ShowDistance(_texts.Text("run.distance", 0));
            _screen.ShowMultiplier(string.Empty);
            _shownMetres = 0;
            Clear();
        }

        public void Tick()
        {
            if (_session == null || _session.IsOver)
            {
                return;
            }

            int metres = (int)_session.Distance;
            if (metres != _shownMetres)
            {
                _shownMetres = metres;
                _screen.ShowDistance(_texts.Text("run.distance", metres));
            }

            PlaceSigns(_world.Threats);
        }

        public void Clear()
        {
            for (int i = 0; i < SignCount; i++)
            {
                _signs[i].gameObject.SetActive(false);
                _signOwners[i] = -1;
            }

            Hint(PlayerAction.Idle);
        }

        private void PlaceSigns(IReadOnlyList<ThreatView> threats)
        {
            PlayerAction wanted = PlayerAction.Idle;
            for (int i = 0; i < SignCount; i++)
            {
                if (i >= threats.Count)
                {
                    _signs[i].gameObject.SetActive(false);
                    _signOwners[i] = -1;
                    continue;
                }

                ThreatView threat = threats[i];
                float left = threat.Threat.ArrivalTime - _session.ElapsedSeconds;
                if (left > SignSeconds)
                {
                    _signs[i].gameObject.SetActive(false);
                    continue;
                }

                PlayerAction counter = CounterRules.CounterTo(threat.Threat.Kind);
                if (_signOwners[i] != threat.Threat.Id)
                {
                    _signOwners[i] = threat.Threat.Id;
                    _signs[i].Dress(counter);
                }

                bool isReady = -left >= ReadyFrom(threat.Threat.Kind);
                Vector3 above = threat.Character.Head + (Vector3.up * SignHeight);
                Vector2 screenPoint = _camera.WorldToScreenPoint(above);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _screen.MarkerArea, screenPoint, null, out Vector2 position);
                _signs[i].gameObject.SetActive(true);
                _signs[i].Show(
                    position,
                    1f - Mathf.Clamp01(left / SignSeconds),
                    isReady,
                    Mathf.Clamp01((SignSeconds - left) / FadeSeconds));
                wanted = i == 0 && isReady ? counter : wanted;
            }

            Hint(wanted);
        }

        // The shield may be raised at any time, but a sign that is always ready would say nothing.
        private float ReadyFrom(ThreatKind kind)
        {
            TimingWindow window = _judge.WindowFor(kind);
            return float.IsInfinity(window.Earliest) ? 2f * window.PerfectEarliest : window.Earliest;
        }

        private void Hint(PlayerAction action)
        {
            if (action == _hinted)
            {
                return;
            }

            _hinted = action;
            string hint = action == PlayerAction.Idle
                ? string.Empty
                : _texts.Text($"hint.{action.ToString().ToLowerInvariant()}");
            _panel.ShowHint(hint, _theme.ColorOf(action));
        }

        private void Praise(Threat threat, TimingGrade grade)
        {
            int multiplier = _session.Multiplier;
            _screen.ShowMultiplier(multiplier > 1 ? _texts.Text("run.multiplier", multiplier) : string.Empty);
            switch (grade)
            {
                case TimingGrade.Perfect:
                    _screen.Say(_texts.Text("run.perfect"), _theme.ColorOf(ThemeColor.Gold));
                    break;
                case TimingGrade.Good:
                    _screen.Say(_texts.Text("run.good"), _theme.ColorOf(ThemeColor.Light));
                    break;
            }
        }
    }
}
