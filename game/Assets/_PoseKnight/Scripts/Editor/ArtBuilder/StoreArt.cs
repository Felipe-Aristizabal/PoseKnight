using System;
using System.Collections.Generic;
using System.Linq;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Editor.ArtBuilder.Characters;
using PoseKnight.Editor.ArtBuilder.Environment;
using PoseKnight.Editor.ArtBuilder.Meshes;
using PoseKnight.Presentation.World;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoseKnight.Editor.ArtBuilder
{
    /// <summary>
    /// Builds the full art from free packages of the Asset Store. Their licence does not allow the files in a public
    /// repository, so everything made from them stays in Assets/ThirdParty, which Git ignores. The game looks for the
    /// result when it starts and takes the stand-in art if there is none.
    /// </summary>
    public static class StoreArt
    {
        public const string Root = "Assets/ThirdParty/";

        public static ArtSet Build()
        {
            var folder = new AssetFolder(Root + "Generated");
            AssetFolder paints = folder.Inside("Materials");
            var materials = new MaterialLibrary(paints);
            var shared = new SharedArt(folder, folder, materials);
            var known = new Dictionary<Material, Material>();
            Material Paint(Material original)
            {
                if (!known.TryGetValue(original, out Material paint))
                {
                    // Several packages use the same names, so a part of the identity keeps them apart.
                    string id = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(original)).Substring(0, 6);
                    paint = paints.Save(MaterialLibrary.For(original), $"{original.name}_{id}.mat");
                    known.Add(original, paint);
                }

                return paint;
            }

            GameObject[] road = BuildRoad(folder.Inside("Road"), materials.Solid, Paint);
            var figures = new StoreFigureFactory(folder, materials, shared, Paint);
            return ArtSetFile.Save(
                new AssetFolder(Root + "Resources"),
                "StoreArt.asset",
                shared,
                road,
                figures.Knight(),
                figures.Raider(),
                figures.Mage(),
                figures.Flyer());
        }

        private static GameObject[] BuildRoad(AssetFolder folder, Material ground, Func<Material, Material> paint)
        {
            var samples = new GameObject("Samples").transform;
            GameObject Sample(StoreAsset thing)
            {
                GameObject sample = Object.Instantiate(thing.Load<GameObject>(), samples);
                foreach (Renderer renderer in sample.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(paint).ToArray();
                }

                return sample;
            }

            try
            {
                var kit = new EnvironmentKit
                {
                    NearTrees = new[] { Sample(StoreAssets.Nature.SmallTree) },
                    FarTrees = new[]
                    {
                        Sample(StoreAssets.Nature.SmallTree),
                        Sample(StoreAssets.Nature.RoundTree),
                        Sample(StoreAssets.Nature.TallTree),
                        Sample(StoreAssets.Nature.Oak)
                    },
                    SmallThings = new[]
                    {
                        Sample(StoreAssets.Nature.Grass),

                        // The flowers of the package are pink, a colour that is not in our palette.
                        SharedArt.Model("Flowers", NatureMeshes.Flowers(), ground, samples).gameObject,
                        Sample(StoreAssets.Nature.Bush),
                        Sample(StoreAssets.Nature.Stone)
                    },
                    Landmarks = new[]
                    {
                        new EnvironmentKit.Landmark(Sample(StoreAssets.Nature.Ruin), -6.2f, 12f),
                        new EnvironmentKit.Landmark(Sample(StoreAssets.Nature.Rock), 8.5f, 40f, 0.8f),
                        new EnvironmentKit.Landmark(Sample(StoreAssets.Nature.Stump), 4.6f)
                    }
                };
                return new RoadPieceFactory(kit, ground).Build(folder, folder);
            }
            finally
            {
                Object.DestroyImmediate(samples.gameObject);
            }
        }
    }
}
