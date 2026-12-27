using System;
using System.Collections.Generic;
using PoseKnight.Application.Ports;
using PoseKnight.Application.Runs;
using PoseKnight.Domain.Actions;
using PoseKnight.Domain.Combat;
using PoseKnight.Presentation.Audio;
using PoseKnight.Presentation.World.Characters;
using PoseKnight.Presentation.World.Effects;
using PoseKnight.Presentation.World.Environment;
using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Pool;

namespace PoseKnight.Presentation.World
{
    /// <summary>Shows a run: moves the world, brings the enemies, and lets every hit be seen and heard.</summary>
    public sealed class RunWorld : MonoBehaviour
    {
        private const int KindCount = 3;
        private const int ProjectileCount = 4;
        private const float ArrowSeconds = 0.14f;
        private const float ReturnSeconds = 0.3f;
        private const float SwordSeconds = 0.09f;
        private const float GoneAfterSeconds = 1.6f;
        private const float TurnSeconds = 0.7f;
        private const float Braking = 22f;

        [SerializeField] private RoadView _road;
        [SerializeField] private Transform _enemies;
        [SerializeField] private Transform _effectsRoot;
        [SerializeField] private CinemachineImpulseSource _shake;
        [SerializeField] private CinemachineCamera _welcomeCamera;
        [SerializeField] private CinemachineCamera _runCamera;
        [SerializeField] private Transform _welcomePlace;

        private readonly List<ThreatView> _active = new List<ThreatView>(12);
        private readonly List<ThreatView> _leaving = new List<ThreatView>(12);
        private readonly ObjectPool<CharacterView>[] _pools = new ObjectPool<CharacterView>[KindCount];
        private readonly Projectile[] _bolts = new Projectile[ProjectileCount];
        private readonly Projectile[] _arrows = new Projectile[ProjectileCount];

        private ArtSet _art;
        private KnightView _knight;
        private EffectPool _effects;
        private SoundPlayer _sounds;
        private RunSession _session;
        private float _speed;

        public KnightView Knight => _knight;

        /// <summary>The enemies that still have to be beaten, the nearest first.</summary>
        public IReadOnlyList<ThreatView> Threats => _active;

        public void Construct(ArtSet art, SoundPlayer sounds, int seed)
        {
            _art = art;
            _sounds = sounds;
            _road.Build(art.RoadPieces, art.RoadPieceLength, seed);
            _knight = Instantiate(art.Knight, transform);

            _effects = new EffectPool(_effectsRoot);
            _effects.Prepare(art.SwordHit);
            _effects.Prepare(art.ShieldHit);
            _effects.Prepare(art.ArrowHit);
            _effects.Prepare(art.KnightHit);

            foreach (ThreatKind kind in Enum.GetValues(typeof(ThreatKind)))
            {
                CharacterView prefab = art.Enemy(kind);
                _pools[(int)kind] = new ObjectPool<CharacterView>(
                    () => Instantiate(prefab, _enemies),
                    enemy => enemy.gameObject.SetActive(true),
                    enemy => enemy.gameObject.SetActive(false));
            }

            for (int i = 0; i < ProjectileCount; i++)
            {
                _bolts[i] = new Projectile(art.Bolt, _effectsRoot);
                _arrows[i] = new Projectile(art.Arrow, _effectsRoot);
            }
        }

        /// <summary>The knight stands in front of the camera and waits for the player.</summary>
        public void Welcome()
        {
            Clear();
            _knight.Stand();
            _knight.GoTo(new Pose(_welcomePlace.localPosition, _welcomePlace.localRotation), 0f);
            _welcomeCamera.Prioritize();
        }

        /// <summary>The knight turns around and runs toward the castle.</summary>
        public void Begin(RunSession session)
        {
            Clear();
            _session = session;
            session.ThreatAppeared += Bring;
            session.ThreatResolved += Resolve;
            session.Ended += End;
            _knight.GoTo(Pose.identity, TurnSeconds);
            _knight.StartRunning();
            _runCamera.Prioritize();
        }

        /// <summary>Shows what the player just did. Works in the tutorial too, where no run is going on.</summary>
        public void Show(ActionReading reading)
        {
            _knight.Follow(reading);
            if (reading.Started == PlayerAction.Slash)
            {
                _sounds.Play(SoundCue.Swing);
            }
            else if (reading.Started == PlayerAction.Shoot)
            {
                _sounds.Play(SoundCue.BowShot);
            }
            else if (reading.Started == PlayerAction.Block)
            {
                _sounds.Play(SoundCue.ShieldUp);
            }
        }

