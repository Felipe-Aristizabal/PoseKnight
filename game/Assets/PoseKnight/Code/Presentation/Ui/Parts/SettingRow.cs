using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>
    /// One line of the settings. Up and down move between the lines, left and right change the value. A lozenge in the
    /// margin marks the line, as readers used to mark their books.
    /// </summary>
    public sealed class SettingRow : Selectable
    {
        [SerializeField] private GameObject _mark;

        private IAdjustable _value;

        public override void OnMove(AxisEventData eventData)
        {
            switch (eventData.moveDir)
            {
                case MoveDirection.Left:
                    _value.Step(-1);
                    break;
                case MoveDirection.Right:
                    _value.Step(1);
                    break;
                default:
                    base.OnMove(eventData);
                    break;
            }
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            Select();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            _mark.SetActive(true);
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            _mark.SetActive(false);
        }

        protected override void Awake()
        {
            base.Awake();
            _value = GetComponentInChildren<IAdjustable>(true);
            _mark.SetActive(false);
        }
    }
}
