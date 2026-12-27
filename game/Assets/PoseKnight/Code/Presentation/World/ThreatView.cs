using PoseKnight.Domain.Combat;
using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.World
{
    /// <summary>
    /// One enemy on its way to the knight. Its place follows from the seconds that are left, so what the player
    /// sees and what the rules judge can never disagree.
    /// </summary>
    public sealed class ThreatView
    {
        private const float StrikeDistance = 1.7f;
        private const float RaiderSpeed = 4f;
        private const float MageDistance = 9f;
        private const float FlyerHeight = 2.6f;
        private const float FlyerDistance = 3f;
        private const float FlyerSpeed = 2f;
        private const float RoadHalfWidth = 2.2f;
        private const float StrikeLead = 0.25f;

        /// <summary>Seconds that a bolt needs from the mage to the shield.</summary>
        public const float BoltSeconds = 0.9f;

        private readonly CharacterView _character;
        private readonly Transform _transform;
        private bool _hasAttacked;

        public ThreatView(Threat threat, CharacterView character)
        {
            Threat = threat;
            _character = character;
            _transform = character.transform;
            _transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            _transform.localScale = Vector3.one;
            character.SetPace(1f);
            character.Play(threat.Kind == ThreatKind.Mage ? CharacterMove.Idle : CharacterMove.Run, 0f);
        }

        public Threat Threat { get; }

        public CharacterView Character => _character;

        public bool IsBeaten { get; private set; }

        /// <summary>Seconds since the enemy was beaten or got through.</summary>
        public float Age { get; private set; }

        public bool IsResolved { get; private set; }

        /// <summary>True exactly once, when the enemy starts to attack.</summary>
        public bool Approach(float secondsLeft, float worldSpeed)
        {
            _transform.localPosition = PlaceAt(secondsLeft, worldSpeed);
            float lead = Threat.Kind == ThreatKind.Mage ? BoltSeconds : StrikeLead;
            if (_hasAttacked || secondsLeft > lead)
            {
                return false;
            }

            _hasAttacked = true;
            _character.Play(CharacterMove.Slash);
            return true;
        }

        public void Resolve(bool isBeaten)
        {
            IsResolved = true;
            IsBeaten = isBeaten;
            if (!isBeaten)
            {
                return;
            }

            _character.Play(CharacterMove.Die, 0.05f);
            if (Threat.Kind != ThreatKind.Mage)
            {
                Tween.PunchScale(_transform, new Vector3(0.25f, -0.25f, 0.25f), 0.25f);
            }
        }

        /// <summary>After the fight the enemy stays behind with the rest of the world.</summary>
        public void LeaveBehind(float metres, float deltaSeconds)
        {
            Age += deltaSeconds;
            Vector3 place = _transform.localPosition + (Vector3.back * metres);
            if (Threat.Kind == ThreatKind.Flyer && IsBeaten)
            {
                place.y = Mathf.Max(0f, place.y - (6f * Age * deltaSeconds * 2f));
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
                    float sway = Mathf.Sin((Threat.Id * 1.7f) + (secondsLeft * 2f));
                    return new Vector3(
                        (Threat.LaneOffset * RoadHalfWidth * Mathf.Clamp01(ahead)) + (sway * 0.3f),
                        FlyerHeight + (sway * 0.2f) + (late * 2f),
                        FlyerDistance + (ahead * (worldSpeed + FlyerSpeed)) + (late * 4f));
                default:
                    // Enemies start in their own lane and meet the knight in the middle.
                    float lane = Threat.LaneOffset * RoadHalfWidth * Mathf.Clamp01((ahead - 0.3f) / 1.5f);
                    return new Vector3(lane, 0f, StrikeDistance + (ahead * (worldSpeed + RaiderSpeed)));
            }
        }
    }
}
