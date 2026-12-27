using System;
using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.Audio
{
    /// <summary>Which recordings belong to which moment, and the two pieces of music.</summary>
    [CreateAssetMenu(fileName = "SoundSet", menuName = "PoseKnight/Sound set")]
    public sealed class SoundSet : ScriptableObject
    {
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _runMusic;
        [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

        public AudioClip MenuMusic => _menuMusic;

        public AudioClip RunMusic => _runMusic;

        public IReadOnlyList<Entry> Entries => _entries;

        /// <summary>All layers play together: a clang and a thud make one blow.</summary>
        [Serializable]
        public struct Entry
        {
            public SoundCue Cue;
            public Layer[] Layers;
        }

        [Serializable]
        public struct Layer
        {
            public AudioClip Clip;
            [Range(0f, 1f)] public float Volume;
        }
    }
}
