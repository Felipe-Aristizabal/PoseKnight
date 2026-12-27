using PrimeTween;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.UI.Components
{
    /// <summary>A word on a scroll beside the knight: the speech bubble of the Middle Ages.</summary>
    public sealed class FloatingWord : MonoBehaviour
    {
        private const float UnrollSeconds = 0.16f;
        private const float ReadSeconds = 0.55f;
        private const float RollUpSeconds = 0.1f;

        private static readonly Vector3 Rolled = new Vector3(0.02f, 1f, 1f);

        [SerializeField] private RectTransform _scroll;
        [SerializeField] private TMP_Text _label;

        private Sequence _saying;

        public void Say(string word, Color color)
        {
            _saying.Stop();
            _label.text = word;
            _label.color = color;
            _scroll.localScale = Rolled;
            _scroll.gameObject.SetActive(true);
            _saying = Sequence.Create()
                .Chain(Tween.Scale(_scroll, Vector3.one, UnrollSeconds, Ease.OutBack))
                .ChainDelay(ReadSeconds)
                .Chain(Tween.Scale(_scroll, Rolled, RollUpSeconds, Ease.InQuad))
                .ChainCallback(_scroll, scroll => scroll.gameObject.SetActive(false));
        }

        public void Hush()
        {
            _saying.Stop();
            _scroll.gameObject.SetActive(false);
        }
    }
}
