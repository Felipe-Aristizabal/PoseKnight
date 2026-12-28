using System;
using System.Collections.Generic;
using NUnit.Framework;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Recognition;
using PoseKnight.Application.Settings;
using PoseKnight.Tests.EditMode.Support;

namespace PoseKnight.Tests.EditMode.Application
{
    public sealed class SettingsApplierTests
    {
        private readonly FakeRecogniser _network = new FakeRecogniser();
        private readonly FakeRecogniser _rules = new FakeRecogniser();
        private readonly FakeLanguages _languages = new FakeLanguages();
        private readonly FakeVolumes _volumes = new FakeVolumes();
        private readonly FakeCamera _camera = new FakeCamera();
        private BodyActionSource _body;
        private SettingsKeeper _settings;

        [SetUp]
        public void Start()
        {
            _body = new BodyActionSource(_network);
            _settings = new SettingsKeeper(new FakeSettingsStore());
            _settings.Change(settings => settings.WithLanguageCode("es").WithMusicVolume(0.3f));
            _camera.TurnedOn.Clear();
            _camera.State = CameraState.Off;
            _ = new SettingsApplier(
                _settings,
                _languages,
                _volumes,
                _camera,
                _body,
                new Dictionary<RecogniserChoice, IRecogniser>
                {
                    [RecogniserChoice.Network] = _network,
                    [RecogniserChoice.Rules] = _rules,
                });
        }

        [Test]
        public void TheLastChoicesCountFromTheFirstMoment()
        {
            Assert.That(_languages.InUse, Is.EqualTo("es"));
            Assert.That(_volumes.Music, Is.EqualTo(0.3f));
            Assert.That(_volumes.Effects, Is.EqualTo(GameSettings.Default.EffectsVolume));
        }

        [Test]
        public void AChangeCountsAtOnce()
        {
            _settings.Change(settings => settings.WithLanguageCode("en").WithEffectsVolume(0.1f));

            Assert.That(_languages.InUse, Is.EqualTo("en"));
            Assert.That(_volumes.Effects, Is.EqualTo(0.1f));
        }

        [Test]
        public void ThePlayerChoosesWhoJudgesTheMoves()
        {
            _settings.Change(settings => settings.WithRecogniser(RecogniserChoice.Rules));
            _rules.Questions = _network.Questions = 0;

            _body.See(0.0, new JointPoint[MotionWindow.JointCount]);

            Assert.That(_rules.Questions, Is.EqualTo(1));
            Assert.That(_network.Questions, Is.Zero);
        }

        [Test]
        public void AnotherCameraReplacesTheOneThatIsOn()
        {
            _camera.State = CameraState.On;

            _settings.Change(settings => settings.WithCameraName("Second"));

            Assert.That(_camera.TurnedOn, Is.EqualTo(new[] { "Second" }));
        }

        [Test]
        public void ChoosingACameraDoesNotTurnItOn()
        {
            _settings.Change(settings => settings.WithCameraName("Second"));

            Assert.That(_camera.TurnedOn, Is.Empty);
        }

        private sealed class FakeRecogniser : IRecogniser
        {
            public int Questions { get; set; }

            public TriggerSettings Trigger => TriggerSettings.Default;

            public void Recognise(ReadOnlySpan<float> window, Span<float> probabilities)
            {
                Questions++;
            }
        }

        private sealed class FakeLanguages : ILanguageSwitch
        {
            public IReadOnlyList<string> Codes { get; } = new[] { "en", "es" };

            public string InUse { get; private set; }

            public string NameOf(string code)
            {
                return code;
            }

            public void Use(string code)
            {
                InUse = code;
            }
        }

        private sealed class FakeVolumes : IVolumeControl
        {
            public float Music { get; private set; }

            public float Effects { get; private set; }

            public void SetMusic(float volume)
            {
                Music = volume;
            }

            public void SetEffects(float volume)
            {
                Effects = volume;
            }
        }

        private sealed class FakeCamera : ICameraSwitch
        {
            public event Action<CameraState> StateChanged;

            public CameraState State { get; set; }

            public IReadOnlyList<string> Names { get; } = new[] { "First", "Second" };

            public List<string> TurnedOn { get; } = new List<string>();

            public void TurnOn(string name)
            {
                TurnedOn.Add(name);
                StateChanged?.Invoke(State);
            }

            public void TurnOff()
            {
                State = CameraState.Off;
            }
        }
    }
}
