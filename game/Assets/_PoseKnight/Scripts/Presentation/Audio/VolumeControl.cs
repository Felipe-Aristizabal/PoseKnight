using PoseKnight.Application.Ports;

namespace PoseKnight.Presentation.Audio
{
    /// <summary>Hands the two volumes of the settings to the players of music and sounds.</summary>
    public sealed class VolumeControl : IVolumeControl
    {
        private readonly MusicPlayer _music;
        private readonly SoundPlayer _sounds;

        public VolumeControl(MusicPlayer music, SoundPlayer sounds)
        {
            _music = music;
            _sounds = sounds;
        }

        public void SetMusic(float volume)
        {
            _music.SetVolume(volume);
        }

        public void SetEffects(float volume)
        {
            _sounds.SetVolume(volume);
        }
    }
}
