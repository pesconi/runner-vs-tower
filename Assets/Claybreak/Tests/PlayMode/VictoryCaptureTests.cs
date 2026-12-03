using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// D40 record (user decision 2026-11-29, option A): the leader's size steps with the army, the victory build (the
    /// survivors fly to their places in a giant Bibopzi, glow, and the smooth giant wearing the skin dances above the result
    /// card) and the defeat (the leader alone, sad, above the card), on the OPPO CPH2791 screen shape (1080×2354, half
    /// size), wearing the MINT CHIP paint and the CHEF BOP hat. Runs only when asked and with a GPU (batchmode without
    /// -nographics): <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.VictoryCaptureTests -victoryCaptureDir &lt;folder&gt;</c>.
    /// Without the folder it still checks the build's numbers (one piece per survivor, the giant shown, the leader back).
    /// </summary>
    public sealed class VictoryCaptureTests
    {
        private const string FolderArgument = "-victoryCaptureDir";
        private const int Width = 540;
        private const int Height = 1177;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorPlaysIntro = false;
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator TheSurvivorsBuildTheGiantAndTheLeaderGrowsWithTheArmy()
        {
            string folder = Argument(FolderArgument);
            bool capture = folder != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            ClaybreakFlow flow = null;
            yield return Start(f => flow = f);
            RunCrowd crowd = flow.Crowd;
            Camera view = crowd.CameraRig.GetComponent<Camera>();
            using var shot = capture ? new ShapeSkinCaptureTests.Shot(view, Width, Height) : null;
            using var tiers = capture ? new ShapeSkinCaptureTests.Sheet(3, 1, Width, Height) : null;
            using var build = capture ? new ShapeSkinCaptureTests.Sheet(9, 1, Width, Height) : null;

            yield return new WaitForSeconds(1f);
            Assert.AreEqual(CrowdLeader.Scale, crowd.Leader.TargetScale, 1e-4f, "a small army: the run size");
            yield return Take(shot, tiers, 0, "small", flow);
            crowd.SetArmy(40);
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(LeaderTiers.ScaleFor(40), crowd.Leader.CurrentScale, 0.05f, "eased to the next step");
            yield return Take(shot, tiers, 1, "40", flow);
            crowd.SetArmy(crowd.MaximumArmy);
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(LeaderTiers.Largest, crowd.Leader.CurrentScale, 0.05f);
            yield return Take(shot, tiers, 2, "cap", flow);

            yield return WaitFor(() => flow.State == FlowState.Assault, 60f);
            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            crowd.SetArmy(crowd.MaximumArmy);
            yield return new WaitForSeconds(1.2f);
            int survivors = crowd.Army + flow.Field.InFlight;
            flow.EditorEndLevel(true);
            VictoryShowcase showcase = flow.Showcase;
            Assert.IsTrue(showcase.Building);
            Assert.AreEqual(Mathf.Min(survivors, showcase.Capacity), showcase.Pieces, "one piece per survivor");
            Assert.AreEqual(0, crowd.Army, "the crowd's units are the pieces now");
            Assert.IsFalse(crowd.Leader.Visible, "the leader waits to appear as the giant");

            if (capture)
            {
                StoreCaptureTestsUi.OnCamera(view);
            }

            // D49: the call, the six parts, the legs, the torso, the arms, the head, the flash, the pose, the result card.
            float[] moments = { 0.3f, 0.85f, 1.3f, 1.85f, 2.4f, 3.1f, 3.4f, 3.9f, 5.2f };
            string[] labels = { "call", "parts", "legs", "torso", "arms", "head", "flash", "pose", "result" };
            int[] docked = { 0, 0, 0, 2, 3, 5, 6, 6, 6 };
            for (int i = 0; i < moments.Length; i++)
            {
                yield return WaitFor(() => showcase.Time >= moments[i], 10f);
                Assert.GreaterOrEqual(showcase.Docked, docked[i], $"parts docked at {labels[i]}");
                if (labels[i] == "pose")
                {
                    Assert.IsFalse(flow.Hud.CountersShown, "the army is the giant: no counter reads zero over the show");
                    Assert.AreEqual(StoryTexts.GiantPose, flow.Hud.TitleShown, "the pose has its title");
                }

                yield return Take(shot, build, i, labels[i], flow);
            }

            Assert.IsTrue(crowd.Leader.Visible && crowd.Leader.Staged, "the smooth giant is the staged leader");
            Assert.AreEqual(showcase.GiantScale, crowd.Leader.CurrentScale, 1e-4f);
            Assert.AreEqual(0, showcase.PiecesDrawn, "the pieces gave way to the giant");
            Assert.AreEqual(FlowState.Won, flow.State);

            if (capture)
            {
                tiers.Save(Path.Combine(folder, "lider-patamares.png"));
                build.Save(Path.Combine(folder, "vitoria-montagem.png"));
            }
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator TheMachineWaitsForTheGiantsBlowThroughTheWholeShow()
        {
            ClaybreakFlow flow = null;
            yield return Start(f => flow = f);
            yield return WaitFor(() => flow.State == FlowState.Assault, 60f);
            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            AssaultTower tower = flow.Tower;
            tower.Hit(tower.MaximumHealth);
            Assert.AreEqual(FlowState.Won, flow.State);
            VictoryShowcase showcase = flow.Showcase;
            Assert.IsTrue(showcase.Blow, "level 1's machine waits for the giant's blow");
            Assert.IsFalse(showcase.Short, "a fresh save plays the full show");
            Assert.Greater(VictoryBuild.ResultDelay(false), AssaultTower.BlowPatience, "the case: the full show outlasts the patience");

            yield return WaitFor(() => showcase.Time >= VictoryBuild.ResultDelay(false), 15f);
            Assert.IsTrue(showcase.Posed, "the giant posed");
            Assert.IsTrue(tower.AwaitingBlow, "the machine flew off before the giant's show ended");
            yield return WaitFor(() => showcase.BlowLanded, 5f);
            Assert.IsTrue(showcase.BlowLanded, "the giant never landed its blow");
            Assert.IsFalse(tower.AwaitingBlow, "the blow sends the machine off");
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator TheFirstLevelOpensOnTheDressedLeader()
        {
            string folder = Argument(FolderArgument);
            bool capture = folder != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
#if UNITY_EDITOR
            ClaybreakFlow.EditorPlaysIntro = true;
#endif
            ClaybreakFlow flow = null;
            yield return Start(f => flow = f);
            RunCrowd crowd = flow.Crowd;
            Camera view = crowd.CameraRig.GetComponent<Camera>();
            using var shot = capture ? new ShapeSkinCaptureTests.Shot(view, Width, Height) : null;
            using var sheet = capture ? new ShapeSkinCaptureTests.Sheet(2, 1, Width, Height) : null;
            Assert.IsTrue(flow.InIntro, "the first level of a session opens on the leader");
            Assert.IsTrue(crowd.Leader.Staged);
            float startZ = crowd.Position.z;
            yield return new WaitForSeconds(0.7f);
            Assert.AreEqual(startZ, crowd.Position.z, 1e-3f, "the run waits for the opening");
            yield return Take(shot, sheet, 0, "intro", flow);
            yield return WaitFor(() => !flow.InIntro, ClaybreakFlow.IntroSeconds + 1f);
            Assert.IsFalse(flow.InIntro, "the opening ends by itself");
            Assert.IsFalse(crowd.Leader.Staged, "the leader is back at the front of the run");
            yield return new WaitForSeconds(1f);
            Assert.Greater(crowd.Position.z, startZ + 1f, "the run started");
            yield return Take(shot, sheet, 1, "run", flow);
            if (capture)
            {
                sheet.Save(Path.Combine(folder, "abertura.png"));
            }
        }

        // D40.3: the shop's fitting room: the HATS tab with the CHEF BOP tried on, then the PAINTS tab with SORBET tried on.
        [UnityEngine.TestTools.UnityTest]
        public IEnumerator TheShopFittingRoomShowsTheLookTriedOn()
        {
            string folder = Argument(FolderArgument);
            bool capture = folder != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (folder != null)
            {
                Directory.CreateDirectory(folder);
            }
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Progress.Save.coins = 600;
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            using var shot = capture ? new ShapeSkinCaptureTests.Shot(view, Width, Height) : null;
            using var sheet = capture ? new ShapeSkinCaptureTests.Sheet(2, 1, Width, Height) : null;
            if (capture)
            {
                StoreCaptureTestsUi.OnCamera(view);
            }

            Press("/Ui/Screens/Home/Safe/ShopButton");
            Press("/Ui/Screens/Shop/Safe/TabHATS");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row2/Action");
            Assert.AreEqual(1, flow.TrialIndex, "CHEF BOP tried on");
            Assert.AreEqual("bibopzi", flow.Progress.Save.shape, "trying on does not buy");
            yield return new WaitForSeconds(0.8f);
            Assert.IsTrue(flow.FittingRoomOn && flow.Crowd.Leader.Staged);
            Camera fittingView = flow.FittingCamera;
            Debug.Log($"[FittingCapture] leader ground={flow.Crowd.Leader.Ground} draws={flow.Crowd.Leader.DrawCalls} visible={flow.Crowd.Leader.Visible} "
                + $"scale={flow.Crowd.Leader.CurrentScale} camera enabled={fittingView.enabled} active={fittingView.isActiveAndEnabled} "
                + $"at {fittingView.transform.position} forward {fittingView.transform.forward} mask={fittingView.cullingMask} far={fittingView.farClipPlane} "
                + $"target={fittingView.targetTexture} leader layer={flow.Crowd.Swarm.gameObject.layer}");
            if (capture)
            {
                yield return null;
                yield return null;
                RenderTexture room = flow.FittingCamera.targetTexture;
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = room;
                var read = new Texture2D(room.width, room.height, TextureFormat.RGBA32, false);
                read.ReadPixels(new Rect(0, 0, room.width, room.height), 0, 0);
                RenderTexture.active = previous;
                File.WriteAllBytes(Path.Combine(folder, "provador-textura.png"), read.EncodeToPNG());
                UnityEngine.Object.Destroy(read);
            }

            yield return Take(shot, sheet, 0, "fitting-hat", flow);

            Press("/Ui/Screens/Shop/Safe/TabPAINTS");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row5/Action");
            Assert.AreEqual(4, flow.TrialIndex, "SORBET tried on");
            Assert.AreEqual(flow.Progress.Catalog.Shapes[0].mesh, flow.Crowd.Swarm.UnitMesh, "the hat tried on the other tab is off");
            yield return new WaitForSeconds(0.8f);
            yield return Take(shot, sheet, 1, "fitting-paint", flow);
            if (capture)
            {
                sheet.Save(Path.Combine(folder, "provador.png"));
            }
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            target.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator AtADefeatTheLeaderStandsAloneAndSad()
        {
            string folder = Argument(FolderArgument);
            bool capture = folder != null && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            ClaybreakFlow flow = null;
            yield return Start(f => flow = f);
            RunCrowd crowd = flow.Crowd;
            Camera view = crowd.CameraRig.GetComponent<Camera>();
            using var shot = capture ? new ShapeSkinCaptureTests.Shot(view, Width, Height) : null;
            using var sheet = capture ? new ShapeSkinCaptureTests.Sheet(2, 1, Width, Height) : null;
            yield return WaitFor(() => flow.State == FlowState.Assault, 60f);
            Assert.AreEqual(FlowState.Assault, flow.State);
            crowd.SetArmy(0);
            flow.EditorEndLevel(false);
            Assert.IsTrue(crowd.Leader.Staged, "the leader is on the defeat stage");
            if (capture)
            {
                StoreCaptureTestsUi.OnCamera(view);
            }

            yield return new WaitForSeconds(0.7f);
            yield return Take(shot, sheet, 0, "defeat", flow);
            yield return new WaitForSeconds(1.2f);
            yield return Take(shot, sheet, 1, "defeat-result", flow);
            if (capture)
            {
                sheet.Save(Path.Combine(folder, "derrota.png"));
            }
        }

        // Scene loaded, the MINT CHIP paint and the CHEF BOP hat worn, level 1 running.
        private static IEnumerator Start(Action<ClaybreakFlow> found)
        {
            if (Argument(FolderArgument) != null)
            {
                Directory.CreateDirectory(Argument(FolderArgument));
            }
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Progression progress = flow.Progress;
            progress.Save.coins = 1_000_000;
            int chef = -1;
            for (int i = 0; i < progress.Catalog.Shapes.Count; i++)
            {
                if (progress.Catalog.Shapes[i].id == "chef")
                {
                    chef = i;
                }
            }

            Assert.GreaterOrEqual(chef, 0, "the CHEF BOP hat is in the catalog");
            Assert.IsTrue(progress.TryBuyShape(chef));
            Assert.IsTrue(progress.TryBuySkin(1), "the MINT CHIP paint");
            flow.Crowd.UseShape(progress.Shape);
            found(flow);
            yield return WaitFor(() => flow.State == FlowState.Run, 5f);
            Assert.AreEqual(FlowState.Run, flow.State);
        }

        private static IEnumerator Take(ShapeSkinCaptureTests.Shot shot, ShapeSkinCaptureTests.Sheet sheet, int column, string label,
            ClaybreakFlow flow)
        {
            CrowdLeader leader = flow.Crowd.Leader;
            VictoryShowcase showcase = flow.Showcase;
            Debug.Log($"[VictoryCapture] {label} state={flow.State} army={flow.Crowd.Army} leader scale={leader.CurrentScale:0.00} "
                + $"visible={leader.Visible} staged={leader.Staged} pieces={showcase.Pieces} drawn={showcase.PiecesDrawn} "
                + $"piece={showcase.PieceScale:0.00} giant={showcase.GiantScale:0.00} t={showcase.Time:0.00}");
            if (shot == null)
            {
                yield break;
            }

            yield return shot.Take();
            sheet.Put(column, 0, shot.Panel);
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

    /// <summary>The overlay canvas is not drawn into a render texture: on the game camera, as the store and fit captures do.</summary>
    internal static class StoreCaptureTestsUi
    {
        public static void OnCamera(Camera view)
        {
            var canvas = GameObject.Find("/Ui").GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = view;
            canvas.planeDistance = 1f;
        }
    }
}
