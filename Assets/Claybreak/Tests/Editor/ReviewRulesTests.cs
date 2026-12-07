using NUnit.Framework;

namespace Claybreak.Tests
{
    /// <summary>
    /// Growth plan F5 (2026-12-07): when the in-app review card is requested. First after the boss of world 1 or at the 7th
    /// win, whichever comes first; then at most once every 30 days and 3 times in all. The bridge does nothing outside an
    /// Android player and never blocks.
    /// </summary>
    public sealed class ReviewRulesTests
    {
        private const int Today = 20430;
        private static readonly ReviewPolicy Policy = ClaybreakReview.Policy;

        private static SaveData Save(int wins, bool world1Cleared = false, int asks = 0, int lastDay = 0)
        {
            return new SaveData
            {
                levelsWon = wins,
                worlds = new[] { new WorldSave { id = "world1", loop = world1Cleared ? 1 : 0 }, new WorldSave { id = "world2" } },
                reviewAsks = asks,
                reviewLastDay = lastDay,
            };
        }

        [Test]
        public void ThePolicyIsThreeAsksAMonthApart()
        {
            Assert.AreEqual(3, Policy.MaximumAsks);
            Assert.AreEqual(30, Policy.DaysBetween);
            Assert.AreEqual(7, ClaybreakReview.FirstAfterWins);
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(6, false)]
        [TestCase(7, true)]
        [TestCase(40, true)]
        public void TheSeventhWinEarnsTheFirstRequest(int wins, bool due)
        {
            Assert.AreEqual(due, ClaybreakReview.IsDue(Save(wins), Today));
        }

        [Test]
        public void TheBossOfWorldOneEarnsItBeforeTheSeventhWin()
        {
            Assert.IsTrue(ClaybreakReview.IsDue(Save(3, world1Cleared: true), Today));
        }

        [Test]
        public void AnotherWorldClearedDoesNotCount()
        {
            SaveData save = Save(3);
            save.worlds[1].loop = 1;
            Assert.IsFalse(ClaybreakReview.IsDue(save, Today));
        }

        [Test]
        public void AtMostOnceEveryThirtyDays()
        {
            SaveData save = Save(10);
            Assert.IsTrue(ClaybreakReview.IsDue(save, Today));
            ClaybreakReview.Record(save, Today);
            Assert.AreEqual(1, save.reviewAsks);
            Assert.AreEqual(Today, save.reviewLastDay);
            Assert.IsFalse(ClaybreakReview.IsDue(save, Today), "asked twice on the same day");
            Assert.IsFalse(ClaybreakReview.IsDue(save, Today + 29), "asked again within a month");
            Assert.IsTrue(ClaybreakReview.IsDue(save, Today + 30));
        }

        [Test]
        public void NeverMoreThanThreeTimes()
        {
            SaveData save = Save(10);
            int day = Today;
            for (int ask = 0; ask < 3; ask++)
            {
                Assert.IsTrue(ClaybreakReview.IsDue(save, day), "ask " + (ask + 1));
                ClaybreakReview.Record(save, day);
                day += 30;
            }

            Assert.AreEqual(3, save.reviewAsks);
            Assert.IsFalse(ClaybreakReview.IsDue(save, day));
            Assert.IsFalse(ClaybreakReview.IsDue(save, day + 3650), "a fourth request years later");
            ClaybreakReview.Record(save, day);
            Assert.AreEqual(3, save.reviewAsks, "the count never passes the policy");
        }

        // A phone clock moved back a little never asks early; one that once ran years ahead never locks the request for good.
        [Test]
        public void ClockChangesNeitherAskEarlyNorLockForGood()
        {
            Assert.IsFalse(ReviewRules.IsDue(1, Today, Today - 1, true, Policy));
            Assert.IsFalse(ReviewRules.IsDue(1, Today, Today - 29, true, Policy));
            Assert.IsTrue(ReviewRules.IsDue(1, Today + 3650, Today, true, Policy));
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void AnUnknownDayNeverAsks(int today)
        {
            Assert.IsFalse(ReviewRules.IsDue(0, 0, today, true, Policy));
        }

        [Test]
        public void NotEarnedNeverAsks()
        {
            Assert.IsFalse(ReviewRules.IsDue(0, 0, Today, false, Policy));
            Assert.IsFalse(ClaybreakReview.IsDue(null, Today));
            Assert.IsFalse(ClaybreakReview.Earned(new SaveData()));
        }

        [Test]
        public void APolicyIsNeverNegative()
        {
            var policy = new ReviewPolicy(-1, 0);
            Assert.AreEqual(0, policy.MaximumAsks);
            Assert.AreEqual(1, policy.DaysBetween);
            Assert.IsFalse(ReviewRules.IsDue(0, 0, Today, true, policy));
        }

        // In the Editor (and any player that is not Android) the request does nothing and calls back at once, never throws.
        [Test]
        public void OutsideAndroidTheRequestFinishesAtOnce()
        {
            int finished = 0;
            Assert.DoesNotThrow(() => new PlayInAppReview().Request(() => finished++));
            Assert.DoesNotThrow(() => new PlayInAppReview(true).Request(() => finished++));
            Assert.AreEqual(2, finished);
            Assert.DoesNotThrow(() => ClaybreakReview.Create().Request(null));
        }

        [Test]
        public void RateOpensTheGamePageOnGooglePlay()
        {
            Assert.AreEqual("https://play.google.com/store/apps/details?id=com.example.game", ClaybreakReview.StorePage("com.example.game"));
        }
    }
}
