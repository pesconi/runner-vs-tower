using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// D42.2 (studio art standard: D42 = A, D45 = B): the Bibopzi drawn as "stickers". The frames are photographed in Blender
    /// (<c>Tools/blender/bibopzi_figurinhas.py</c>) and packed by <c>Tools/art/bibopzi_atlas.py</c> into an atlas, a paint mask
    /// and a layout file; here they are imported, and each shop shape (the hats) gets one quad whose UVs point at its rows.
    /// The crowd, the leader, the units in flight and the victory pieces draw those quads with one material on
    /// <c>StudioKit/StickerInstanced</c>, through the kit's instanced draws, unchanged.
    /// </summary>
    public static class StickerArt
    {
        public const string AtlasPath = "Assets/Claybreak/Content/Style/BibopziStickers.png";
        public const string MaskPath = "Assets/Claybreak/Content/Style/BibopziStickersMask.png";
        public const string LayoutPath = "Assets/Claybreak/Content/Style/BibopziStickers.json";
        public const string Folder = "Assets/Claybreak/Content/Generated/Stickers";
        public const string MaterialPath = Folder + "/CrowdSticker.mat";
        public const string OutlineMaterialPath = Folder + "/LeaderStickerOutline.mat";
        /// <summary>The light ring on the ground under the leader (LeaderMark.GroundRing): the blob shadow's shader, a ring mesh.</summary>
        public const string RingMaterialPath = Folder + "/LeaderRing.mat";
        public const string RingMeshPath = Folder + "/LeaderRing.asset";
        /// <summary>The ring's inner and outer radius against the unit (m, at the leader's scale 1) and its sides.</summary>
        public const float RingInner = 0.34f;
        public const float RingOuter = 0.6f;
        public const int RingSides = 32;

        // D42.7: the leader is seen close (the opening shot, the fitting room), so it reads the same sheet at twice the size.
        public const string LeaderAtlasPath = "Assets/Claybreak/Content/Style/BibopziStickersLeader.png";
        public const string LeaderMaskPath = "Assets/Claybreak/Content/Style/BibopziStickersLeaderMask.png";
        public const string LeaderMaterialPath = Folder + "/LeaderSticker.mat";
        public const int LeaderScale = 2;
        public const string ShaderName = ToonShaderIds.StickerInstancedShader; // D42.8: the shader lives in the kit
        /// <summary>A flat ring on the ground around the origin (two triangles a side, facing up).</summary>
        public static Mesh Ring()
        {
            var vertices = new Vector3[RingSides * 2];
            var triangles = new int[RingSides * 6];
            for (int i = 0; i < RingSides; i++)
            {
                float angle = i * 2f * Mathf.PI / RingSides;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                vertices[i * 2] = direction * RingInner;
                vertices[i * 2 + 1] = direction * RingOuter;
                int next = (i + 1) % RingSides;
                int t = i * 6;
                triangles[t] = i * 2;
                triangles[t + 1] = next * 2;
                triangles[t + 2] = i * 2 + 1;
                triangles[t + 3] = i * 2 + 1;
                triangles[t + 4] = next * 2;
                triangles[t + 5] = next * 2 + 1;
            }

            var mesh = new Mesh { name = "LeaderRing", vertices = vertices, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }

        public const string SilhouetteKeyword = "STICKER_SILHOUETTE";
        public const string AtlasScript = "Tools/art/bibopzi_atlas.py";

        /// <summary>Atlas columns: the run frames, then standing, then cheering.</summary>
        public const int Columns = 10;
        public const int RunFrames = 8;
        public const int StandColumn = 8;

        /// <summary>Atlas rows: per hat, the back view then the front view.</summary>
        public const int Rows = 8;

        /// <summary>Metres per Blender unit: the robot (2.3 units to the top of the spring) stands about 0.9 m tall.</summary>
        public const float ModelScale = 0.39f;

        /// <summary>What a cell frames in Blender units (orthographic, 408 x 512 pixels at scale 3.0).</summary>
        public const float CellModelWidth = 3f * 408f / 512f;
        public const float CellModelHeight = 3f;

        /// <summary>Where the feet (the model's origin) fall in a cell, from its bottom: the camera aims at 1.25 units up,
        /// 29.2 degrees above the horizon from behind and 9.3 from the front.</summary>
        public const float FeetBack = 0.1362f;
        public const float FeetFront = 0.0888f;

        /// <summary>The accent parts' own colour (sweatband, joints, spring), worn when the paint has no second colour.</summary>
        public static readonly Color Accent = new Color32(0xff, 0xc4, 0x28, 0xff);

        /// <summary>1 / the linear value of the neutral grey (sRGB 0.8) the body and the accent are photographed in.</summary>
        public const float TintGain = 1.656f;

        /// <summary>The hats in row order: the shop's shapes in <see cref="WorldContent.Shapes"/> order.</summary>
        public static readonly string[] Hats = { "Base", "Chef", "Heli", "Fire" };

        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int MaskTex = Shader.PropertyToID("_MaskTex");
        private static readonly int AccentColor = Shader.PropertyToID("_AccentColor");
        private static readonly int Grid = Shader.PropertyToID("_Grid");
        private static readonly int Cell = Shader.PropertyToID("_Cell");
        private static readonly int Gain = Shader.PropertyToID("_TintGain");

        [Serializable]
        public sealed class Layout
        {
            public int size;
            public int cellWidth;
            public int cellHeight;
            public int columns;
            public int rows;
            public float[] boxes;
        }

        public static string MeshPath(int hat) => Folder + "/Sticker" + Hats[hat] + ".asset";

        public static Mesh LoadMesh(int hat) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(hat));

        public static Layout ReadLayout()
        {
            if (!File.Exists(LayoutPath))
            {
                throw new InvalidOperationException($"missing {LayoutPath} (python -X utf8 {AtlasScript} <frames>)");
            }

            return JsonUtility.FromJson<Layout>(File.ReadAllText(LayoutPath));
        }

        /// <summary>Null when the layout file is the one this code draws with.</summary>
        public static string LayoutProblem(Layout layout)
        {
            if (layout == null || layout.columns != Columns || layout.rows != Rows || layout.boxes == null
                || layout.boxes.Length != Hats.Length * 4)
            {
                return $"{LayoutPath} must describe {Columns} columns, {Rows} rows and one box per hat";
            }

            if (layout.cellWidth * Columns > layout.size || layout.cellHeight * Rows > layout.size)
            {
                return $"{LayoutPath}: the cells do not fit the atlas";
            }

            for (int hat = 0; hat < Hats.Length; hat++)
            {
                Rect box = Box(layout, hat);
                if (box.xMin < 0f || box.yMin < 0f || box.xMax > 1f || box.yMax > 1f || box.width <= 0f
                    || box.yMin > Mathf.Min(FeetBack, FeetFront) || box.yMax <= Mathf.Max(FeetBack, FeetFront))
                {
                    return $"{LayoutPath}: the box of {Hats[hat]} must sit inside the cell and hold the feet";
                }
            }

            return null;
        }

        public static Rect Box(Layout layout, int hat)
        {
            int i = hat * 4;
            return Rect.MinMaxRect(layout.boxes[i], layout.boxes[i + 1], layout.boxes[i + 2], layout.boxes[i + 3]);
        }

        /// <summary>Height of the hat's figure above its feet, in metres (the back view, the run's).</summary>
        public static float Height(Layout layout, int hat)
        {
            return (Box(layout, hat).yMax - FeetBack) * CellModelHeight * ModelScale;
        }

        public static void Build()
        {
            ToonLabBuilder.EnsureFolder(Folder);
            ConfigureImporter(AtlasPath, true);
            ConfigureImporter(MaskPath, false);
            ConfigureImporter(LeaderAtlasPath, true, 2048 * LeaderScale);
            ConfigureImporter(LeaderMaskPath, false, 2048 * LeaderScale);
            Layout layout = ReadLayout();
            string problem = LayoutProblem(layout);
            if (problem != null)
            {
                throw new InvalidOperationException(problem);
            }

            for (int hat = 0; hat < Hats.Length; hat++)
            {
                ToonLabBuilder.SaveMesh(Quad(layout, hat), MeshPath(hat));
            }

            Shader shader = Shader.Find(ShaderName) ?? throw new InvalidOperationException("missing " + ShaderName);
            SaveMaterial(MaterialPath, shader, layout, false, AtlasPath, MaskPath);
            SaveMaterial(LeaderMaterialPath, shader, layout, false, LeaderAtlasPath, LeaderMaskPath);
            SaveMaterial(OutlineMaterialPath, shader, layout, true, LeaderAtlasPath, LeaderMaskPath);
            ToonLabBuilder.SaveMesh(Ring(), RingMeshPath);
            ToonLabBuilder.SaveMaterial(RingMaterialPath, Shader.Find(ToonLabBuilder.ShadowShaderName), material =>
            {
                // The leader's instances are in the animated layout: the ring reads the same buffer.
                material.EnableKeyword(ToonShaderIds.AnimatedKeyword);
                material.SetColor("_ShadowColor", new Color(1f, 1f, 1f, 0.9f));
                material.SetFloat("_GroundHeight", 0.03f);
                material.enableInstancing = true;
            });
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The quad of one hat: UV0 = its box in the back-view cell of column 0 (the shader steps to the frame's column and to
        /// the front row), UV1 = the same box as cell corners (the shader places it by the feet), positions = the figure's
        /// width and height on the ground (bounds only: the shader faces the camera on its own).
        /// </summary>
        public static Mesh Quad(Layout layout, int hat)
        {
            Rect box = Box(layout, hat);
            float cellU = layout.cellWidth / (float)layout.size;
            float cellV = layout.cellHeight / (float)layout.size;
            float rowTop = 1f - hat * 2 * cellV; // rows run from the top of the image
            float halfWidth = Mathf.Max(0.5f - box.xMin, box.xMax - 0.5f) * CellModelWidth * ModelScale;
            float height = Height(layout, hat);
            var corners = new[] { new Vector2(box.xMin, box.yMin), new Vector2(box.xMax, box.yMin), new Vector2(box.xMax, box.yMax), new Vector2(box.xMin, box.yMax) };
            var uv = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                uv[i] = new Vector2(corners[i].x * cellU, rowTop - cellV + corners[i].y * cellV);
            }

            var mesh = new Mesh { name = "Sticker" + Hats[hat] };
            mesh.vertices = new[]
            {
                new Vector3(-halfWidth, 0f, 0f), new Vector3(halfWidth, 0f, 0f), new Vector3(halfWidth, height, 0f), new Vector3(-halfWidth, height, 0f),
            };
            mesh.uv = uv;
            mesh.uv2 = corners;
            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateBounds();
            mesh.UploadMeshData(false);
            return mesh;
        }

        /// <summary>What is wrong with the generated assets (empty when the scene can draw the stickers).</summary>
        public static List<string> Problems()
        {
            var problems = new List<string>();
            Layout layout;
            try
            {
                layout = ReadLayout();
            }
            catch (Exception e)
            {
                problems.Add(e.Message);
                return problems;
            }

            string layoutProblem = LayoutProblem(layout);
            if (layoutProblem != null)
            {
                problems.Add(layoutProblem);
                return problems;
            }

            foreach ((string path, int scale) in new[] { (AtlasPath, 1), (MaskPath, 1), (LeaderAtlasPath, LeaderScale), (LeaderMaskPath, LeaderScale) })
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                int size = layout.size * scale;
                if (texture == null || texture.width != size || texture.height != size)
                {
                    problems.Add($"{path} must be imported at {size} x {size} (run Claybreak > Build Scene)");
                }
            }

            for (int hat = 0; hat < Hats.Length; hat++)
            {
                Mesh mesh = LoadMesh(hat);
                if (mesh == null || mesh.vertexCount != 4 || UnitShapeRules.Triangles(mesh) != 2
                    || Mathf.Abs(mesh.bounds.max.y - Height(layout, hat)) > 1e-4f || Mathf.Abs(mesh.bounds.min.y) > 1e-4f)
                {
                    problems.Add($"{MeshPath(hat)} is not the quad of {LayoutPath} (run Claybreak > Build Scene)");
                }
            }

            foreach ((string path, bool silhouette) in new[] { (MaterialPath, false), (LeaderMaterialPath, false), (OutlineMaterialPath, true) })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || material.shader == null || material.shader.name != ShaderName)
                {
                    problems.Add($"{path} must be on {ShaderName} (run Claybreak > Build Scene)");
                    continue;
                }

                if (ShaderUtil.ShaderHasError(material.shader))
                {
                    problems.Add($"{ShaderName} has compile errors (see the Editor log)");
                }

                if (!material.IsKeywordEnabled(ToonShaderIds.InstancesKeyword) || ToonInstanceMotion.LayoutOf(material) != ToonInstanceLayout.Animated
                    || material.IsKeywordEnabled(SilhouetteKeyword) != silhouette || material.GetTexture(MainTex) == null
                    || (!silhouette && material.GetTexture(MaskTex) == null))
                {
                    problems.Add($"{path}: instanced, animated layout, atlas and mask set, silhouette only on the outline");
                }

                string instancing = ToonInstanceDraw.ValidateMaterial(material);
                if (instancing != null)
                {
                    problems.Add(path + ": " + instancing);
                }
            }

            return problems;
        }

        private static void SaveMaterial(string path, Shader shader, Layout layout, bool silhouette, string atlas, string mask)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            material.EnableKeyword(ToonShaderIds.InstancesKeyword);
            material.EnableKeyword(ToonShaderIds.AnimatedKeyword);
            if (silhouette)
            {
                material.EnableKeyword(SilhouetteKeyword);
            }
            else
            {
                material.DisableKeyword(SilhouetteKeyword);
            }

            material.SetTexture(MainTex, AssetDatabase.LoadAssetAtPath<Texture2D>(atlas));
            material.SetTexture(MaskTex, AssetDatabase.LoadAssetAtPath<Texture2D>(mask));
            material.SetColor(AccentColor, Accent);
            // The shader steps one column per frame: the atlas is a hair wider than its columns (2048 against 10 x 204).
            material.SetVector(Grid, new Vector4(layout.size / (float)layout.cellWidth, layout.size / (float)layout.cellHeight, RunFrames, StandColumn));
            material.SetVector(Cell, new Vector4(CellModelWidth * ModelScale, CellModelHeight * ModelScale, FeetBack, FeetFront));
            material.SetFloat(Gain, TintGain);
            material.SetFloat("_LineTint", 1f);
            material.enableInstancing = true; // the fallback route draws it with RenderMeshInstanced
            EditorUtility.SetDirty(material);
        }

        private static void ConfigureImporter(string path, bool colour, int size = 2048)
        {
            if (!File.Exists(path))
            {
                throw new InvalidOperationException($"missing {path} (python -X utf8 {AtlasScript} <frames>)");
            }

            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            TextureImporterFormat format = colour ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_8x8;
            if (importer.textureType == TextureImporterType.Default && importer.sRGBTexture == colour && importer.mipmapEnabled
                && importer.wrapMode == TextureWrapMode.Clamp && importer.filterMode == FilterMode.Trilinear
                && importer.npotScale == TextureImporterNPOTScale.None && importer.maxTextureSize == size
                && importer.alphaIsTransparency == colour && android.overridden && android.format == format
                && android.maxTextureSize == size)
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = colour;
            importer.alphaSource = colour ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            importer.alphaIsTransparency = colour;
            importer.mipmapEnabled = true;
            importer.mipmapFilter = TextureImporterMipFilter.BoxFilter;
            importer.mipMapsPreserveCoverage = colour; // thin limbs survive the alpha test far away
            importer.alphaTestReferenceValue = 0.5f;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 1;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = size;
            importer.textureCompression = TextureImporterCompression.Compressed;
            android.overridden = true;
            android.maxTextureSize = size;
            android.format = format;
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
        }
    }
}
