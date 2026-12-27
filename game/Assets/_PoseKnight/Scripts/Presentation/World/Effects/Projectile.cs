using System;
using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.World.Effects
{
    /// <summary>An arrow or a bolt that flies to its target, even if the target moves.</summary>
    public sealed class Projectile
    {
        private readonly Transform _transform;
        private Vector3 _from;
        private Func<Vector3> _target;
        private Action _arrived;

        public Projectile(GameObject prefab, Transform root)
        {
            _transform = UnityEngine.Object.Instantiate(prefab, root).transform;
            _transform.gameObject.SetActive(false);
        }

        public bool IsFlying { get; private set; }

        public Vector3 Position => _transform.position;

        public void Fly(Vector3 from, Func<Vector3> target, float seconds, Action arrived)
        {
            Tween.StopAll(_transform);
            IsFlying = true;
            _from = from;
            _target = target;
            _arrived = arrived;
            _transform.position = from;
            _transform.gameObject.SetActive(true);
            Tween.Custom(_transform, 0f, 1f, seconds, (_, progress) => Move(progress), Ease.Linear)
                .OnComplete(Land);
        }

        public void Vanish()
        {
            Tween.StopAll(_transform);
            IsFlying = false;
            _transform.gameObject.SetActive(false);
        }

        private void Move(float progress)
        {
            Vector3 place = Vector3.Lerp(_from, _target(), progress);
            Vector3 way = place - _transform.position;
            if (way.sqrMagnitude > 1e-6f)
            {
                _transform.rotation = Quaternion.LookRotation(way);
            }

            _transform.position = place;
        }

        private void Land()
        {
            Vanish();
            _arrived?.Invoke();
        }
    }
}
