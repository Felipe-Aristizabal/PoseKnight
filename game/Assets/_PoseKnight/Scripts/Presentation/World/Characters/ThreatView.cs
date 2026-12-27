using PoseKnight.Domain.Combat;
using UnityEngine;

namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>
    /// One enemy on its way to the knight. Its place follows from the seconds that are left, so what the player
    /// sees and what the rules judge can never disagree.
    /// </summary>
    public sealed class ThreatView
    {
        private const float StrikeDistance = 2.5f;
        private const float RaiderSpeed = 4f;
        private const float MageDistance = 9f;
        private const float FlyerHeight = 2.6f;
        private const float FlyerDistance = 3f;
        private const float FlyerSpeed = 5f;
        private const float SwoopSeconds = 2f;
        private const float SwoopSteepness = 3f;
        private const float RoadHalfWidth = 2.2f;
        private const float StrikeLead = 0.25f;
        private const float CastLead = 0.3f;
        private const float Gravity = 22f;

        /// <summary>Seconds that a bolt needs from the mage to the shield.</summary>
        public const float BoltSeconds = 0.9f;

        private readonly CharacterView _character;
        private readonly Transform _transform;
        private bool _hasLiftedArm;
        private bool _hasAttacked;
        private Vector3 _flight;
        private Vector3 _drift;
        private float _spin;

        public ThreatView(Threat threat, CharacterView character)
        {
            Threat = threat;
            _character = character;
            _transform = character.transform;
            _transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            character.SetPace(1f);
            character.Play(threat.Kind == ThreatKind.Mage ? CharacterMove.Idle : CharacterMove.Run, 0f);
        }

        public Threat Threat { get; }

        public CharacterView Character => _character;

        public bool IsBeaten { get; private set; }

        /// <summary>Seconds since the enemy was beaten or got through.</summary>
        public float Age { get; private set; }

        /// <summary>Until the enemy reaches the knight. The player should act at zero.</summary>
        public float SecondsLeft { get; private set; }

        /// <summary>True exactly once, when the enemy starts to attack.</summary>
        public bool Approach(float secondsLeft, float worldSpeed)
        {
            SecondsLeft = secondsLeft;
            _transform.localPosition = PlaceAt(secondsLeft, worldSpeed);
            float lead = Threat.Kind == ThreatKind.Mage ? BoltSeconds : 0f;
            float armLead = Threat.Kind == ThreatKind.Mage ? CastLead : StrikeLead;
            if (!_hasLiftedArm && secondsLeft <= lead + armLead)
            {
                _hasLiftedArm = true;
                _character.Play(CharacterMove.Slash);
            }

            if (_hasAttacked || secondsLeft > lead)
            {
                return false;
            }

            _hasAttacked = true;
            return true;
        }

        public void Resolve(bool isBeaten)
        {
            IsBeaten = isBeaten;
            float side = Threat.LaneOffset < 0f ? -1f : 1f;
            if (!isBeaten)
            {
                // Whoever gets through passes beside or above the knight and never fills the picture.
                _drift = Threat.Kind == ThreatKind.Flyer ? new Vector3(side, 7f, 0f) : new Vector3(side * 7f, 0f, 0f);
                return;
            }

            _character.Play(CharacterMove.Die, 0.05f);
            switch (Threat.Kind)
            {
                case ThreatKind.Raider:
                    _flight = new Vector3(side * 5f, 7.5f, 13f);
                    _spin = side * -280f;
                    break;
                case ThreatKind.Flyer:
                    _flight = new Vector3(side * 2f, 3f, 10f);
                    _spin = side * -160f;
                    break;
            }
        }

        /// <summary>After the fight the enemy stays behind with the rest of the world.</summary>
        public void LeaveBehind(float metres, float deltaSeconds)
        {
            Age += deltaSeconds;
            Vector3 place = _transform.localPosition + (Vector3.back * metres) + (_drift * deltaSeconds);
            if (_flight != Vector3.zero)
            {
                place += _flight * deltaSeconds;
                _flight += Vector3.down * (Gravity * deltaSeconds);
                _transform.Rotate(Vector3.forward, _spin * deltaSeconds, Space.Self);
                if (place.y <= 0f)
                {
                    place.y = 0f;
                    _flight = Vector3.zero;
                }
            }

            _transform.localPosition = place;
        }

        private Vector3 PlaceAt(float secondsLeft, float worldSpeed)
        {
            float ahead = Mathf.Max(0f, secondsLeft);
            float late = Mathf.Min(0f, secondsLeft);
            switch (Threat.Kind)
            {
                case ThreatKind.Mage:
                    float side = Threat.LaneOffset < 0f ? -1f : 1f;
                    return new Vector3(side * RoadHalfWidth * 0.8f, 0f, MageDistance + (secondsLeft * worldSpeed));
                case ThreatKind.Flyer:
                    // It comes down from the sky and then keeps a distance at which an archer can aim, however fast the run.
                    float sway = Mathf.Sin((Threat.Id * 1.7f) + (secondsLeft * 2f));
                    float swoop = Mathf.Max(0f, ahead - SwoopSeconds);
                    return new Vector3(
                        (Threat.LaneOffset * RoadHalfWidth * Mathf.Clamp01(ahead)) + (sway * 0.3f),
                        FlyerHeight + (sway * 0.2f) + (late * 2f) + (swoop * swoop * SwoopSteepness),
                        FlyerDistance + (ahead * FlyerSpeed) + (late * 4f));
                default:
                    // Enemies start in their own lane and meet the knight in the middle.
                    float lane = Threat.LaneOffset * RoadHalfWidth * Mathf.Clamp01((ahead - 0.3f) / 1.5f);
                    return new Vector3(lane, 0f, StrikeDistance + (ahead * (worldSpeed + RaiderSpeed)));
            }
        }
    }
}
