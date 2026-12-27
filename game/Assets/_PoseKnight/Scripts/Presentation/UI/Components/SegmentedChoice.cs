using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>A few pennons side by side, the chosen one is red. For lists of open length use a stepper.</summary>
    public sealed class SegmentedChoice : MonoBehaviour, IAdjustable
    {
        [SerializeField] private Button _optionPrefab;

        private readonly List<Button> _options = new List<Button>();
        private int _count;
        private int _chosen;

        /// <summary>Tells the number of the chosen option.</summary>
        public event Action<int> Chosen;

        public void Show(IReadOnlyList<string> options, int chosen)
        {
            _count = options.Count;
            _chosen = chosen;
            while (_options.Count < _count)
            {
                AddOption(_options.Count);
            }

            for (int i = 0; i < _options.Count; i++)
            {
                _options[i].gameObject.SetActive(i < _count);
                if (i < _count)
                {
                    _options[i].GetComponentInChildren<TMP_Text>(true).text = options[i];
                    _options[i].GetComponent<Pennon>().Raise(i == chosen);
                }
            }
        }

        public void Step(int direction)
        {
            int next = Mathf.Clamp(_chosen + direction, 0, _count - 1);
            if (next != _chosen)
            {
                Chosen?.Invoke(next);
            }
        }

        private void AddOption(int index)
        {
            Button option = Instantiate(_optionPrefab, transform);
            option.onClick.AddListener(() => Chosen?.Invoke(index));
            _options.Add(option);
        }
    }
}
