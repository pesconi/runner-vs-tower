using NUnit.Framework;

namespace Claybreak.Tests
{
    /// <summary>
    /// Growth plan F9 = B (2026-12-07, replaces D6): the interstitial from level 4 of the game (counted in the save, not per
    /// session), at most once every 3 levels and at least 90 s apart; levels counted on every finish, won or lost.
    /// </summary>
    public sealed class InterstitialRulesTests
    {
        private const long Now = 1_796_000_000L;
        private static readonly InterstitialPolicy Policy = ClaybreakInterstitial.Policy;

        private static SaveData Save(int wins, int levels, long lastShown = 0)
        {
            return new SaveData { levelsWon = wins, interstitialLevels = levels, interstitialLastShown = lastShown };
        }

        [Test]
        public void ThePolicyIsTheUsersOptionB()
        {
            Assert.AreEqual(4, Policy.WinsBeforeFirst);
            Assert.AreEqual(3, Policy.LevelsBetween);
            Assert.AreEqual(90, Policy.SecondsBetween);
        }

        [TestCase(0, false)]
        [TestCase(3, false)]
        [TestCase(4, true)]
        [TestCase(30, true)]
        public void NeverBeforeLevelFourOfTheGame(int wins, bool due)
        {
            Assert.AreEqual(due, ClaybreakInterstitial.IsDue(Save(wins, 10), Now));
        }

        [TestCase(0, false)]
        [TestCase(2, false)]
        [TestCase(3, true)]
        public void AtMostOnceEveryThreeLevels(int levelsSinceLast, bool due)
        {
            Assert.AreEqual(due, ClaybreakInterstitial.IsDue(Save(10, levelsSinceLast, Now - 600), Now));
        }

        [Test]
        public void AtLeastNinetySecondsApart()
        {
            Assert.IsFalse(ClaybreakInterstitial.IsDue(Save(10, 5, Now - 89), Now));
            Assert.IsTrue(ClaybreakInterstitial.IsDue(Save(10, 5, Now - 90), Now));
        }

        // A phone clock moved back never shows one early; one that once ran ahead never locks it for long.
        [Test]
        public void ClockChangesNeitherShowEarlyNorLock()
        {
            Assert.IsFalse(InterstitialRules.IsDue(10, 5, Now, Now - 30, Policy));
            Assert.IsTrue(InterstitialRules.IsDue(10, 5, Now + 86_400, Now, Policy));
        }

        [Test]
        public void ShowingStartsTheCountAgain()
        {
            SaveData save = Save(10, 7);
            Assert.IsTrue(ClaybreakInterstitial.IsDue(save, Now));
            ClaybreakInterstitial.RecordShown(save, Now);
            Assert.AreEqual(0, save.interstitialLevels);
            Assert.AreEqual(Now, save.interstitialLastShown);
            Assert.IsFalse(ClaybreakInterstitial.IsDue(save, Now + 600), "no level since the last one");
            for (int i = 0; i < 3; i++)
            {
                save.interstitialLevels = InterstitialRules.CountLevel(save.interstitialLevels);
            }

            Assert.IsFalse(ClaybreakInterstitial.IsDue(save, Now + 60), "3 levels but within 90 s");
            Assert.IsTrue(ClaybreakInterstitial.IsDue(save, Now + 90));
        }

        // The count is the save's: a win and a loss both count, also across sessions (a fresh Progression on the same save).
        [Test]
        public void EveryFinishedLevelCountsInTheSave()
        {
            using var content = new TestContent();
            var save = new SaveData();
            var progression = new Progression(content.Catalog, save);
            progression.Complete(false, 0, 0);
            progression.Complete(true, 10, 5);
            Assert.AreEqual(2, progression.Save.interstitialLevels);
            var nextSession = new Progression(content.Catalog, SaveCopy(progression.Save));
            nextSession.Complete(true, 10, 5);
            Assert.AreEqual(3, nextSession.Save.interstitialLevels);
        }

        [Test]
        public void OutcomesHaveTheMeasurementNames()
        {
            Assert.AreEqual("shown", InterstitialRules.Name(InterstitialOutcome.Shown));
            Assert.AreEqual("not_loaded", InterstitialRules.Name(InterstitialOutcome.NotLoaded));
            Assert.AreEqual("not_due", InterstitialRules.Name(InterstitialOutcome.NotDue));
            Assert.AreEqual("interstitial_ad", ClaybreakMetrics.InterstitialAdEvent);
        }

        [Test]
        public void APolicyIsNeverNegative()
        {
            var policy = new InterstitialPolicy(0, 0, -5);
            Assert.AreEqual(1, policy.WinsBeforeFirst);
            Assert.AreEqual(1, policy.LevelsBetween);
            Assert.AreEqual(0, policy.SecondsBetween);
            Assert.IsFalse(ClaybreakInterstitial.IsDue(null, Now));
        }

        private static SaveData SaveCopy(SaveData save)
        {
            Assert.IsTrue(SaveStore.TryDeserialize(SaveStore.Serialize(save), out SaveData copy));
            return copy;
        }
    }
}
