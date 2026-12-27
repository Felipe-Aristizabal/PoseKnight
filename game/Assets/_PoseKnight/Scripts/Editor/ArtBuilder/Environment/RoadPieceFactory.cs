using System.Collections.Generic;
using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Editor.ArtBuilder.Meshes;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder.Environment
{
    /// <summary>Builds the pieces from which the endless road is laid.</summary>
    public sealed class RoadPieceFactory
    {
        public const float Length = 20f;

        private const int Count = 5;
        private const int Trees = 17;
        private const int SmallThings = 14;
        private const float FreeSide = 9.5f;
        private const float LastTree = 47f;

        private readonly EnvironmentKit _kit;
        private readonly Material _ground;

        public RoadPieceFactory(EnvironmentKit kit, Material ground)
        {
            _kit = kit;
            _ground = ground;
        }

        public GameObject[] Build(AssetFolder meshes, AssetFolder prefabs)
        {
            var pieces = new GameObject[Count];
            for (int i = 0; i < Count; i++)
            {
                pieces[i] = BuildPiece(meshes, prefabs, i);
            }

            return pieces;
        }

        private GameObject BuildPiece(AssetFolder meshes, AssetFolder prefabs, int number)
        {
            string name = $"Road{number + 1}";
            var piece = new GameObject(name);
            Mesh ground = meshes.Save(GroundMesh.Build("Ground", number, Length), name + "Ground.asset");
            Transform land = SharedArt.Model("Ground", ground, _ground, piece.transform);
            land.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            MeshCombiner blender = Plant(number);
            int part = 1;
            foreach ((Material material, Mesh mesh) in blender.Blend())
            {
                Mesh saved = meshes.Save(mesh, $"{name}Plants{part++}.asset");
                SharedArt.Model(material.name, saved, material, piece.transform);
            }

            return prefabs.SavePrefab(piece.transform).gameObject;
        }

        private MeshCombiner Plant(int number)
        {
            var random = new System.Random(100 + number);
            var blender = new MeshCombiner();
            for (int i = 0; i < Trees; i++)
            {
                // Trees stand closer together near the road, so they form an avenue and not a plantation.
                float side = i % 2 == 0 ? -1f : 1f;
                float x = side * (FreeSide + (Mathf.Pow(random.Range(0f, 1f), 1.4f) * (LastTree - FreeSide)));
                IReadOnlyList<GameObject> kinds = Mathf.Abs(x) < 15f ? _kit.NearTrees : _kit.FarTrees;
                Put(blender, random.Pick(kinds), x, random.Range(0f, Length), random.Range(0f, 360f), random.Range(0.8f, 1.25f), 0.1f);
            }

            for (int i = 0; i < SmallThings; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                Put(
                    blender,
                    _kit.SmallThings[i % _kit.SmallThings.Count],
                    side * random.Range(3.2f, 8.8f),
                    random.Range(0.5f, Length - 0.5f),
                    random.Range(0f, 360f),
                    random.Range(0.8f, 1.35f),
                    0f);
            }

            if (number < _kit.Landmarks.Count && _kit.Landmarks[number] != null)
            {
                EnvironmentKit.Landmark mark = _kit.Landmarks[number];
                Put(blender, mark.Thing, mark.X, Length / 2f, mark.Turn, mark.Size, 0.05f);
            }

            return blender;
        }

        private static void Put(MeshCombiner blender, GameObject thing, float x, float z, float turn, float size, float depth)
        {
            blender.Add(thing, Matrix4x4.TRS(
                new Vector3(x, GroundMesh.Height(x) - depth, z), Quaternion.Euler(0f, turn, 0f), Vector3.one * size));
        }
    }
}
