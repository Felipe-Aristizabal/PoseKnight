using PoseKnight.Domain.Combat;
using PoseKnight.Presentation.World;
using PoseKnight.Presentation.World.Characters;
using UnityEngine.InputSystem;

namespace PoseKnight.Tests.PlayMode.Support
{
    /// <summary>Answers every enemy with the right key at the right moment, as a very good player would.</summary>
    public sealed class KeyboardFighter
    {
        private readonly VirtualKeyboard _keyboard;
        private readonly RunWorld _world;
        private int _answered = -1;
        private Key _held = Key.None;

        public KeyboardFighter(VirtualKeyboard keyboard, RunWorld world)
        {
            _keyboard = keyboard;
            _world = world;
        }

        /// <summary>How many enemies got an answer.</summary>
        public int Answers { get; private set; }

        /// <summary>Call once per frame.</summary>
        public void Fight()
        {
            ThreatView next = _world.Threats.Count > 0 ? _world.Threats[0] : null;
            bool isAnswered = next != null && next.Threat.Id == _answered;
            if (_held != Key.None && !isAnswered)
            {
                Rest();
                return;
            }

            if (next == null || isAnswered || next.SecondsLeft > SecondsBefore(next.Threat.Kind))
            {
                return;
            }

            _answered = next.Threat.Id;
            _held = KeyAgainst(next.Threat.Kind);
            _keyboard.Press(_held);
            Answers++;
        }

        public void Rest()
        {
            if (_held != Key.None)
            {
                _keyboard.Release(_held);
                _held = Key.None;
            }
        }

        private static Key KeyAgainst(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Raider:
                    return Key.J;
                case ThreatKind.Mage:
                    return Key.K;
                default:
                    return Key.L;
            }
        }

        // The sword strikes at the last moment, the shield waits for the bolt, and the arrow needs time to fly.
        private static float SecondsBefore(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Raider:
                    return 0.1f;
                case ThreatKind.Mage:
                    return 0.5f;
                default:
                    return 1.1f;
            }
        }
    }
}
