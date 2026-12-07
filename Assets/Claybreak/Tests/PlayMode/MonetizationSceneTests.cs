using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Claybreak.Tests
{
    /// <summary>
    /// RT-7 in the real scene with a stand-in for the ads SDK (the Editor has no ads): the continue offer and its
    /// NO THANKS, doubling the coins on the result, the interstitial call between levels and the daily gift.
    /// </summary>
    public sealed class MonetizationSceneTests
    {
        private const string ScenePath = "Assets/Claybreak/Content/Claybreak.unity";

        private sealed class FakeAds : IAdGateway
        {
            public bool Ready = true;
            public bool Earns = true;
            public int RewardedShown;
            public int LevelsFinished;
            public int InterstitialAsked;

            public bool RewardedReady => Ready;
            public bool PrivacyOptionsRequired => false;
            public event Action Changed;

            public void ShowRewarded(Action<bool> earned)
            {
                RewardedShown++;
                earned(Earns);
            }

            public void LevelFinished()
            {
                LevelsFinished++;
            }

            public InterstitialOutcome InterstitialResult = InterstitialOutcome.Shown;

            public void ShowInterstitialIfDue(Action<InterstitialOutcome> done)
            {
                InterstitialAsked++;
                done(InterstitialResult);
            }

            public void ShowPrivacyOptions()
            {
            }

            public void RaiseChanged()
            {
                Changed?.Invoke();
            }
        }

        private sealed class FakeReview : IReviewPrompt
        {
            public int Requested;

            public void Request(Action finished)
            {
                Requested++;
                finished();
            }
        }

        private FakeAds ads;
        private FakeReview review;

        [SetUp]
        public void SetUp()
        {
            ads = new FakeAds();
            review = new FakeReview();
#if UNITY_EDITOR
            ClaybreakFlow.EditorAds = ads;
            ClaybreakFlow.EditorReview = review;
#endif
        }

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorAds = null;
            ClaybreakFlow.EditorReview = null;
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityTest]
        public IEnumerator ContinueBringsTheArmyBackOnceThenTheLossCounts()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            RunCrowd crowd = flow.Crowd;
            crowd.SetArmy(0);
            yield return null;
            Assert.AreEqual(FlowState.ContinueOffer, flow.State, "no continue was offered");
            Assert.IsTrue(flow.Screens.ContinueShown);
            Press("/Ui/Screens/Continue/Safe/Card/WatchAd");
            Assert.AreEqual(1, ads.RewardedShown);
            Assert.AreEqual(FlowState.Assault, flow.State, "the earned continue did not resume the assault");
            Assert.Greater(crowd.Army, 0, "the continue brought no units back");

            crowd.SetArmy(0);
            yield return null;
            Assert.AreEqual(FlowState.Lost, flow.State, "a second continue was offered in the same level");
            Assert.AreEqual(1, flow.Progress.Save.levelsLost);
        }

        [UnityTest]
        public IEnumerator NoThanksEndsTheLevelWithoutAnAd()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Crowd.SetArmy(0);
            yield return null;
            Assert.AreEqual(FlowState.ContinueOffer, flow.State);
            Press("/Ui/Screens/Continue/Safe/Card/NoThanks");
            Assert.AreEqual(FlowState.Lost, flow.State);
            Assert.AreEqual(0, ads.RewardedShown);
            Assert.AreEqual(1, flow.Progress.Save.levelsLost);
        }

        [UnityTest]
        public IEnumerator NoAdLoadedMeansNoOffer()
        {
            ads.Ready = false;
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Crowd.SetArmy(0);
            yield return null;
            Assert.AreEqual(FlowState.Lost, flow.State, "a continue was offered without an ad to play");
            yield return WaitForResult(flow);
            Assert.IsFalse(flow.Screens.ResultAdShown, "the result offered an ad that is not loaded");
        }

        [UnityTest]
        public IEnumerator DoubleCoinsPaysTheLevelAgainAndSkipsTheInterstitial()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Tower.Hit(flow.Tower.Health);
            Assert.AreEqual(FlowState.Won, flow.State);
            Assert.AreEqual(1, ads.LevelsFinished);
            int coins = flow.Progress.Save.coins;
            yield return WaitForResult(flow);
            Assert.IsTrue(flow.Screens.ResultAdShown, "the result did not offer to double the coins");
            Press("/Ui/Screens/Result/Safe/RewardedOffer");
            Assert.AreEqual(coins + flow.LastOutcome.Coins, flow.Progress.Save.coins, "the coins were not doubled");
            Assert.IsFalse(flow.Screens.ResultAdShown, "the offer stayed after it was used");
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(FlowState.Run, flow.State);
            Assert.AreEqual(0, ads.InterstitialAsked, "an interstitial right after a chosen rewarded ad");
        }

        // Growth plan F5: NEXT after the 7th win requests the review card once (counted in the save, in place of the
        // interstitial) and the next level starts when the flow calls back (the frequency rules: ReviewRulesTests).
        [UnityTest]
        public IEnumerator NextAfterTheSeventhWinRequestsTheReviewOnce()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Progress.Save.levelsWon = ClaybreakReview.FirstAfterWins - 1;
            flow.Progress.Save.interstitialLevels = 10; // the interstitial would be due too: the review takes the tap
            flow.Tower.Hit(flow.Tower.Health);
            Assert.AreEqual(FlowState.Won, flow.State);
            yield return WaitForResult(flow);
            Assert.AreEqual(0, review.Requested, "the request came before NEXT");
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(1, review.Requested);
            Assert.AreEqual(1, flow.Progress.Save.reviewAsks);
            Assert.AreEqual(DailyReward.Today(), flow.Progress.Save.reviewLastDay);
            Assert.AreEqual(FlowState.Run, flow.State, "the next level did not start after the review flow");
            Assert.AreEqual(0, ads.InterstitialAsked, "an interstitial on the same tap as the review request");
        }

        // Growth plan F9 = B: NEXT after the 4th win of the game asks for the interstitial (the saved limits allow it) and,
        // once it was shown, the save starts the count again; before the 4th win it is never asked for.
        [UnityTest]
        public IEnumerator NextAfterTheFourthWinShowsTheInterstitialAndCountsItInTheSave()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Progress.Save.levelsWon = ClaybreakInterstitial.FromLevel - 1;
            flow.Progress.Save.interstitialLevels = ClaybreakInterstitial.EveryLevels;
            flow.Tower.Hit(flow.Tower.Health);
            yield return WaitForResult(flow);
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(1, ads.InterstitialAsked);
            Assert.AreEqual(0, review.Requested);
            Assert.AreEqual(0, flow.Progress.Save.interstitialLevels, "the shown interstitial did not restart the count");
            Assert.Greater(flow.Progress.Save.interstitialLastShown, 0L);
            Assert.AreEqual(FlowState.Run, flow.State);
        }

        [UnityTest]
        public IEnumerator NextBeforeTheFourthWinNeverAsksForTheInterstitial()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Progress.Save.levelsWon = ClaybreakInterstitial.FromLevel - 2;
            flow.Progress.Save.interstitialLevels = 10;
            flow.Tower.Hit(flow.Tower.Health);
            yield return WaitForResult(flow);
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(0, ads.InterstitialAsked, "an interstitial before level 4 of the game");
            Assert.AreEqual(FlowState.Run, flow.State);
        }

        [UnityTest]
        public IEnumerator NextBeforeTheReviewIsEarnedNeverRequestsIt()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Tower.Hit(flow.Tower.Health);
            yield return WaitForResult(flow);
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(0, review.Requested, "the first win asked for a review");
            Assert.AreEqual(0, flow.Progress.Save.reviewAsks);
            Assert.AreEqual(FlowState.Run, flow.State);
        }

        // User, 2026-12-03 (A): the result card offers the cheapest upgrade and buys it on one tap.
        [UnityTest]
        public IEnumerator TheResultCardBuysTheCheapestUpgradeOnOneTap()
        {
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Progression progress = flow.Progress;
            int track = progress.CheapestUpgrade;
            progress.Save.coins = progress.NextUpgradeCost(track);
            flow.Tower.Hit(flow.Tower.Health);
            yield return WaitForResult(flow);
            Assert.IsTrue(flow.Screens.ResultUpgradeEnabled, "a win with the coins for an upgrade did not offer it");
            Assert.IsFalse(flow.Screens.PowerUpShown, "POWER UP belongs to a lost level");
            int level = progress.UpgradeLevel(track);
            int coins = progress.Save.coins;
            int cost = progress.NextUpgradeCost(track);
            Press("/Ui/Screens/Result/Safe/Card/Upgrade");
            Assert.AreEqual(level + 1, progress.UpgradeLevel(track), "the tap did not buy the step");
            Assert.AreEqual(coins - cost, progress.Save.coins);
            Assert.IsTrue(flow.Screens.ResultShown, "buying left the result card");
            if (flow.Screens.ResultUpgradeShown)
            {
                Assert.AreEqual(progress.CanBuyUpgrade(progress.CheapestUpgrade), flow.Screens.ResultUpgradeEnabled,
                    "the offer was not refreshed after the purchase");
            }
        }

        // User, 2026-12-03 (A + B): a lost level without the coins says how many are missing; with them, POWER UP opens the
        // shop on UPGRADES.
        [UnityTest]
        public IEnumerator ALostLevelLeadsToTheUpgrades()
        {
            ads.Ready = false;
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Progression progress = flow.Progress;
            progress.Save.coins = 0;
            flow.Crowd.SetArmy(0);
            yield return null;
            Assert.AreEqual(FlowState.Lost, flow.State);
            yield return WaitForResult(flow);
            Assert.IsTrue(flow.Screens.ResultUpgradeShown, "the lost card did not show the upgrade");
            if (!progress.CanBuyUpgrade(progress.CheapestUpgrade))
            {
                Assert.IsFalse(flow.Screens.ResultUpgradeEnabled, "the upgrade is on without the coins for it");
                Assert.IsFalse(flow.Screens.PowerUpShown, "POWER UP without coins for anything");
            }

            progress.Save.coins = progress.NextUpgradeCost(progress.CheapestUpgrade);
            flow.Screens.SetResultUpgrade(progress, true);
            Assert.IsTrue(flow.Screens.ResultUpgradeEnabled);
            Assert.IsTrue(flow.Screens.PowerUpShown, "a lost level with coins for an upgrade did not show POWER UP");
            Press("/Ui/Screens/Result/Safe/Card/PowerUp");
            Assert.AreEqual(FlowState.Menu, flow.State);
            Assert.IsTrue(flow.Screens.ShopShown, "POWER UP did not open the shop");
            Assert.AreEqual(ShopTab.Upgrades, flow.Screens.Tab);
        }

        // F9 = B: when the saved limits allow it, NEXT after a win asks for the interstitial; with no ad loaded the next level
        // starts at once and nothing is counted as shown.
        [UnityTest]
        public IEnumerator NextAfterAWinAsksForTheInterstitial()
        {
            ads.Ready = false;
            ads.InterstitialResult = InterstitialOutcome.NotLoaded;
            yield return ReachAssault();
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            flow.Progress.Save.levelsWon = ClaybreakInterstitial.FromLevel;
            flow.Progress.Save.interstitialLevels = ClaybreakInterstitial.EveryLevels;
            flow.Tower.Hit(flow.Tower.Health);
            yield return WaitForResult(flow);
            Press("/Ui/Screens/Result/Safe/Card/Primary");
            Assert.AreEqual(1, ads.InterstitialAsked);
            Assert.AreEqual(0L, flow.Progress.Save.interstitialLastShown, "an interstitial that did not show was counted");
            Assert.AreEqual(ClaybreakInterstitial.EveryLevels + 1, flow.Progress.Save.interstitialLevels);
            Assert.AreEqual(FlowState.Run, flow.State, "the next level did not start after the interstitial call");
        }

        [UnityTest]
        public IEnumerator DailyGiftPaysOnceFromTheHomeScreen()
        {
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.AreEqual(FlowState.Menu, flow.State);
            Assert.IsTrue(flow.Screens.DailyShown, "a fresh player has no daily gift");
            int coins = flow.Progress.Save.coins;
            Press("/Ui/Screens/Home/Safe/DailyGift");
            Assert.Greater(flow.Progress.Save.coins, coins);
            Assert.IsFalse(flow.Screens.DailyShown, "the gift stayed after the claim");
            Assert.AreEqual(1, flow.Progress.Save.dailyClaims);
        }

        private IEnumerator ReachAssault()
        {
            yield return LoadScene(true);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            RunCrowd crowd = flow.Crowd;
            bool grown = false;
            float deadline = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < deadline && flow.State != FlowState.Assault)
            {
                // A real army at the firing line (the continue needs one).
                if (!grown && flow.State == FlowState.Run)
                {
                    crowd.SetArmy(40);
                    grown = true;
                }

                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
        }

        private static IEnumerator WaitForResult(ClaybreakFlow flow)
        {
            float deadline = Time.realtimeSinceStartup + 12f; // D49: the full show takes 4.4 s
            while (Time.realtimeSinceStartup < deadline && !flow.Screens.ResultShown)
            {
                yield return null;
            }

            Assert.IsTrue(flow.Screens.ResultShown, "the result never showed");
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            var button = target.GetComponent<UnityEngine.UI.Button>();
            Assert.IsTrue(button.interactable, path + " is disabled");
            button.onClick.Invoke();
        }

        private static IEnumerator LoadScene(bool startsWithoutTap)
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = startsWithoutTap;
            ClaybreakFlow.EditorUsesDeviceGateLevel = false;
            AsyncOperation load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            while (!load.isDone)
            {
                yield return null;
            }
#else
            Assert.Ignore("Editor only.");
#endif

            yield return null;
            yield return null;
        }
    }
}
