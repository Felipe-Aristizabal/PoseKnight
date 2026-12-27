using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>One line of the credits: what it is, who made it, under which licence.</summary>
    public sealed class CreditRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _work;
        [SerializeField] private TMP_Text _author;
        [SerializeField] private TMP_Text _licence;

        public void Show(string work, string author, string licence)
        {
            _work.text = work;
            _author.text = author;
            _licence.text = licence;
        }
    }
}
