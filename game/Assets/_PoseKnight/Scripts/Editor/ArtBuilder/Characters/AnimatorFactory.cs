using System.Collections.Generic;
using System.Linq;
using PoseKnight.Presentation.World.Characters;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>Turns a list of movements into the animator that CharacterView expects.</summary>
    public static class AnimatorFactory
    {
        private const string Pace = "Pace";
        private const string Nothing = "Nothing";
        private const float BlendSeconds = 0.12f;

        public static AnimatorController Build(string path, IReadOnlyList<MoveClip> moves)
        {
            AssetDatabase.DeleteAsset(path);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter(new AnimatorControllerParameter
            {
                name = Pace,
                type = AnimatorControllerParameterType.Float,
                defaultFloat = 1f
            });

            AnimatorStateMachine body = controller.layers[0].stateMachine;
            var states = new Dictionary<CharacterMove, AnimatorState>();
            foreach (MoveClip move in moves.Where(move => !move.IsForArms))
            {
                states.Add(move.Move, AddState(body, move));
            }

            foreach (MoveClip move in moves.Where(move => !move.IsForArms && move.Then != null))
            {
                FollowWith(states[move.Move], states[move.Then.Value]);
            }

            foreach (MoveClip move in moves.Where(move => move.IsForArms))
            {
                AddArmLayer(controller, move);
            }

            return controller;
        }

        private static void AddArmLayer(AnimatorController controller, MoveClip move)
        {
            var machine = new AnimatorStateMachine { name = move.Move.ToString(), hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(machine, controller);
            controller.AddLayer(new AnimatorControllerLayer
            {
                name = move.Move.ToString(),
                defaultWeight = 1f,
                avatarMask = move.Mask,
                stateMachine = machine
            });

            AnimatorState rest = machine.AddState(Nothing);
            machine.defaultState = rest;
            AnimatorState state = AddState(machine, move);
            if (!move.IsHeld)
            {
                FollowWith(state, rest);
            }
        }

        private static AnimatorState AddState(AnimatorStateMachine machine, MoveClip move)
        {
            AnimatorState state = machine.AddState(move.Move.ToString());
            state.motion = move.Clip;
            state.speed = move.Speed;
            if (move.Move == CharacterMove.Run)
            {
                state.speedParameter = Pace;
                state.speedParameterActive = true;
            }

            return state;
        }

        private static void FollowWith(AnimatorState state, AnimatorState next)
        {
            AnimatorStateTransition transition = state.AddTransition(next);
            transition.hasExitTime = true;
            transition.exitTime = 0.9f;
            transition.hasFixedDuration = true;
            transition.duration = BlendSeconds;
        }
    }
}
