using System;

namespace PoseKnight.Application.Settings
{
    /// <summary>The player's choices as one immutable value, so a change is always a whole, valid set.</summary>
    public sealed class GameSettings
    {
        public GameSettings(
            string languageCode,
            float musicVolume,
            float effectsVolume,
            string cameraName,
            bool mirrorView,
            RecogniserChoice recogniser)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                throw new ArgumentException("A language code is required.", nameof(languageCode));
            }

            LanguageCode = languageCode;
            MusicVolume = Volume(musicVolume, nameof(musicVolume));
            EffectsVolume = Volume(effectsVolume, nameof(effectsVolume));
            CameraName = cameraName ?? throw new ArgumentNullException(nameof(cameraName));
            MirrorView = mirrorView;
            Recogniser = recogniser;
        }

        public static GameSettings Default { get; } =
            new GameSettings("en", 0.7f, 1f, string.Empty, true, RecogniserChoice.Network);

        public string LanguageCode { get; }

        public float MusicVolume { get; }

        public float EffectsVolume { get; }

        /// <summary>Empty means the system's first camera.</summary>
        public string CameraName { get; }

        public bool MirrorView { get; }

        public RecogniserChoice Recogniser { get; }

        public GameSettings WithLanguageCode(string value)
        {
            return new GameSettings(value, MusicVolume, EffectsVolume, CameraName, MirrorView, Recogniser);
        }

        public GameSettings WithMusicVolume(float value)
        {
            return new GameSettings(LanguageCode, value, EffectsVolume, CameraName, MirrorView, Recogniser);
        }

        public GameSettings WithEffectsVolume(float value)
        {
            return new GameSettings(LanguageCode, MusicVolume, value, CameraName, MirrorView, Recogniser);
        }

        public GameSettings WithCameraName(string value)
        {
            return new GameSettings(LanguageCode, MusicVolume, EffectsVolume, value, MirrorView, Recogniser);
        }

        public GameSettings WithMirrorView(bool value)
        {
            return new GameSettings(LanguageCode, MusicVolume, EffectsVolume, CameraName, value, Recogniser);
        }

        public GameSettings WithRecogniser(RecogniserChoice value)
        {
            return new GameSettings(LanguageCode, MusicVolume, EffectsVolume, CameraName, MirrorView, value);
        }

        private static float Volume(float value, string name)
        {
            if (!(value >= 0f && value <= 1f))
            {
                throw new ArgumentOutOfRangeException(name);
            }

            return value;
        }
    }
}
