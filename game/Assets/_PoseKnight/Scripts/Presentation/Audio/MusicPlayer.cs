using PrimeTween;
using UnityEngine;

namespace PoseKnight.Presentation.Audio
{
    /// <summary>Two players that fade into each other, so music never stops with a cut.</summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const float FadeSeconds = 1.2f;
        private const float Headroom = 0.55f;
        private const float DuckedShare = 0.35f;

        private AudioSource _current;
        private AudioSource _other;
        private float _volume = 1f;
        private float _duck = 1f;

        public void Construct()
        {
            _current = CreateSource();
            _other = CreateSource();
        }

        public void SetVolume(float volume)
        {
            if (Mathf.Approximately(_volume, volume))
            {
                return;
            }

            _volume = volume;
            Tween.StopAll(_current);
            _current.volume = Loudness;
        }

        /// <summary>Quieter while the game is paused.</summary>
        public void Duck(bool isQuiet)
        {
            _duck = isQuiet ? DuckedShare : 1f;
            Fade(_current, Loudness, FadeSeconds * 0.4f);
        }

        public void Play(AudioClip music)
        {
            if (music == null || _current.clip == music)
            {
                return;
            }

            (_current, _other) = (_other, _current);
            Fade(_other, 0f, FadeSeconds);
            Tween.StopAll(_current);
            _current.clip = music;
            _current.volume = 0f;
            _current.Play();
            Fade(_current, Loudness, FadeSeconds);
        }

        private float Loudness => _volume * _duck * Headroom;

        private static void Fade(AudioSource source, float volume, float seconds)
        {
            Tween.StopAll(source);
            if (!Mathf.Approximately(source.volume, volume))
            {
                Tween.AudioVolume(source, volume, seconds, useUnscaledTime: true);
            }
        }

        private AudioSource CreateSource()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.ignoreListenerPause = true;
            return source;
        }
    }
}
