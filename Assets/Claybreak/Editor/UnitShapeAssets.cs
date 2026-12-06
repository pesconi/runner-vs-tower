using System;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Editor;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// The generated crowd shape meshes (RT-6t.2; RT-6t.20 added Coelhinho, Sapinho and Pinguim), written as mesh assets under
    /// <see cref="Folder"/>. Legacy shapes come from <see cref="UnitShapeRecipes"/>, each with and without eyes. RT-6v3.4a: the
    /// Bibopzi comes in three levels written by Blender as simple data (<see cref="SimpleMeshData"/>; since the studiokit's K.v4f
    /// the scripts and the data are the studio cast package's, <see cref="BibopziModel"/>):
    /// <see cref="ShapeLevel.Crowd"/> (the 300 units, asset "Bibopzi", same GUID as the RT-6t.22 recipe it replaces),
    /// <see cref="ShapeLevel.Detail"/> (the leader) and <see cref="ShapeLevel.Reserve"/> (the gate's fallback); since the
    /// K.v4f session 2 the package's cast writes those meshes (<see cref="BibopziCast"/>, <see cref="ModelOrder"/>), the
    /// recipes are still written here. Deterministic and idempotent (assets keep their GUIDs). Runs inside <see cref="ToonLabBuilder.Build"/> (so inside the
    /// scene builder too). The validator checks every entry (<see cref="ClaybreakValidation"/>).
    /// </summary>
    public static class UnitShapeAssets
    {
        public const string Folder = "Assets/Claybreak/Content/Generated/Units";

        /// <summary>Which budget a shape mesh answers to (direcao-visual-v3.md 3.1 and the style guide's class table).</summary>
        public enum ShapeLevel
        {
            /// <summary>The RT-6t recipes: 200-500 triangles, flat low poly.</summary>
            Legacy,
            /// <summary>v3 crowd unit: the guide's Unit range (800-1200).</summary>
            Crowd,
            /// <summary>v3 detailed: the guide's Leader range (3000-5000).</summary>
            Detail,
            /// <summary>v3 reserve (~500, smooth): the guide's Unit reserve range.</summary>
            Reserve,
        }

        /// <summary>Triangle range of a level (the v3 ones mirror the style guide; StyleGuideTests checks they agree).</summary>
        public static Vector2Int Budget(ShapeLevel level)
        {
            switch (level)
            {
                case ShapeLevel.Crowd: return new Vector2Int(800, 1200);
                case ShapeLevel.Detail: return new Vector2Int(3000, 5000);
                case ShapeLevel.Reserve: return new Vector2Int(450, 550);
                default: return new Vector2Int(UnitShapeRecipes.MinimumTriangles, UnitShapeRecipes.MaximumTriangles);
            }
        }

        public sealed class Entry
        {
            public Entry(string id, bool eyes, Func<Mesh> build, Color32? frontMarker)
            {
                Id = id;
                HasEyes = eyes;
                Build = build;
                FrontMarker = frontMarker;
                Level = ShapeLevel.Legacy;
            }

            /// <summary>
            /// A shape written by Blender as simple data (<paramref name="data"/>, absolute or project-relative; its scripts in
            /// <paramref name="scripts"/>); always with eyes, painted by
            /// the face atlas on its masked front (RT-6v3.4b), not geometry.
            /// </summary>
            public Entry(string id, BibopziHats.Hat hat, ShapeLevel level, string data, string scripts, Color32? frontMarker)
            {
                ScriptsFolder = scripts;
                Id = id;
                HasEyes = true;
                PaintedFace = true;
                Level = level;
                DataPath = data;
                FrontMarker = frontMarker;
                Build = () => BibopziCast.ModelMesh(hat, LevelName(level), id);
            }

            /// <summary>Asset name (also the mesh name).</summary>
            public string Id { get; }
            public bool HasEyes { get; }

            /// <summary>The eyes are the face atlas's (UV2.w face mask and UV0 on the front, RT-6v3.4b), not eye-colored vertices.</summary>
            public bool PaintedFace { get; }
            public Func<Mesh> Build { get; }
            public ShapeLevel Level { get; }

            /// <summary>The simple-data file of a Blender shape (absolute or project-relative), null for a recipe.</summary>
            public string DataPath { get; }

            /// <summary>The folder of the Blender scripts that wrote <see cref="DataPath"/> (for the source hash), null for a recipe.</summary>
            public string ScriptsFolder { get; }

            /// <summary>Fixed color whose frontmost vertex must stick out on +Z (null = symmetric shape, nothing to check).</summary>
            public Color32? FrontMarker { get; }
            public string Path => Folder + "/" + Id + ".asset";
            public Vector2Int Budget => UnitShapeAssets.Budget(Level);
        }

        /// <summary>The package's level name of a Blender shape level (<see cref="BibopziModel.Levels"/>).</summary>
        public static string LevelName(ShapeLevel level) => level.ToString().ToLowerInvariant();

        /// <summary>The Bibopzi model of a hat (the studio cast package's) at a shape level; its asset name is the cast's.</summary>
        private static Entry Bibopzi(string variant, ShapeLevel level)
        {
            BibopziHats.Hat hat = BibopziHats.All[BibopziHats.IndexOf(variant)];
            string data = BibopziModel.DataPath(variant, LevelName(level));
            return new Entry(BibopziCast.ModelName(hat, LevelName(level)), hat, level, data, BibopziModel.ScriptsFolder, UnitShapeRecipes.BibopziOrange);
        }

        /// <summary>What this game orders from the cast for its 3D shapes: every hat in the three levels, in <see cref="Folder"/>.</summary>
        public static CastOrder ModelOrder => new CastOrder
        {
            ModelFolder = Folder,
            ModelLevels = new[] { LevelName(ShapeLevel.Crowd), LevelName(ShapeLevel.Detail), LevelName(ShapeLevel.Reserve) },
        };

        /// <summary>Lab order: shape × eyes (the first is the provisional default while D25 is open).</summary>
        public static readonly Entry[] All =
        {
            new Entry("Bolinha", true, () => UnitShapeRecipes.Bolinha(true), UnitShapeRecipes.Eyes),
            new Entry("BolinhaNoEyes", false, () => UnitShapeRecipes.Bolinha(false), null),
            new Entry("Pintinho", true, () => UnitShapeRecipes.Pintinho(true), UnitShapeRecipes.Orange),
            new Entry("PintinhoNoEyes", false, () => UnitShapeRecipes.Pintinho(false), UnitShapeRecipes.Orange),
            // RT-6t.20: the three shapes sold in the shop (D31 A).
            new Entry("Coelhinho", true, () => UnitShapeRecipes.Coelhinho(true), UnitShapeRecipes.Eyes),
            new Entry("CoelhinhoNoEyes", false, () => UnitShapeRecipes.Coelhinho(false), null),
            new Entry("Sapinho", true, () => UnitShapeRecipes.Sapinho(true), UnitShapeRecipes.Eyes),
            new Entry("SapinhoNoEyes", false, () => UnitShapeRecipes.Sapinho(false), null),
            new Entry("Pinguim", true, () => UnitShapeRecipes.Pinguim(true), UnitShapeRecipes.Orange),
            new Entry("PinguimNoEyes", false, () => UnitShapeRecipes.Pinguim(false), UnitShapeRecipes.Orange),
            // 2026-11-25: Bibopzi, the default shape (user's decision); its feet stick out at the front. RT-6v3.4a: from Blender,
            // three levels (the eyeless variant of the RT-6t.22 recipe is gone: D25 A settled on eyes, the reserve is a level).
            Bibopzi("base", ShapeLevel.Crowd),
            Bibopzi("base", ShapeLevel.Detail),
            Bibopzi("base", ShapeLevel.Reserve),
            // D39 = B (2026-11-29): the shop's accessories, the same Bibopzi with a piece in place of the spring, in the same
            // three levels (the variants of the studio cast package's bibopzi.py).
            Bibopzi("chef", ShapeLevel.Crowd),
            Bibopzi("chef", ShapeLevel.Detail),
            Bibopzi("chef", ShapeLevel.Reserve),
            Bibopzi("heli", ShapeLevel.Crowd),
            Bibopzi("heli", ShapeLevel.Detail),
            Bibopzi("heli", ShapeLevel.Reserve),
            Bibopzi("fire", ShapeLevel.Crowd),
            Bibopzi("fire", ShapeLevel.Detail),
            Bibopzi("fire", ShapeLevel.Reserve),
        };

        /// <summary>The generated entry called <paramref name="id"/> (an unknown id is a programming error).</summary>
        public static Entry Named(string id)
        {
            return Array.Find(All, entry => entry.Id == id) ?? throw new ArgumentException($"no unit shape '{id}'", nameof(id));
        }

        /// <summary>The entry whose asset is at <paramref name="path"/>, or null.</summary>
        public static Entry AtPath(string path)
        {
            return Array.Find(All, entry => entry.Path == path);
        }

        [MenuItem("Claybreak/Build Unit Shapes")]
        public static void Build()
        {
            EnsureFolder(Folder);
            foreach (Entry entry in All)
            {
                if (entry.DataPath == null)
                {
                    Save(WithMarks(entry.Build()), entry.Path);
                }
            }

            // The Bibopzi's levels come from the studio cast package's cast (the same names and folder, so the same GUIDs).
            BibopziCast.Build(ModelOrder);
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// RT-6v3.4b: every crowd shape is drawn with the crowd's animated material (UV2 marks, face atlas by UV0). A recipe
        /// shape gets UV0 and UV2 written as zeros (nothing moves, no face) instead of leaving the channels to the platform's
        /// default for a missing stream.
        /// </summary>
        public static Mesh WithMarks(Mesh mesh)
        {
            int n = mesh.vertexCount;
            if (!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0))
            {
                mesh.SetUVs(0, new Vector2[n]);
            }

            if (!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord1))
            {
                mesh.SetUVs(1, new System.Collections.Generic.List<Vector4>(new Vector4[n]));
            }

            // D39: the crowd material reads the accent weight (UV3.x); a recipe shape has no accent parts.
            if (!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord2))
            {
                mesh.SetUVs(JungleDegree.StudioKit.Toon.ToonVinylAccent.UvChannel, new System.Collections.Generic.List<Vector2>(new Vector2[n]));
            }

            return mesh;
        }

        public static Mesh Load(Entry entry)
        {
            return AssetDatabase.LoadAssetAtPath<Mesh>(entry.Path);
        }

        private static void Save(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return;
            }

            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
