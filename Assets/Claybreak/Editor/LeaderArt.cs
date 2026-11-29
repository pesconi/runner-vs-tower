using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Claybreak.Editor
{
    /// <summary>
    /// The crowd leader's outline (universo-bibopzi, 2026-11-29, user's direction: no crown; the leader is told from the crowd
    /// by its size and an outline of its own). For every shape the leader can wear, a copy of the mesh it draws
    /// (<see cref="WorldContent.ShapeDefinition.LeaderAsset"/>, or the crowd mesh) with the normals smoothed across hard edges
    /// (one normal per position, so the hull pushed along them has no crack at a seam) and only what the outline shader reads:
    /// positions, normals and the motion marks of UV2 (the spring, hands and key move with the body). Named
    /// <c>&lt;source&gt;Outline</c> beside the source in Generated/Units; it answers to its source's style class and budget
    /// (<see cref="SourceOfOutline"/>). The material is <c>Claybreak/LeaderOutline</c> with the instances keyword, GPU
    /// instancing and the crowd's motion (copied by <see cref="BibopziFaceArt.Apply"/>). Assets rewritten in place so
    /// references keep their ids.
    /// </summary>
    public static class LeaderArt
    {
        public const string OutlineShader = "Claybreak/LeaderOutline";
        public const string OutlineMaterialPath = UnitShapeAssets.Folder + "/LeaderOutline.mat";
        public const string OutlineSuffix = "Outline";

        /// <summary>
        /// Width of the rim as a share of the screen height: about 7 px on the OPPO's 2354 px (3.5 px on the half-size
        /// captures), thick enough to read at the front of 300 units, thin enough not to swallow the face.
        /// </summary>
        public const float OutlineWidth = 0.003f;

        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");

        /// <summary>The outline copy of <paramref name="source"/>.</summary>
        public static string OutlinePath(UnitShapeAssets.Entry source) => UnitShapeAssets.Folder + "/" + source.Id + OutlineSuffix + ".asset";

        /// <summary>The shape whose outline copy lives at <paramref name="path"/>, or null when it is not one.</summary>
        public static UnitShapeAssets.Entry SourceOfOutline(string path)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (!path.StartsWith(UnitShapeAssets.Folder + "/", StringComparison.Ordinal) || !name.EndsWith(OutlineSuffix, StringComparison.Ordinal))
            {
                return null;
            }

            string id = name.Substring(0, name.Length - OutlineSuffix.Length);
            foreach (UnitShapeAssets.Entry entry in UnitShapeAssets.All)
            {
                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return null;
        }

        /// <summary>The meshes the leader can draw: each shop shape's detailed level, or its crowd mesh.</summary>
        public static IEnumerable<UnitShapeAssets.Entry> LeaderSources()
        {
            var seen = new HashSet<string>();
            foreach (WorldContent.ShapeDefinition shape in WorldContent.Shapes)
            {
                UnitShapeAssets.Entry source = shape.LeaderAsset ?? shape.Asset;
                if (seen.Add(source.Id))
                {
                    yield return source;
                }
            }
        }

        /// <summary>The outline copies (after the shape meshes exist, before the catalog points at them) and the material.</summary>
        public static void BuildAssets()
        {
            foreach (UnitShapeAssets.Entry source in LeaderSources())
            {
                Mesh mesh = UnitShapeAssets.Load(source) ?? throw new InvalidOperationException("missing " + source.Path);
                SaveMesh(OutlineMesh(mesh), OutlinePath(source));
            }

            Shader shader = Shader.Find(OutlineShader) ?? throw new InvalidOperationException("missing " + OutlineShader);
            var material = AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, OutlineMaterialPath);
            }

            material.shader = shader;
            material.EnableKeyword(ToonShaderIds.InstancesKeyword);
            material.SetFloat(OutlineWidthId, OutlineWidth);
            material.SetColor(OutlineColorId, Color.white);
            material.enableInstancing = true; // the fallback route draws it with RenderMeshInstanced (RT-6t.11)
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The outline copy of <paramref name="source"/>: same vertices, triangles and UV2 marks; every vertex gets the
        /// normalized sum of the face normals of all the triangles at its position, each weighted by its angle there (welded
        /// within 0.1 mm), so the result does not depend on how the faces are split into triangles.
        /// </summary>
        public static Mesh OutlineMesh(Mesh source)
        {
            Vector3[] vertices = source.vertices;
            int[] triangles = source.triangles;
            var sums = new Dictionary<Vector3Int, Vector3>();
            Vector3Int Key(Vector3 p) => new Vector3Int(Mathf.RoundToInt(p.x * 1e4f), Mathf.RoundToInt(p.y * 1e4f), Mathf.RoundToInt(p.z * 1e4f));
            for (int t = 0; t < triangles.Length; t += 3)
            {
                Vector3 a = vertices[triangles[t]];
                Vector3 b = vertices[triangles[t + 1]];
                Vector3 c = vertices[triangles[t + 2]];
                Vector3 face = Vector3.Cross(b - a, c - a);
                if (face.sqrMagnitude < 1e-20f)
                {
                    continue;
                }

                face.Normalize();
                Vector3[] corner = { a, b, c };
                for (int k = 0; k < 3; k++)
                {
                    // Weighted by the triangle's angle at this corner: the sum does not depend on how a face is split.
                    Vector3 p = corner[k];
                    float angle = Vector3.Angle(corner[(k + 1) % 3] - p, corner[(k + 2) % 3] - p) * Mathf.Deg2Rad;
                    Vector3 weighted = face * angle;
                    Vector3Int key = Key(p);
                    sums[key] = sums.TryGetValue(key, out Vector3 sum) ? sum + weighted : weighted;
                }
            }

            Vector3[] fallback = source.normals;
            var normals = new Vector3[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 sum = sums.TryGetValue(Key(vertices[i]), out Vector3 s) ? s : Vector3.zero;
                normals[i] = sum.sqrMagnitude > 1e-12f ? sum.normalized : fallback.Length == vertices.Length ? fallback[i] : Vector3.up;
            }

            var mesh = new Mesh { name = source.name + OutlineSuffix };
            mesh.indexFormat = source.indexFormat;
            mesh.vertices = vertices;
            mesh.normals = normals;
            var marks = new List<Vector4>();
            source.GetUVs(1, marks);
            if (marks.Count == vertices.Length)
            {
                mesh.SetUVs(1, marks);
            }

            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            mesh.UploadMeshData(false);
            return mesh;
        }

        private static void SaveMesh(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }

            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
        }
    }
}
