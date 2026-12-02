using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// D42.3: the Scrap King's sheet as game assets - the texture import, one quad per drawing (its cell of the sheet) and
    /// the material (Claybreak/StickerBoard). The sheet and its layout come from Tools/art/rei_atlas.py (our own Blender
    /// photos); the scene builder stands the quads up as the body of <see cref="TowerKind.ScrapKing"/>.
    /// </summary>
    public static class ScrapKingArt
    {
        public const string SheetPath = "Assets/Claybreak/Content/Style/ScrapKing.png";
        public const string LayoutPath = "Assets/Claybreak/Content/Style/ScrapKing.json";
        public const string MaterialPath = StickerArt.Folder + "/ScrapKing.mat";
        public const string ShaderName = "Claybreak/StickerBoard";

        /// <summary>Height of the whole drawing (the smoke included) on the track, meters: as tall as the towers.</summary>
        public const float Height = 12.5f;

        public static readonly string[] OpeningPaths =
        {
            "Assets/Claybreak/Content/Style/Opening1.png", "Assets/Claybreak/Content/Style/Opening2.png",
            "Assets/Claybreak/Content/Style/Opening3.png",
        };

        [Serializable]
        public sealed class Layout
        {
            public int size, columns, rows;
            public string[] states;
            public float u1, v1, ground, aspect;
        }

        public static string MeshPath(int state) => $"{StickerArt.Folder}/ScrapKing{(ScrapKingState)state}.asset";

        public static Mesh LoadMesh(int state) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(state));

        public static Material LoadMaterial() => AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);

        public static Layout ReadLayout() => JsonUtility.FromJson<Layout>(File.ReadAllText(LayoutPath));

        public static int StateCount => Enum.GetValues(typeof(ScrapKingState)).Length;

        public static string LayoutProblem(Layout layout)
        {
            return layout == null || layout.states == null || layout.states.Length != StateCount
                || layout.columns * layout.rows < StateCount || layout.u1 <= 0f || layout.v1 <= 0f || layout.aspect <= 0f
                ? $"{LayoutPath} does not describe {StateCount} drawings (run Tools/art/rei_atlas.py)" : null;
        }

        public static void Build()
        {
            ToonLabBuilder.EnsureFolder(StickerArt.Folder);
            ConfigureSheet();
            foreach (string path in OpeningPaths)
            {
                ConfigureSprite(path);
            }

            Layout layout = ReadLayout();
            string problem = LayoutProblem(layout);
            if (problem != null)
            {
                throw new InvalidOperationException(problem);
            }

            for (int state = 0; state < StateCount; state++)
            {
                ToonLabBuilder.SaveMesh(Quad(layout, state), MeshPath(state));
            }

            Shader shader = Shader.Find(ShaderName) ?? throw new InvalidOperationException("missing " + ShaderName);
            Material material = LoadMaterial();
            if (material == null)
            {
                material = new Material(shader) { name = "ScrapKing" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }

            material.shader = shader;
            material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath));
            material.SetFloat("_Cutoff", 0.5f);
            material.SetFloat("_Flash", 0f);
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The quad of one drawing: its cell of the sheet (rows from the top), standing on the ground line of the photo,
        /// facing the run (-Z).
        /// </summary>
        public static Mesh Quad(Layout layout, int state)
        {
            float cellU = 1f / layout.columns;
            float cellV = 1f / layout.rows;
            float u0 = (state % layout.columns) * cellU;
            float v0 = 1f - (state / layout.columns + 1) * cellV;
            float width = Height * layout.aspect;
            float below = Height * layout.ground / layout.v1;
            var mesh = new Mesh { name = "ScrapKing" + (ScrapKingState)state };
            mesh.vertices = new[]
            {
                new Vector3(-width * 0.5f, -below, 0f), new Vector3(width * 0.5f, -below, 0f),
                new Vector3(width * 0.5f, Height - below, 0f), new Vector3(-width * 0.5f, Height - below, 0f),
            };
            mesh.uv = new[]
            {
                new Vector2(u0, v0), new Vector2(u0 + cellU * layout.u1, v0), new Vector2(u0 + cellU * layout.u1, v0 + cellV * layout.v1),
                new Vector2(u0, v0 + cellV * layout.v1),
            };
            mesh.triangles = new[] { 0, 3, 2, 0, 2, 1 };
            mesh.RecalculateBounds();
            mesh.UploadMeshData(false);
            return mesh;
        }

        /// <summary>What is wrong with the generated assets (empty when the scene can stand the Scrap King up).</summary>
        public static List<string> Problems()
        {
            var problems = new List<string>();
            if (!File.Exists(LayoutPath) || AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath) == null)
            {
                problems.Add($"missing {SheetPath} or its layout (run Tools/art/rei_atlas.py)");
                return problems;
            }

            string layoutProblem = LayoutProblem(ReadLayout());
            if (layoutProblem != null)
            {
                problems.Add(layoutProblem);
            }

            Material material = LoadMaterial();
            if (material == null || material.shader == null || material.shader.name != ShaderName
                || material.GetTexture("_MainTex") == null)
            {
                problems.Add($"{MaterialPath} must draw the sheet with {ShaderName} (rebuild the scene)");
            }

            for (int state = 0; state < StateCount; state++)
            {
                if (LoadMesh(state) == null)
                {
                    problems.Add($"missing {MeshPath(state)} (rebuild the scene)");
                }
            }

            foreach (string path in OpeningPaths)
            {
                if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null)
                {
                    problems.Add($"missing the opening panel {path} (run Tools/art/rei_atlas.py and rebuild the scene)");
                }
            }

            return problems;
        }

        private static void ConfigureSheet()
        {
            AssetDatabase.ImportAsset(SheetPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(SheetPath)
                ?? throw new InvalidOperationException($"missing {SheetPath} (run Tools/art/rei_atlas.py)");
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = true;
            importer.mipMapsPreserveCoverage = true;
            importer.alphaTestReferenceValue = 0.5f;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.maxTextureSize = 2048;
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6,
            });
            importer.SaveAndReimport();
        }

        private static void ConfigureSprite(string path)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path)
                ?? throw new InvalidOperationException($"missing {path} (run Tools/art/rei_atlas.py)");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.sRGBTexture = true;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 1024;
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android", overridden = true, maxTextureSize = 1024, format = TextureImporterFormat.ASTC_6x6,
            });
            importer.SaveAndReimport();
        }
    }
}
