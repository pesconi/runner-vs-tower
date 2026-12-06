using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// D42.2 (studio art standard: D42 = A, D45 = B): the Bibopzi drawn as "stickers". Since the studiokit's K.v4f the frames,
    /// their sheets (atlas, paint mask and layout, at two sizes) and the facts of the frames (grid, what a cell frames, the
    /// feet, the grey of the photos) are the studio cast package's (<see cref="BibopziStickers"/>, com.jungledegree.studiocast,
    /// over the kit's sticker factory); here each shop shape (the hats, in the package's variant order) gets one quad whose UVs
    /// point at its rows, and the game's materials read the package's sheets.
    /// The crowd, the leader, the units in flight and the victory pieces draw those quads with one material on
    /// <c>StudioKit/StickerInstanced</c>, through the kit's instanced draws, unchanged.
    /// </summary>
    public static class StickerArt
    {
        public const string AtlasPath = BibopziStickers.AtlasPath;
        public const string MaskPath = BibopziStickers.MaskPath;
        public const string LayoutPath = BibopziStickers.LayoutPath;
        public const string Folder = "Assets/Claybreak/Content/Generated/Stickers";
        public const string MaterialPath = Folder + "/CrowdSticker.mat";
        public const string OutlineMaterialPath = Folder + "/LeaderStickerOutline.mat";
        /// <summary>D49: the plates behind the parts of the giant, their border and the sparks of a clunk (unlit, instanced).</summary>
        public const string PartMaterialPath = Folder + "/GigaboltPart.mat";

        // D42.7: the leader is seen close (the opening shot, the fitting room), so it reads the same sheet at twice the size.
        public const string LeaderAtlasPath = BibopziStickers.LeaderAtlasPath;
        public const string LeaderMaskPath = BibopziStickers.LeaderMaskPath;
        public const string LeaderMaterialPath = Folder + "/LeaderSticker.mat";
        public const int LeaderScale = BibopziStickers.LeaderScale;
        public const string ShaderName = ToonShaderIds.StickerInstancedShader; // D42.8: the shader lives in the kit
        public const string SilhouetteKeyword = "STICKER_SILHOUETTE";
        /// <summary>The game's pictures from the same frames (shop figures, the docs showcase).</summary>
        public const string FiguresScript = "Tools/art/bibopzi_shop_figures.py";

        public const int RunFrames = BibopziStickers.RunFrames;

        /// <summary>The hats in the package's variant (row) order: the shop's shapes in <see cref="WorldContent.Shapes"/> order.</summary>
        public static readonly string[] Hats = { "Base", "Chef", "Heli", "Fire" };

        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int MaskTex = Shader.PropertyToID("_MaskTex");
        private static readonly int AccentColor = Shader.PropertyToID("_AccentColor");
        private static readonly int Grid = Shader.PropertyToID("_Grid");
        private static readonly int Cell = Shader.PropertyToID("_Cell");
        private static readonly int Gain = Shader.PropertyToID("_TintGain");

        public static string MeshPath(int hat) => Folder + "/Sticker" + Hats[hat] + ".asset";

        public static Mesh LoadMesh(int hat) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(hat));

        public static StickerSheet.GridLayout ReadLayout() => BibopziStickers.ReadLayout();

        /// <summary>Null when the layout file is the one this code draws with (the package's facts, one hat per variant).</summary>
        public static string LayoutProblem(StickerSheet.GridLayout layout)
        {
            return Hats.Length != BibopziModel.Variants.Length
                ? $"{Hats.Length} hats for {BibopziModel.Variants.Length} variants of the sticker sheet"
                : BibopziStickers.LayoutProblem(layout);
        }

        /// <summary>Height of the hat's figure above its feet, in metres (the back view, the run's).</summary>
        public static float Height(StickerSheet.GridLayout layout, int hat) => BibopziStickers.Height(layout, hat);

        public static void Build()
        {
            ToonLabBuilder.EnsureFolder(Folder);
            BibopziStickers.ConfigureTextures();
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
            return BibopziStickers.Quad(layout, hat, "Sticker" + Hats[hat]);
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
            material.SetColor(AccentColor, BibopziStickers.Accent);
            // The shader steps one column per frame: the atlas is a hair wider than its columns (2048 against 10 x 204).
            material.SetVector(Grid, new Vector4(layout.size / (float)layout.cellWidth, layout.size / (float)layout.cellHeight,
                BibopziStickers.RunFrames, BibopziStickers.StandColumn));
            material.SetVector(Cell, new Vector4(BibopziStickers.CellModelWidth * BibopziStickers.ModelScale,
                BibopziStickers.CellModelHeight * BibopziStickers.ModelScale, BibopziStickers.FeetBack, BibopziStickers.FeetFront));
            material.SetFloat(Gain, BibopziStickers.TintGain);
            material.SetFloat("_LineTint", 1f);
            material.enableInstancing = true; // the fallback route draws it with RenderMeshInstanced
            EditorUtility.SetDirty(material);
        }
    }
}
