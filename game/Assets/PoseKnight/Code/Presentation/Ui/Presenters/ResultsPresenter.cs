using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Combat;
using PoseKnight.Presentation.Ui.Screens;
using PrimeTween;

namespace PoseKnight.Presentation.Ui.Presenters
{
    /// <summary>Shows a finished run. The score counts up, because that is the moment to enjoy.</summary>
    public sealed class ResultsPresenter
    {
        private const float CountSeconds = 1.1f;

        private readonly ResultsScreen _screen;
        private readonly ITranslator _texts;
        private RunResult _result;

        public ResultsPresenter(ResultsScreen screen, ITranslator texts)
        {
            _screen = screen;
            _texts = texts;
            texts.LanguageChanged += () =>
            {
                if (_result != null)
                {
                    ShowTexts(_result.Score);
                }
            };
        }

        public void Show(RunResult result)
        {
            _result = result;
            ShowTexts(0);
            _screen.ShowRecord(result.IsNewRecord);
            Tween.Custom(this, 0f, result.Score, CountSeconds, (self, value) => self.ShowScore((int)value), Ease.OutCubic);
        }

        private void ShowTexts(int score)
        {
            ShowScore(score);
            _screen.ShowDetails(
                _texts.Text("run.distance", (int)_result.Distance),
                _texts.Text("run.number", _result.BestCombo),
                _texts.Text("run.number", _result.Beaten(ThreatKind.Raider)),
                _texts.Text("run.number", _result.Beaten(ThreatKind.Mage)),
                _texts.Text("run.number", _result.Beaten(ThreatKind.Flyer)));
        }

        private void ShowScore(int score)
        {
            _screen.ShowScore(_texts.Text("run.number", score));
        }
    }
}
