using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>
    /// Every button of the game. Pointing at one chooses it, exactly as the arrow keys do, so there is always one raised
    /// pennon and never two.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class GameButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
    {
        private static readonly Vector3 Tug = new Vector3(0.07f, -0.05f, 0f);

        [SerializeField] private Pennon _pennon;
        [SerializeField] private GameObject _bodyShortcut;

        public event Action Clicked;

        /// <summary>Shows the sign of the move that presses this button too.</summary>
        public void ShowBodyShortcut(bool isVisible)
        {
            if (_bodyShortcut != null)
            {
                _bodyShortcut.SetActive(isVisible);
            }
        }

        public void Press()
        {
            Tween.PunchScale(_pennon.transform, Tug, 0.25f, useUnscaledTime: true);
            Clicked?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            EventSystem.current.SetSelectedGameObject(gameObject, eventData);
        }

        public void OnSelect(BaseEventData eventData)
        {
            _pennon.Raise(true);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            _pennon.Raise(false);
        }

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Press);
        }

        private void OnDisable()
        {
            Tween.StopAll(_pennon.transform);
            _pennon.transform.localScale = Vector3.one;
            _pennon.Raise(false);
        }
    }
}
