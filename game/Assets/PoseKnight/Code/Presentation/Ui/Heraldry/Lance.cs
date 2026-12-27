using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>
    /// The lance that carries all flags of the interface. It stands upright while the player chooses and is lowered for the
    /// charge, so one movement tells that the run begins.
    /// </summary>
    public sealed class Lance : MonoBehaviour
    {
        private const float Seconds = 0.34f;

        [Tooltip("Its pivot is the point of the lance, the shaft is a child.")]
        [SerializeField] private RectTransform _tip;

        /// <summary>Takes the pose without a movement, for the first page.</summary>
        public void Hold(LancePose pose)
        {
            Tween.StopAll(_tip);
            _tip.anchoredPosition = pose.Point;
            _tip.localRotation = Turned(pose);
            _tip.localScale = Vector3.one * pose.Size;
        }

        public void Swing(LancePose pose)
        {
            Tween.StopAll(_tip);
            if (_tip.anchoredPosition == pose.Point)
            {
                return;
            }

            Tween.UIAnchoredPosition(_tip, pose.Point, Seconds, Ease.InOutCubic, useUnscaledTime: true);
            Tween.LocalRotation(_tip, Turned(pose), Seconds, Ease.InOutCubic, useUnscaledTime: true);
            Tween.Scale(_tip, pose.Size, Seconds, Ease.InOutCubic, useUnscaledTime: true);
        }

        private static Quaternion Turned(LancePose pose)
        {
            return Quaternion.Euler(0f, 0f, pose.Angle);
        }
    }
}
