using System;
using System.Collections.Generic;
using System.Linq;
using PoseKnight.Application.Ports;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PoseKnight.Infrastructure.Localisation
{
    /// <summary>Texts and languages from Unity's Localization package. Create it once the package is ready.</summary>
    public sealed class UnityTranslator : ITranslator, ILanguageSwitch, IDisposable
    {
        private const string Table = "Game";

        public UnityTranslator()
        {
            Codes = LocalizationSettings.AvailableLocales.Locales.Select(locale => locale.Identifier.Code).ToList();
            LocalizationSettings.SelectedLocaleChanged += Announce;
        }

        public event Action LanguageChanged;

        public IReadOnlyList<string> Codes { get; }

        public string Text(string key, params object[] values)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString(Table, key, values);
        }

        public string NameOf(string code)
        {
            string name = Find(code).Identifier.CultureInfo.NativeName;
            return char.ToUpperInvariant(name[0]) + name.Substring(1);
        }

        public void Use(string code)
        {
            Locale locale = Find(code);
            if (LocalizationSettings.SelectedLocale != locale)
            {
                LocalizationSettings.SelectedLocale = locale;
            }
        }

        public void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= Announce;
        }

        private static Locale Find(string code)
        {
            List<Locale> locales = LocalizationSettings.AvailableLocales.Locales;
            return locales.Find(locale => locale.Identifier.Code == code) ?? locales[0];
        }

        private void Announce(Locale locale)
        {
            LanguageChanged?.Invoke();
        }
    }
}
