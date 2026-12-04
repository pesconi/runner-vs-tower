using System;
using System.Collections;
using JungleDegree.StudioKit.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-04, the first reports of players of the published game: a full chest waits for the tap and opens, a notice
    /// stays until the tap with the game held still, the first level shows the hand, and the settings page says OK once a
    /// switch changed.
    /// </summary>
    public sealed class PlayerReportTests
    {
        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        private static LevelOutcome WinThatOpensTheChest()
        {
            return new LevelOutcome(true, 3, 120, null, false, null, new ChestOutcome(ChestRules.WinsPerChest, true, 150, -1, -1), 3);
        }

        private static ChestBadge ResultChest()
        {
            return GameObject.Find("/Ui/Screens/Result").GetComponentInChildren<ChestBadge>(false);
        }

        [UnityTest]
        public IEnumerator AFullChestWaitsForTheTapAndOpens()
        {
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Screens.ShowResult(WinThatOpensTheChest(), "RESCUED 3", false, null, flow.Progress.Catalog);
            ChestBadge chest = ResultChest();
            Assert.IsNotNull(chest, "the result shows no chest meter");
            yield return WaitFor(() => chest.Waiting, ChestBadge.FillSeconds + 2f);
            Assert.IsTrue(chest.Waiting, "the full chest does not wait for the tap");
            Assert.IsFalse(chest.Open);
            Assert.AreEqual(1f, chest.Fill, 1e-3f, "the bar is not full");
            var line = chest.transform.Find("Line").GetComponent<TMPro.TMP_Text>();
            Assert.AreEqual(ChestBadge.TapLine, line.text, "the chest does not say how to open it");

            // The tap: the whole meter is one button.
            var button = chest.GetComponent<UnityEngine.UI.Button>();
            Assert.IsTrue(button != null && button.interactable && button.targetGraphic.raycastTarget, "the meter takes no tap");
            button.onClick.Invoke();
            Assert.IsFalse(chest.Waiting);
            yield return WaitFor(() => chest.Open, 1f);
            Assert.IsTrue(chest.Open, "the tap did not open the chest");
            StringAssert.Contains("150", line.text, "the open chest does not say what it gave");
        }

        [UnityTest]
        public IEnumerator AFullChestNobodyTapsOpensByItself()
        {
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Screens.ShowResult(WinThatOpensTheChest(), "RESCUED 3", false, null, flow.Progress.Catalog);
            ChestBadge chest = ResultChest();
            yield return WaitFor(() => chest.Open, ChestBadge.FillSeconds + ChestBadge.AutoOpenSeconds + 2f);
            Assert.IsTrue(chest.Open, "the chest stayed closed at 3/3");
        }

        [UnityTest]
        public IEnumerator ANoticeStaysUntilTheTapWithTheGameHeldStill()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            yield return WaitFor(() => flow.State == FlowState.Run, 8f);
            Assert.AreEqual(FlowState.Run, flow.State, "the run did not start (the notices live on the HUD)");
            var callout = UnityEngine.Object.FindFirstObjectByType<MechanicCallout>(FindObjectsInactive.Include);
            callout.Announce(Mechanic.Saw, default, false);
            callout.Announce(Mechanic.Wall, default, false);
            yield return WaitFor(() => callout.Showing, 2f);
            Assert.IsTrue(callout.Showing, "the card did not come up");
            Assert.IsFalse(callout.CanClose, "a stray tap would close the card at once");
            float until = Time.realtimeSinceStartup + 3.5f;
            while (Time.realtimeSinceStartup < until)
            {
                yield return null;
            }

            Assert.IsTrue(callout.Showing && callout.CanClose, "the card went away by itself");
            Assert.AreEqual(0f, Time.timeScale, "the game runs under the card");
            Assert.IsTrue(GameObject.Find("/Ui/Hud/Callout/Prompt").activeInHierarchy, "the card does not say how to close it");

            callout.Close();
            yield return WaitFor(() => callout.Showing, 2f);
            Assert.IsTrue(callout.Showing && callout.Busy, "the second notice did not follow");
            callout.Close();
            Assert.IsFalse(callout.Busy);
            Assert.AreEqual(1f, Time.timeScale, "the game did not go on after the last card");
        }

        [UnityTest]
        public IEnumerator TheFirstRunShowsTheHandUntilTheGestureIsDone()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            var tutor = UnityEngine.Object.FindFirstObjectByType<GestureTutor>(FindObjectsInactive.Include);
            yield return WaitFor(() => flow.State == FlowState.Run && tutor.Showing, 8f);
            Assert.AreEqual(FlowState.Run, flow.State);
            Assert.IsTrue(flow.Teaching(Gesture.Drag) && tutor.Showing && tutor.Shown == Gesture.Drag, "no hand on the first run");
            Assert.IsFalse(GestureRules.Learned(flow.Progress.Save.gesturesLearned, Gesture.Drag));
            // Nobody touches the screen in this test: the hand is still there seconds later (it used to be a 2.5 s line).
            float until = Time.realtimeSinceStartup + 3.5f;
            while (Time.realtimeSinceStartup < until && flow.State == FlowState.Run)
            {
                yield return null;
            }

            if (flow.State == FlowState.Run)
            {
                Assert.IsTrue(tutor.Showing, "the hand left before the player dragged");
            }
        }

        [UnityTest]
        public IEnumerator TheSettingsWayOutSaysOkOnceASwitchChanged()
        {
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            bool sound = GameAudio.SoundMuted;
            try
            {
                flow.Screens.ShowSettings();
                Assert.AreEqual("BACK", flow.Screens.SettingsExitShown);
                Press("/Ui/Screens/Settings/Safe/Sound");
                Assert.IsTrue(flow.Screens.SettingsChanged);
                Assert.AreEqual("OK", flow.Screens.SettingsExitShown, "a changed switch did not turn BACK into OK");
                Press("/Ui/Screens/Settings/Safe/Sound");
                Assert.AreEqual("BACK", flow.Screens.SettingsExitShown, "a switch put back still says OK");
                Press("/Ui/Screens/Settings/Safe/Music");
                Press("/Ui/Screens/Settings/Safe/Music");
                Press("/Ui/Screens/Settings/Safe/Sound");
                Press("/Ui/Screens/Settings/Safe/Back");
                Assert.IsFalse(flow.Screens.SettingsShown, "OK did not leave the page");
                flow.Screens.ShowSettings();
                Assert.AreEqual("BACK", flow.Screens.SettingsExitShown, "the page opened again still says OK");
            }
            finally
            {
                GameAudio.SetSoundMuted(sound);
            }
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            target.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!condition() && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
        }
    }
}
