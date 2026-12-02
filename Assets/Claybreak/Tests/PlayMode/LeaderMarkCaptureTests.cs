using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-02 record (user: the leader's gold rim "faz parecer bem simplístico"): the ways of telling the leader from its
    /// crowd (<see cref="LeaderMark"/>), each in the run camera of world 1 with the army at its cap, one panel a mark in the
    /// enum's order, written as <c>lider-destaque.png</c> for the user's choice.
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.LeaderMarkCaptureTests -leaderMarkCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class LeaderMarkCaptureTests
    {
        private const string FolderArgument = "-leaderMarkCaptureDir";
        private const string OutlineMaterialPath = "Assets/Claybreak/Content/Generated/Stickers/LeaderStickerOutline.mat";
        private const int Width = 1080;
        private const int Height = 2354;

        /// <summary>The ink line is drawn this much wider than the gold rim (it has to read as line weight, not as a halo).</summary>
        private const float InkWidth = 1.5f;

        /// <summary>Seconds into the gate run of world 1 when no obstacle crosses the leader on screen.</summary>
        private const float CleanMoment = 2.3f;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesDeviceGateRun = false;
            ClaybreakFlow.EditorUsesDeviceGateLevel = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
            ClaybreakFlow.EditorDeviceGateWorld = 1;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureEveryMarkInTheRun()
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
            var outline = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(OutlineMaterialPath);
            float width = outline.GetFloat("_OutlineWidth");
            var marks = (LeaderMark[])System.Enum.GetValues(typeof(LeaderMark));
            try
            {
                using var shot = new ShapeSkinCaptureTests.Shot(flow.Crowd.CameraRig.GetComponent<Camera>(), Width, Height);
                using var sheet = new ShapeSkinCaptureTests.Sheet(marks.Length, 1, Width, Height);
                // One frozen moment for every panel (the obstacles clear of the leader): only the mark changes between them.
                yield return new WaitForSeconds(CleanMoment);
                Time.timeScale = 0f;
                for (int i = 0; i < marks.Length; i++)
                {
                    flow.Crowd.Leader.Mark = marks[i];
                    outline.SetFloat("_OutlineWidth", marks[i] == LeaderMark.InkLine ? width * InkWidth : width);
                    yield return null;
                    yield return null;
                    yield return shot.Take();
                    sheet.Put(i, 0, shot.Panel);
                    Vector3 onScreen = flow.Crowd.CameraRig.GetComponent<Camera>().WorldToViewportPoint(flow.Crowd.Leader.Ground);
                    Debug.Log($"[LeaderMarkCapture] {marks[i]} army={flow.Crowd.Army} draws={flow.Crowd.Leader.DrawCalls} "
                        + $"leader at {onScreen.x:0.000} {onScreen.y:0.000} scale={flow.Crowd.Leader.CurrentScale:0.00}");
                }

                sheet.Save(Path.Combine(folder, "lider-destaque.png"));
            }
            finally
            {
                Time.timeScale = 1f;
                outline.SetFloat("_OutlineWidth", width);
                flow.Crowd.Leader.Mark = LeaderMark.GoldRim;
            }
        }
    }
}
