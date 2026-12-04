using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Claybreak.Tests
{
    /// <summary>
    /// RT-6t.16: every menu screen fits from 16:9 to 21:9. The canvas is drawn by the game camera into a texture of each
    /// portrait shape (1080 wide: 1920, 2340, 2400 and 2520 tall), so the canvas scaler sizes it as that phone would; on
    /// each screen (home, settings, the four shop tabs, worlds, result, continue offer) every active button must lie
    /// inside the screen, and a button in a scroll list inside the list's sides (the list's mask cuts the rest). With a GPU
    /// and <c>-screenFitCaptureDir &lt;folder&gt;</c> (batchmode without -nographics) it also saves one sheet per screen
    /// with the four shapes side by side (<c>telas-&lt;screen&gt;.png</c>, half size), plus the run HUD.
    /// RT-6t.17: every menu label is TextMeshPro drawn from the static atlas (no glyph missing), a button's caption fits
    /// its face, and the home level meter marks the boss level with the crown.
    /// </summary>
    public sealed class ScreenFitTests
    {
        private const string FolderArgument = "-screenFitCaptureDir";
        // K.v4d: the shapes, the button and text checks and the sheet are the kit's ScreenFit; this test knows the screens.
        private const int ScreenWidth = ScreenFit.Width;
        private static readonly int[] Heights = ScreenFit.Heights;
        private static readonly string[] ShapeNames = ScreenFit.ShapeNames;
        private const int Gap = 12;

        private static readonly string[] Screens = { "home", "ajustes", "loja-upgrades", "loja-elites", "loja-skins", "loja-formas", "mundos",
            "resultado-vitoria", "resultado-derrota", "continuar", "hud" };

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityTest]
        public IEnumerator EveryButtonFitsOnEveryPortraitShape()
        {
            string folder = Argument(FolderArgument);
            bool capture = folder != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Assert.AreEqual(FlowState.Menu, flow.State);
            // Enough coins that the shop shows its buy buttons enabled (the layout is the same either way).
            flow.Progress.Save.coins = 5000;

            var canvas = GameObject.Find("/Ui").GetComponent<Canvas>();
            var canvasRect = (RectTransform)canvas.transform;
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            RenderMode oldMode = canvas.renderMode;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = view;
            canvas.planeDistance = 1f;

            var sheets = new Dictionary<string, Texture2D>();
            var problems = new List<string>();
            try
            {
                for (int shape = 0; shape < Heights.Length; shape++)
                {
                    int height = Heights[shape];
                    var target = new RenderTexture(ScreenWidth, height, 24, RenderTextureFormat.ARGB32);
                    view.targetTexture = target;
                    yield return null;
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    Vector2 size = canvasRect.rect.size;
                    Assert.AreEqual(ScreenWidth, size.x, 1f, $"{ShapeNames[shape]}: the canvas does not match the width");
                    Assert.AreEqual(height, size.y, 1f, $"{ShapeNames[shape]}: the canvas is not the screen's shape");

                    for (int s = 0; s < Screens.Length; s++)
                    {
                        Show(flow, Screens[s]);
                        yield return null;
                        Canvas.ForceUpdateCanvases();
                        yield return null;
                        ScreenFit.CheckButtons(canvasRect, $"{ShapeNames[shape]} {Screens[s]}", problems);
                        ScreenFit.CheckTexts(canvasRect, $"{ShapeNames[shape]} {Screens[s]}", problems);
                        ScreenFit.CheckGrid(canvasRect, $"{ShapeNames[shape]} {Screens[s]}", problems);
                        if (Screens[s] == "home")
                        {
                            CheckBossCrown(flow, problems);
                        }
                        if (capture)
                        {
                            if (!sheets.TryGetValue(Screens[s], out Texture2D sheet))
                            {
                                sheet = ScreenFit.NewSheet(Gap);
                                sheets.Add(Screens[s], sheet);
                            }

                            ScreenFit.Paste(target, sheet, shape, Gap);
                        }
                    }

                    view.targetTexture = null;
                    UnityEngine.Object.Destroy(target);
                }

                if (capture)
                {
                    Directory.CreateDirectory(folder);
                    foreach (KeyValuePair<string, Texture2D> sheet in sheets)
                    {
                        sheet.Value.Apply();
                        File.WriteAllBytes(Path.Combine(folder, $"telas-{sheet.Key}.png"), sheet.Value.EncodeToPNG());
                    }
                }
            }
            finally
            {
                view.targetTexture = null;
                canvas.renderMode = oldMode;
                foreach (Texture2D sheet in sheets.Values)
                {
                    UnityEngine.Object.Destroy(sheet);
                }
            }

            Assert.IsEmpty(problems, "buttons off the screen:\n" + string.Join("\n", problems));
        }

        internal static void Show(ClaybreakFlow flow, string screen)
        {
            ClaybreakScreens screens = flow.Screens;
            Progression progress = flow.Progress;
            flow.Hud.Show(false);
            switch (screen)
            {
                case "home":
                    screens.ShowHome(progress);
                    break;
                case "ajustes":
                    // The fullest card: with the privacy options (shown where consent is asked).
                    screens.SetPrivacyVisible(true);
                    screens.ShowSettings();
                    break;
                case "loja-upgrades":
                    screens.ShowShop(progress);
                    Press("Ui/Screens/Shop/Safe/TabUPGRADES");
                    break;
                case "loja-elites":
                    Press("Ui/Screens/Shop/Safe/TabELITES");
                    break;
                case "loja-skins":
                    Press("Ui/Screens/Shop/Safe/TabPAINTS");
                    break;
                case "loja-formas":
                    // RT-6t.20: the SHAPES tab with one shape bought (BIBOPZI and BALL free, CHICK worn, the rest at their price).
                    progress.TryBuyShape(2);
                    Press("Ui/Screens/Shop/Safe/TabHATS");
                    break;
                case "mundos":
                    screens.ShowWorlds(progress);
                    break;
                case "resultado-vitoria":
                    screens.ShowResult(new LevelOutcome(true, 3, 120, null, false, null), "240 left standing", false);
                    screens.SetResultAd("WATCH AD  x2 COINS");
                    screens.SetResultUpgrade(progress, false);
                    break;
                case "resultado-derrota":
                    screens.ShowResult(new LevelOutcome(false, 0, 20, null, false, null), "the machine holds", false);
                    // The fullest loss card: the upgrade offer and POWER UP beside HOME.
                    screens.SetResultUpgrade(progress, true);
                    break;
                case "continuar":
                    screens.ShowContinue(40);
                    break;
                default:
                    screens.HideAll();
                    flow.Hud.Show(true);
                    flow.Hud.SetLevel("LEVEL 10");
                    flow.Hud.SetArmy(300);
                    flow.Hud.SetSpecials(12, true);
                    flow.Hud.SetCoins(12345);
                    flow.Hud.SetHint("DRAG TO PICK A GATE");
                    break;
            }
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            target.GetComponent<Button>().onClick.Invoke();
        }

        // The last level of the shown world is the boss: its meter mark is the crown, and the other used marks are dots.
        private static void CheckBossCrown(ClaybreakFlow flow, List<string> problems)
        {
            int count = flow.Progress.World.LevelCount;
            Transform dots = GameObject.Find("Ui/Screens/Home/Safe/LevelMeter/Dots").transform;
            for (int i = 0; i < count && i < dots.childCount; i++)
            {
                Sprite sprite = dots.GetChild(i).GetComponent<Image>().sprite;
                bool crown = sprite != null && sprite.name == "Crown";
                if (crown != (i == count - 1))
                {
                    problems.Add($"home: level mark {i + 1} of {count} is {(sprite == null ? "empty" : sprite.name)}");
                }
            }
        }

        internal static string Argument(string name)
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
