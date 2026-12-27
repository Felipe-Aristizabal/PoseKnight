using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;
using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>The player's knight. It answers every recognised movement at once, whether an enemy is near or not.</summary>
    public sealed class KnightView : MonoBehaviour
    {
        private const float RunClipSpeed = 9f;
        private const float BowSeconds = 0.55f;
        private const float TrailSeconds = 0.26f;
        private const float FlashSeconds = 0.35f;

        [SerializeField] private CharacterView _character;
        [SerializeField] private GameObject _sword;
        [SerializeField] private GameObject _carriedShield;
        [SerializeField] private GameObject _raisedShield;
        [SerializeField] private GameObject _bow;
        [SerializeField] private ArcherTurn _archerTurn;
        [SerializeField] private BladeTrail _swordTrail;

        private bool _isBlocking;
        private Tween _putBowAway;
        private Pose _from;
        private Pose _to;

        public CharacterView Character => _character;

        public void Stand()
        {
            Rest();
            _character.SetPace(1f);
            _character.Play(CharacterMove.Idle, 0.25f);
        }

        public void StartRunning()
        {
            Rest();
            _character.Play(CharacterMove.Run, 0.2f);
        }

        public void Run(float metresPerSecond)
        {
            _character.SetPace(metresPerSecond / RunClipSpeed);
        }

        /// <summary>Moves to a place in the world and turns the way it faces.</summary>
        public void GoTo(Pose place, float seconds)
        {
            Tween.StopAll(transform);
            if (seconds <= 0f)
            {
                transform.SetLocalPositionAndRotation(place.position, place.rotation);
                return;
            }

            _from = new Pose(transform.localPosition, transform.localRotation);
            _to = place;
            Tween.Custom(transform, 0f, 1f, seconds, (_, share) => Walk(share), Ease.OutCubic);
        }

        public void Follow(ActionReading reading)
        {
            if (reading.IsBlocking != _isBlocking)
            {
                _isBlocking = reading.IsBlocking;
                RaiseShield(_isBlocking);
            }

            switch (reading.Started)
            {
                case PlayerAction.Slash:
                    HoldBow(false);
                    _character.Play(CharacterMove.Slash, 0.05f);
                    _swordTrail.Follow(TrailSeconds);
                    break;
                case PlayerAction.Shoot:
                    HoldBow(true);
                    _character.Play(CharacterMove.Shoot, 0.05f);
                    break;
            }
        }

        public void GetHurt()
        {
            _character.Play(CharacterMove.Hurt);
            Tween.PunchLocalPosition(transform, Vector3.back * 0.35f, FlashSeconds);
        }

        public void Fall()
        {
            Rest();
            _character.Play(CharacterMove.Die, 0.15f);
        }

        public void Cheer()
        {
            Rest();
            _character.Play(CharacterMove.Victory, 0.25f);
        }

        private void Rest()
        {
            _isBlocking = false;
            HoldBow(false);
        }

        private void Walk(float share)
        {
            transform.SetLocalPositionAndRotation(
                Vector3.Lerp(_from.position, _to.position, share),
                Quaternion.Slerp(_from.rotation, _to.rotation, share));
        }

        private void RaiseShield(bool isRaised)
        {
            HoldBow(false);
            if (isRaised)
            {
                _character.Play(CharacterMove.Block);
                Tween.PunchScale(_raisedShield.transform, Vector3.one * 0.35f, 0.2f);
            }
            else
            {
                _character.RestArms();
            }
        }

        private void PutBowAway()
        {
            HoldBow(false);
            _character.RestArms();
        }

        private void HoldBow(bool isHeld)
        {
            _putBowAway.Stop();
            _archerTurn.Turn(isHeld);
            _bow.SetActive(isHeld);
            _sword.SetActive(!isHeld);
            _raisedShield.SetActive(!isHeld && _isBlocking);
            _carriedShield.SetActive(!isHeld && !_isBlocking);
            if (isHeld)
            {
                _putBowAway = Tween.Delay(this, BowSeconds, knight => knight.PutBowAway());
            }
        }
    }
}
