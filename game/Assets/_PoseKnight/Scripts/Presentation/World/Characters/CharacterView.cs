using System;
using UnityEngine;

namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>
    /// A figure with an animator. Movements of the arms live on layers above the body, so that a knight can swing a
    /// sword without stopping to run.
    /// </summary>
    public sealed class CharacterView : MonoBehaviour
    {
        private const int Body = 0;

        private static readonly int Pace = Animator.StringToHash("Pace");
        private static readonly int Nothing = Animator.StringToHash("Nothing");
        private static readonly int[] States =
            Array.ConvertAll(Enum.GetNames(typeof(CharacterMove)), Animator.StringToHash);

        private readonly int[] _layers = new int[States.Length];

        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _head;
        [SerializeField] private Transform _chest;
        [SerializeField] private Transform _hand;

        /// <summary>Where signs above the figure belong.</summary>
        public Vector3 Head => _head.position;

        /// <summary>Where bolts and arrows hit.</summary>
        public Vector3 Chest => _chest.position;

        /// <summary>Where bolts and arrows start.</summary>
        public Vector3 Hand => _hand.position;

        private void Awake()
        {
            for (int move = 0; move < States.Length; move++)
            {
                int layer = _animator.layerCount - 1;
                while (layer > Body && !_animator.HasState(layer, States[move]))
                {
                    layer--;
                }

                _layers[move] = layer;
            }
        }

        public void Play(CharacterMove move, float blendSeconds = 0.08f)
        {
            int layer = _layers[(int)move];
            _animator.CrossFadeInFixedTime(States[(int)move], blendSeconds, layer, 0f);
            RestArms(blendSeconds, layer);
        }

        /// <summary>Ends whatever the arms are doing.</summary>
        public void RestArms()
        {
            RestArms(0.15f, Body);
        }

        /// <summary>1 is the speed the running clip was made for.</summary>
        public void SetPace(float pace)
        {
            _animator.SetFloat(Pace, pace);
        }

        private void RestArms(float blendSeconds, int exceptLayer)
        {
            for (int layer = Body + 1; layer < _animator.layerCount; layer++)
            {
                if (layer != exceptLayer)
                {
                    _animator.CrossFadeInFixedTime(Nothing, blendSeconds, layer, 0f);
                }
            }
        }
    }
}
