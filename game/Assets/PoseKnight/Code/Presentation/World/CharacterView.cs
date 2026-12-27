using System;
using UnityEngine;

namespace PoseKnight.Presentation.World
{
    /// <summary>
    /// A figure with an animator. Movements of the arms play on their own layer, so that a knight can swing a
    /// sword without stopping to run.
    /// </summary>
    public sealed class CharacterView : MonoBehaviour
    {
        private const int Body = 0;
        private const int Arms = 1;

        private static readonly int Pace = Animator.StringToHash("Pace");
        private static readonly int Nothing = Animator.StringToHash("Nothing");
        private static readonly int[] States = HashStates();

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

        public void Play(CharacterMove move, float blendSeconds = 0.08f)
        {
            int layer = UsesArms(move) && _animator.layerCount > Arms ? Arms : Body;
            _animator.CrossFadeInFixedTime(States[(int)move], blendSeconds, layer, 0f);
            if (layer == Body && _animator.layerCount > Arms)
            {
                RestArms();
            }
        }

        /// <summary>Ends whatever the arms are doing.</summary>
        public void RestArms(float blendSeconds = 0.15f)
        {
            _animator.CrossFadeInFixedTime(Nothing, blendSeconds, Arms, 0f);
        }

        /// <summary>1 is the speed the running clip was made for.</summary>
        public void SetPace(float pace)
        {
            _animator.SetFloat(Pace, pace);
        }

        private static bool UsesArms(CharacterMove move)
        {
            return move == CharacterMove.Slash
                || move == CharacterMove.Block
                || move == CharacterMove.Shoot
                || move == CharacterMove.Hurt;
        }

        private static int[] HashStates()
        {
            string[] names = Enum.GetNames(typeof(CharacterMove));
            return Array.ConvertAll(names, Animator.StringToHash);
        }
    }
}
