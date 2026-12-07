using System.IO;
using Claybreak.Editor;
using NUnit.Framework;

namespace Claybreak.Tests
{
    /// <summary>
    /// D35 = A: the studio's AdMob IDs live outside the repository and are checked before a game build. The IDs below
    /// are made up (no real account).
    /// </summary>
    public sealed class AdMobIdsTests
    {
        private const string App = "ca-app-pub-1111222233334444~5555666677";
        private const string Unit = "ca-app-pub-1111222233334444/8888999900";

        [Test]
        public void AProductionPairOfOneAccountPasses()
        {
            Assert.IsNull(ClaybreakAdMob.Problem(App, Unit));
        }

        [Test]
        public void MalformedMixedOrTestIdsAreRefused()
        {
            Assert.IsNotNull(ClaybreakAdMob.Problem(Unit, Unit), "the app ID needs '~'");
            Assert.IsNotNull(ClaybreakAdMob.Problem(App, App), "the unit needs '/'");
            Assert.IsNotNull(ClaybreakAdMob.Problem(App, "ca-app-pub-9999222233334444/8888999900"), "two accounts");
            Assert.IsNotNull(ClaybreakAdMob.Problem(ProjectConfiguration.SampleAdMobAppId, "ca-app-pub-3940256099942544/5224354917"),
                "Google's test IDs");
            Assert.IsNotNull(ClaybreakAdMob.Problem(null, Unit));
        }

        // Growth plan F9 = B: with the interstitial on, the store build needs the studio's interstitial unit of the same account.
        [Test]
        public void TheInterstitialUnitMustBeTheStudiosOwn()
        {
            Assert.IsNull(ClaybreakAdMob.InterstitialProblem(App, "ca-app-pub-1111222233334444/1234567890"));
            StringAssert.Contains("interstitialAdUnitId is missing", ClaybreakAdMob.InterstitialProblem(App, null));
            StringAssert.Contains("interstitialAdUnitId is missing", ClaybreakAdMob.InterstitialProblem(App, ""));
            Assert.IsNotNull(ClaybreakAdMob.InterstitialProblem(App, App), "the unit needs '/'");
            Assert.IsNotNull(ClaybreakAdMob.InterstitialProblem(App, "ca-app-pub-3940256099942544/1033173712"), "Google's test unit");
            Assert.IsNotNull(ClaybreakAdMob.InterstitialProblem(App, "ca-app-pub-9999222233334444/1234567890"), "two accounts");
        }

        // Until the user creates the unit, the store build stops with a message that says what to do; a file with the unit loads.
        [Test]
        public void AStoreBuildWithoutTheInterstitialUnitStopsWithAClearMessage()
        {
            Assert.IsTrue(MonetizationContent.InterstitialOn, "F9 = B: the interstitial is on");
            string path = Path.Combine(Path.GetTempPath(), "claybreak-admob-ids-test.json");
            try
            {
                File.WriteAllText(path, "{\"androidAppId\":\"" + App + "\",\"rewardedAdUnitId\":\"" + Unit + "\"}");
                var error = Assert.Throws<System.InvalidOperationException>(() => ClaybreakAdMob.Load(path));
                StringAssert.Contains("interstitialAdUnitId", error.Message);
                StringAssert.Contains("store build stops", error.Message);
                Assert.AreEqual(string.Empty, ClaybreakAdMob.Load(path, false).InterstitialUnitId, "off: no interstitial unit needed");

                const string interstitial = "ca-app-pub-1111222233334444/1234567890";
                File.WriteAllText(path, "{\"androidAppId\":\"" + App + "\",\"rewardedAdUnitId\":\"" + Unit
                    + "\",\"interstitialAdUnitId\":\"" + interstitial + "\"}");
                Assert.AreEqual(interstitial, ClaybreakAdMob.Load(path).InterstitialUnitId);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Test]
        public void OnlyThePlayBundleCarriesTheStudioIdsByDefault()
        {
            Assert.IsTrue(ClaybreakBuild.UsesProductionAds(false, true, false), "game AAB");
            Assert.IsFalse(ClaybreakBuild.UsesProductionAds(false, false, false), "sideloaded game APK: Google's test IDs");
            Assert.IsTrue(ClaybreakBuild.UsesProductionAds(false, false, true), "game APK with -claybreakProductionAds");
            Assert.IsFalse(ClaybreakBuild.UsesProductionAds(true, false, true), "measurement player");
            Assert.IsFalse(ClaybreakBuild.UsesProductionAds(true, true, false), "measurement bundle");
        }

        [Test]
        public void TheIdsFileLivesOutsideTheRepositoryAndIsIgnoredByGit()
        {
            Assert.IsFalse(ClaybreakBuild.InsideARepository(ClaybreakAdMob.DefaultPath),
                "the default admob-ids.json path must be outside every repository");
            StringAssert.Contains("admob-ids.json", File.ReadAllText(".gitignore"));
        }

        [Test]
        public void AMissingFileStopsTheGameBuildWithAClearMessage()
        {
            string missing = Path.Combine(Path.GetTempPath(), "claybreak-no-such-admob-ids.json");
            var error = Assert.Throws<System.InvalidOperationException>(() => ClaybreakAdMob.Load(missing));
            StringAssert.Contains(missing, error.Message);
            StringAssert.Contains("D35", error.Message);
        }
    }
}
