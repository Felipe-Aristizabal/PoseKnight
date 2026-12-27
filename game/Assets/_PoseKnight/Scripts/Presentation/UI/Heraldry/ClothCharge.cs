using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>Lets a sign ride on the waves of the cloth that it is sewn on.</summary>
    public sealed class ClothCharge : MonoBehaviour
    {
        [SerializeField] private ClothGraphic _cloth;

        private RectTransform _transform;
        private Vector2 _rest;

        private void Awake()
        {
            _transform = (RectTransform)transform;
            _rest = _transform.anchoredPosition;
        }

        private void LateUpdate()
        {
            Vector3 place = _cloth.transform.InverseTransformPoint(_transform.position);
            _transform.anchoredPosition = _rest + _cloth.Sway(place);
            _transform.localRotation = Quaternion.Euler(0f, 0f, _cloth.Tilt(place));
        }
    }
}
