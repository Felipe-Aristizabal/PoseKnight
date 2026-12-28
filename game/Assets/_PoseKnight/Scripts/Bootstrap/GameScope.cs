using System;
using System.Collections.Generic;
using PoseKnight.Application.Navigation;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;
using PoseKnight.Application.Runs;
using PoseKnight.Application.Settings;
using PoseKnight.Domain.Combat;
using PoseKnight.Domain.Runs;
using PoseKnight.Infrastructure.Controls;
using PoseKnight.Infrastructure.Localization;
using PoseKnight.Infrastructure.Storage;
using PoseKnight.Presentation.Audio;
using PoseKnight.Presentation.Flow;
using PoseKnight.Presentation.UI;
using PoseKnight.Presentation.UI.Presenters;
using PoseKnight.Presentation.UI.Screens;
using PoseKnight.Presentation.UI.Theme;
using PoseKnight.Presentation.World;
using PoseKnight.Vision.Pose;
using PoseKnight.Vision.Recognition;
using PoseKnight.Vision.Webcam;
using Unity.InferenceEngine;
using UnityEngine;
using UnityEngine.Localization.Settings;
using VContainer;
using VContainer.Unity;

namespace PoseKnight.Bootstrap
{
    /// <summary>
    /// The one place where the game is put together. Every class asks for what it needs in its constructor, and only
    /// this one knows who gets what.
    /// </summary>
    public sealed class GameScope : LifetimeScope
    {
        // Built from Asset Store packages that may not be published, so a fresh copy of the project has none of them.
        private const string StoreArt = "StoreArt";
        private const string StoreSounds = "StoreSounds";

        [Header("Scene")]
        [SerializeField] private GameInterface _interface;
        [SerializeField] private RunWorld _world;
        [SerializeField] private Camera _camera;
        [SerializeField] private MusicPlayer _music;
        [SerializeField] private SoundPlayer _sounds;

        [Header("Data")]
        [SerializeField] private UiTheme _theme;
        [SerializeField] private CreditsList _credits;
        [SerializeField] private ArtSet _standInArt;

        [Header("Vision")]
        [SerializeField] private ModelAsset _poseNetwork;
        [SerializeField] private ModelAsset _silhouetteNetwork;
        [SerializeField] private ModelAsset _gestureNetwork;
        [SerializeField] private TextAsset _calibration;
        [SerializeField] private Shader _cutOut;

        protected override void Configure(IContainerBuilder builder)
        {
            AddRules(builder);
            AddPlayer(builder);
            AddWorld(builder);
            AddPages(builder);
            builder.RegisterEntryPoint<GameLoop>();
        }

        // Texts have to be there before the first page asks for one, so the game waits for them.
        private async void Start()
        {
            await LocalizationSettings.InitializationOperation.Task;
            if (this != null)
            {
                Build();
            }
        }

        private static void AddRules(IContainerBuilder builder)
        {
            string firstLanguage = UnityEngine.Application.systemLanguage == SystemLanguage.Spanish ? "es" : "en";
            builder.RegisterInstance(HitJudge.CreateDefault());
            builder.RegisterInstance(new DifficultyCurve());
            builder.RegisterInstance<IRandomSource>(new SeededRandomSource(Environment.TickCount));
            builder.RegisterInstance<ISettingsStore>(new PlayerPrefsSettingsStore(firstLanguage));
            builder.Register<IRecordStore, PlayerPrefsRecordStore>(Lifetime.Singleton);
            builder.Register<UnityTranslator>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<GameFlow>(Lifetime.Singleton);
            builder.Register<SettingsKeeper>(Lifetime.Singleton);
        }

