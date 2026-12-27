using PoseKnight.Application.Ports;
using PoseKnight.Domain.Actions;
using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.World
{
    /// <summary>The player's knight. It answers every recognised movement at once, whether an enemy is near or not.</summary>
    public sealed class KnightView : MonoBehaviour
    {
        private const float RunClipSpeed = 9f;
        private const float BowSeconds = 0.7f;
        private const float FlashSeconds = 0.35f;

        [SerializeField] private CharacterView _character;
        [SerializeField] private GameObject[] _swordAndShield;
        [SerializeField] private GameObject _bow;
        [SerializeField] private TrailRenderer _swordTrail;

        private bool _isBlocking;
        private Tween _putBowAway;
        private Tween _endTrail;

        public CharacterView Character => _character;

        public void Stand()
        {
            HoldBow(false);
            _isBlocking = false;
            _character.SetPace(1f);
            _character.Play(CharacterMove.Idle, 0.25f);
        }

        public void Run(float metresPerSecond)
        {
            _character.SetPace(metresPerSecond / RunClipSpeed);
        }

        public void StartRunning()
        {
            HoldBow(false);
            _character.Play(CharacterMove.Run, 0.2f);
        }

        public void Follow(ActionReading reading)
        {
            switch (reading.Started)
            {
                case PlayerAction.Slash:
                    HoldBow(false);
                    _character.Play(CharacterMove.Slash);
                    ShowTrail();
                    break;
                case PlayerAction.Shoot:
                    HoldBow(true);
                    _character.Play(CharacterMove.Shoot);
                    break;
            }

            if (reading.IsBlocking != _isBlocking)
            {
                _isBlocking = reading.IsBlocking;
                if (_isBlocking)
                {
                    HoldBow(false);
                    _character.Play(CharacterMove.Block);
                }
                else
                {
                    _character.RestArms();
                }
            }
        }

        public void GetHurt()
        {
            _character.Play(CharacterMove.Hurt);
            Tween.PunchLocalPosition(transform, Vector3.back * 0.35f, FlashSeconds);
        }

        public void Fall()
        {
            HoldBow(false);
            _character.Play(CharacterMove.Die, 0.15f);
        }

        private void ShowTrail()
        {
            if (_swordTrail == null)
            {
                return;
            }

            _endTrail.Stop();
            _swordTrail.Clear();
            _swordTrail.emitting = true;
            _endTrail = Tween.Delay(_swordTrail, FlashSeconds, trail => trail.emitting = false);
        }

        private void HoldBow(bool isHeld)
        {
            _putBowAway.Stop();
            foreach (GameObject item in _swordAndShield)
            {
                item.SetActive(!isHeld);
            }

            if (_bow != null)
            {
                _bow.SetActive(isHeld);
            }

            if (isHeld)
            {
                _putBowAway = Tween.Delay(this, BowSeconds, knight => knight.HoldBow(false));
            }
        }
    }
}
