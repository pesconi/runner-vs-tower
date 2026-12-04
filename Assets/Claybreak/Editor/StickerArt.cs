using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.Editor;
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
    /// The packing, the layout file, the texture import and the quad are the kit's sticker factory (K.v4c:
    /// <c>Tools~/art/sticker_atlas.py</c>, <see cref="StickerSheet"/>); this class keeps what is this game's: the hats, the
    /// frames, the camera of the photos and the materials.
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
        /// <summary>D49: the plates behind the parts of the giant, their border and the sparks of a clunk (unlit, instanced).</summary>
        public const string PartMaterialPath = Folder + "/GigaboltPart.mat";

        // D42.7: the leader is seen close (the opening shot, the fitting room), so it reads the same sheet at twice the size.
        public const string LeaderAtlasPath = "Assets/Claybreak/Content/Style/BibopziStickersLeader.png";
        public const string LeaderMaskPath = "Assets/Claybreak/Content/Style/BibopziStickersLeaderMask.png";
        public const string LeaderMaterialPath = Folder + "/LeaderSticker.mat";
        public const int LeaderScale = 2;
        public const string ShaderName = ToonShaderIds.StickerInstancedShader; // D42.8: the shader lives in the kit
        public const string SilhouetteKeyword = "STICKER_SILHOUETTE";
        public const string AtlasScript = "Tools/art/bibopzi_atlas.py";

        /// <summary>Atlas columns: the run frames, then standing, then cheering.</summary>
        public const int Columns = 10;
        public const int RunFrames = 8;
        public const int StandColumn = 8;

        /// <summary>Atlas rows: per hat, the back view then the front view.</summary>
        public const int Rows = 8;
        public const int RowsPerHat = 2;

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

        /// <summary>What a cell frames, for the kit's quad: the feet of the back view (the run's) set the height.</summary>
        private static readonly StickerSheet.GridCell CellFrame = new StickerSheet.GridCell
        {
            Width = CellModelWidth, Height = CellModelHeight, Scale = ModelScale, Feet = FeetBack,
        };

        public static string MeshPath(int hat) => Folder + "/Sticker" + Hats[hat] + ".asset";

        public static Mesh LoadMesh(int hat) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(hat));

        public static StickerSheet.GridLayout ReadLayout()
        {
            if (!File.Exists(LayoutPath))
            {
                throw new InvalidOperationException($"missing {LayoutPath} (python -X utf8 {AtlasScript} <frames>)");
            }

            return StickerSheet.ReadGrid(LayoutPath);
        }

        /// <summary>Null when the layout file is the one this code draws with.</summary>
        public static string LayoutProblem(StickerSheet.GridLayout layout)
        {
            string problem = StickerSheet.GridProblem(layout, Columns, Rows, Hats.Length);
            if (problem != null)
            {
                return $"{LayoutPath}: {problem}";
            }

            for (int hat = 0; hat < Hats.Length; hat++)
            {
                Rect box = layout.Box(hat);
                if (box.yMin > Mathf.Min(FeetBack, FeetFront) || box.yMax <= Mathf.Max(FeetBack, FeetFront))
                {
                    return $"{LayoutPath}: the box of {Hats[hat]} must hold the feet";
                }
            }

            return null;
        }

        /// <summary>Height of the hat's figure above its feet, in metres (the back view, the run's).</summary>
        public static float Height(StickerSheet.GridLayout layout, int hat) => StickerSheet.GridHeight(layout, hat, CellFrame);

        public static void Build()
        {
            ToonLabBuilder.EnsureFolder(Folder);
            ConfigureImporter(AtlasPath, true);
            ConfigureImporter(MaskPath, false);
            ConfigureImporter(LeaderAtlasPath, true, 2048 * LeaderScale);
            ConfigureImporter(LeaderMaskPath, false, 2048 * LeaderScale);
            StickerSheet.GridLayout layout = ReadLayout();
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
            ToonLabBuilder.SaveMaterial(PartMaterialPath, Shader.Find("Universal Render Pipeline/Unlit"), material =>
            {
                // One flat color a draw (the plate, its ink border, the sparks), set by the showcase.
                material.SetColor("_BaseColor", VictoryShowcase.PlateInk);
                material.enableInstancing = true;
            });
            SaveMaterial(OutlineMaterialPath, shader, layout, true, LeaderAtlasPath, LeaderMaskPath);
            AssetDatabase.SaveAssets();
        }

        /// <summary>The quad of one hat (the kit's grid quad: the shader steps to the frame's column and to the front row).</summary>
        public static Mesh Quad(StickerSheet.GridLayout layout, int hat)
        {
            return StickerSheet.GridQuad(layout, hat, RowsPerHat, CellFrame, "Sticker" + Hats[hat]);
        }

        /// <summary>What is wrong with the generated assets (empty when the scene can draw the stickers).</summary>
        public static List<string> Problems()
        {
            var problems = new List<string>();
            StickerSheet.GridLayout layout;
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

        private static void SaveMaterial(string path, Shader shader, StickerSheet.GridLayout layout, bool silhouette, string atlas, string mask)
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

            StickerSheet.ConfigureGridTexture(path, colour, size);
        }
    }
}
