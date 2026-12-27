using System.Collections.Generic;
using PoseKnight.Domain.Combat;
using PoseKnight.Presentation.World.Characters;
using UnityEngine;

namespace PoseKnight.Presentation.World
{
    /// <summary>
    /// Everything that gives the game its look. There are two sets: simple stand-ins that are part of the
    /// repository, and one built from free Asset Store packages, which may not be published with the source.
    /// </summary>
    [CreateAssetMenu(fileName = "ArtSet", menuName = "PoseKnight/Art set")]
    public sealed class ArtSet : ScriptableObject
    {
        [SerializeField] private KnightView _knight;
        [SerializeField] private CharacterView _raider;
        [SerializeField] private CharacterView _mage;
        [SerializeField] private CharacterView _flyer;
        [SerializeField] private GameObject[] _roadPieces;
        [SerializeField] private float _roadPieceLength = 20f;
        [SerializeField] private GameObject _bolt;
        [SerializeField] private GameObject _arrow;
        [SerializeField] private ParticleSystem _swordHit;
        [SerializeField] private ParticleSystem _shieldHit;
        [SerializeField] private ParticleSystem _arrowHit;
        [SerializeField] private ParticleSystem _knightHit;

        public KnightView Knight => _knight;

        public IReadOnlyList<GameObject> RoadPieces => _roadPieces;

        public float RoadPieceLength => _roadPieceLength;

        public GameObject Bolt => _bolt;

        public GameObject Arrow => _arrow;

        public ParticleSystem SwordHit => _swordHit;

        public ParticleSystem ShieldHit => _shieldHit;

        public ParticleSystem ArrowHit => _arrowHit;

        public ParticleSystem KnightHit => _knightHit;

        public CharacterView Enemy(ThreatKind kind)
        {
            switch (kind)
            {
                case ThreatKind.Mage:
                    return _mage;
                case ThreatKind.Flyer:
                    return _flyer;
                default:
                    return _raider;
            }
        }
    }
}
