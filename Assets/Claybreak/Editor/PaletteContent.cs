using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>One world palette as written in the art direction (sRGB hex), in <see cref="ToonPalette.ColorNames"/> order.</summary>
    public sealed class PaletteDefinition
    {
        public string Name;
        public string SkyTop, SkyBottom, Fog, Ground, Track, TrackStripe, Crowd, FoliageDark, FoliageLight, Trunk, Rock,
            UiAccent, UiInk, TowerLight, TowerDark, TowerDetail, Defense;

        /// <summary>D41.3: the parts' color of the free world color in this world (not a palette role; null = their own).</summary>
        public string Parts;
        // Tower* fill the palette's structure colors (the towers are this game's structures).
        // RT-6v3.3 (D36): colored depth fog, from the middle of the play area to just past the camera far clip (170 m): the far
        // ground meets the fog color at the horizon, the towers keep most of their colors (structures take a third of it) and
        // the props come in at the horizon almost fully fogged (review round 1).
        public float FogStart = 40f;
        public float FogEnd = 180f;

        public string[] Hex => new[]
        {
            SkyTop, SkyBottom, Fog, Ground, Track, TrackStripe, Crowd, FoliageDark, FoliageLight, Trunk, Rock, UiAccent, UiInk,
            TowerLight, TowerDark, TowerDetail, Defense,
        };
    }

    /// <summary>
    /// The world palettes as code, like the rest of the content: the scene builder rewrites the assets from here on every build,
    /// so a palette change is a reviewed edit of this file. D41.3 = A (2026-11-30): every world is a cheerful day (before, RT-6v3.3
    /// D36's "night factory" with a dark blue sky), each with its own accents, and still follows the D36
    /// contrast logic, checked by the style validator: the crowd is the most saturated color (CIELAB chroma 81–108), the
    /// track is neutral (chroma ≤ 15) and far from the crowd in value (|ΔL*| ≥ 30: light track in worlds 1–3, dark in world 4
    /// for the light lime crowd), the defenses sit across the hue wheel from the crowd (≥ 115°). The fog is on again
    /// (D36 revises RT-6t.13), in the color of the world's horizon (the sky bottom), so the far ground melts into the sky. Asset names stay the first palettes' (stable ids).
    /// </summary>
    public static class PaletteContent
    {
        public const string Folder = WorldContent.DataFolder + "/Palettes";

        /// <summary>One palette per world, in catalog order.</summary>
        public static PaletteDefinition[] Palettes => new[]
        {
            // D41.3 = A (2026-11-30, "A, parque de manhã"): every world is a cheerful day; world 1 the morning park, worlds
            // 2-4 its sisters (beach afternoon, candy orchard, frozen-lake morning). Same D36 contrast logic, same crowd colors.
            new PaletteDefinition
            {
                Name = "Pastel",
                SkyTop = "#5bb8f5", SkyBottom = "#c4e8ff", Fog = "#c4e8ff", Ground = "#7ccb5c",
                Track = "#fbf7ee", TrackStripe = "#efe6d4", Crowd = "#ff2e9a", Parts = "#ffd23f",
                FoliageDark = "#3d9b47", FoliageLight = "#93da62", Trunk = "#9a6a44", Rock = "#f2ecdc",
                UiAccent = "#ff6f91", UiInk = "#3b2f4a",
                TowerLight = "#fffaf0", TowerDark = "#5b7bd6", TowerDetail = "#ffcf3a", Defense = "#1f8a6e",
            },
            new PaletteDefinition
            {
                Name = "PorDoSol",
                SkyTop = "#3fb6e8", SkyBottom = "#d2f3f7", Fog = "#d2f3f7", Ground = "#e9d98f",
                Track = "#fbf8f1", TrackStripe = "#efe8da", Crowd = "#f0600a", Parts = "#2f7be8",
                FoliageDark = "#2f9a78", FoliageLight = "#86d6a2", Trunk = "#9a6a44", Rock = "#f7e7c4",
                UiAccent = "#f26a5a", UiInk = "#2d2448",
                // 2026-12-03 (T-COR-M2): the defense blue lost 14% of its chroma (was #3a52c8, same hue and value). On screen it had
                // become as vivid as the army in the assault (50.4 against 50.3: the D36 rule failed); the army must lead.
                TowerLight = "#fffaf2", TowerDark = "#3f86c0", TowerDetail = "#ffb347", Defense = "#4754b9",
            },
            new PaletteDefinition
            {
                Name = "Doce",
                SkyTop = "#86ccff", SkyBottom = "#ffe0ef", Fog = "#ffe0ef", Ground = "#96dcb4",
                Track = "#fdfaf4", TrackStripe = "#f1e9ea", Crowd = "#a03cff", Parts = "#ffd23f",
                FoliageDark = "#49b37f", FoliageLight = "#b2eec6", Trunk = "#b07a5a", Rock = "#ffc6dc",
                UiAccent = "#2fa7e6", UiInk = "#24435a",
                TowerLight = "#fffaf4", TowerDark = "#d86a9a", TowerDetail = "#5ff2c2", Defense = "#9a8a08",
            },
            new PaletteDefinition
            {
                Name = "Aurora",
                SkyTop = "#6cbcf2", SkyBottom = "#86b0d6", Fog = "#86b0d6", Ground = "#2f7a9e",
                Track = "#1c2030", TrackStripe = "#272c3e", Crowd = "#9be21c", Parts = "#ff5fa0",
                FoliageDark = "#2f8a6a", FoliageLight = "#7fc9a5", Trunk = "#6a5a52", Rock = "#cfdff2",
                UiAccent = "#ff8a5c", UiInk = "#22313f",
                TowerLight = "#f4f9ff", TowerDark = "#4a64b0", TowerDetail = "#6af0ff", Defense = "#7a2f9e",
            },
        };

        public static string PalettePath(int world) => $"{Folder}/{Palettes[world].Name}.asset";

        /// <summary>The palette asset of a world (catalog index), or null before the first build.</summary>
        public static ToonPalette Load(int world) => AssetDatabase.LoadAssetAtPath<ToonPalette>(PalettePath(world));

        /// <summary>Writes every palette asset from <see cref="Palettes"/>.</summary>
        public static void Write()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder(WorldContent.DataFolder, "Palettes");
            }

            PaletteDefinition[] definitions = Palettes;
            for (int w = 0; w < definitions.Length; w++)
            {
                string path = PalettePath(w);
                var palette = AssetDatabase.LoadAssetAtPath<ToonPalette>(path);
                if (palette == null)
                {
                    palette = ScriptableObject.CreateInstance<ToonPalette>();
                    AssetDatabase.CreateAsset(palette, path);
                }

                palette.EditorAssign(Colors(definitions[w]), definitions[w].FogStart, definitions[w].FogEnd);
                EditorUtility.SetDirty(palette);
            }
        }

        /// <summary>D41.3: the parts' color of world <paramref name="world"/>'s free world color (alpha 0 = their own).</summary>
        public static Color PartsOf(int world)
        {
            string hex = world >= 0 && world < Palettes.Length ? Palettes[world].Parts : null;
            return hex != null && ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.clear;
        }

        /// <summary>The colors of a definition, parsed from its hex values.</summary>
        public static Color[] Colors(PaletteDefinition definition)
        {
            string[] hex = definition.Hex;
            var colors = new Color[hex.Length];
            for (int i = 0; i < hex.Length; i++)
            {
                if (!ColorUtility.TryParseHtmlString(hex[i], out colors[i]))
                {
                    throw new System.FormatException($"palette {definition.Name}: '{hex[i]}' ({ToonPalette.ColorNames[i]}) is not a color");
                }
            }

            return colors;
        }
    }
}
