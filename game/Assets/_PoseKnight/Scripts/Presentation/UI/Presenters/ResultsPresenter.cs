using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Heraldry;
using PoseKnight.Presentation.UI.Screens;
using PrimeTween;

namespace PoseKnight.Presentation.UI.Presenters
{
    /// <summary>Shows a finished run: the score counts up, then the knight is granted a coat of arms for it.</summary>
    public sealed class ResultsPresenter
    {
        private const float CountSeconds = 1.1f;

        private readonly ResultsScreen _screen;
        private readonly ITranslator _texts;
        private readonly Blazon _blazon;

        private RunResult _result;
        private Arms _arms;

        public ResultsPresenter(ResultsScreen screen, ITranslator texts)
        {
            _screen = screen;
            _texts = texts;
            _blazon = new Blazon(texts);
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
            _arms = Herald.ForRun(
                result.Beaten(ThreatKind.Raider),
                result.Beaten(ThreatKind.Mage),
                result.Beaten(ThreatKind.Flyer),
                result.BestCombo,
                result.IsNewRecord);
            ShowTexts(0);
            _screen.ShowRecord(result.IsNewRecord);
            _screen.Grant(_arms);
            Tween.StopAll(this);
            if (result.Score > 0)
            {
                Tween.Custom(
                    this, 0f, result.Score, CountSeconds, (self, value) => self.ShowScore((int)value), Ease.OutCubic);
            }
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
            _screen.ShowBlazon(_blazon.Of(_arms));
        }

        private void ShowScore(int score)
        {
            _screen.ShowScore(_texts.Text("run.number", score));
        }
    }
}
