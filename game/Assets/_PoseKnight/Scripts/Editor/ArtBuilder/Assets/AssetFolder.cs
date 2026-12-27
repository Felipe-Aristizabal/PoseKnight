using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>Saves what the workshop makes. Building something again replaces it and keeps every reference to it.</summary>
    public sealed class AssetFolder
    {
        private readonly string _path;

        public AssetFolder(string path)
        {
            _path = path;
            Directory.CreateDirectory(path);
            AssetDatabase.ImportAsset(path);
        }

        public AssetFolder Inside(string name)
        {
            return new AssetFolder(PathOf(name));
        }

        public string PathOf(string file)
        {
            return _path + "/" + file;
        }

        public T Save<T>(T asset, string file)
            where T : Object
        {
            string path = PathOf(file);
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(asset, path);
                return asset;
            }

            asset.name = existing.name;
            EditorUtility.CopySerialized(asset, existing);
            Object.DestroyImmediate(asset);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        /// <summary>Saves a figure or a thing as a prefab and removes it from the scene.</summary>
        public T SavePrefab<T>(T part)
            where T : Component
        {
            GameObject root = part.gameObject;
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PathOf(root.name + ".prefab"));
            Object.DestroyImmediate(root);
            return saved.GetComponent<T>();
        }

        /// <summary>Fills the private fields that a designer would fill in the Inspector.</summary>
        public static void Fill(Object target, params (string Field, object Value)[] values)
        {
            using var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field)
                    ?? throw new ArgumentException($"{target.GetType().Name} has no field {field}.");
                switch (value)
                {
                    case float number:
                        property.floatValue = number;
                        break;
                    case int number:
                        property.intValue = number;
                        break;
                    case Color color:
                        property.colorValue = color;
                        break;
                    case Object reference:
                        property.objectReferenceValue = reference;
                        break;
                    case Object[] references:
                        property.arraySize = references.Length;
                        for (int i = 0; i < references.Length; i++)
                        {
                            property.GetArrayElementAtIndex(i).objectReferenceValue = references[i];
                        }

                        break;
                    default:
                        throw new ArgumentException($"{field} can not hold {value}.");
                }
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
