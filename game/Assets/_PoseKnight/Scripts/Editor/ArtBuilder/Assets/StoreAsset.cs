using System.IO;
using UnityEditor;
using Object = UnityEngine.Object;

namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>
    /// One file from a package of the Asset Store. Unity ships the identity of a file with its package, so it is the
    /// same on every computer, wherever the package lies in the project.
    /// </summary>
    public sealed class StoreAsset
    {
        private readonly string _package;
        private readonly string _guid;

        public StoreAsset(string package, string guid)
        {
            _package = package;
            _guid = guid;
        }

        public string Path => AssetDatabase.GUIDToAssetPath(_guid);

        public T Load<T>()
            where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(Path);
            return asset != null ? asset : throw new FileNotFoundException(
                $"The package \"{_package}\" is missing. Assets/ThirdParty/README.md tells where to get it.");
        }
    }
}
