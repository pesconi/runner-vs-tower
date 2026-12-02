using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// D48 = C (user, 2026-12-02: no rim; "colocar algo que diferencie o robô chefe, a crowd não precisa necessariamente ser
    /// igual a ele"): the captain in the run camera of world 1 with the army at its cap, one frozen moment, one panel a body
    /// paint - the crowd's own (only the size), a white captain, a gold one and the slate one (the game's: the user's pick, "4") - written as
    /// <c>capitao.png</c> for the user's look.
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.CaptainCaptureTests -captainCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class CaptainCaptureTests
    {
        private const string FolderArgument = "-captainCaptureDir";
        private const int Width = 1080;
        private const int Height = 2354;

        /// <summary>Seconds into the gate run of world 1 when no obstacle crosses the leader on screen.</summary>
        private const float CleanMoment = 2.3f;

        private static readonly Color White = new Color(1f, 0.96f, 0.9f);

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesDeviceGateRun = false;
            ClaybreakFlow.EditorUsesDeviceGateLevel = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
            ClaybreakFlow.EditorDeviceGateWorld = 1;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureTheCaptainInItsCrowd()
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
            ClaybreakFlow flow = null;
            yield return ShapeSkinCaptureTests.LoadWorldRun(1, loaded => flow = loaded);
            Assert.IsTrue(flow.Progress.TryWearSkin(0));
            flow.Crowd.Wear(flow.Progress.CrowdColorIn(0));
            JungleDegree.StudioKit.Toon.ToonVinylAccent.Clear();
            CrowdLeader leader = flow.Crowd.Leader;
            Color own = leader.CaptainPaint;
            (bool captain, Color paint)[] looks = { (false, own), (true, White), (true, CrowdLeader.CaptainGold), (true, CrowdLeader.CaptainSlate) };
            try
            {
                using var shot = new ShapeSkinCaptureTests.Shot(flow.Crowd.CameraRig.GetComponent<Camera>(), Width, Height);
                using var sheet = new ShapeSkinCaptureTests.Sheet(looks.Length, 1, Width, Height);
                yield return new WaitForSeconds(CleanMoment);
                Time.timeScale = 0f;
                for (int i = 0; i < looks.Length; i++)
                {
                    leader.Captain = looks[i].captain;
                    leader.CaptainPaint = looks[i].paint;
                    yield return null;
                    yield return null;
                    yield return shot.Take();
                    sheet.Put(i, 0, shot.Panel);
                    Vector3 onScreen = flow.Crowd.CameraRig.GetComponent<Camera>().WorldToViewportPoint(leader.Ground);
                    Debug.Log($"[CaptainCapture] captain={looks[i].captain} body={leader.BodyColor} army={flow.Crowd.Army} draws={leader.DrawCalls} "
                        + $"leader at {onScreen.x:0.000} {onScreen.y:0.000} scale={leader.CurrentScale:0.00}");
                }

                sheet.Save(Path.Combine(folder, "capitao.png"));
            }
            finally
            {
                leader.Captain = true;
                leader.CaptainPaint = own;
            }
        }
    }
}
