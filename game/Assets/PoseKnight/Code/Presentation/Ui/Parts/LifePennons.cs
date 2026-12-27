using PoseKnight.Presentation.Ui.Heraldry;
using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>The lives of the knight hang from the lance as pennons. A lost one is torn off, and only a rag stays.</summary>
    public sealed class LifePennons : MonoBehaviour
    {
        private const float FallSeconds = 0.7f;

        private static readonly Vector2 Fall = new Vector2(-150f, -420f);
        private static readonly Vector3 Spin = new Vector3(0f, 0f, -70f);

        [SerializeField] private ClothGraphic[] _pennons;
        [SerializeField] private ClothGraphic[] _rags;
        [SerializeField] private ParticleSystem _threads;

        private Vector2[] _places;
        private int _shown;

        public void Show(int lives)
        {
            for (int i = 0; i < _pennons.Length; i++)
            {
                bool isLost = i >= lives;
                if (!isLost)
                {
                    Hoist(i);
                }
                else if (i < _shown)
                {
                    TearOff(i);
                }

                _rags[i].gameObject.SetActive(isLost);
            }

            _shown = lives;
        }

        private void Awake()
        {
            _places = System.Array.ConvertAll(_pennons, pennon => pennon.rectTransform.anchoredPosition);
        }

        private void Hoist(int index)
        {
            RectTransform pennon = _pennons[index].rectTransform;
            Tween.StopAll(pennon);
            pennon.anchoredPosition = _places[index];
            pennon.localRotation = Quaternion.identity;
            pennon.gameObject.SetActive(true);
        }

        private void TearOff(int index)
        {
            RectTransform pennon = _pennons[index].rectTransform;
            Tween.StopAll(pennon);
            Tween.LocalRotation(pennon, Spin, FallSeconds, Ease.InQuad);
            Tween.UIAnchoredPositionX(pennon, _places[index].x + Fall.x, FallSeconds, Ease.OutQuad);
            Tween.UIAnchoredPositionY(pennon, _places[index].y + Fall.y, FallSeconds, Ease.InQuad)
                .OnComplete(pennon, torn => torn.gameObject.SetActive(false));
            if (_threads != null)
            {
                _threads.transform.position = _rags[index].transform.position;
                _threads.Play();
            }
        }
    }
}
