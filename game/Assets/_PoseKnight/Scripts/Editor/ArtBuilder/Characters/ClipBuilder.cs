using System;
using UnityEditor;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>Writes a short animation clip from a few poses.</summary>
    public sealed class ClipBuilder
    {
        private readonly AnimationClip _clip;

        public ClipBuilder(string name, bool isLooping = false)
        {
            _clip = new AnimationClip { name = name, frameRate = 60f };
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(_clip);
            settings.loopTime = isLooping;
            AnimationUtility.SetAnimationClipSettings(_clip, settings);
        }

        public ClipBuilder Turn(string part, params (float Second, Vector3 Angles)[] poses)
        {
            return Animate(part, "localEulerAnglesRaw", poses);
        }

        public ClipBuilder Move(string part, params (float Second, Vector3 Place)[] poses)
        {
            return Animate(part, "m_LocalPosition", poses);
        }

        public AnimationClip Build()
        {
            return _clip;
        }

        private ClipBuilder Animate(string part, string property, (float Second, Vector3 Value)[] poses)
        {
            for (int axis = 0; axis < 3; axis++)
            {
                int current = axis;
                Keyframe[] keys = Array.ConvertAll(poses, pose => new Keyframe(pose.Second, pose.Value[current]));
                var curve = new AnimationCurve(keys);
                for (int i = 0; i < keys.Length; i++)
                {
                    AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                    AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto);
                }

                EditorCurveBinding binding = EditorCurveBinding.FloatCurve(
                    part, typeof(Transform), property + "." + "xyz"[axis]);
                AnimationUtility.SetEditorCurve(_clip, binding, curve);
            }

            return this;
        }
    }
}
