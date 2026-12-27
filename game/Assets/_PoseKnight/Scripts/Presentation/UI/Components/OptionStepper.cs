using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>Lets the player step through a list of any length with two arrows.</summary>
    public sealed class OptionStepper : MonoBehaviour, IAdjustable
    {
        [SerializeField] private Button _previous;
        [SerializeField] private Button _next;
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

        public void Step(int direction)
        {
            if (_options.Count > 1)
            {
                Show(_options, (_index + direction + _options.Count) % _options.Count);
                Chosen?.Invoke(_index);
            }
        }

        private void Awake()
        {
            _previous.onClick.AddListener(() => Step(-1));
            _next.onClick.AddListener(() => Step(1));
        }
    }
}
