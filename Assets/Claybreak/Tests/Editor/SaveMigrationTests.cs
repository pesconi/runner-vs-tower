using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Claybreak.Tests
{
    /// <summary>
    /// The versioned save (RT-5): every fixture save of the slice (version 1) migrates to version 2 keeping
    /// coins, stars, the upgrade and the Brute; damaged saves start fresh; normalized saves pass the
    /// validator and survive a write and a read. Also the world list rules (more than one world) and the crowd shape of
    /// version 4 (RT-6t.6b: older saves get the shape they were drawn with; an unknown shape falls back to the default) and
    /// the shapes bought in the shop of version 5 (RT-6t.20, D31 A: a version-4 save owns the free Bolinha and the shape it
    /// wore when that was on offer then, so a Pintinho player keeps it without paying; nothing else comes for free). Since
    /// version 7 (D39 = B) the old skins and shapes are retired: each one owned comes back as its price in coins. Version 8
    /// (growth plan F5) counts the in-app review requests, from zero for every older save.
    /// </summary>
    public sealed class SaveMigrationTests
    {
        private const string Fixtures = "Assets/Claybreak/Editor/SaveFixtures/";
        private TestContent content;

        [SetUp]
        public void SetUp()
        {
            content = new TestContent();
        }

        [TearDown]
        public void TearDown()
        {
            content.Dispose();
        }

        private static string Fixture(string name)
        {
            return File.ReadAllText(Fixtures + name);
        }

        private Progression Load(string name, out int version)
        {
            Assert.IsTrue(SaveStore.TryDeserialize(Fixture(name), out SaveData save, out version), name + " was refused");
            var progression = new Progression(content.Catalog, save);
            var problems = new List<string>();
            Assert.IsTrue(SaveValidator.Validate(progression.Save, content.Catalog, problems), string.Join("; ", problems));
            return progression;
        }

        [Test]
        public void SliceSaveMidWorldKeepsEverything()
        {
            Progression progression = Load("v1-mid-world.json", out int version);
            Assert.AreEqual(1, version);
            Assert.AreEqual(SaveData.CurrentVersion, progression.Save.version);
            Assert.AreEqual(315, progression.Save.coins);
            Assert.AreEqual(4, progression.LevelIndex);
            Assert.AreEqual(0, progression.WorldProgress.loop);
            Assert.AreEqual(2, progression.UpgradeLevel(0), "starting army step");
            Assert.AreEqual(10, progression.Loadout.StartingArmy);
            Assert.IsTrue(progression.IsUnitOwned(0), "the Brute");
            Assert.IsTrue(progression.IsUnitEquipped(0), "the Brute stays on, as in the slice");
            Assert.AreEqual(3, progression.StarsAt(0));
            Assert.AreEqual(1, progression.StarsAt(3));
            Assert.AreEqual(3 + 2 + 3 + 1, progression.TotalStars);
            Assert.AreEqual(4, progression.Save.levelsWon);
            Assert.AreEqual(2, progression.Save.levelsLost);
            Assert.AreEqual("clay", progression.Skin.id);
        }

        [Test]
        public void SliceSaveAfterTheBossKeepsItsLoopAndTheMaxedUpgradeFitsTheTrack()
        {
            Progression progression = Load("v1-looped.json", out _);
            Assert.AreEqual(2, progression.WorldProgress.loop);
            Assert.AreEqual(1, progression.LevelIndex);
            Assert.AreEqual(2400, progression.Save.coins);
            // The slice had 6 army steps; the test catalog has 5: the save is clamped, never trusted.
            Assert.AreEqual(5, progression.UpgradeLevel(0));
            Assert.AreEqual(TestContent.LevelsPerWorld, progression.WorldProgress.stars.Length);
            Assert.IsTrue(progression.IsUnitOwned(2), "the Warden's level was beaten (the world was cleared), so it is owned");
        }

        [Test]
        public void FreshSliceSaveMigratesToAFreshSave()
        {
            Progression progression = Load("v1-fresh.json", out _);
            Assert.AreEqual(0, progression.Save.coins);
            Assert.AreEqual(0, progression.LevelIndex);
            Assert.AreEqual(0, progression.UpgradeLevel(0));
            Assert.AreEqual(0, progression.EquippedCount);
        }

        [Test]
        public void HandEditedSliceSaveIsClamped()
        {
            Progression progression = Load("v1-hand-edited.json", out _);
            Assert.AreEqual(0, progression.Save.coins);
            Assert.AreEqual(TestContent.LevelsPerWorld - 1, progression.LevelIndex);
            Assert.AreEqual(0, progression.WorldProgress.loop);
            Assert.AreEqual(3, progression.StarsAt(0));
            Assert.AreEqual(0, progression.StarsAt(1));
            Assert.AreEqual(5, progression.UpgradeLevel(0));
        }

        [Test]
        public void UnknownIdsAreDroppedAndKnownOnesKept()
        {
            Progression progression = Load("v2-unknown-ids.json", out int version);
            Assert.AreEqual(2, version);
            Assert.AreEqual(1, progression.Save.worlds.Length, "the removed world is gone");
            Assert.AreEqual(2, progression.LevelIndex);
            Assert.AreEqual(1, progression.UpgradeLevel(0));
            Assert.AreEqual(5, progression.UpgradeLevel(1), "damage clamped to its last step");
            CollectionAssert.AreEqual(new[] { "brute" }, progression.Save.units);
            CollectionAssert.AreEqual(new[] { "brute" }, progression.Save.loadout);
            CollectionAssert.AreEqual(new[] { "clay" }, progression.Save.skins, "the free skin is always owned; the retired one is paid back");
            Assert.AreEqual("clay", progression.Skin.id);
            Assert.AreEqual(120 + 150, progression.Save.coins, "the retired Coral comes back as coins (D39)");
        }

        [TestCase("damaged-truncated.json")]
        [TestCase("damaged-future.json")]
        [TestCase("damaged-text.json")]
        public void DamagedSavesStartFresh(string name)
        {
            Assert.IsFalse(SaveStore.TryDeserialize(Fixture(name), out SaveData read, out _));
            Assert.AreEqual(0, read.coins);
            Assert.AreEqual(SaveData.CurrentVersion, read.version);
        }

        [TestCase("")]
        [TestCase("{\"version\":0}")]
        [TestCase("{\"coins\":5}")]
        public void SavesWithoutAKnownVersionStartFresh(string json)
        {
            Assert.IsFalse(SaveStore.TryDeserialize(json, out SaveData read));
            Assert.AreEqual(0, read.coins);
        }

        [Test]
        public void OversizedSaveIsRefused()
        {
            string json = "{\"version\":2,\"units\":[\"" + new string('a', SaveStore.MaximumJsonLength) + "\"]}";
            Assert.IsFalse(SaveStore.TryDeserialize(json, out _));
        }

        [Test]
        public void LongListsAreCut()
        {
            var units = new string[SaveStore.MaximumListLength + 50];
            for (int i = 0; i < units.Length; i++)
            {
                units[i] = "brute";
            }

            string json = SaveStore.Serialize(new SaveData { units = units });
            Assert.IsTrue(SaveStore.TryDeserialize(json, out SaveData read));
            Assert.AreEqual(SaveStore.MaximumListLength, read.units.Length);
            Assert.AreEqual(1, new Progression(content.Catalog, read).Save.units.Length, "duplicates collapse");
        }

        [Test]
        public void NormalizedSaveRoundTrips()
        {
            Progression progression = Load("v1-mid-world.json", out _);
            progression.Save.coins += 2000;
            Assert.IsTrue(progression.TryBuyUnit(1));
            Assert.IsTrue(progression.TryBuySkin(1));
            string written = SaveStore.Serialize(progression.Save);
            Assert.IsTrue(SaveStore.TryDeserialize(written, out SaveData read, out int version));
            Assert.AreEqual(SaveData.CurrentVersion, version);
            Assert.AreEqual(written, SaveStore.Serialize(new Progression(content.Catalog, read).Save));
        }

        [Test]
        public void SecondWorldOpensAfterTheBossWithEnoughStars()
        {
            using var two = new TestContent(2, starsForWorld2: 10);
            var save = new SaveData();
            save.worlds = new[] { new WorldSave { id = SaveMigration.V1WorldId, nextLevel = TestContent.LevelsPerWorld - 1, stars = new[] { 3, 3, 3, 0, 0, 0 } } };
            var progression = new Progression(two.Catalog, save);
            Assert.IsFalse(progression.IsWorldUnlocked(1));
            Assert.IsFalse(progression.TrySelectWorld(1));

            LevelOutcome outcome = progression.Complete(true, 10, 1);
            Assert.AreEqual(10, progression.TotalStars);
            Assert.AreEqual("world2", outcome.OpenedWorld?.WorldId, "boss beaten with 10 stars opens world 2");
            Assert.AreEqual(1, progression.WorldIndex, "and NEXT plays it");
            Assert.AreEqual("world2", progression.Save.world);
            Assert.IsTrue(progression.TrySelectWorld(0), "world 1 can be replayed");
            Assert.AreEqual(0, progression.LevelIndex);
            Assert.AreEqual(1, progression.WorldProgress.loop);
        }

        [Test]
        public void SecondWorldStaysShutWithoutTheStars()
        {
            using var two = new TestContent(2, starsForWorld2: 15);
            var save = new SaveData();
            save.worlds = new[] { new WorldSave { id = SaveMigration.V1WorldId, nextLevel = TestContent.LevelsPerWorld - 1 } };
            var progression = new Progression(two.Catalog, save);
            LevelOutcome outcome = progression.Complete(true, 10, 1);
            Assert.IsTrue(outcome.ClearedWorld);
            Assert.IsNull(outcome.OpenedWorld);
            Assert.AreEqual(0, progression.WorldIndex);
            Assert.IsFalse(progression.IsWorldUnlocked(1));
        }

        [Test]
        public void ASavedLockedWorldFallsBackToTheFirst()
        {
            using var two = new TestContent(2, starsForWorld2: 15);
            var progression = new Progression(two.Catalog, new SaveData { world = "world2" });
            Assert.AreEqual(0, progression.WorldIndex);
            Assert.AreEqual(SaveMigration.V1WorldId, progression.Save.world);
        }

        [Test]
        public void VersionThreeSaveMigratesWearingBibopziWithTheRetiredSkinsPaidBack()
        {
            Assert.IsTrue(Fixture("v3-four-worlds.json").Contains("\"version\":3"), "the fixture stands for a version-3 save");
            Assert.IsFalse(Fixture("v3-four-worlds.json").Contains("\"shape\""));
            Progression progression = Load("v3-four-worlds.json", out int version);
            Assert.AreEqual(3, version);
            Assert.AreEqual(8, SaveData.CurrentVersion);
            Assert.AreEqual(SaveData.CurrentVersion, progression.Save.version);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape);
            Assert.AreEqual(0, progression.ShapeIndex, "Bibopzi is the catalog default");
            Assert.AreEqual(4200 + 150 + 300 + 1500, progression.Save.coins, "Coral, Mango and Lagoon come back as coins");
            Assert.AreEqual("clay", progression.Save.skin, "the worn Lagoon is retired: the world color");
            CollectionAssert.AreEqual(new[] { "clay" }, progression.Save.skins);
            CollectionAssert.AreEqual(new[] { "bibopzi" }, progression.Save.ownedShapes, "the Bolinha is retired (it was free)");
            StringAssert.Contains("\"shape\":\"bibopzi\"", SaveStore.Serialize(progression.Save));
        }

        [TestCase("v1-mid-world.json", 1, 315)]
        [TestCase("v2-world1-at-boss.json", 2, 900 + 150)]
        public void OlderSavesWearBibopziToo(string name, int expectedVersion, int coins)
        {
            Progression progression = Load(name, out int version);
            Assert.AreEqual(expectedVersion, version);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape);
            CollectionAssert.AreEqual(new[] { "bibopzi" }, progression.Save.ownedShapes);
            Assert.AreEqual(coins, progression.Save.coins);
        }

        // RT-6t.20 acceptance fixtures (version 4 with the Bolinha, with the Pintinho, without a shape, a hand edit), through
        // every later step: since version 7 each retired look owned comes back as its price; a hand-edited list gives nothing.
        [TestCase("v4-ball.json", 640 + 150)]
        [TestCase("v4-chick-bubblegum.json", 9800 + 150 + 800 + 2500 + 300)]
        [TestCase("v4-no-shape.json", 1180 + 300)]
        [TestCase("v4-hand-edited-shapes.json", 75)]
        [TestCase("v5-ball.json", 530 + 150 + 500)]
        [TestCase("v5-bunny.json", 2210 + 150 + 500 + 300 + 1000)]
        [TestCase("v6-ball-picked.json", 1310 + 150 + 500 + 300)]
        [TestCase("v6-retired-looks.json", 1310 + 150 + 500 + 300 + 1000)]
        public void RetiredLooksComeBackAsCoins(string name, int coins)
        {
            Progression progression = Load(name, out int version);
            Assert.Less(version, SaveData.CurrentVersion);
            Assert.AreEqual(SaveData.CurrentVersion, progression.Save.version);
            Assert.AreEqual(coins, progression.Save.coins);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape, "every worn animal shape was retired");
            CollectionAssert.AreEqual(new[] { "bibopzi" }, progression.Save.ownedShapes);
            Assert.AreEqual("clay", progression.Save.skin, "every worn color skin was retired");
            CollectionAssert.AreEqual(new[] { "clay" }, progression.Save.skins);
            Assert.AreEqual(Vector4.zero, (Vector4)progression.PartsColor, "the world color keeps the parts' own color");
        }

        // The version-7 step alone: each retired id owned is paid once (repeats in the list count once), dropped, and a worn
        // one becomes the free default; new ids are untouched.
        [Test]
        public void RetireOldLooksPaysEachRetiredIdOnce()
        {
            var save = new SaveData
            {
                coins = 10,
                skins = new[] { "clay", "frost", "frost", "mint-chip" },
                skin = "frost",
                ownedShapes = new[] { "bibopzi", "penguin", "chef", "penguin", "ball" },
                shape = "penguin"
            };
            Assert.AreEqual(2500 + 2400, SaveMigration.RetireOldLooks(save));
            Assert.AreEqual(10 + 2500 + 2400, save.coins);
            CollectionAssert.AreEqual(new[] { "clay", "mint-chip" }, save.skins);
            CollectionAssert.AreEqual(new[] { "bibopzi", "chef" }, save.ownedShapes);
            Assert.AreEqual(string.Empty, save.skin);
            Assert.AreEqual(SaveMigration.DefaultShape, save.shape);

            var worn = new SaveData { skins = new[] { "mint-chip" }, skin = "mint-chip", ownedShapes = new[] { "chef" }, shape = "chef" };
            Assert.AreEqual(0, SaveMigration.RetireOldLooks(worn));
            Assert.AreEqual("mint-chip", worn.skin, "a look of the new shop stays worn");
            Assert.AreEqual("chef", worn.shape);

            var rich = new SaveData { coins = int.MaxValue - 5, skins = new[] { "ember" } };
            SaveMigration.RetireOldLooks(rich);
            Assert.AreEqual(int.MaxValue, rich.coins, "never overflows");
            Assert.AreEqual(0, SaveMigration.RetireOldLooks(null));
        }

        // Once on version 7 the step never runs again: a crafted version-7 list with retired ids is dropped, not paid.
        [Test]
        public void VersionSevenNeverPaysForRetiredIds()
        {
            Assert.IsTrue(SaveStore.TryDeserialize(
                "{\"version\":7,\"coins\":5,\"skins\":[\"clay\",\"frost\"],\"skin\":\"frost\",\"shape\":\"bunny\",\"ownedShapes\":[\"bunny\"]}",
                out SaveData read, out int version));
            Assert.AreEqual(7, version);
            var progression = new Progression(content.Catalog, read);
            Assert.AreEqual(5, progression.Save.coins);
            Assert.AreEqual("clay", progression.Save.skin);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape);
        }

        // Version 8 (growth plan F5): a version-7 save from a phone keeps everything and starts the review count at zero; the
        // boss of world 1 already beaten means the request is earned at the next NEXT after a win.
        [Test]
        public void VersionSevenMigratesToEightWithoutAReviewAsked()
        {
            Progression progression = Load("v7-world1-cleared.json", out int version);
            Assert.AreEqual(7, version);
            SaveData save = progression.Save;
            Assert.AreEqual(8, SaveData.CurrentVersion);
            Assert.AreEqual(SaveData.CurrentVersion, save.version);
            Assert.AreEqual(0, save.reviewAsks);
            Assert.AreEqual(0, save.reviewLastDay);
            Assert.AreEqual(0, save.interstitialLevels, "F9 = B: an updated player meets the first interstitial 3 levels later");
            Assert.AreEqual(0L, save.interstitialLastShown);
            Assert.AreEqual(2480, save.coins);
            Assert.AreEqual(13, save.levelsWon);
            Assert.AreEqual(4, save.levelsLost);
            Assert.AreEqual(1, save.worlds[0].loop);
            Assert.AreEqual(4, save.chestsOpened);
            Assert.AreEqual(260, save.rescued);
            Assert.AreEqual(63, save.seenMechanics);
            Assert.AreEqual(3, save.gesturesLearned);
            Assert.AreEqual(20428, save.dailyLastDay);
            Assert.AreEqual(SaveMigration.DefaultShape, save.shape);
            Assert.IsTrue(ClaybreakReview.IsDue(save, 20430), "the boss of world 1 beaten earns the first request");
        }

        // Version 7 never had the review fields: a hand edit that put them there is ignored (the count starts at zero).
        [Test]
        public void AHandEditedVersionSevenReviewCountIsIgnored()
        {
            Progression progression = Load("v7-hand-edited-review.json", out int version);
            Assert.AreEqual(7, version);
            Assert.AreEqual(0, progression.Save.reviewAsks);
            Assert.AreEqual(0, progression.Save.reviewLastDay);
            Assert.AreEqual(90, progression.Save.coins);
            Assert.AreEqual(4, progression.Save.worlds[0].nextLevel);
            Assert.IsFalse(ClaybreakReview.IsDue(progression.Save, 20430), "4 wins and world 1 not cleared: not earned yet");
        }

        // Version 7 never had the interstitial fields (F9 = B): a hand edit that put them there is ignored.
        [Test]
        public void AHandEditedVersionSevenInterstitialCountIsIgnored()
        {
            Assert.IsTrue(SaveStore.TryDeserialize("{\"version\":7,\"levelsWon\":20,\"interstitialLevels\":50,\"interstitialLastShown\":1796000000}",
                out SaveData read, out int version));
            Assert.AreEqual(7, version);
            Assert.AreEqual(0, read.interstitialLevels);
            Assert.AreEqual(0L, read.interstitialLastShown);
            Assert.AreEqual(20, read.levelsWon);
        }

        // Version 8 keeps the interstitial count and clock it wrote; negative values are made safe.
        [Test]
        public void VersionEightKeepsTheInterstitialCount()
        {
            var progression = new Progression(content.Catalog, new SaveData { interstitialLevels = 2, interstitialLastShown = 1796000000L });
            Assert.IsTrue(SaveStore.TryDeserialize(SaveStore.Serialize(progression.Save), out SaveData read));
            Assert.AreEqual(2, read.interstitialLevels);
            Assert.AreEqual(1796000000L, read.interstitialLastShown);
            Assert.IsTrue(SaveStore.TryDeserialize("{\"version\":8,\"interstitialLevels\":-3,\"interstitialLastShown\":-9}", out SaveData crafted));
            Assert.AreEqual(0, crafted.interstitialLevels);
            Assert.AreEqual(0L, crafted.interstitialLastShown);
        }

        // Version 8 keeps the count it wrote, through a write and a read; a count past the policy is cut to it.
        [Test]
        public void VersionEightKeepsTheReviewCount()
        {
            var progression = new Progression(content.Catalog, new SaveData { reviewAsks = 2, reviewLastDay = 20431 });
            string written = SaveStore.Serialize(progression.Save);
            Assert.IsTrue(SaveStore.TryDeserialize(written, out SaveData read, out int version));
            Assert.AreEqual(SaveData.CurrentVersion, version);
            Assert.AreEqual(2, read.reviewAsks);
            Assert.AreEqual(20431, read.reviewLastDay);

            Assert.IsTrue(SaveStore.TryDeserialize("{\"version\":8,\"reviewAsks\":99,\"reviewLastDay\":-4}", out SaveData crafted));
            var normalized = new Progression(content.Catalog, crafted);
            Assert.AreEqual(ClaybreakReview.Policy.MaximumAsks, normalized.Save.reviewAsks);
            Assert.AreEqual(0, normalized.Save.reviewLastDay);
        }

        // Versions 1 to 3 never had a shape: a crafted one is replaced (save review, RT-6t.20) and never paid back.
        [TestCase("{\"version\":3,\"shape\":\"chick\",\"ownedShapes\":[\"chick\",\"bunny\"]}")]
        [TestCase("{\"version\":2,\"shape\":\"chick\"}")]
        public void OlderVersionsNeverKeepACraftedShape(string json)
        {
            Assert.IsTrue(SaveStore.TryDeserialize(json, out SaveData read));
            var progression = new Progression(content.Catalog, read);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape);
            CollectionAssert.AreEqual(new[] { SaveMigration.DefaultShape }, progression.Save.ownedShapes);
            Assert.AreEqual(0, progression.Save.coins, "the Bolinha was free: nothing to pay back");
        }

        // A save that cannot be read is kept once before the fresh save replaces it (save review, RT-6t.20).
        [Test]
        public void AnUnreadableSaveIsKeptBeforeStartingFresh()
        {
            string saved = PlayerPrefs.GetString(SaveStore.Key, null);
            bool hadBackup = PlayerPrefs.HasKey(SaveStore.UnreadableBackupKey);
            string oldBackup = PlayerPrefs.GetString(SaveStore.UnreadableBackupKey, null);
            try
            {
                PlayerPrefs.DeleteKey(SaveStore.UnreadableBackupKey);
                PlayerPrefs.SetString(SaveStore.Key, "{\"version\":99,\"coins\":5}");
                LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("could not be read"));
                SaveData fresh = SaveStore.Load();
                Assert.AreEqual(0, fresh.coins);
                Assert.AreEqual("{\"version\":99,\"coins\":5}", PlayerPrefs.GetString(SaveStore.UnreadableBackupKey));
            }
            finally
            {
                if (saved == null) PlayerPrefs.DeleteKey(SaveStore.Key); else PlayerPrefs.SetString(SaveStore.Key, saved);
                if (hadBackup) PlayerPrefs.SetString(SaveStore.UnreadableBackupKey, oldBackup); else PlayerPrefs.DeleteKey(SaveStore.UnreadableBackupKey);
            }
        }

        // A hand-edited version-4 save can never get a shape sold since version 5 for free (nor its price back).
        [Test]
        public void MigrationNeverGrantsAShapeSoldSinceVersionFive()
        {
            SaveData save = new SaveData { shape = "bunny", ownedShapes = new[] { "bunny" } };
            SaveMigration.AddOwnedShapes(save);
            CollectionAssert.AreEqual(new[] { SaveMigration.ShapeBeforeV4 }, save.ownedShapes);
            Assert.IsTrue(SaveStore.TryDeserialize("{\"version\":4,\"shape\":\"bunny\",\"ownedShapes\":[\"bunny\"]}", out SaveData read));
            var progression = new Progression(content.Catalog, read);
            Assert.AreEqual(SaveMigration.DefaultShape, progression.Save.shape);
            Assert.AreEqual(0, progression.Save.coins);
        }

        // The version-6 step alone: only the old default (or no shape) changes; ownership of the rest is untouched.
        [TestCase("ball", new[] { "ball" }, "bibopzi", new[] { "bibopzi", "ball" })]
        [TestCase("", new string[0], "bibopzi", new[] { "bibopzi" })]
        [TestCase("chick", new[] { "ball", "chick" }, "chick", new[] { "bibopzi", "ball", "chick" })]
        [TestCase("bunny", new[] { "bibopzi", "bunny" }, "bunny", new[] { "bibopzi", "bunny" })]
        public void DefaultToBibopziOnlyReplacesTheOldDefault(string shape, string[] owned, string worn, string[] ownedAfter)
        {
            var save = new SaveData { shape = shape, ownedShapes = owned };
            SaveMigration.DefaultToBibopzi(save);
            Assert.AreEqual(worn, save.shape);
            CollectionAssert.AreEqual(ownedAfter, save.ownedShapes);
        }

        // Version 7: a worn shape that is not owned falls back to the default; unknown and repeated ids are dropped and the
        // free shape (Bibopzi) is always owned, in catalog order.
        [TestCase("{\"version\":7,\"shape\":\"heli\",\"ownedShapes\":[\"chef\"]}", "bibopzi", new[] { "bibopzi", "chef" })]
        [TestCase("{\"version\":7,\"shape\":\"chef\",\"ownedShapes\":[\"dragon\",\"chef\",\"chef\"]}", "chef", new[] { "bibopzi", "chef" })]
        [TestCase("{\"version\":7,\"shape\":\"heli\",\"ownedShapes\":null}", "bibopzi", new[] { "bibopzi" })]
        [TestCase("{\"version\":7}", "bibopzi", new[] { "bibopzi" })]
        [TestCase("{\"version\":7,\"shape\":\"heli\",\"ownedShapes\":[\"heli\",\"chef\"]}", "heli", new[] { "bibopzi", "chef", "heli" })]
        public void VersionSevenIsNormalized(string json, string worn, string[] owned)
        {
            Assert.IsTrue(SaveStore.TryDeserialize(json, out SaveData read));
            var progression = new Progression(content.Catalog, read);
            Assert.AreEqual(worn, progression.Save.shape);
            CollectionAssert.AreEqual(owned, progression.Save.ownedShapes);
            var problems = new List<string>();
            Assert.IsTrue(SaveValidator.Validate(progression.Save, content.Catalog, problems), string.Join("; ", problems));
        }

        [TestCase("{\"version\":4,\"shape\":\"dragon\"}")]
        [TestCase("{\"version\":4,\"shape\":\"\"}")]
        [TestCase("{\"version\":4}")]
        [TestCase("{\"version\":4,\"shape\":null}")]
        public void UnknownOrMissingShapeFallsBackToTheDefault(string json)
        {
            Assert.IsTrue(SaveStore.TryDeserialize(json, out SaveData read));
            var progression = new Progression(content.Catalog, read);
            Assert.AreEqual(content.Catalog.Shapes[0].id, progression.Save.shape);
            var problems = new List<string>();
            Assert.IsTrue(SaveValidator.Validate(progression.Save, content.Catalog, problems), string.Join("; ", problems));
        }

        // RT-6t.20 (D31 A), D39 = B: an accessory is bought once with coins and worn at once; an owned one is worn again for free.
        [Test]
        public void ShapesAreBoughtWornAndRoundTrip()
        {
            var progression = new Progression(content.Catalog, new SaveData { coins = 1200 });
            Assert.AreEqual(0, progression.ShapeIndex);
            Assert.IsTrue(progression.IsShapeOwned(0), "the free shape");
            Assert.IsFalse(progression.TryWearShape(0), "already worn");
            Assert.IsFalse(progression.TryWearShape(1), "not owned");
            Assert.IsFalse(progression.TryBuyShape(-1));
            Assert.IsFalse(progression.TryBuyShape(content.Catalog.Shapes.Count));
            Assert.IsFalse(progression.TryBuyShape(0), "the free shape is not sold");
            Assert.IsTrue(progression.CanPowerUp);

            Assert.IsTrue(progression.TryBuyShape(1));
            Assert.AreEqual(900, progression.Save.coins, "the chef hat costs 300");
            Assert.AreEqual("chef", progression.Save.shape, "a bought shape is worn at once");
            Assert.IsFalse(progression.TryBuyShape(1), "bought only once");
            Assert.IsFalse(progression.TryBuyShape(2), "900 coins do not buy the propeller (1000)");
            Assert.IsTrue(progression.TryWearShape(0));
            Assert.AreEqual(900, progression.Save.coins, "wearing an owned shape is free");
            Assert.IsTrue(progression.TryWearShape(1));

            string written = SaveStore.Serialize(progression.Save);
            Assert.IsTrue(SaveStore.TryDeserialize(written, out SaveData read, out int version));
            Assert.AreEqual(SaveData.CurrentVersion, version);
            var again = new Progression(content.Catalog, read);
            Assert.AreEqual("chef", again.Save.shape);
            CollectionAssert.AreEqual(new[] { "bibopzi", "chef" }, again.Save.ownedShapes);
        }

        // D39 = B: a paint has a second color for the parts; the free world color has none.
        [Test]
        public void APaintColorsThePartsAndTheWorldColorDoesNot()
        {
            var progression = new Progression(content.Catalog, new SaveData { coins = 200 });
            Assert.AreEqual(0f, progression.PartsColor.a);
            Assert.IsTrue(progression.TryBuySkin(1));
            Assert.AreEqual(content.Catalog.Skins[1].partsColor, progression.PartsColor);
            Assert.Greater(progression.PartsColor.a, 0f);
            Assert.IsTrue(progression.TryWearSkin(0));
            Assert.AreEqual(0f, progression.PartsColor.a);
        }

        [Test]
        public void ValidatorRefusesAWornShapeThatIsNotOwned()
        {
            var progression = new Progression(content.Catalog, new SaveData());
            progression.Save.shape = "heli";
            var problems = new List<string>();
            Assert.IsFalse(SaveValidator.Validate(progression.Save, content.Catalog, problems));
            StringAssert.Contains("not owned", string.Join("; ", problems));

            problems.Clear();
            progression.Save.shape = "chef";
            progression.Save.ownedShapes = new[] { "chef" };
            Assert.IsFalse(SaveValidator.Validate(progression.Save, content.Catalog, problems));
            StringAssert.Contains("free crowd shape", string.Join("; ", problems));
        }

        [Test]
        public void ValidatorRefusesAShapeOutsideTheCatalog()
        {
            var progression = new Progression(content.Catalog, new SaveData());
            progression.Save.shape = "dragon";
            var problems = new List<string>();
            Assert.IsFalse(SaveValidator.Validate(progression.Save, content.Catalog, problems));
            StringAssert.Contains("dragon", string.Join("; ", problems));
        }

        [Test]
        public void DeviceGateWearsTheHeaviestShape()
        {
            SaveData gate = Progression.MaximumLoadout(content.Catalog);
            Assert.AreEqual("chef", gate.shape, "the test chef hat has the most triangles");
            Assert.AreEqual(content.Catalog.Shapes.Count, gate.ownedShapes.Length, "the gate loadout owns every shape");

            // The heaviest shape first: the pick is by triangles, not by position.
            var heavy = new Mesh { name = "heavy", vertices = new[] { Vector3.zero, Vector3.up, Vector3.right }, triangles = new int[30 * 3] };
            var light = new Mesh { name = "light", vertices = heavy.vertices, triangles = new int[3] };
            var catalog = ScriptableObject.CreateInstance<ClaybreakCatalog>();
            try
            {
                catalog.EditorAssign(new WorldEntry[0], new UpgradeTrack[0], new UnitType[0], new[] { new CrowdSkin { id = "clay", title = "CLAY" } },
                    new[]
                    {
                        new CrowdShapeOption { id = "heavy", title = "HEAVY", mesh = heavy },
                        new CrowdShapeOption { id = "light", title = "LIGHT", mesh = light }
                    },
                    1, 3, new CoinRules());
                Assert.AreEqual("heavy", Progression.MaximumLoadout(catalog).shape);
            }
            finally
            {
                Object.DestroyImmediate(catalog);
                Object.DestroyImmediate(heavy);
                Object.DestroyImmediate(light);
            }
        }
    }
}
