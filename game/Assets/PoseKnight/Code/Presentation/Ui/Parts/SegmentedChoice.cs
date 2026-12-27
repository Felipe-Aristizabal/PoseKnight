using System;
using System.Collections.Generic;
using PoseKnight.Presentation.Ui.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>A few options side by side, one of them chosen. For lists of open length use a stepper.</summary>
    public sealed class SegmentedChoice : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private Button _optionPrefab;

        private readonly List<Button> _buttons = new List<Button>();

        /// <summary>Tells the number of the chosen option.</summary>
        public event Action<int> Chosen;

        public void Show(IReadOnlyList<string> options, int chosen)
        {
            while (_buttons.Count < options.Count)
            {
                AddButton(_buttons.Count);
            }

            for (int i = 0; i < _buttons.Count; i++)
            {
                _buttons[i].gameObject.SetActive(i < options.Count);
                if (i < options.Count)
                {
                    TMP_Text label = _buttons[i].GetComponentInChildren<TMP_Text>(true);
                    label.text = options[i];
                    label.color = _theme.ColorOf(i == chosen ? ThemeColor.Light : ThemeColor.Ink);
                    Color face = _theme.ColorOf(ThemeColor.Ink);
                    face.a = i == chosen ? 1f : 0f;
                    _buttons[i].image.color = face;
                }
            }
        }

        private void AddButton(int index)
        {
            Button button = Instantiate(_optionPrefab, transform);
            button.onClick.AddListener(() => Chosen?.Invoke(index));
            _buttons.Add(button);
        }
    }
}
