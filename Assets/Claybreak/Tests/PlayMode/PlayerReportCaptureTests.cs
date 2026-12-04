using System.Collections;
using System.IO;
using JungleDegree.StudioKit.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-04, the players' reports, for the user's look: <c>relatos.png</c>, two rows of six panels. Top row: the
    /// screen as it was (the new piece turned off); bottom row: as it is now. Panels: the first run (the hand, DRAG), the
    /// first assault (the hand, HOLD), a notice (TAP TO CONTINUE), the full chest waiting for the tap, the chest opened,
    /// the settings page (BACK, then OK after a switch).
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.PlayerReportCaptureTests -reportCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class PlayerReportCaptureTests
    {
        private const string FolderArgument = "-reportCaptureDir";
        private const int Width = 540;
        private const int Height = 1170;

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureThePlayersReports()
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            var callout = Object.FindFirstObjectByType<MechanicCallout>(FindObjectsInactive.Include);
            var tutor = Object.FindFirstObjectByType<GestureTutor>(FindObjectsInactive.Include);
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            StoreCaptureTestsUi.OnCamera(view);
            using var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height);
            using var sheet = new ShapeSkinCaptureTests.Sheet(6, 2, Width, Height);

            // 0: the first run. The hand slides; the old screen had the hint line alone (for 2.5 s).
            float deadline = Time.realtimeSinceStartup + 20f;
            while ((flow.State != FlowState.Run || !tutor.Showing) && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsTrue(tutor.Showing, "no hand on the first run");
            GameObject tutorRoot = GameObject.Find("/Ui/Hud/GestureTutor");
            yield return new WaitForSecondsRealtime(0.75f);
            yield return shot.Take();
            sheet.Put(0, 1, shot.Panel);
            tutorRoot.SetActive(false);
            yield return shot.Take();
            sheet.Put(0, 0, shot.Panel);

            // 2: a notice, with and without the line that says how to close it.
            callout.Announce(Mechanic.Saw, default, false);
            yield return new WaitForSecondsRealtime(MechanicCallout.SkipAfter + 0.3f);
            GameObject prompt = GameObject.Find("/Ui/Hud/Callout/Prompt");
            yield return shot.Take();
            sheet.Put(2, 1, shot.Panel);
            prompt.SetActive(false);
            yield return null;
            // The card's own Update turns the line back on: take the old look with the card's script paused for a frame.
            callout.enabled = false;
            prompt.SetActive(false);
            yield return shot.Take();
            sheet.Put(2, 0, shot.Panel);
            callout.enabled = true;
            callout.Close();

            // 1: the first assault.
            deadline = Time.realtimeSinceStartup + 90f;
            while (flow.State != FlowState.Assault && flow.State != FlowState.Lost && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State);
            yield return new WaitForSecondsRealtime(1.6f);
            Assert.IsTrue(tutor.Showing && tutor.Shown == Gesture.Hold, "no hand on the first assault");
            yield return shot.Take();
            sheet.Put(1, 1, shot.Panel);
            tutorRoot.SetActive(false);
            yield return shot.Take();
            sheet.Put(1, 0, shot.Panel);

            // 3 and 4: the full chest. It used to open by itself half a second after the bar filled.
            ClaybreakCatalog catalog = flow.Progress.Catalog;
            var opening = new LevelOutcome(true, 3, 120, null, false, null, new ChestOutcome(ChestRules.WinsPerChest, true, 150, -1, -1), 3);
            flow.Hud.Show(false);
            flow.Screens.ShowResult(opening, "RESCUED 3  ·  42 left standing", false, "NEXT: A WALL!", catalog);
            ChestBadge chest = GameObject.Find("/Ui/Screens/Result").GetComponentInChildren<ChestBadge>(false);
            yield return new WaitForSecondsRealtime(ChestBadge.FillSeconds + 0.33f);
            Assert.IsTrue(chest.Waiting);
            yield return shot.Take();
            sheet.Put(3, 1, shot.Panel);
            chest.OpenNow();
            yield return new WaitForSecondsRealtime(ChestBadge.OpenSeconds + 0.2f);
            yield return shot.Take();
            sheet.Put(4, 1, shot.Panel);
            sheet.Put(3, 0, shot.Panel);
            sheet.Put(4, 0, shot.Panel);

            // 5: settings. BACK as it opens; OK once a switch changed.
            bool sound = GameAudio.SoundMuted;
            flow.Screens.ShowSettings();
            yield return new WaitForSecondsRealtime(0.2f);
            yield return shot.Take();
            sheet.Put(5, 0, shot.Panel);
            GameAudio.SetSoundMuted(!sound);
            flow.Screens.ShowSettings();
            GameAudio.SetSoundMuted(sound);
            GameObject.Find("/Ui/Screens/Settings/Safe/Sound").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            GameObject.Find("/Ui/Screens/Settings/Safe/Sound").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            GameObject.Find("/Ui/Screens/Settings/Safe/Music").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            bool changed = flow.Screens.SettingsChanged;
            yield return new WaitForSecondsRealtime(0.2f);
            yield return shot.Take();
            sheet.Put(5, 1, shot.Panel);
            GameObject.Find("/Ui/Screens/Settings/Safe/Music").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            GameAudio.SetSoundMuted(sound);
            Assert.IsTrue(changed, "the settings page did not see the change");
            sheet.Save(Path.Combine(folder, "relatos.png"));
        }

        /// <summary>
        /// A player: "remover contorno na fonte dos números ou remover grossura". <c>numeros.png</c>: three columns (the
        /// outline as published, thin, none) by two rows (the gates ahead; just after a gate, with the number that jumps
        /// and the counter). The game stands still while the three are taken, so only the outline differs.
        /// </summary>
        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureTheNumberOutlines()
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            StoreCaptureTestsUi.OnCamera(view);
            using var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height);
            using var sheet = new ShapeSkinCaptureTests.Sheet(3, 2, Width, Height);
            float deadline = Time.realtimeSinceStartup + 20f;
            while (flow.State != FlowState.Run && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            var materials = new System.Collections.Generic.Dictionary<Material, float>();
            foreach (TMPro.TMP_Text text in Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Material material = text.fontSharedMaterial;
                if (material != null && System.Array.IndexOf(NumberPresets, material.name) >= 0 && !materials.ContainsKey(material))
                {
                    materials.Add(material, material.GetFloat(TMPro.ShaderUtilities.ID_OutlineWidth));
                }
            }

            Assert.AreEqual(NumberPresets.Length, materials.Count, "not every number preset is in the scene");
            try
            {
                float firstZ = flow.ActiveLevel.RunGates[0].z;
                for (int row = 0; row < 2; row++)
                {
                    int army = flow.Crowd.Army;
                    deadline = Time.realtimeSinceStartup + 30f;
                    while ((row == 0 ? flow.Crowd.Position.z <= firstZ - 9f : flow.Crowd.Army == army) && Time.realtimeSinceStartup < deadline)
                    {
                        yield return null;
                    }

                    if (row == 1)
                    {
                        yield return new WaitForSeconds(0.12f);
                    }

                    Time.timeScale = 0f;
                    for (int column = 0; column < OutlineWidths.Length; column++)
                    {
                        foreach (System.Collections.Generic.KeyValuePair<Material, float> entry in materials)
                        {
                            entry.Key.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, OutlineWidths[column][System.Array.IndexOf(NumberPresets, entry.Key.name)]);
                        }

                        yield return null;
                        yield return shot.Take();
                        sheet.Put(column, row, shot.Panel);
                    }

                    Time.timeScale = 1f;
                }
            }
            finally
            {
                foreach (System.Collections.Generic.KeyValuePair<Material, float> entry in materials)
                {
                    entry.Key.SetFloat(TMPro.ShaderUtilities.ID_OutlineWidth, entry.Value);
                }
            }

            sheet.Save(Path.Combine(folder, "numeros.png"));
        }

        // The outline presets that draw numbers (GameFonts): gate labels of each side, the jumping number, the HUD's counter.
        private static readonly string[] NumberPresets = { "Baloo2 Gate Good", "Baloo2 Gate Bad", "Baloo2 Float", "Baloo2 Counter" };

        // Outline width of each preset above, by column: as published (version 1.0), thin (GameFonts today), none.
        private static readonly float[][] OutlineWidths =
        {
            new[] { 0.4f, 0.4f, 0.18f, 0.22f },
            new[] { 0.2f, 0.2f, 0.09f, 0.15f },
            new[] { 0f, 0f, 0f, 0f },
        };
    }
}
