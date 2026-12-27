using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace PoseKnight.Editor.ArtBuilder.Meshes
{
    /// <summary>
    /// Melts many small things into one mesh for each material. A piece of the road with thirty trees and bushes
    /// then costs as much as one model.
    /// </summary>
    public sealed class MeshCombiner
    {
        private readonly Dictionary<Material, Heap> _heaps = new Dictionary<Material, Heap>();

        public void Add(GameObject prop, Matrix4x4 place)
        {
            var lod = prop.GetComponentInChildren<LODGroup>(true);
            IEnumerable<Renderer> renderers = lod != null
                ? lod.GetLODs()[0].renderers
                : prop.GetComponentsInChildren<Renderer>(true);
            Matrix4x4 toProp = Matrix4x4.Translate(-prop.transform.position);
            foreach (Renderer renderer in renderers.Where(renderer => renderer is MeshRenderer))
            {
                Mesh mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                Matrix4x4 toPiece = place * toProp * renderer.transform.localToWorldMatrix;

                // This also reads meshes that a package marked as not readable.
                using Mesh.MeshDataArray data = MeshUtility.AcquireReadOnlyMeshData(mesh);
                for (int part = 0; part < mesh.subMeshCount; part++)
                {
                    HeapFor(renderer.sharedMaterials[Mathf.Min(part, renderer.sharedMaterials.Length - 1)])
                        .Add(data[0], part, toPiece);
                }
            }
        }

        public IEnumerable<(Material Material, Mesh Mesh)> Blend()
        {
            return _heaps.Select(heap => (heap.Key, heap.Value.ToMesh()));
        }

        private Heap HeapFor(Material material)
        {
            if (!_heaps.TryGetValue(material, out Heap heap))
            {
                heap = new Heap();
                _heaps.Add(material, heap);
            }

            return heap;
        }

        private sealed class Heap
        {
            private readonly List<Vector3> _positions = new List<Vector3>();
            private readonly List<Vector3> _normals = new List<Vector3>();
            private readonly List<Vector2> _uvs = new List<Vector2>();
            private readonly List<Color32> _colors = new List<Color32>();
            private readonly List<int> _corners = new List<int>();
            private bool _hasUvs;
            private bool _hasColors;

            public void Add(Mesh.MeshData data, int part, Matrix4x4 place)
            {
                int count = data.vertexCount;
                using var positions = new NativeArray<Vector3>(count, Allocator.Temp);
                using var normals = new NativeArray<Vector3>(count, Allocator.Temp);
                using var uvs = new NativeArray<Vector2>(count, Allocator.Temp);
                using var colors = new NativeArray<Color>(count, Allocator.Temp);
                using var corners = new NativeArray<int>(data.GetSubMesh(part).indexCount, Allocator.Temp);
                data.GetVertices(positions);
                data.GetNormals(normals);
                data.GetIndices(corners, part);
                bool hasUvs = data.HasVertexAttribute(VertexAttribute.TexCoord0);
                bool hasColors = data.HasVertexAttribute(VertexAttribute.Color);
                _hasUvs |= hasUvs;
                _hasColors |= hasColors;
                if (hasUvs)
                {
                    data.GetUVs(0, uvs);
                }

                if (hasColors)
                {
                    data.GetColors(colors);
                }

                // Only the corners that this part of the mesh uses.
                Matrix4x4 forNormals = place.inverse.transpose;
                var known = new Dictionary<int, int>();
                foreach (int corner in corners)
                {
                    if (!known.TryGetValue(corner, out int index))
                    {
                        index = _positions.Count;
                        known.Add(corner, index);
                        _positions.Add(place.MultiplyPoint3x4(positions[corner]));
                        _normals.Add(forNormals.MultiplyVector(normals[corner]).normalized);
                        _uvs.Add(hasUvs ? uvs[corner] : Vector2.zero);
                        _colors.Add(hasColors ? colors[corner] : Color.white);
                    }

                    _corners.Add(index);
                }
            }

            public Mesh ToMesh()
            {
                var mesh = new Mesh();
                if (_positions.Count > ushort.MaxValue)
                {
                    mesh.indexFormat = IndexFormat.UInt32;
                }

                mesh.SetVertices(_positions);
                mesh.SetNormals(_normals);
                if (_hasUvs)
                {
                    mesh.SetUVs(0, _uvs);
                }

                if (_hasColors)
                {
                    mesh.SetColors(_colors);
                }

                mesh.SetTriangles(_corners, 0);
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
