using System;
using System.Collections.Generic;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// The Bibopzi's face and motion on this game's crowd material (RT-6v3.4b, <c>docs/direcao-visual-v3.md</c> 3.2, 3.3 and
    /// D36). Since the studiokit's K.v4f the face atlas, its script, its import and its checks, the parts' motion and the
    /// dressing of a vinyl material are the studio cast package's (<see cref="BibopziFaceAtlas"/>, <see cref="BibopziCast.DressVinyl"/>);
    /// here the game puts them on its own materials: the crowd, the leader, the units in flight and the obstacle deaths share
    /// the crowd material; the leader's outline moves with it; the blob shadow takes the same animated layout (the kit reads
    /// 80-byte instances for both).
    /// </summary>
    public static class BibopziFaceArt
    {
        public const string AtlasPath = BibopziFaceAtlas.AtlasPath;

        public static Texture2D LoadAtlas() => BibopziFaceAtlas.Load();

        /// <summary>Imports the atlas and puts face, motion and accent on the crowd material (and the motion on the leader's outline).</summary>
        public static void Apply()
        {
            Material crowd = Load<Material>(ToonLabBuilder.SwarmMaterialPath);
            Material shadow = Load<Material>(ToonLabBuilder.ShadowMaterialPath);
            if (crowd.shader.name != ToonShaderIds.ToonVinylShader)
            {
                throw new InvalidOperationException($"{ToonLabBuilder.SwarmMaterialPath} must be on {ToonShaderIds.ToonVinylShader} first (StyleGuideContent.ApplySurfaces)");
            }

            // D39 = B: the paints color the parts marked in UV3.x (the kit's vinyl accent, a global the flow writes).
            BibopziCast.DressVinyl(crowd);
            // Universo-bibopzi: the leader's outline moves its spring, hands and key with the body (same 80-byte instances).
            Material outline = Load<Material>(LeaderArt.OutlineMaterialPath);
            BibopziCast.PartsMotion().ApplyTo(outline);
            EditorUtility.SetDirty(outline);
            // The blob shadow reads the same 80-byte instances (no vertex motion in it, only the layout).
            shadow.EnableKeyword(ToonShaderIds.AnimatedKeyword);
            EditorUtility.SetDirty(shadow);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The problems of the atlas (the package's checks: the script's current output, its cells and margins, its import)
        /// and of this game's crowd materials (the face, motion and layout keywords).
        /// </summary>
        public static List<string> Problems()
        {
            List<string> problems = BibopziFaceAtlas.Problems();
            Material crowd = AssetDatabase.LoadAssetAtPath<Material>(ToonLabBuilder.SwarmMaterialPath);
            Material shadow = AssetDatabase.LoadAssetAtPath<Material>(ToonLabBuilder.ShadowMaterialPath);
            if (crowd == null || !crowd.IsKeywordEnabled(ToonShaderIds.AnimatedKeyword) || !crowd.IsKeywordEnabled(ToonShaderIds.FaceKeyword)
                || !crowd.IsKeywordEnabled(ToonShaderIds.AccentKeyword) || crowd.GetTexture(ToonShaderIds.VinylFaceAtlas) != LoadAtlas())
            {
                problems.Add($"{ToonLabBuilder.SwarmMaterialPath} needs the animated layout, the face atlas and the accent (rebuild the scene)");
            }

            if (shadow == null || !shadow.IsKeywordEnabled(ToonShaderIds.AnimatedKeyword))
            {
                problems.Add($"{ToonLabBuilder.ShadowMaterialPath} needs the animated layout with the crowd's (rebuild the scene)");
            }

            return problems;
        }

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new InvalidOperationException("missing " + path);
        }
    }
}
