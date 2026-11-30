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
            using var build = capture ? new ShapeSkinCaptureTests.Sheet(6, 1, Width, Height) : null;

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
            crowd.SetArmy(90);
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

            float[] moments = { 0.55f, 1.0f, 1.55f, 2.1f, 2.45f, 3.6f };
            string[] labels = { "launch", "half", "built", "flash", "giant", "result" };
            float start = Time.time;
            for (int i = 0; i < moments.Length; i++)
            {
                yield return WaitFor(() => Time.time - start >= moments[i], 10f);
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
