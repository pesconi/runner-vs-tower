using NUnit.Framework;
using UnityEditor;

namespace Claybreak.Tests
{
    /// <summary>D41.5a: the chest (first at the first win, then every 3 wins; every third gives a look) and "o que vem aí".</summary>
    public sealed class ChestTests
    {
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

        [TestCase(0, 0, true)]
        [TestCase(0, 1, false)]
        [TestCase(1, 1, false)]
        [TestCase(2, 1, true)]
        [TestCase(2, 7, true)]
        public void TheFirstWinOpensAChestThenEveryThird(int wins, int opened, bool opens)
        {
            Assert.AreEqual(opens, ChestRules.Opens(wins, opened));
        }

        [Test]
        public void EveryThirdChestGivesALookAndCoinChestsScaleWithTheLevel()
        {
            Assert.IsFalse(ChestRules.GivesLook(0));
            Assert.IsFalse(ChestRules.GivesLook(1));
            Assert.IsTrue(ChestRules.GivesLook(2));
            Assert.IsTrue(ChestRules.GivesLook(5));
            Assert.AreEqual(ChestRules.MinimumCoins, ChestRules.Coins(5));
            Assert.AreEqual(150, ChestRules.Coins(50));
        }

        [Test]
        public void WinsFillTheChestAndLossesDoNot()
        {
            var progression = new Progression(content.Catalog, new SaveData());
            ChestOutcome first = progression.Complete(true, 100, 60).Chest;
            Assert.IsTrue(first.Opened && first.Coins >= ChestRules.MinimumCoins && !first.GaveLook, "the first win opens a coin chest");
            Assert.AreEqual(1, progression.Save.chestsOpened);
            Assert.AreEqual(0, progression.Save.chestWins);

            Assert.IsFalse(progression.Complete(false, 100, 0).Chest.Opened);
            Assert.AreEqual(0, progression.Save.chestWins, "a loss counts nothing");
            Assert.AreEqual(1, progression.Complete(true, 100, 60).Chest.Filled);
            Assert.AreEqual(2, progression.Complete(true, 100, 60).Chest.Filled);
            ChestOutcome second = progression.Complete(true, 100, 60).Chest;
            Assert.IsTrue(second.Opened && second.Coins > 0, "the third win after the first chest opens the second");
            Assert.AreEqual(2, progression.Save.chestsOpened);
        }

        [Test]
        public void TheThirdChestGivesTheCheapestLookNotOwned()
        {
            var save = new SaveData { chestsOpened = 2, chestWins = 2 };
            var progression = new Progression(content.Catalog, save);
            ChestOutcome chest = progression.Complete(true, 100, 60).Chest;
            Assert.IsTrue(chest.Opened && chest.GaveLook);
            Assert.AreEqual(0, chest.Coins);
            Assert.AreEqual("mint-chip", content.Catalog.Skins[chest.SkinGift].id, "MINT CHIP (150) is the cheapest look");
            Assert.IsTrue(progression.IsSkinOwned(chest.SkinGift));
            StringAssert.Contains("MINT CHIP", ChestBadge.Line(chest, content.Catalog));
        }

        [Test]
        public void TheNextNoveltyIsRealAndTheBossIsAnnounced()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>("Assets/Claybreak/Content/Data/Catalog.asset");
            ClaybreakWorld world = catalog.Worlds[0].world;
            int last = world.LevelCount - 1;
            Assert.AreEqual("NEXT: THE BOSS!", NextNovelty.Describe(world.Levels, last, 0));
            Assert.AreEqual("IN 2 LEVELS: THE BOSS!", NextNovelty.Describe(world.Levels, last - 1, 1), "a replay only announces the boss");
            Assert.IsNotNull(NextNovelty.Describe(world.Levels, 1, 0));
            Assert.IsNull(NextNovelty.Describe(world.Levels, 0, 0), "nothing after a cleared world");
        }
    }
}
