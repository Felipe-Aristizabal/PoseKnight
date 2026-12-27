using System.Collections.Generic;
using UnityEngine;

namespace PoseKnight.Presentation.World.Effects
{
    /// <summary>Plays short particle effects without creating new objects in the middle of a fight.</summary>
    public sealed class EffectPool
    {
        private const int Copies = 4;

        private readonly Dictionary<ParticleSystem, Queue<ParticleSystem>> _pools =
            new Dictionary<ParticleSystem, Queue<ParticleSystem>>();
        private readonly Transform _root;

        public EffectPool(Transform root)
        {
            _root = root;
        }

        public void Prepare(ParticleSystem prefab)
        {
            if (prefab == null || _pools.ContainsKey(prefab))
            {
                return;
            }

            var copies = new Queue<ParticleSystem>();
            for (int i = 0; i < Copies; i++)
            {
                ParticleSystem copy = Object.Instantiate(prefab, _root);
                copy.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                copies.Enqueue(copy);
            }

            _pools.Add(prefab, copies);
        }

        public void Play(ParticleSystem prefab, Vector3 position)
        {
            if (prefab == null || !_pools.TryGetValue(prefab, out Queue<ParticleSystem> copies))
            {
                return;
            }

            ParticleSystem effect = copies.Dequeue();
            copies.Enqueue(effect);
            effect.transform.position = position;
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effect.Play(true);
        }
    }
}
