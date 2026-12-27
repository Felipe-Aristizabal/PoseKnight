using System;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>How the lance is held while a page is open.</summary>
    [Serializable]
    public struct LancePose
    {
        [Tooltip("Where the point is, from the top left corner of the page.")]
        [SerializeField] private Vector2 _point;
        [Tooltip("0 points up, -90 points to the right.")]
        [SerializeField] private float _angle;
        [SerializeField] private float _size;

        public LancePose(Vector2 point, float angle, float size)
        {
            _point = point;
            _angle = angle;
            _size = size;
        }

        public Vector2 Point => _point;

        public float Angle => _angle;

        public float Size => _size;

        /// <param name="share">0 is the first pose, 1 the second.</param>
        public static LancePose Between(LancePose first, LancePose second, float share)
        {
            return new LancePose(
                Vector2.LerpUnclamped(first._point, second._point, share),
                Mathf.LerpUnclamped(first._angle, second._angle, share),
                Mathf.LerpUnclamped(first._size, second._size, share));
        }
    }
}
