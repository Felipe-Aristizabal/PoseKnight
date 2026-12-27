using System;
using PoseKnight.Presentation.UI.Heraldry;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PoseKnight.Presentation.UI.Screens
{
    /// <summary>What all pages share: their cloths unfurl, and only the open page takes clicks.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class ScreenView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [Tooltip("Empty while running, where the same keys fight.")]
        [SerializeField] private GameObject _firstSelected;
        [SerializeField] private LancePose _lance;

        private Unfurling[] _cloths = Array.Empty<Unfurling>();
        private Tween _leaving;

        public bool IsVisible { get; private set; }

        public LancePose Lance => _lance;

        /// <summary>Call once at the start, before anything is shown.</summary>
        public void Prepare()
        {
            _cloths = GetComponentsInChildren<Unfurling>(true);
            Listen(false);
            gameObject.SetActive(false);
        }

        public void Show()
        {
            if (IsVisible)
            {
                return;
            }

            IsVisible = true;
            _leaving.Stop();
            gameObject.SetActive(true);
            Listen(true);
            foreach (Unfurling cloth in _cloths)
            {
                if (cloth.gameObject.activeInHierarchy)
                {
                    cloth.Open();
                }
            }

            EventSystem.current.SetSelectedGameObject(_firstSelected);
        }

        public void Hide()
        {
            if (!IsVisible)
            {
                return;
            }

            IsVisible = false;
            Listen(false);
            foreach (Unfurling cloth in _cloths)
            {
                if (cloth.gameObject.activeInHierarchy)
                {
                    cloth.Close();
                }
            }

            _leaving = Tween.Delay(
                this, Unfurling.CloseSeconds, screen => screen.gameObject.SetActive(false), useUnscaledTime: true);
        }

        private void Listen(bool isListening)
        {
            _group.blocksRaycasts = isListening;
            _group.interactable = isListening;
        }
    }
}
