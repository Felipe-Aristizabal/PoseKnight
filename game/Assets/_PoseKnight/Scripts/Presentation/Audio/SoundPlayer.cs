using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.Audio
{
    /// <summary>Plays short sounds. A little change in pitch keeps a repeated sound from tiring the ear.</summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const int Voices = 10;
        private const float PitchSpread = 0.06f;

        private readonly Dictionary<SoundCue, SoundSet.Layer[]> _cues = new Dictionary<SoundCue, SoundSet.Layer[]>();
        private readonly List<AudioSource> _voices = new List<AudioSource>(Voices);
        private float _volume = 1f;
        private int _next;

        /// <summary>Without a set the game is silent. The repository has none, because the recordings are not ours.</summary>
        public void Construct(SoundSet set)
        {
            if (set != null)
            {
                foreach (SoundSet.Entry entry in set.Entries)
                {
                    _cues[entry.Cue] = entry.Layers;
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
            if (!_cues.TryGetValue(cue, out SoundSet.Layer[] layers))
            {
                return;
            }

            AudioSource voice = _voices[_next];
            _next = (_next + 1) % Voices;
            voice.pitch = 1f + Random.Range(-PitchSpread, PitchSpread);
            foreach (SoundSet.Layer layer in layers)
            {
                voice.PlayOneShot(layer.Clip, layer.Volume * _volume);
            }
        }
    }
}
