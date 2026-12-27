using System;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Editor.ArtBuilder.Characters;
using PoseKnight.Editor.ArtBuilder.Environment;
using PoseKnight.Editor.ArtBuilder.Meshes;
using PoseKnight.Presentation.World;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PoseKnight.Editor.ArtBuilder
{
    /// <summary>Builds the art that comes with the repository: everything here is made of our own triangles.</summary>
    public static class StandInArt
    {
        private const string Root = "Assets/_PoseKnight/";

        public static ArtSet Build()
        {
            var art = new AssetFolder(Root + "Art");
            var prefabs = new AssetFolder(Root + "Prefabs");
            var materials = new MaterialLibrary(art.Inside("Materials"));
            var shared = new SharedArt(art, prefabs, materials);
            GameObject[] road = BuildRoad(art.Inside("Environment"), prefabs.Inside("Environment"), materials.Solid);

            AssetFolder figures = prefabs.Inside("Characters");
            var dolls = new DollFactory(art.Inside("Characters"), figures, materials, shared);
            return ArtSetFile.Save(
                new AssetFolder(Root + "Data"),
                "StandInArt.asset",
                shared,
                road,
                figures.SavePrefab(dolls.Knight()),
                dolls.Raider(),
                dolls.Mage(),
                dolls.Flyer());
        }

        private static GameObject[] BuildRoad(AssetFolder art, AssetFolder prefabs, Material paint)
        {
            var samples = new GameObject("Samples").transform;
            GameObject Sample(Mesh mesh) => SharedArt.Model(mesh.name, mesh, paint, samples).gameObject;
            try
            {
                var kit = new EnvironmentKit
                {
                    NearTrees = Array.ConvertAll(new[] { NatureMeshes.Fir() }, Sample),
                    FarTrees = Array.ConvertAll(new[] { NatureMeshes.Oak(), NatureMeshes.Fir(), NatureMeshes.Poplar() }, Sample),
                    SmallThings = Array.ConvertAll(
                        new[] { NatureMeshes.Grass(), NatureMeshes.Flowers(), NatureMeshes.Bush(), NatureMeshes.Boulder() }, Sample),
                    Landmarks = new[]
                    {
                        new EnvironmentKit.Landmark(Sample(NatureMeshes.RuinedWall()), -6.4f, 14f),
                        new EnvironmentKit.Landmark(Sample(NatureMeshes.StandingStone()), 7.8f, 20f),
                        new EnvironmentKit.Landmark(Sample(NatureMeshes.Stump()), 4.6f)
                    }
                };
                return new RoadPieceFactory(kit, paint).Build(art.Inside("Road"), prefabs);
            }
            finally
            {
                Object.DestroyImmediate(samples.gameObject);
            }
        }
    }
}