        private void AddPlayer(IContainerBuilder builder)
        {
            builder.Register<KeyboardActionSource>(Lifetime.Singleton);
            builder.Register<BackKey>(Lifetime.Singleton);
            builder.Register<ShyPointer>(Lifetime.Singleton);
            builder.Register<PlayerCamera>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register(_ => new PictureCutter(_cutOut), Lifetime.Singleton);
            builder.Register(c => new PoseNetwork(_poseNetwork, c.Resolve<PictureCutter>()), Lifetime.Singleton);
            builder.Register(
                c => new SilhouetteNetwork(_silhouetteNetwork, c.Resolve<PictureCutter>()), Lifetime.Singleton);
            builder.RegisterInstance(CalibrationFile.Read(_calibration.text));
            builder.Register(
                c => new NetworkRecogniser(_gestureNetwork, c.Resolve<Calibration>().Trigger), Lifetime.Singleton);
            builder.Register<IReadOnlyDictionary<RecogniserChoice, IRecogniser>>(
                c => new Dictionary<RecogniserChoice, IRecogniser>
                {
                    [RecogniserChoice.Network] = c.Resolve<NetworkRecogniser>(),
                    [RecogniserChoice.Rules] = new RuleRecogniser(c.Resolve<Calibration>().Rules, TriggerSettings.Default),
                },
                Lifetime.Singleton);
            builder.Register(c => new BodyActionSource(c.Resolve<NetworkRecogniser>()), Lifetime.Singleton);
            builder.Register<PlayerWatcher>(Lifetime.Singleton);
            builder.Register<PlayerSight>(Lifetime.Singleton);
        }

        private void AddWorld(IContainerBuilder builder)
        {
            SoundSet recordings = Resources.Load<SoundSet>(StoreSounds);
            ArtSet art = Resources.Load<ArtSet>(StoreArt);
            _music.Construct();
            _sounds.Construct(recordings);
            _world.Construct(art != null ? art : _standInArt, _sounds, Environment.TickCount);

            builder.RegisterInstance(recordings != null ? recordings : ScriptableObject.CreateInstance<SoundSet>());
            builder.RegisterInstance(_music);
            builder.RegisterInstance(_sounds);
            builder.RegisterInstance(_world);
            builder.RegisterInstance(_camera);
            builder.Register<IVolumeControl, VolumeControl>(Lifetime.Singleton);
            builder.Register<TimeFlow>(Lifetime.Singleton);
            builder.Register<RunDirector>(Lifetime.Singleton);
            builder.Register<TutorialDirector>(Lifetime.Singleton);
        }

        private void AddPages(IContainerBuilder builder)
        {
            builder.RegisterInstance(_theme);
            builder.RegisterInstance(_credits);
            builder.RegisterInstance(_interface);
            builder.RegisterInstance(_interface.Run);
            builder.RegisterInstance(_interface.Tutorial);
            builder.RegisterInstance(_interface.Results);
            builder.RegisterInstance(_interface.Settings);
            builder.RegisterInstance(_interface.Credits);
            builder.RegisterInstance(_interface.Wind);

            builder.Register(c => new ScreenDirector(c.Resolve<GameFlow>(), Pages(), Sheets(), _interface.Lance), Lifetime.Singleton);
            builder.Register(CreateStandard, Lifetime.Singleton);
            builder.Register<RunPresenter>(Lifetime.Singleton);
            builder.Register<TutorialPresenter>(Lifetime.Singleton);
            builder.Register<ResultsPresenter>(Lifetime.Singleton);
            builder.Register<SettingsPresenter>(Lifetime.Singleton);
            builder.Register<CreditsPresenter>(Lifetime.Singleton);
            builder.Register<PageNavigation>(Lifetime.Singleton);
            builder.Register<GameSounds>(Lifetime.Singleton);
            builder.Register<SettingsApplier>(Lifetime.Singleton);

            // Nobody asks for these, they only listen. The language has to be right before the pages are filled.
            builder.RegisterBuildCallback(c =>
            {
                c.Resolve<SettingsApplier>();
                c.Resolve<SettingsPresenter>();
                c.Resolve<CreditsPresenter>();
                c.Resolve<GameSounds>();
            });
        }

        private Dictionary<GameState, ScreenView> Pages()
        {
            return new Dictionary<GameState, ScreenView>
            {
                [GameState.Menu] = _interface.Menu,
                [GameState.Tutorial] = _interface.Tutorial,
                [GameState.Running] = _interface.Run,
                [GameState.Paused] = _interface.Pause,
                [GameState.Results] = _interface.Results,
            };
        }

        private ScreenView[] Sheets()
        {
            return new ScreenView[] { _interface.Settings, _interface.Credits };
        }

        private CameraPanelPresenter CreateStandard(IObjectResolver container)
        {
            PlayerWatcher watcher = container.Resolve<PlayerWatcher>();
            return new CameraPanelPresenter(
                _interface.Standard,
                container.Resolve<ICameraSwitch>(),
                container.Resolve<BodyActionSource>(),
                container.Resolve<SettingsKeeper>(),
                container.Resolve<ITranslator>(),
                () => watcher.Picture,
                () => watcher.Silhouette,
                () => watcher.Head);
        }
    }
}
