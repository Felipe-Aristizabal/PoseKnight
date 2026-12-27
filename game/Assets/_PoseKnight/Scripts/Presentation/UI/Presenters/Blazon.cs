using PoseKnight.Application.Ports;
using PoseKnight.Domain.Heraldry;

namespace PoseKnight.Presentation.UI.Presenters
{
    /// <summary>
    /// Puts a coat of arms into words the way heralds do: field, figures, tincture. The wording is so strict that a painter
    /// could paint the shield from it.
    /// </summary>
    public sealed class Blazon
    {
        private readonly ITranslator _texts;

        public Blazon(ITranslator texts)
        {
            _texts = texts;
        }

        public string Of(Arms arms)
        {
            string number = arms.ChargeCount == 1 ? "one" : "many";
            return _texts.Text(
                $"blazon.{Arrangement(arms)}",
                _texts.Text($"blazon.{Key(arms.Field)}"),
                _texts.Text($"blazon.{Key(arms.Charge)}.{number}"),
                _texts.Text($"blazon.{Key(arms.Figures)}"));
        }

        private static string Arrangement(Arms arms)
        {
            return arms.Ordinary == Ordinary.None
                ? arms.ChargeCount == 1 ? "single" : "three"
                : Key(arms.Ordinary);
        }

        private static string Key(System.Enum word)
        {
            return word.ToString().ToLowerInvariant();
        }
    }
}
