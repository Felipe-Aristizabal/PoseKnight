using System;
using PoseKnight.Application.Ports;

namespace PoseKnight.Application.Settings
{
    /// <summary>The one place that knows the current settings. Every change is stored and announced.</summary>
    public sealed class SettingsKeeper
    {
        private readonly ISettingsStore _store;

        public SettingsKeeper(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            Current = store.Load();
        }

        public event Action<GameSettings> Changed;

        public GameSettings Current { get; private set; }

        /// <example>Change(settings => settings.WithMirrorView(false))</example>
        public void Change(Func<GameSettings, GameSettings> edit)
        {
            Current = edit(Current);
            _store.Save(Current);
            Changed?.Invoke(Current);
        }
    }
}
