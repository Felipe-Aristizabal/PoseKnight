using System;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Heraldry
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

        public Vector2 Point => _point;

        public float Angle => _angle;

        public float Size => _size;
    }
}
