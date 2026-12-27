using System;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>A slider from silent to loud.</summary>
    [RequireComponent(typeof(Slider))]
    public sealed class VolumeSlider : MonoBehaviour
    {
        private Slider _slider;

        public event Action<float> Changed;

        private Slider Slider => _slider != null ? _slider : _slider = GetComponent<Slider>();

        public void Show(float volume)
        {
            Slider.SetValueWithoutNotify(volume);
        }

        private void Awake()
        {
            Slider.onValueChanged.AddListener(volume => Changed?.Invoke(volume));
        }
    }
}
