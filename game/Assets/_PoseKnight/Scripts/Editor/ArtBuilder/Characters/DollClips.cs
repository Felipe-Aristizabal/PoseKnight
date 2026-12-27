using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>The movements of the wooden figures. Bodies hop, arms swing.</summary>
    public static class DollClips
    {
        public const string Body = "Body";
        public const string RightArm = "Body/ArmR";
        public const string LeftArm = "Body/ArmL";

        public static AnimationClip Idle()
        {
            return new ClipBuilder("Idle", true)
                .Move(Body, (0f, Vector3.zero), (0.9f, Up(0.03f)), (1.8f, Vector3.zero))
                .Turn(Body, (0f, Roll(-1.5f)), (0.9f, Roll(1.5f)), (1.8f, Roll(-1.5f)))
                .Build();
        }

        public static AnimationClip Run()
        {
            return new ClipBuilder("Run", true)
                .Move(Body, (0f, Vector3.zero), (0.12f, Up(0.2f)), (0.24f, Vector3.zero), (0.36f, Up(0.2f)), (0.48f, Vector3.zero))
                .Turn(
                    Body,
                    (0f, new Vector3(8f, 0f, 0f)),
                    (0.12f, new Vector3(8f, 0f, -7f)),
                    (0.24f, new Vector3(8f, 0f, 0f)),
                    (0.36f, new Vector3(8f, 0f, 7f)),
                    (0.48f, new Vector3(8f, 0f, 0f)))
                .Build();
        }

        public static AnimationClip Hover()
        {
            return new ClipBuilder("Hover", true)
                .Move(Body, (0f, Vector3.zero), (0.25f, Up(0.12f)), (0.5f, Vector3.zero))
                .Turn(RightArm, (0f, Roll(28f)), (0.25f, Roll(-32f)), (0.5f, Roll(28f)))
                .Turn(LeftArm, (0f, new Vector3(0f, 180f, 28f)), (0.25f, new Vector3(0f, 180f, -32f)), (0.5f, new Vector3(0f, 180f, 28f)))
                .Build();
        }

        public static AnimationClip Hurt()
        {
            return new ClipBuilder("Hurt")
                .Turn(Body, (0f, Vector3.zero), (0.08f, new Vector3(-28f, 0f, 6f)), (0.4f, Vector3.zero))
                .Build();
        }

        public static AnimationClip Die()
        {
            return new ClipBuilder("Die")
                .Move(Body, (0f, Vector3.zero), (0.14f, Up(0.3f)), (0.45f, Up(0.18f)))
                .Turn(Body, (0f, Vector3.zero), (0.14f, new Vector3(-30f, 0f, 8f)), (0.45f, new Vector3(-88f, 0f, 14f)))
                .Build();
        }

        public static AnimationClip Victory()
        {
            return new ClipBuilder("Victory", true)
                .Move(Body, (0f, Vector3.zero), (0.22f, Up(0.35f)), (0.44f, Vector3.zero), (0.9f, Vector3.zero))
                .Turn(RightArm, (0f, new Vector3(-165f, 0f, 0f)), (0.44f, new Vector3(-150f, 0f, -20f)), (0.9f, new Vector3(-165f, 0f, 0f)))
                .Build();
        }

        /// <summary>From above the shoulder down to the other side.</summary>
        public static AnimationClip Slash()
        {
            return new ClipBuilder("Slash")
                .Turn(
                    RightArm,
                    (0f, new Vector3(-150f, 20f, 0f)),
                    (0.05f, new Vector3(-165f, 30f, 0f)),
                    (0.16f, new Vector3(-35f, -65f, 0f)),
                    (0.4f, new Vector3(-20f, 0f, 0f)))
                .Build();
        }

        /// <summary>The slower blow of an enemy: the arm goes up for a quarter of a second and then comes down.</summary>
        public static AnimationClip Strike()
        {
            return new ClipBuilder("Strike")
                .Turn(
                    RightArm,
                    (0f, new Vector3(-30f, 0f, 0f)),
                    (0.17f, new Vector3(-175f, 0f, 0f)),
                    (0.27f, new Vector3(-50f, 0f, 0f)),
                    (0.7f, new Vector3(-30f, 0f, 0f)))
                .Build();
        }

        public static AnimationClip Pounce()
        {
            return new ClipBuilder("Pounce")
                .Move(Body, (0f, Vector3.zero), (0.15f, new Vector3(0f, 0.2f, -0.3f)), (0.27f, new Vector3(0f, -0.2f, 0.5f)), (0.6f, Vector3.zero))
                .Build();
        }

        public static AnimationClip Block()
        {
            return new ClipBuilder("Block")
                .Turn(LeftArm, (0f, new Vector3(-30f, 0f, 0f)), (0.08f, new Vector3(-85f, 35f, 0f)), (0.6f, new Vector3(-80f, 35f, 0f)))
                .Build();
        }

        /// <summary>Both arms point to the side, because an archer stands sideways.</summary>
        public static AnimationClip Shoot()
        {
            return new ClipBuilder("Shoot")
                .Turn(LeftArm, (0f, Roll(-80f)), (0.05f, Roll(-90f)), (0.7f, Roll(-90f)))
                .Turn(
                    RightArm,
                    (0f, Roll(-60f)),
                    (0.05f, new Vector3(-30f, 0f, -80f)),
                    (0.14f, new Vector3(-30f, 0f, 60f)),
                    (0.7f, new Vector3(-30f, 0f, 40f)))
                .Build();
        }

        private static Vector3 Up(float height)
        {
            return new Vector3(0f, height, 0f);
        }

        private static Vector3 Roll(float degrees)
        {
            return new Vector3(0f, 0f, degrees);
        }
    }
}
