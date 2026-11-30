using System;
using System.Collections;
using System.IO;
using JungleDegree.StudioKit.Toon;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// D41.3 (art direction "funny and cheerful", D41 = A): the choice sheet of character + scenery. Each column is one
    /// look on world 1 in the real game (the opening on the leader, then the run a moment later), on the OPPO CPH2791
    /// screen shape (1080×2354, half size): the current night palette, then three daylight candidates that only swap data
    /// (sky, fog, ground, track, trees, rocks, tower colors, the crowd's body and parts colors and the light), so whichever
    /// the user picks is a palette edit, not new art. Nothing here changes the game. Runs only when asked and with a GPU
    /// (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter DaylightLookCaptureTests -daylightCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class DaylightLookCaptureTests
    {
        private const string FolderArgument = "-daylightCaptureDir";
        private const int Width = 540;
        private const int Height = 1177;

        /// <summary>A candidate look: palette colors (sRGB hex), the crowd's body and parts colors, and the light.</summary>
        private sealed class Candidate
        {
            public string Name;
            public string SkyTop, SkyBottom, Ground, Track, Stripe, FoliageDark, FoliageLight, Trunk, Rock;
            public string TowerLight, TowerDark, TowerDetail, Defense, Body, Parts;
            public Color Ambient;
            public Color Sun;
            public float SunIntensity;
        }

        private static readonly Candidate[] Candidates =
        {
            new Candidate
            {
                Name = "A-parque", SkyTop = "#5bb8f5", SkyBottom = "#c4e8ff", Ground = "#7ccb5c", Track = "#fbf7ee",
                Stripe = "#efe6d4", FoliageDark = "#3d9b47", FoliageLight = "#93da62", Trunk = "#9a6a44", Rock = "#f2ecdc",
                TowerLight = "#fffaf0", TowerDark = "#5b7bd6", TowerDetail = "#ffcf3a", Defense = "#d0453a",
                Body = "#ff4fa3", Parts = "#ffd23f",
                Ambient = new Color(0.58f, 0.6f, 0.62f), Sun = new Color(1f, 0.96f, 0.88f), SunIntensity = 1.25f,
            },
            new Candidate
            {
                Name = "B-algodao-doce", SkyTop = "#ff9fca", SkyBottom = "#ffe4f0", Ground = "#93dcc2", Track = "#fffaf6",
                Stripe = "#f4e8ee", FoliageDark = "#52bf9d", FoliageLight = "#b8f0d8", Trunk = "#c48cab", Rock = "#fff1b8",
                TowerLight = "#fffaf6", TowerDark = "#8b6ad8", TowerDetail = "#ff8fc0", Defense = "#e0603a",
                Body = "#3f7bff", Parts = "#ffffff",
                Ambient = new Color(0.62f, 0.58f, 0.62f), Sun = new Color(1f, 0.95f, 0.95f), SunIntensity = 1.2f,
            },
            new Candidate
            {
                Name = "C-tarde-dourada", SkyTop = "#ffa04c", SkyBottom = "#ffe4a6", Ground = "#b8d850", Track = "#fff8ea",
                Stripe = "#f2e5cc", FoliageDark = "#4f9e36", FoliageLight = "#c8e95e", Trunk = "#8a5530", Rock = "#ffe9c2",
                TowerLight = "#fff8ea", TowerDark = "#c0503a", TowerDetail = "#3fd0ff", Defense = "#7a3fd0",
                Body = "#19b6e6", Parts = "#ff7a3d",
                Ambient = new Color(0.62f, 0.56f, 0.48f), Sun = new Color(1f, 0.9f, 0.75f), SunIntensity = 1.25f,
            },
        };

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorPlaysIntro = false;
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
            ToonVinylAccent.Clear();
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureTheCurrentLookAndThreeDaylightLooks()
        {
            string folder = Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
            using var sheet = new ShapeSkinCaptureTests.Sheet(Candidates.Length + 1, 2, Width, Height);
            for (int column = 0; column <= Candidates.Length; column++)
            {
                Candidate candidate = column == 0 ? null : Candidates[column - 1];
#if UNITY_EDITOR
                ClaybreakFlow.EditorUsesFreshSave = true;
                ClaybreakFlow.EditorStartsWithoutTap = true;
                ClaybreakFlow.EditorPlaysIntro = true;
#endif
                yield return ClaybreakSceneTests.LoadScene(false);
                var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
                Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
                yield return WaitFor(() => flow.InIntro, 5f);
                Assert.IsTrue(flow.InIntro, "the first level opens on the leader");
                ToonPalette palette = null;
                if (candidate != null)
                {
                    palette = Dress(flow, candidate);
                }

                Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
                using (var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height))
                {
                    yield return new WaitForSeconds(0.7f);
                    yield return shot.Take();
                    sheet.Put(column, 0, shot.Panel);
                    yield return WaitFor(() => !flow.InIntro, ClaybreakFlow.IntroSeconds + 1f);
                    yield return new WaitForSeconds(1.2f);
                    yield return shot.Take();
                    sheet.Put(column, 1, shot.Panel);
                }

                Debug.Log($"[DaylightCapture] {(candidate == null ? "current" : candidate.Name)} done");
                if (palette != null)
                {
                    UnityEngine.Object.Destroy(palette);
                }
            }

            sheet.Save(Path.Combine(folder, "personagem-cenario.png"));
        }

        // The candidate on world 1: the scenery's palette, density and light, then the army's body and parts colors.
        private static ToonPalette Dress(ClaybreakFlow flow, Candidate c)
        {
            ToonPalette palette = ScriptableObject.CreateInstance<ToonPalette>();
            string json = "{"
                + Field("skyTop", c.SkyTop) + Field("skyBottom", c.SkyBottom) + Field("fog", c.SkyBottom)
                + "\"fogStart\":40,\"fogEnd\":180,"
                + Field("ground", c.Ground) + Field("track", c.Track) + Field("trackStripe", c.Stripe)
                + Field("crowd", c.Body) + Field("foliageDark", c.FoliageDark) + Field("foliageLight", c.FoliageLight)
                + Field("trunk", c.Trunk) + Field("rock", c.Rock) + Field("uiAccent", "#ff6f91") + Field("uiInk", "#3b2f4a")
                + Field("structureLight", c.TowerLight) + Field("structureDark", c.TowerDark)
                + Field("structureDetail", c.TowerDetail) + Field("defense", c.Defense).TrimEnd(',')
                + "}";
            JsonUtility.FromJsonOverwrite(json, palette);
            Assert.IsNull(palette.Validate(), "the candidate palette is usable");
            WorldLook look = flow.Progress.Catalog.Worlds[0].world.Look;
            look.palette = palette;
            look.ambient = c.Ambient;
            look.sun = c.Sun;
            look.sunIntensity = c.SunIntensity;
            flow.Scenery.Apply(0, look);
            Color body = Hex(c.Body);
            flow.Crowd.Wear(body);
            flow.Field.Wear(body);
            ToonVinylAccent.Wear(Hex(c.Parts));
            return palette;
        }

        private static string Field(string name, string hex)
        {
            Color color = Hex(hex);
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "\"{0}\":{{\"r\":{1:R},\"g\":{2:R},\"b\":{3:R},\"a\":1}},", name, color.r, color.g, color.b);
        }

        private static Color Hex(string hex)
        {
            Assert.IsTrue(ColorUtility.TryParseHtmlString(hex, out Color color), hex);
            return color;
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!condition() && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            yield return null;
        }

        private static string Argument(string name)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == name)
                {
                    return arguments[i + 1];
                }
            }

            return null;
        }
    }
}
