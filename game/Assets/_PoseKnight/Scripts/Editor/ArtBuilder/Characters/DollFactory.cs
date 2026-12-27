using System.Collections.Generic;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Editor.ArtBuilder.Meshes;
using PoseKnight.Presentation.World.Characters;
using UnityEditor.Animations;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>Carves the wooden figures that stand in for the characters of the Asset Store.</summary>
    public sealed class DollFactory
    {
        private readonly AssetFolder _art;
        private readonly AssetFolder _prefabs;
        private readonly MaterialLibrary _materials;
        private readonly SharedArt _shared;
        private readonly Dictionary<CharacterMove, AnimationClip> _clips = new Dictionary<CharacterMove, AnimationClip>();

        public DollFactory(AssetFolder art, AssetFolder prefabs, MaterialLibrary materials, SharedArt shared)
        {
            _art = art;
            _prefabs = prefabs;
            _materials = materials;
            _shared = shared;
            _clips[CharacterMove.Idle] = SaveClip(DollClips.Idle());
            _clips[CharacterMove.Run] = SaveClip(DollClips.Run());
            _clips[CharacterMove.Hurt] = SaveClip(DollClips.Hurt());
            _clips[CharacterMove.Die] = SaveClip(DollClips.Die());
            _clips[CharacterMove.Victory] = SaveClip(DollClips.Victory());
            _clips[CharacterMove.Slash] = SaveClip(DollClips.Slash());
            _clips[CharacterMove.Block] = SaveClip(DollClips.Block());
            _clips[CharacterMove.Shoot] = SaveClip(DollClips.Shoot());
        }

        public KnightView Knight()
        {
            AnimatorController animator = AnimatorFactory.Build(_art.PathOf("Knight.controller"), new[]
            {
                Move(CharacterMove.Idle),
                Move(CharacterMove.Run),
                new MoveClip(CharacterMove.Hurt, _clips[CharacterMove.Hurt]) { Then = CharacterMove.Run },
                Move(CharacterMove.Die),
                Move(CharacterMove.Victory),
                new MoveClip(CharacterMove.Slash, _clips[CharacterMove.Slash]) { IsForArms = true },
                new MoveClip(CharacterMove.Block, _clips[CharacterMove.Block]) { IsForArms = true, IsHeld = true },
                new MoveClip(CharacterMove.Shoot, _clips[CharacterMove.Shoot]) { IsForArms = true }
            });
            Mesh arm = SaveMesh(DollMeshes.Arm("KnightArm", Palette.Steel, Palette.SteelShade, 0.42f, 0.11f));
            Doll doll = Build("Knight", animator, DollMeshes.KnightBody(), DollMeshes.KnightHead(), 1.14f, arm, new Vector3(0.36f, 1f, 0f));
            Transform sword = SharedArt.Model("Sword", _shared.Sword, _materials.Solid, doll.RightArm);
            sword.localPosition = new Vector3(0f, -0.47f, 0f);
            sword.localRotation = Quaternion.Euler(70f, 0f, 0f);
            Transform carried = SharedArt.Model("CarriedShield", _shared.Shield, _materials.Solid, doll.LeftArm);
            carried.localPosition = new Vector3(-0.12f, -0.3f, 0f);
            carried.localRotation = Quaternion.Euler(0f, -90f, 0f);
            carried.localScale = Vector3.one * 0.75f;
            Transform bow = SharedArt.Model("Bow", _shared.Bow, _materials.Solid, doll.LeftArm);
            bow.localPosition = new Vector3(0f, -0.47f, 0f);
            bow.localRotation = Quaternion.Euler(90f, 0f, 0f);

            CharacterView character = Finish(doll, headTop: 0.95f, hand: doll.LeftArm, handPlace: Vector3.down * 0.47f);
            return AddKnight(character, doll.Body, doll.Head, sword, carried, bow, _shared, _materials);
        }

        public CharacterView Raider()
        {
            AnimatorController animator = EnemyAnimator("Raider", _clips[CharacterMove.Run], SaveClip(DollClips.Strike()));
            Mesh arm = SaveMesh(DollMeshes.Arm("RaiderArm", Palette.Goblin, Palette.Goblin, 0.46f, 0.17f));
            Doll doll = Build("Raider", animator, DollMeshes.RaiderBody(), DollMeshes.RaiderHead(), 1.16f, arm, new Vector3(0.5f, 1f, 0f));
            Transform axe = SharedArt.Model("Axe", SaveMesh(DollMeshes.Axe()), _materials.Solid, doll.RightArm);
            axe.localPosition = new Vector3(0f, -0.52f, 0f);
            axe.localRotation = Quaternion.Euler(70f, 0f, 0f);
            axe.localScale = Vector3.one * 1.3f;
            return _prefabs.SavePrefab(Finish(doll, 0.75f, doll.RightArm, Vector3.down * 0.5f));
        }

        public CharacterView Mage()
        {
            AnimatorController animator = EnemyAnimator("Mage", _clips[CharacterMove.Run], SaveClip(DollClips.Strike()));
            Mesh arm = SaveMesh(DollMeshes.Arm("MageArm", Palette.SpellShade, Palette.White, 0.4f, 0.13f));
            Doll doll = Build("Mage", animator, DollMeshes.MageBody(), DollMeshes.MageHead(), 1.28f, arm, new Vector3(0.36f, 1.1f, 0f));
            Transform staff = SharedArt.Model("Staff", SaveMesh(DollMeshes.Staff()), _materials.Solid, doll.RightArm);
            staff.localPosition = new Vector3(0f, -0.45f, 0f);
            staff.localRotation = Quaternion.Euler(40f, 0f, 0f);
            return _prefabs.SavePrefab(Finish(doll, 1.15f, staff, Vector3.up * 1.12f));
        }

        public CharacterView Flyer()
        {
            AnimationClip hover = SaveClip(DollClips.Hover());
            AnimatorController animator = EnemyAnimator("Flyer", hover, SaveClip(DollClips.Pounce()), hover);
            Mesh wing = SaveMesh(DollMeshes.Wing());
            Doll doll = Build("Flyer", animator, DollMeshes.FlyerBody(), null, 0.9f, wing, new Vector3(0.36f, 0.55f, -0.05f));
            doll.LeftArm.localRotation = Quaternion.Euler(0f, 180f, 0f);
            return _prefabs.SavePrefab(Finish(doll, 0.35f, doll.Body, new Vector3(0f, 0.5f, 0.4f)));
        }

        /// <summary>Gives a figure the abilities of the player's knight and saves it.</summary>
        public static KnightView AddKnight(
            CharacterView character,
            Transform spine,
            Transform neck,
            Transform sword,
            Transform carriedShield,
            Transform bow,
            SharedArt shared,
            MaterialLibrary materials)
        {
            Transform root = character.transform;
            Transform raised = SharedArt.Model("RaisedShield", shared.Shield, materials.Solid, root);
            raised.localPosition = new Vector3(-0.18f, 1.05f, 0.62f);
            raised.localScale = Vector3.one * 1.35f;
            raised.gameObject.SetActive(false);
            bow.gameObject.SetActive(false);

            Transform trail = SharedArt.Model("SwordTrail", null, materials.Flat, root);
            trail.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var sweep = trail.gameObject.AddComponent<BladeTrail>();
            AssetFolder.Fill(sweep, ("_blade", sword), ("_inner", Palette.Vermilion), ("_outer", Palette.White));

            var turn = root.gameObject.AddComponent<ArcherTurn>();
            AssetFolder.Fill(turn, ("_spine", spine), ("_neck", neck));
            var knight = root.gameObject.AddComponent<KnightView>();
            AssetFolder.Fill(
                knight,
                ("_character", character),
                ("_sword", sword.gameObject),
                ("_carriedShield", carriedShield.gameObject),
                ("_raisedShield", raised.gameObject),
                ("_bow", bow.gameObject),
                ("_archerTurn", turn),
                ("_swordTrail", sweep));
            return knight;
        }

        private MoveClip Move(CharacterMove move)
        {
            return new MoveClip(move, _clips[move]);
        }

        private AnimatorController EnemyAnimator(string name, AnimationClip run, AnimationClip attack, AnimationClip idle = null)
        {
            CharacterMove rest = name == "Mage" ? CharacterMove.Idle : CharacterMove.Run;
            return AnimatorFactory.Build(_art.PathOf(name + ".controller"), new[]
            {
                new MoveClip(CharacterMove.Idle, idle != null ? idle : _clips[CharacterMove.Idle]),
                new MoveClip(CharacterMove.Run, run),
                new MoveClip(CharacterMove.Slash, attack) { Then = rest },
                Move(CharacterMove.Die)
            });
        }

        private Doll Build(
            string name, AnimatorController animator, Mesh body, Mesh head, float neck, Mesh arm, Vector3 shoulder)
        {
            var root = new GameObject(name, typeof(Animator));
            root.GetComponent<Animator>().runtimeAnimatorController = animator;
            var doll = new Doll { Root = root.transform };
            doll.Body = SharedArt.Model("Body", SaveMesh(body), _materials.Solid, root.transform);
            doll.Head = new GameObject("Head").transform;
            doll.Head.SetParent(doll.Body, false);
            doll.Head.localPosition = Vector3.up * neck;
            if (head != null)
            {
                SharedArt.Model("Helmet", SaveMesh(head), _materials.Solid, doll.Head);
            }

            doll.RightArm = SharedArt.Model("ArmR", arm, _materials.Solid, doll.Body);
            doll.RightArm.localPosition = shoulder;
            doll.RightArm.localRotation = Quaternion.Euler(-30f, 0f, 0f);
            doll.LeftArm = SharedArt.Model("ArmL", arm, _materials.Solid, doll.Body);
            doll.LeftArm.localPosition = new Vector3(-shoulder.x, shoulder.y, shoulder.z);
            doll.LeftArm.localRotation = Quaternion.Euler(-30f, 0f, 0f);
            return doll;
        }

        private static CharacterView Finish(Doll doll, float headTop, Transform hand, Vector3 handPlace)
        {
            var view = doll.Root.gameObject.AddComponent<CharacterView>();
            AssetFolder.Fill(
                view,
                ("_animator", doll.Root.GetComponent<Animator>()),
                ("_head", Marker("AboveHead", doll.Head, Vector3.up * headTop)),
                ("_chest", Marker("Chest", doll.Body, Vector3.up * (doll.Head.localPosition.y * 0.75f))),
                ("_hand", Marker("Hand", hand, handPlace)));
            return view;
        }

        /// <summary>An empty point that moves with a part of the figure.</summary>
        public static Transform Marker(string name, Transform parent, Vector3 place)
        {
            Transform marker = new GameObject(name).transform;
            marker.SetParent(parent, false);
            marker.localPosition = place;
            return marker;
        }

        private Mesh SaveMesh(Mesh mesh)
        {
            return _art.Save(mesh, mesh.name + ".asset");
        }

        private AnimationClip SaveClip(AnimationClip clip)
        {
            return _art.Save(clip, clip.name + ".anim");
        }

        private sealed class Doll
        {
            public Transform Root;
            public Transform Body;
            public Transform Head;
            public Transform RightArm;
            public Transform LeftArm;
        }
    }
}
