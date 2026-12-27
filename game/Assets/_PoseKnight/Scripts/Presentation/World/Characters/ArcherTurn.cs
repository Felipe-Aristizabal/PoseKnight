using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>
    /// Archers stand sideways. This turns the upper body after the animator has posed it, so the legs can go on running
    /// and the eyes stay on the target.
    /// </summary>
    public sealed class ArcherTurn : MonoBehaviour
    {
        private const float TurnSeconds = 0.08f;

        [SerializeField] private Transform _spine;
        [SerializeField] private Transform _neck;
        [SerializeField] private float _degrees = 75f;

        private float _share;
        private float _target;

        public void Turn(bool isSideways)
        {
            float target = isSideways ? 1f : 0f;
            if (Mathf.Approximately(_target, target))
            {
                return;
            }

            _target = target;
            Tween.StopAll(this);
            if (!Mathf.Approximately(_share, target))
            {
                Tween.Custom(this, _share, target, TurnSeconds, (turn, share) => turn._share = share);
            }
        }

        private void LateUpdate()
        {
            if (_share > 0f)
            {
                _spine.Rotate(Vector3.up, _degrees * _share, Space.World);
                _neck.Rotate(Vector3.up, -_degrees * _share, Space.World);
            }
        }
    }
}
