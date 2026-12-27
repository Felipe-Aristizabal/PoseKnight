using System.Linq;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Editor.ArtBuilder.Environment;
using PoseKnight.Presentation.World;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder
{
    /// <summary>Writes the list from which the game takes its figures, roads and effects.</summary>
    public static class ArtSetFile
    {
        public static ArtSet Save(
            AssetFolder folder, string file, SharedArt shared, GameObject[] road, params Component[] figures)
        {
            ArtSet set = folder.Save(ScriptableObject.CreateInstance<ArtSet>(), file);
            AssetFolder.Fill(
                set,
                ("_knight", figures[0]),
                ("_raider", figures[1]),
                ("_mage", figures[2]),
                ("_flyer", figures[3]),
                ("_roadPieces", road.Cast<Object>().ToArray()),
                ("_roadPieceLength", RoadPieceFactory.Length),
                ("_bolt", shared.Bolt),
                ("_arrow", shared.Arrow),
                ("_swordHit", shared.SwordHit),
                ("_shieldHit", shared.ShieldHit),
                ("_arrowHit", shared.ArrowHit),
                ("_knightHit", shared.KnightHit));
            return set;
        }
    }
}
