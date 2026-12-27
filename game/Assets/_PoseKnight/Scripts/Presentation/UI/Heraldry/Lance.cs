using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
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

        private LancePose _now;
        private LancePose _from;
        private LancePose _to;

        /// <summary>Takes the pose without a movement, for the first page.</summary>
        public void Hold(LancePose pose)
        {
            Tween.StopAll(this);
            Take(pose);
        }

        public void Swing(LancePose pose)
        {
            Tween.StopAll(this);
            _from = _now;
            _to = pose;
            Tween.Custom(
                this,
                0f,
                1f,
                Seconds,
                (lance, share) => lance.Take(LancePose.Between(lance._from, lance._to, share)),
                Ease.InOutCubic,
                useUnscaledTime: true);
        }

        private void Take(LancePose pose)
        {
            _now = pose;
            _tip.anchoredPosition = pose.Point;
            _tip.localRotation = Quaternion.Euler(0f, 0f, pose.Angle);
            _tip.localScale = Vector3.one * pose.Size;
        }
    }
}
