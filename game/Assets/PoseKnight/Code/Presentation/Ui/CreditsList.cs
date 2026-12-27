using System;
using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.Ui
{
    /// <summary>Everything this game is built from: names, authors and licences are never translated.</summary>
    [CreateAssetMenu(fileName = "Credits", menuName = "PoseKnight/Credits")]
    public sealed class CreditsList : ScriptableObject
    {
        [SerializeField] private Section[] _sections = Array.Empty<Section>();

        public IReadOnlyList<Section> Sections => _sections;

        [Serializable]
        public sealed class Section
        {
            [SerializeField] private string _headingKey;
            [SerializeField] private Entry[] _entries = Array.Empty<Entry>();

            public string HeadingKey => _headingKey;

            public IReadOnlyList<Entry> Entries => _entries;
        }

        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private string _work;
            [SerializeField] private string _author;
            [SerializeField] private string _licence;
            [SerializeField] private string _link;

            public string Work => _work;

            public string Author => _author;

            public string Licence => _licence;

            public string Link => _link;
        }
    }
}
