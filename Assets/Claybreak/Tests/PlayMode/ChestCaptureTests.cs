using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-03 (user: "o baú parece um café... uma progress bar, destaque pra isso"): the chest meter for the user's
    /// look, written as <c>bau.png</c> - the home screen with the meter under the level meter, then the result after a win
    /// that fills the bar, one that opens the chest (bar filling, then the chest open) and one two wins away.
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.ChestCaptureTests -chestCaptureDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class ChestCaptureTests
    {
        private const string FolderArgument = "-chestCaptureDir";
        private const int Width = 1080;
        private const int Height = 2354;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator CaptureTheChestMeter()
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            var screens = Object.FindFirstObjectByType<ClaybreakScreens>();
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            StoreCaptureTestsUi.OnCamera(view);
            using var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height);
            using var sheet = new ShapeSkinCaptureTests.Sheet(5, 1, Width, Height);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return shot.Take();
            sheet.Put(0, 0, shot.Panel);

            ClaybreakCatalog catalog = flow.Progress.Catalog;
            var filling = new LevelOutcome(true, 3, 120, null, false, null, new ChestOutcome(2, false, 0, -1, -1), 3);
            screens.ShowResult(filling, "RESCUED 3  ·  42 left standing", false, "NEXT: A WALL!", catalog);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return shot.Take();
            sheet.Put(1, 0, shot.Panel);

            var opening = new LevelOutcome(true, 3, 120, null, false, null, new ChestOutcome(ChestRules.WinsPerChest, true, 150, -1, -1), 3);
            screens.ShowResult(opening, "RESCUED 3  ·  42 left standing", false, "NEXT: A WALL!", catalog);
            yield return new WaitForSecondsRealtime(ChestBadge.FillSeconds * 0.55f);
            yield return shot.Take();
            sheet.Put(2, 0, shot.Panel);
            yield return new WaitForSecondsRealtime(ChestBadge.FillSeconds);
            Object.FindFirstObjectByType<ChestBadge>().OpenNow();
            yield return new WaitForSecondsRealtime(ChestBadge.OpenSeconds + 0.2f);
            yield return shot.Take();
            sheet.Put(3, 0, shot.Panel);

            var far = new LevelOutcome(true, 2, 90, null, false, null, new ChestOutcome(1, false, 0, -1, -1), 2);
            screens.ShowResult(far, "RESCUED 2  ·  17 left standing", false, null, catalog);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return shot.Take();
            sheet.Put(4, 0, shot.Panel);
            sheet.Save(Path.Combine(folder, "bau.png"));
        }
    }
}
