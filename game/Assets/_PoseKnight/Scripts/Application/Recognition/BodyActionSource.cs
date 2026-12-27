using System;
using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;

namespace PoseKnight.Application.Recognition
{
    /// <summary>Lets the player's body control the knight: camera pictures go in, game actions come out.</summary>
    public sealed class BodyActionSource : IActionSource
    {
        public const int ActionCount = 4;

        private const double SecondsPerSample = 1.0 / MotionWindow.SamplesPerSecond;
        private const double LostAfterSeconds = 0.5;

        private readonly MotionWindow _movement = new MotionWindow();
        private readonly float[] _window = new float[MotionWindow.Length];
        private readonly float[] _probabilities = new float[ActionCount];
        private readonly JointPoint[] _body = new JointPoint[MotionWindow.JointCount];

        private IRecogniser _recogniser;
        private ActionTrigger _trigger;
        private PlayerAction _started;
        private double _lastSeen;
        private double _nextSample;

        public BodyActionSource(IRecogniser recogniser)
        {
            Use(recogniser);
        }

        public bool SeesPlayer { get; private set; }

        /// <summary>The body in the newest picture that showed a player.</summary>
        public ReadOnlySpan<JointPoint> Body => _body;

        /// <summary>How many pictures showed a player so far.</summary>
        public int BodiesSeen { get; private set; }

        /// <summary>How likely each action is right now, in the order of the enum.</summary>
        public ReadOnlySpan<float> Probabilities => _probabilities;

        /// <summary>Changes who judges the movements, for example from the trained network to the rules.</summary>
        public void Use(IRecogniser recogniser)
        {
            if (recogniser == null)
            {
                throw new ArgumentNullException(nameof(recogniser));
            }

            if (recogniser != _recogniser)
            {
                _recogniser = recogniser;
                _trigger = new ActionTrigger(recogniser.Trigger);
                Forget();
            }
        }

        /// <summary>Call this for every camera picture that shows a player.</summary>
        public void See(double time, ReadOnlySpan<JointPoint> joints)
        {
            if (!SeesPlayer || time - _lastSeen > LostAfterSeconds)
            {
                Forget();
                _nextSample = time;
            }

            SeesPlayer = true;
            _lastSeen = time;
            _movement.Add(time, joints);
            joints.CopyTo(_body);
            BodiesSeen++;

            // The recognisers learned from 30 samples per second, whatever this camera delivers.
            for (; _nextSample <= time; _nextSample += SecondsPerSample)
            {
                _movement.Write(_nextSample, _window);
                _recogniser.Recognise(_window, _probabilities);
                PlayerAction started = _trigger.Update(_nextSample, _probabilities);
                _started = started != PlayerAction.Idle ? started : _started;
            }
        }

        /// <summary>Call this for a camera picture without a player.</summary>
        public void SeeNobody(double time)
        {
            if (SeesPlayer && time - _lastSeen > LostAfterSeconds)
            {
                Forget();
            }
        }

        public ActionReading Read()
        {
            PlayerAction started = _started;
            _started = PlayerAction.Idle;
            return new ActionReading(started, _trigger.IsBlocking);
        }

        private void Forget()
        {
            SeesPlayer = false;
            _started = PlayerAction.Idle;
            _movement.Clear();
            _trigger.Reset();
            Array.Clear(_probabilities, 0, ActionCount);
        }
    }
}
