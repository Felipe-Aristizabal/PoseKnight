using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>Lets the player step through a list of options with two arrows.</summary>
    public sealed class OptionStepper : MonoBehaviour
    {
        [SerializeField] private GameButton _previous;
        [SerializeField] private GameButton _next;
        [SerializeField] private TMP_Text _label;

        private IReadOnlyList<string> _options = Array.Empty<string>();
        private int _index;

        /// <summary>Tells the number of the chosen option.</summary>
        public event Action<int> Chosen;

        public void Show(IReadOnlyList<string> options, int index)
        {
            _options = options;
            _index = Mathf.Clamp(index, 0, Mathf.Max(0, options.Count - 1));
            _label.text = options.Count > 0 ? options[_index] : string.Empty;
            _previous.gameObject.SetActive(options.Count > 1);
            _next.gameObject.SetActive(options.Count > 1);
        }

        private void Awake()
        {
            _previous.Clicked += () => Step(-1);
            _next.Clicked += () => Step(1);
        }

        private void Step(int direction)
        {
            if (_options.Count < 2)
            {
                return;
            }

            Show(_options, (_index + direction + _options.Count) % _options.Count);
            Chosen?.Invoke(_index);
        }
    }
}
