using PoseKnight.Application.Ports;
using PoseKnight.Presentation.Ui.Screens;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Fills the credits from the list that is kept as data.</summary>
    public sealed class CreditsPresenter
    {
        private readonly CreditsScreen _screen;
        private readonly CreditsList _credits;
        private readonly ITranslator _texts;

        public CreditsPresenter(CreditsScreen screen, CreditsList credits, ITranslator texts)
        {
            _screen = screen;
            _credits = credits;
            _texts = texts;
            texts.LanguageChanged += Fill;
            Fill();
        }

        private void Fill()
        {
            _screen.Clear();
            foreach (CreditsList.Section section in _credits.Sections)
            {
                _screen.AddHeading(_texts.Text(section.HeadingKey));
                foreach (CreditsList.Entry entry in section.Entries)
                {
                    _screen.AddRow(entry.Work, entry.Author, entry.Licence);
                }
            }
        }
    }
}
