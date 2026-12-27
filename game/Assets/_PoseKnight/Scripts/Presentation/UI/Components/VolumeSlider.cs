using System;
using PoseKnight.Presentation.UI.Heraldry;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>From silent to loud in ten lozenges.</summary>
    [RequireComponent(typeof(Slider))]
    public sealed class VolumeSlider : MonoBehaviour, IAdjustable
    {
        private const float StepSize = 0.1f;

        [SerializeField] private LozengeBand _band;

        private Slider _slider;

        public event Action<float> Changed;

        private Slider Slider => _slider != null ? _slider : _slider = GetComponent<Slider>();

        public void Show(float volume)
        {
            Slider.SetValueWithoutNotify(volume);
            _band.Share = volume;
        }

        public void Step(int direction)
        {
            Slider.value = Mathf.Round((Slider.value + (direction * StepSize)) / StepSize) * StepSize;
        }

        private void Awake()
        {
            Slider.onValueChanged.AddListener(volume =>
            {
                _band.Share = volume;
                Changed?.Invoke(volume);
            });
        }
    }
}
