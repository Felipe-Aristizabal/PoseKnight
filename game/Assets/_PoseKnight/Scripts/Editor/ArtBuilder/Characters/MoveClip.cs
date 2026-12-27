using PoseKnight.Presentation.World.Characters;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>One movement of a figure and the way its animator should play it.</summary>
    public sealed class MoveClip
    {
        public MoveClip(CharacterMove move, AnimationClip clip)
        {
            Move = move;
            Clip = clip;
        }

        public CharacterMove Move { get; }

        public AnimationClip Clip { get; }

        public float Speed { get; set; } = 1f;

        /// <summary>The arms move on a layer above the body, so the legs can go on running.</summary>
        public bool IsForArms { get; set; }

        /// <summary>Which parts of a human figure a movement of the arms may touch.</summary>
        public AvatarMask Mask { get; set; }

        /// <summary>The arms stay in the last pose until something else begins.</summary>
        public bool IsHeld { get; set; }

        /// <summary>What the body does when the movement is over. Without it the figure stays in the last pose.</summary>
        public CharacterMove? Then { get; set; }
    }
}