        public void Tick(float deltaSeconds)
        {
            if (_session == null)
            {
                return;
            }

            // Nobody stops at once, not even a knight who falls.
            _speed = _session.IsOver ? Mathf.MoveTowards(_speed, 0f, Braking * deltaSeconds) : _session.Speed;
            float metres = _speed * deltaSeconds;
            _road.Advance(metres);
            if (!_session.IsOver)
            {
                _knight.Run(_speed);
                BringNearer();
            }

            for (int i = _leaving.Count - 1; i >= 0; i--)
            {
                _leaving[i].LeaveBehind(metres, deltaSeconds);
                if (_leaving[i].Age > GoneAfterSeconds)
                {
                    PutAway(_leaving[i]);
                    _leaving.RemoveAt(i);
                }
            }
        }

        private void BringNearer()
        {
            foreach (ThreatView threat in _active)
            {
                float left = threat.Threat.ArrivalTime - _session.ElapsedSeconds;
                if (threat.Approach(left, _session.Speed) && threat.Threat.Kind == ThreatKind.Mage)
                {
                    CastBolt(threat);
                }
            }
        }

        private void Clear()
        {
            _session = null;
            _active.ForEach(PutAway);
            _leaving.ForEach(PutAway);
            _active.Clear();
            _leaving.Clear();
            foreach (Projectile bolt in _bolts)
            {
                bolt.Vanish();
            }

            foreach (Projectile arrow in _arrows)
            {
                arrow.Vanish();
            }
        }

        private void Bring(Threat threat)
        {
            _active.Add(new ThreatView(threat, _pools[(int)threat.Kind].Get()));
        }

        private void PutAway(ThreatView threat)
        {
            _pools[(int)threat.Threat.Kind].Release(threat.Character);
        }

        private void CastBolt(ThreatView mage)
        {
            _sounds.Play(SoundCue.Bolt);

            // The verdict comes one recognition delay after the arrival, and the bolt lands with it.
            float seconds = ThreatView.BoltSeconds + _session.RecognitionDelay;
            Projectile bolt = Free(_bolts);
            bolt?.Fly(mage.Character.Hand, () => _knight.Character.Chest + (Vector3.forward * 0.6f), seconds, null);
        }

        private void Resolve(Threat threat, TimingGrade grade)
        {
            int index = _active.FindIndex(view => view.Threat.Id == threat.Id);
            ThreatView view = _active[index];
            _active.RemoveAt(index);
            _leaving.Add(view);

            if (grade == TimingGrade.Miss)
            {
                view.Resolve(false);
                TakeHit();
                return;
            }

            float force = grade == TimingGrade.Perfect ? 0.55f : 0.3f;
            switch (threat.Kind)
            {
                case ThreatKind.Raider:
                    Tween.Delay(this, SwordSeconds, world => world.Beat(view, _art.SwordHit, SoundCue.SwordHit, force));
                    break;
                case ThreatKind.Mage:
                    ReturnBolt(view, force);
                    break;
                case ThreatKind.Flyer:
                    Projectile arrow = Free(_arrows);
                    arrow?.Fly(
                        _knight.Character.Hand,
                        () => view.Character.Chest,
                        ArrowSeconds,
                        () => Beat(view, _art.ArrowHit, SoundCue.ArrowHit, force));
                    break;
            }
        }

        // A bolt that meets the shield flies back to where it came from.
        private void ReturnBolt(ThreatView mage, float force)
        {
            Projectile bolt = Array.Find(_bolts, candidate => candidate.IsFlying) ?? _bolts[0];
            Vector3 shield = _knight.Character.Chest + (Vector3.forward * 0.6f);
            _effects.Play(_art.ShieldHit, shield);
            _sounds.Play(SoundCue.ShieldHit);
            _shake.GenerateImpulseWithForce(force);
            bolt.Fly(shield, () => mage.Character.Chest, ReturnSeconds, () => Beat(mage, _art.ArrowHit, SoundCue.ArrowHit, 0f));
        }

        private void Beat(ThreatView enemy, ParticleSystem effect, SoundCue cue, float force)
        {
            enemy.Resolve(true);
            _effects.Play(effect, enemy.Character.Chest);
            _sounds.Play(cue);
            if (force > 0f)
            {
                _shake.GenerateImpulseWithForce(force);
            }
        }

        private void TakeHit()
        {
            foreach (Projectile bolt in _bolts)
            {
                bolt.Vanish();
            }

            _knight.GetHurt();
            _effects.Play(_art.KnightHit, _knight.Character.Chest);
            _sounds.Play(SoundCue.Hurt);
            _shake.GenerateImpulseWithForce(0.9f);
        }

        private void End(RunResult result)
        {
            _knight.Fall();
            _sounds.Play(SoundCue.RunOver);
        }

        private static Projectile Free(Projectile[] projectiles)
        {
            return Array.Find(projectiles, projectile => !projectile.IsFlying);
        }
    }
}
