using UnityEditor;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder
{
    /// <summary>The menu "PoseKnight" of the editor.</summary>
    public static class ArtMenu
    {
        [MenuItem("PoseKnight/Build the stand-in art")]
        public static void BuildStandInArt()
        {
            Selection.activeObject = StandInArt.Build();
            AssetDatabase.SaveAssets();
            Debug.Log("The stand-in art is ready.");
        }
    }
}
