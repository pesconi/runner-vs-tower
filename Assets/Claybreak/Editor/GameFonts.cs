using System;
using JungleDegree.StudioKit.Editor;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace Claybreak.Editor
{
    /// <summary>
    /// The game's type (RT-6t.9): Baloo 2 ExtraBold (SIL OFL 1.1, from github.com/google/fonts, instanced to weight 800
    /// by <c>Tools/fonts/baloo2-extrabold.py</c>; register in docs/audio-licenses.md). The TTF itself is the dynamic font
    /// of every <c>UI.Text</c> and world <c>TextMesh</c>; the outlined texts (gate labels, army counter, floating number)
    /// use a static TextMeshPro SDF asset baked from it with a fixed character set, and four outline presets sharing its
    /// atlas. Built once and kept (rebuilt only when missing or when the character set no longer fits). The baking, the
    /// presets and the icon sheet are the kit's font factory (<see cref="SdfFontFactory"/>, K.v4d); this class names the
    /// font, the roles and the icons.
    /// </summary>
    public static class GameFonts
    {
        public const string Folder = ClaybreakSceneBuilder.Root + "/Fonts";
        public const string TtfPath = Folder + "/Baloo2-ExtraBold.ttf";
        public const string SdfPath = Folder + "/Baloo2-ExtraBold SDF.asset";
        public const string GateGoodPath = Folder + "/Baloo2 Gate Good.mat";
        public const string GateBadPath = Folder + "/Baloo2 Gate Bad.mat";
        public const string FloatPath = Folder + "/Baloo2 Float.mat";
        public const string CounterPath = Folder + "/Baloo2 Counter.mat";
        /// <summary>RT-6t.17: menu text on a colored face (white with the ink outline; the vertex color tints the face).</summary>
        public const string UiPath = Folder + "/Baloo2 Ui.mat";
        /// <summary>RT-6t.17: menu text on a light card (no outline; the vertex color is the ink).</summary>
        public const string InkPath = Folder + "/Baloo2 Ink.mat";
        /// <summary>RT-6t.17: the inline icons of the menus (star, coin: <see cref="UiIcons"/>), one TMP sprite asset.</summary>
        public const string IconsTexturePath = Folder + "/GameIcons.png";
        public const string IconsPath = Folder + "/GameIcons.asset";
        private const int IconCell = 128;

        /// <summary>
        /// Every character the outlined texts may draw: printable ASCII, the true math signs (minus, times, divide) and
        /// the Portuguese accents (a localized HUD later reuses the same atlas).
        /// </summary>
        public static readonly string Characters = BuildCharacters();

        // The prototype's colors (docs/direcao-visual-crowd.md items 19-21).
        public static readonly Color GoodOutline = Hex("#0f3d2b");
        public static readonly Color BadOutline = Hex("#4f0d19");
        public static readonly Color CounterOutline = Hex("#3b2f4a");

        private const int SamplingPointSize = 64;
        private const int AtlasPadding = 8;
        private const int AtlasSize = 1024;

        public static Font Ttf()
        {
            return AssetDatabase.LoadAssetAtPath<Font>(TtfPath) ?? throw new InvalidOperationException(TtfPath + " is missing.");
        }

        public static TMP_FontAsset Sdf()
        {
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SdfPath) ?? throw new InvalidOperationException(SdfPath + " is missing (build the scene).");
        }

        public static Material Preset(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path) ?? throw new InvalidOperationException(path + " is missing (build the scene).");
        }

        /// <summary>Bakes the SDF asset when missing or incomplete, then (re)writes the four outline presets.</summary>
        public static void BuildAssets()
        {
            TMP_FontAsset sdf = SdfFontFactory.EnsureStatic(Ttf(), SdfPath, Characters, SamplingPointSize, AtlasPadding, AtlasSize);

            // RT-6v3.3: darker and thicker outlines (review: the white number alone is 1.8:1 on a light pink panel), so the gate numbers stay legible over every world's track after the
            // post (measured fill against outline in the style capture, at least 3:1).
            // Players' report (version 1.0): the outline of the numbers read as too heavy; the number presets carry half of it (the HUD's counter a little more, its lines sit on the pale track).
            WritePreset(GateGoodPath, sdf, Color.white, GoodOutline, 0.2f);
            WritePreset(GateBadPath, sdf, Color.white, BadOutline, 0.2f);
            WritePreset(FloatPath, sdf, Color.white, Color.white, 0.09f);
            WritePreset(CounterPath, sdf, Color.white, CounterOutline, 0.15f);
            WritePreset(UiPath, sdf, Color.white, CounterOutline, 0.2f);
            WritePreset(InkPath, sdf, Color.white, CounterOutline, 0f);
            BuildIcons();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Characters of <see cref="Characters"/> the asset cannot draw (empty = complete).</summary>
        public static string MissingCharacters(TMP_FontAsset sdf) => SdfFontFactory.MissingCharacters(sdf, Characters);

        private static void WritePreset(string path, TMP_FontAsset sdf, Color face, Color outline, float width)
        {
            SdfFontFactory.WritePreset(path, sdf, face, outline, width);
        }

        private static string BuildCharacters()
        {
            // RT-6t.17: the menus are TextMeshPro too (cent sign and the play arrow of the buttons).
            return SdfFontFactory.Ascii + "−×÷·…¢▶" + SdfFontFactory.PortugueseAccents;
        }

        public static TMP_SpriteAsset Icons()
        {
            return AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(IconsPath) ?? throw new InvalidOperationException(IconsPath + " is missing (build the scene).");
        }

        // The icon sheet (one 128 px cell per icon, drawn here) and its TMP sprite asset, written by the kit's font factory.
        private static void BuildIcons()
        {
            SdfFontFactory.BuildIconSheet(IconsTexturePath, IconsPath, new[] { UiIcons.StarName, UiIcons.CoinName }, IconCell,
                (icon, point) => icon == 0 ? StarPixel(point) : CoinPixel(point));
        }

        private static readonly Color IconInk = new Color(0.231f, 0.184f, 0.29f, 1f);
        private static readonly Color IconGold = new Color(1f, 0.81f, 0.227f, 1f);
        private static readonly Color IconRim = new Color(0.93f, 0.6f, 0.12f, 1f);
        private static readonly Color IconShine = new Color(1f, 0.92f, 0.6f, 1f);

        // A five-point star, gold over an ink rim.
        private static Color StarPixel(Vector2 point)
        {
            var center = new Vector2(IconCell * 0.5f, IconCell * 0.47f);
            if (InStar(point, center, 62f, 28f))
            {
                return InStar(point, center, 50f, 22f) ? IconGold : IconInk;
            }

            return Color.clear;
        }

        // A coin: ink rim, orange edge, gold face with a lighter mark.
        private static Color CoinPixel(Vector2 point)
        {
            float distance = Vector2.Distance(point, new Vector2(IconCell * 0.5f, IconCell * 0.5f));
            if (distance > 58f)
            {
                return Color.clear;
            }

            if (distance > 50f)
            {
                return IconInk;
            }

            if (distance > 40f)
            {
                return IconRim;
            }

            var mark = new Vector2(point.x - IconCell * 0.5f, point.y - IconCell * 0.5f);
            return Mathf.Abs(mark.x) < 8f && Mathf.Abs(mark.y) < 24f ? IconShine : IconGold;
        }

        private static bool InStar(Vector2 point, Vector2 center, float outer, float inner)
        {
            var polygon = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
                float radius = i % 2 == 0 ? outer : inner;
                polygon[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }

            return SdfFontFactory.InPolygon(polygon, point);
        }


        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}
