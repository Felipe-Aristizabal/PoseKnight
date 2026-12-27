using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Heraldry
{
    /// <summary>Lets words ride on the waves of the cloth that they are written on.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class ClothText : MonoBehaviour
    {
        [SerializeField] private ClothGraphic _cloth;

        private TMP_Text _text;
        private TMP_MeshInfo[] _still;

        private void OnEnable()
        {
            _text = GetComponent<TMP_Text>();
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(Remember);
        }

        private void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(Remember);
        }

        private void LateUpdate()
        {
            Ride();
        }

        /// <summary>Moves every letter to where the cloth is now.</summary>
        public void Ride()
        {
            TMP_TextInfo info = _text.textInfo;
            if (_still == null || info.characterCount == 0)
            {
                return;
            }

            Vector3 place = _cloth.transform.InverseTransformPoint(_text.transform.position);
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo letter = info.characterInfo[i];
                if (!letter.isVisible)
                {
                    continue;
                }

                Vector3[] still = _still[letter.materialReferenceIndex].vertices;
                Vector3[] moved = info.meshInfo[letter.materialReferenceIndex].vertices;
                for (int corner = letter.vertexIndex; corner < letter.vertexIndex + 4; corner++)
                {
                    moved[corner] = still[corner] + (Vector3)_cloth.Sway(place + still[corner]);
                }
            }

            _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }

        private void Remember(Object changed)
        {
            if (changed == _text)
            {
                _still = _text.textInfo.CopyMeshInfoVertexData();
            }
        }
    }
}
