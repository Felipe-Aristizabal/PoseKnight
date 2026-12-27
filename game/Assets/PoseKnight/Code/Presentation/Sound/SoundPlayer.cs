using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.Sound
{
    /// <summary>Plays short sounds. A little change in pitch keeps a repeated sound from tiring the ear.</summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const int Voices = 10;
        private const float PitchSpread = 0.06f;

        private readonly Dictionary<SoundCue, SoundSet.Entry> _entries = new Dictionary<SoundCue, SoundSet.Entry>();
        private readonly List<AudioSource> _voices = new List<AudioSource>(Voices);
        private float _volume = 1f;
        private int _next;

        public void Construct(SoundSet set)
        {
            if (set != null)
            {
                foreach (SoundSet.Entry entry in set.Entries)
                {
                    _entries[entry.Cue] = entry;
                }
            }

            for (int i = 0; i < Voices; i++)
            {
                AudioSource voice = gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                _voices.Add(voice);
            }
        }

        public void SetVolume(float volume)
        {
            _volume = volume;
        }

        public void Play(SoundCue cue)
        {
            if (!_entries.TryGetValue(cue, out SoundSet.Entry entry) || entry.Clips.Length == 0)
            {
                return;
            }

            AudioSource voice = _voices[_next];
            _next = (_next + 1) % Voices;
            voice.pitch = 1f + Random.Range(-PitchSpread, PitchSpread);
            voice.PlayOneShot(entry.Clips[Random.Range(0, entry.Clips.Length)], entry.Volume * _volume);
        }
    }
}
