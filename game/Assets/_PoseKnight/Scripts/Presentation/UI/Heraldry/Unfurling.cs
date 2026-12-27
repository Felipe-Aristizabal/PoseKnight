using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Heraldry
{
    /// <summary>
    /// Lets a cloth drop from its rail or fly out from its pole when a page opens. Nothing in this game fades in, because
    /// nothing in a painted book does.
    /// </summary>
    public sealed class Unfurling : MonoBehaviour
    {
        private const float OpenSeconds = 0.32f;
        private const float Folded = 0.01f;

        /// <summary>How long a page takes to put its cloths away.</summary>
        public const float CloseSeconds = 0.12f;

        [SerializeField] private ClothFastening _fastening = ClothFastening.Pole;
        [SerializeField] private float _delay;

        private Vector3 Rolled =>
            _fastening == ClothFastening.Pole ? new Vector3(Folded, 1f, 1f) : new Vector3(1f, Folded, 1f);

        public void Open()
        {
            Tween.StopAll(transform);
            transform.localScale = Rolled;
            Tween.Scale(transform, Vector3.one, OpenSeconds, Ease.OutBack, startDelay: _delay, useUnscaledTime: true);
        }

        public void Close()
        {
            Tween.StopAll(transform);
            if (transform.localScale != Rolled)
            {
                Tween.Scale(transform, Rolled, CloseSeconds, Ease.InQuad, useUnscaledTime: true);
            }
        }
    }
}
