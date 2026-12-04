using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-03 (user: "novos desafios devem ser corretamente mostrados... eu nem sabia que tinha escudo os chefes"): the
    /// notice of a new challenge for the user's look, written as <c>avisos.png</c> - the old gold line, then the card in the
    /// run (a twist, a trap) and at the firing line (a defense with the arrow on it, the shield, the boss).
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.CalloutCaptureTests -calloutCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class CalloutCaptureTests
    {
        private const string FolderArgument = "-calloutCaptureDir";
        private const int Width = 1080;
        private const int Height = 2354;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = false;
            ClaybreakFlow.EditorStartsWithoutTap = false;
#endif
            Time.timeScale = 1f;
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureTheNotices()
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
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            StoreCaptureTestsUi.OnCamera(view);
            using var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height);
            using var sheet = new ShapeSkinCaptureTests.Sheet(6, 1, Width, Height);
            float deadline = Time.realtimeSinceStartup + 20f;
            while ((flow.State != FlowState.Run || flow.Crowd.Speed <= 0f) && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            yield return new WaitForSeconds(1.5f);
            flow.Hud.Banner("NEW: THE SHIELD!");
            yield return new WaitForSeconds(0.4f);
            yield return shot.Take();
            sheet.Put(0, 0, shot.Panel);
            flow.Hud.ClearBanner();

            int panel = 1;
            foreach (Mechanic mechanic in new[] { Mechanic.GoldGates, Mechanic.Saw })
            {
                callout.Announce(mechanic, default, false);
                yield return new WaitForSecondsRealtime(0.5f);
                Assert.IsTrue(callout.Showing, "the card is up");
                Assert.AreEqual(0f, Time.timeScale, "the game stands still while it is read");
                yield return shot.Take();
                sheet.Put(panel++, 0, shot.Panel);
                callout.Clear();
            }

            Assert.AreEqual(1f, Time.timeScale, "and goes on after it");
            deadline = Time.realtimeSinceStartup + 60f;
            while (flow.State != FlowState.Assault && flow.State != FlowState.Lost && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State);
            yield return new WaitForSeconds(1.2f);
            Vector3 muzzle = Object.FindFirstObjectByType<AssaultTower>().Muzzle.position;
            callout.Announce(Mechanic.Cannon, muzzle, true);
            callout.Announce(Mechanic.Shield, muzzle, true);
            callout.AnnounceBoss(BossRules.Title, BossRules.Rule(BossRule.ShieldReturns), muzzle);
            for (int i = 0; i < 3; i++)
            {
                float until = Time.realtimeSinceStartup + MechanicCallout.SkipAfter + 0.2f;
                while (Time.realtimeSinceStartup < until)
                {
                    yield return null;
                }

                Assert.IsTrue(callout.Showing && callout.CanClose, "one notice after the other, each until the tap");
                yield return shot.Take();
                sheet.Put(panel++, 0, shot.Panel);
                callout.Close();
                yield return null;
            }

            callout.Clear();
            sheet.Save(Path.Combine(folder, "avisos.png"));
        }
    }
}
