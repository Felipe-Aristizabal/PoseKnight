using PoseKnight.Domain.Heraldry;
using PoseKnight.Presentation.Ui.Heraldry;
using PoseKnight.Presentation.Ui.Theme;
using TMPro;
using UnityEngine;

namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>One entry in the roll of arms: everybody whose work is in the game gets a coat of arms of their own.</summary>
    public sealed class CreditRow : MonoBehaviour
    {
        [SerializeField] private UiTheme _theme;
        [SerializeField] private CoatOfArms _arms;
        [SerializeField] private TMP_Text _work;
        [SerializeField] private TMP_Text _author;

        public void Show(string work, string author, string licence)
        {
            _arms.Show(Herald.ForName(author), _theme.Of);
            _work.text = work;
            _author.text = $"{author}  •  {licence}";
        }
    }
}
