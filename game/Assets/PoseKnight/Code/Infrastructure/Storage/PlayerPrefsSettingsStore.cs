using System;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Settings;
using UnityEngine;

namespace PoseKnight.Infrastructure.Storage
{
    /// <summary>Keeps the settings as one piece of JSON. Whatever cannot be read becomes the default.</summary>
    public sealed class PlayerPrefsSettingsStore : ISettingsStore
    {
        private const string Key = "settings";

        private readonly string _firstLanguage;

        /// <param name="firstLanguage">Used until the player chooses a language.</param>
        public PlayerPrefsSettingsStore(string firstLanguage)
        {
            _firstLanguage = firstLanguage;
        }

        public GameSettings Load()
        {
            GameSettings fallback = GameSettings.Default.WithLanguageCode(_firstLanguage);
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (json.Length == 0)
            {
                return fallback;
            }

            try
            {
                return JsonUtility.FromJson<Stored>(json).ToSettings();
            }
            catch (ArgumentException)
            {
                return fallback;
            }
        }

        public void Save(GameSettings settings)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(new Stored(settings)));
            PlayerPrefs.Save();
        }

        [Serializable]
        private sealed class Stored
        {
            public string Language;
            public float Music;
            public float Effects;
            public string Camera;
            public bool Mirror;
            public string Recogniser;

            public Stored(GameSettings settings)
            {
                Language = settings.LanguageCode;
                Music = settings.MusicVolume;
                Effects = settings.EffectsVolume;
                Camera = settings.CameraName;
                Mirror = settings.MirrorView;
                Recogniser = settings.Recogniser.ToString();
            }

            public GameSettings ToSettings()
            {
                var recogniser = (RecogniserChoice)Enum.Parse(typeof(RecogniserChoice), Recogniser);
                return new GameSettings(Language, Music, Effects, Camera ?? string.Empty, Mirror, recogniser);
            }
        }
    }
}
