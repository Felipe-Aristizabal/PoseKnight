using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Presentation.World.Characters;
using UnityEngine;
using UnityEngine.Rendering;

namespace PoseKnight.Editor.ArtBuilder.Characters
{
    /// <summary>The last steps that all figures have in common, wherever their body comes from.</summary>
    public static class FigureAssembly
    {
        /// <summary>An empty point that moves with a part of the figure.</summary>
        public static Transform Marker(string name, Transform part, Vector3 worldPlace)
        {
            Transform marker = new GameObject(name).transform;
            marker.SetParent(part, false);
            marker.position = worldPlace;
            return marker;
        }

        public static CharacterView AddView(
            GameObject figure, Animator animator, Transform head, Transform chest, Transform hand)
        {
            var view = figure.AddComponent<CharacterView>();
            AssetFolder.Fill(view, ("_animator", animator), ("_head", head), ("_chest", chest), ("_hand", hand));
            return view;
        }

        /// <summary>Gives a figure the abilities of the player's knight. The things in its hands are already there.</summary>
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
            trail.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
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
    }
}
