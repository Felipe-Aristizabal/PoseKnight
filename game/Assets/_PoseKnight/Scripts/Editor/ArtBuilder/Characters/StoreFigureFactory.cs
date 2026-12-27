using System;
using System.Collections.Generic;
using System.Linq;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Presentation.World.Characters;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>
    /// Dresses the figures of the Asset Store: our paint, our weapons, and only the movements that the game plays.
    /// </summary>
    public sealed class StoreFigureFactory
    {
        private readonly AssetFolder _folder;
        private readonly AssetFolder _prefabs;
        private readonly MaterialLibrary _materials;
        private readonly SharedArt _shared;
        private readonly Func<Material, Material> _paint;

        public StoreFigureFactory(
            AssetFolder folder, MaterialLibrary materials, SharedArt shared, Func<Material, Material> paint)
        {
            _folder = folder.Inside("Characters");
            _prefabs = _folder;
            _materials = materials;
            _shared = shared;
            _paint = paint;
        }

        public KnightView Knight()
        {
            Transform root = Take(StoreAssets.Hero.Model, "Knight");
            Animator animator = Animate(root, KnightMoves());
            Transform sword = ReplaceSword(root);
            Transform shield = ReplaceShield(root);
            Transform bow = AddBow(root);

            Transform spine = Part(root, "spine_01");
            Transform hand = Part(root, "hand_l");
            CharacterView view = FigureAssembly.AddView(
                root.gameObject,
                animator,
                FigureAssembly.Marker("AboveHead", Part(root, "head"), new Vector3(0f, 2.15f, 0f)),
                FigureAssembly.Marker("Chest", Part(root, "spine_03"), new Vector3(0f, 1.1f, 0.1f)),
                FigureAssembly.Marker("Hand", hand, hand.position));
            return _prefabs.SavePrefab(FigureAssembly.AddKnight(
                view, spine, Part(root, "neck_01"), sword, shield, bow, _shared, _materials));
        }

        public CharacterView Raider()
        {
            Transform root = Take(StoreAssets.Raider.Model, "Raider");
            Animator animator = Animate(root, new[]
            {
                Move(CharacterMove.Idle, StoreAssets.Raider.Idle),
                Move(CharacterMove.Run, StoreAssets.Raider.Run),
                new MoveClip(CharacterMove.Slash, Clip(StoreAssets.Raider.Attack)) { Speed = 2f, Then = CharacterMove.Run },
                Move(CharacterMove.Die, StoreAssets.Raider.Die)
            });
            Transform hand = Part(root, "Hand_R");
            return Finish(root, animator, Part(root, "Head"), 2.35f, Part(root, "Spine"), 1.25f, hand, hand.position);
        }

        public CharacterView Mage()
        {
            Transform root = Take(StoreAssets.Mage.Model, "Mage");
            Animator animator = Animate(root, new[]
            {
                Move(CharacterMove.Idle, StoreAssets.Mage.Idle),
                Move(CharacterMove.Run, StoreAssets.Mage.Run),
                new MoveClip(CharacterMove.Slash, Clip(StoreAssets.Mage.Attack)) { Speed = 1.5f, Then = CharacterMove.Idle },
                Move(CharacterMove.Die, StoreAssets.Mage.Die)
            });
            Transform hand = Part(root, "Hand_R");
            Vector3 tip = hand.position + (Vector3.up * 0.6f);
            return Finish(root, animator, Part(root, "Head"), 2.2f, Part(root, "Spine"), 1.05f, hand, tip);
        }

        public CharacterView Flyer()
        {
            const float size = 1.2f;
            Transform root = new GameObject("Flyer").transform;
            Transform beast = Take(StoreAssets.Flyer.Model, "Beholder");
            beast.SetParent(root, false);
            beast.localScale = Vector3.one * size;

            // This one floats high above its own feet. The game wants to say itself how high it flies.
            Transform body = Part(beast, "Body");
            beast.localPosition = Vector3.up * (0.5f - body.position.y);
            Animator animator = Animate(beast, new[]
            {
                Move(CharacterMove.Idle, StoreAssets.Flyer.Idle),
                Move(CharacterMove.Run, StoreAssets.Flyer.Idle),
                new MoveClip(CharacterMove.Slash, Clip(StoreAssets.Flyer.Attack)) { Speed = 1.4f, Then = CharacterMove.Run },
                Move(CharacterMove.Die, StoreAssets.Flyer.Die)
            });
            return Finish(root, animator, body, 1.35f, body, 0.5f, body, body.position);
        }

        private MoveClip[] KnightMoves()
        {
            AvatarMask swordArm = Mask(
                "SwordArm", AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.RightFingers, AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head);
            AvatarMask shieldArm = Mask("ShieldArm", AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.LeftFingers);
            AvatarMask bothArms = Mask(
                "BothArms",
                AvatarMaskBodyPart.LeftArm,
                AvatarMaskBodyPart.LeftFingers,
                AvatarMaskBodyPart.RightArm,
                AvatarMaskBodyPart.RightFingers,
                AvatarMaskBodyPart.Body,
                AvatarMaskBodyPart.Head);
            return new[]
            {
                Move(CharacterMove.Idle, StoreAssets.Hero.Idle),
                Move(CharacterMove.Run, StoreAssets.Hero.Run),
                new MoveClip(CharacterMove.Hurt, Clip(StoreAssets.Hero.Hurt)) { Then = CharacterMove.Run },
                Move(CharacterMove.Die, StoreAssets.Hero.Die),
                Move(CharacterMove.Victory, StoreAssets.Hero.Victory),
                new MoveClip(CharacterMove.Slash, Clip(StoreAssets.Hero.Slash)) { IsForArms = true, Mask = swordArm },
                new MoveClip(CharacterMove.Block, Clip(StoreAssets.Hero.Block)) { IsForArms = true, Mask = shieldArm, IsHeld = true },
                new MoveClip(CharacterMove.Shoot, Clip(StoreAssets.Hero.Shoot)) { IsForArms = true, Mask = bothArms }
            };
        }

        // Their blade points down in its own space, ours points up.
        private Transform ReplaceSword(Transform root)
        {
            Transform old = Part(root, "PolyartSword");
            Transform sword = SharedArt.Model("Sword", _shared.Sword, _materials.Solid, old.parent);
            sword.localPosition = old.localPosition;
            sword.localRotation = old.localRotation * Quaternion.Euler(180f, 0f, 0f);
            Object.DestroyImmediate(old.gameObject);
            return sword;
        }

        // A round shield has no top, ours has: it is found in the pose in which the knight stands still.
        private Transform ReplaceShield(Transform root)
        {
            Transform old = Part(root, "PolyartShield");
            Transform shield = SharedArt.Model("CarriedShield", _shared.Shield, _materials.Solid, old.parent);
            shield.localScale = Vector3.one * 0.75f;
            Vector3 middle = old.GetComponent<MeshFilter>().sharedMesh.bounds.center;
            InPose(root, StoreAssets.Hero.Idle, 0f, () => shield.SetPositionAndRotation(
                old.TransformPoint(middle), Quaternion.LookRotation(old.forward, Vector3.up)));
            Object.DestroyImmediate(old.gameObject);
            return shield;
        }

        // The bow stands upright and looks from one hand to the other when the string is drawn.
        private Transform AddBow(Transform root)
        {
            Transform left = Part(root, "hand_l");
            Transform right = Part(root, "hand_r");
            Transform bow = SharedArt.Model("Bow", _shared.Bow, _materials.Solid, left);
            InPose(root, StoreAssets.Hero.Shoot, 0f, () => bow.SetPositionAndRotation(
                left.TransformPoint(new Vector3(-0.1f, 0f, 0f)), Quaternion.LookRotation(left.position - right.position, Vector3.up)));
            return bow;
        }

        private static void InPose(Transform root, StoreAsset clip, float second, Action measure)
        {
            AnimationMode.StartAnimationMode();
            AnimationMode.BeginSampling();
            AnimationMode.SampleAnimationClip(root.gameObject, Clip(clip), second);
            AnimationMode.EndSampling();
            measure();
            AnimationMode.StopAnimationMode();
        }

        private CharacterView Finish(
            Transform root, Animator animator, Transform head, float top, Transform chest, float middle, Transform hand, Vector3 grip)
        {
            CharacterView view = FigureAssembly.AddView(
                root.gameObject,
                animator,
                FigureAssembly.Marker("AboveHead", head, new Vector3(0f, top, 0f)),
                FigureAssembly.Marker("Chest", chest, new Vector3(0f, middle, 0f)),
                FigureAssembly.Marker("Hand", hand, grip));
            return _prefabs.SavePrefab(view);
        }

        /// <summary>A copy of a figure without anything that only its own demo needs.</summary>
        private Transform Take(StoreAsset model, string name)
        {
            GameObject figure = Object.Instantiate(model.Load<GameObject>());
            figure.name = name;
            foreach (Collider collider in figure.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(collider);
            }

            foreach (Renderer renderer in figure.GetComponentsInChildren<Renderer>(true))
            {
                renderer.sharedMaterials = Array.ConvertAll(renderer.sharedMaterials, material => _paint(material));
            }

            return figure.transform;
        }

        private Animator Animate(Transform figure, IReadOnlyList<MoveClip> moves)
        {
            AnimatorController controller = AnimatorFactory.Build(_folder.PathOf(figure.name + ".controller"), moves);
            var animator = figure.GetComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            return animator;
        }

        private AvatarMask Mask(string name, params AvatarMaskBodyPart[] parts)
        {
            var mask = new AvatarMask { name = name };
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, parts.Contains((AvatarMaskBodyPart)i));
            }

            return _folder.Save(mask, name + ".mask");
        }

        private static MoveClip Move(CharacterMove move, StoreAsset clip)
        {
            return new MoveClip(move, Clip(clip));
        }

        private static AnimationClip Clip(StoreAsset clip)
        {
            return clip.Load<AnimationClip>();
        }

        private static Transform Part(Transform figure, string name)
        {
            return figure.GetComponentsInChildren<Transform>(true).First(part => part.name == name);
        }
    }
}
