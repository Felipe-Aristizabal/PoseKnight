using System.IO;
using UnityEditor;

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
        }

        /// <summary>Needs the free packages that Assets/ThirdParty/README.md lists.</summary>
        [MenuItem("PoseKnight/Use the Asset Store art")]
        public static void UseStoreArt()
        {
            try
            {
                Selection.activeObject = StoreArt.Build();
                StoreSounds.Build();
                AssetDatabase.SaveAssets();
            }
            catch (FileNotFoundException missing)
            {
                EditorUtility.DisplayDialog("PoseKnight", missing.Message, "OK");
            }
        }
    }
}
