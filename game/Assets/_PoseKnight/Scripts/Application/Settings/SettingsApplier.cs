using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;

namespace PoseKnight.Application.Settings
{
    /// <summary>Carries the choices of the player to the parts of the game they are about.</summary>
    public sealed class SettingsApplier
    {
        private readonly ILanguageSwitch _languages;
        private readonly IVolumeControl _volumes;
        private readonly ICameraSwitch _camera;
        private readonly BodyActionSource _body;
        private readonly IReadOnlyDictionary<RecogniserChoice, IRecogniser> _recognisers;
        private string _cameraName;

        public SettingsApplier(
            SettingsKeeper settings,
            ILanguageSwitch languages,
            IVolumeControl volumes,
            ICameraSwitch camera,
            BodyActionSource body,
            IReadOnlyDictionary<RecogniserChoice, IRecogniser> recognisers)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            _languages = languages ?? throw new ArgumentNullException(nameof(languages));
            _volumes = volumes ?? throw new ArgumentNullException(nameof(volumes));
            _camera = camera ?? throw new ArgumentNullException(nameof(camera));
            _body = body ?? throw new ArgumentNullException(nameof(body));
            _recognisers = recognisers ?? throw new ArgumentNullException(nameof(recognisers));
            _cameraName = settings.Current.CameraName;
            Apply(settings.Current);
            settings.Changed += Apply;
        }

        private void Apply(GameSettings settings)
        {
            _languages.Use(settings.LanguageCode);
            _volumes.SetMusic(settings.MusicVolume);
            _volumes.SetEffects(settings.EffectsVolume);
            _body.Use(_recognisers[settings.Recogniser]);
            if (_cameraName != settings.CameraName)
            {
                _cameraName = settings.CameraName;
                ChangeCamera();
            }
        }

        // Choosing another camera must not turn on one that the player had left off.
        private void ChangeCamera()
        {
            if (_camera.State != CameraState.Off)
            {
                _camera.TurnOn(_cameraName);
            }
        }
    }
}
