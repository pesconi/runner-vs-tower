using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// D42.3/D42.4: the sheets of the Scrap King and of his machines as game assets - per sheet the texture import, one
    /// quad per drawing (its cell of the sheet) and the material (StudioKit/StickerBoard). The sheets and their layouts
    /// come from Tools/art/rei_atlas.py (our own Blender photos, Tools/blender/sucata_maquinas.py); the scene builder
    /// stands the quads up as the body of each <see cref="TowerKind"/> (<see cref="SheetFor"/>).
    /// </summary>
    public static class ScrapKingArt
    {
        public const string SheetFolder = "Assets/Claybreak/Content/Style/Scrap";
        public const string ShaderName = JungleDegree.StudioKit.Toon.ToonShaderIds.StickerBoardShader; // D42.8: the shader lives in the kit

        /// <summary>The sheets, in the atlas script's names: a machine family per world, and the King wearing each world's scrap.</summary>
        public static readonly string[] Sheets = { "vault", "press", "crane", "furnace", "freezer", "rei1", "rei2", "rei3", "rei4" };

        /// <summary>The sheet a tower kind wears: the world's machine, or the Scrap King himself for its boss (D43 = A).</summary>
        public static string SheetFor(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Keep: return "vault";
                case TowerKind.Forge: return "press";
                case TowerKind.Boss: return "rei1";
                case TowerKind.World2Tower: return "crane";
                case TowerKind.World2Boss: return "rei2";
                case TowerKind.World3Tower: return "furnace";
                case TowerKind.World3Boss: return "rei3";
                case TowerKind.World4Tower: return "freezer";
                case TowerKind.World4Boss: return "rei4";
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "no machine for this tower kind");
            }
        }

        /// <summary>Height of the whole drawing (the smoke included) on the track, meters: a machine, or the taller King.</summary>
        public static float HeightOf(string sheet) => sheet.StartsWith("rei", StringComparison.Ordinal) ? 13f : 11f;

        public static string SheetPath(string sheet) => $"{SheetFolder}/{sheet}.png";

        public static string LayoutPath(string sheet) => $"{SheetFolder}/{sheet}.json";

        public static string MaterialName(string sheet) => "Scrap" + char.ToUpperInvariant(sheet[0]) + sheet.Substring(1);

        public static string MaterialPath(string sheet) => $"{StickerArt.Folder}/{MaterialName(sheet)}.mat";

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

        public static string MeshPath(string sheet, int state) => $"{StickerArt.Folder}/{MaterialName(sheet)}{(ScrapKingState)state}.asset";

        public static Mesh LoadMesh(string sheet, int state) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(sheet, state));

        public static Material LoadMaterial(string sheet) => AssetDatabase.LoadAssetAtPath<Material>(MaterialPath(sheet));

        public static Layout ReadLayout(string sheet) => JsonUtility.FromJson<Layout>(File.ReadAllText(LayoutPath(sheet)));

        public static int StateCount => Enum.GetValues(typeof(ScrapKingState)).Length;

        public static string LayoutProblem(string sheet, Layout layout)
        {
            return layout == null || layout.states == null || layout.states.Length != StateCount
                || layout.columns * layout.rows < StateCount || layout.u1 <= 0f || layout.v1 <= 0f || layout.aspect <= 0f
                ? $"{LayoutPath(sheet)} does not describe {StateCount} drawings (run Tools/art/rei_atlas.py)" : null;
        }

        public static void Build()
        {
            ToonLabBuilder.EnsureFolder(StickerArt.Folder);
            foreach (string path in OpeningPaths)
            {
                ConfigureSprite(path);
            }

            Shader shader = Shader.Find(ShaderName) ?? throw new InvalidOperationException("missing " + ShaderName);
            foreach (string sheet in Sheets)
            {
                ConfigureSheet(SheetPath(sheet));
                Layout layout = ReadLayout(sheet);
                string problem = LayoutProblem(sheet, layout);
                if (problem != null)
                {
                    throw new InvalidOperationException(problem);
                }

                for (int state = 0; state < StateCount; state++)
                {
                    ToonLabBuilder.SaveMesh(Quad(sheet, layout, state), MeshPath(sheet, state));
                }

                Material material = LoadMaterial(sheet);
                if (material == null)
                {
                    material = new Material(shader) { name = MaterialName(sheet) };
                    AssetDatabase.CreateAsset(material, MaterialPath(sheet));
                }

                material.shader = shader;
                material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath(sheet)));
                material.SetFloat("_Cutoff", 0.5f);
                material.SetFloat("_Flash", 0f);
                EditorUtility.SetDirty(material);
            }

            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The quad of one drawing: its cell of the sheet (rows from the top), standing on the ground line of the photo,
        /// facing the run (-Z).
        /// </summary>
        public static Mesh Quad(string sheet, Layout layout, int state)
        {
            float cellU = 1f / layout.columns;
            float cellV = 1f / layout.rows;
            float u0 = (state % layout.columns) * cellU;
            float v0 = 1f - (state / layout.columns + 1) * cellV;
            float Height = HeightOf(sheet);
            float width = Height * layout.aspect;
            float below = Height * layout.ground / layout.v1;
            var mesh = new Mesh { name = MaterialName(sheet) + (ScrapKingState)state };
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
            foreach (string sheet in Sheets)
            {
                if (!File.Exists(LayoutPath(sheet)) || AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath(sheet)) == null)
                {
                    problems.Add($"missing {SheetPath(sheet)} or its layout (run Tools/art/rei_atlas.py)");
                    continue;
                }

                string layoutProblem = LayoutProblem(sheet, ReadLayout(sheet));
                if (layoutProblem != null)
                {
                    problems.Add(layoutProblem);
                }

                Material material = LoadMaterial(sheet);
                if (material == null || material.shader == null || material.shader.name != ShaderName
                    || material.GetTexture("_MainTex") == null)
                {
                    problems.Add($"{MaterialPath(sheet)} must draw the sheet with {ShaderName} (rebuild the scene)");
                }

                for (int state = 0; state < StateCount; state++)
                {
                    if (LoadMesh(sheet, state) == null)
                    {
                        problems.Add($"missing {MeshPath(sheet, state)} (rebuild the scene)");
                    }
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

        private static void ConfigureSheet(string path)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path)
                ?? throw new InvalidOperationException($"missing {path} (run Tools/art/rei_atlas.py)");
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
