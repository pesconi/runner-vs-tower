using NUnit.Framework;
using Claybreak.Editor;
using UnityEditor;
using UnityEngine;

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
            var rules = new CoinRules { chestPerReward = 1.5f, chestMinimum = 20 };
            Assert.AreEqual(20, rules.Chest(5));
            Assert.AreEqual(75, rules.Chest(50));
        }

        [Test]
        public void WinsFillTheChestAndLossesDoNot()
        {
            var progression = new Progression(content.Catalog, new SaveData());
            ChestOutcome first = progression.Complete(true, 100, 60).Chest;
            Assert.IsTrue(first.Opened && first.Coins >= content.Catalog.Coins.chestMinimum && !first.GaveLook, "the first win opens a coin chest");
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
            Assert.AreEqual("NEXT: THE BOSS!", NextNovelty.Describe(catalog.Worlds, 0, last, 0));
            Assert.AreEqual("IN 2 LEVELS: THE BOSS!", NextNovelty.Describe(catalog.Worlds, 0, last - 1, 1), "a replay only announces the boss");
            Assert.AreEqual("NEXT: GOLD GATES!", NextNovelty.Describe(catalog.Worlds, 0, 6, 0), "D41.5c: the gold gates debut on level 7");
            Assert.IsNull(NextNovelty.Describe(catalog.Worlds, 0, 0, 0), "nothing after a cleared world");
        }

        [Test]
        public void EachDebutIsShownOnceInPlayOrder()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>("Assets/Claybreak/Content/Data/Catalog.asset");
            Assert.IsNull(LevelDebuts.RunDebut(catalog.Worlds, 0, 0), "level 1 teaches by hints, not banners");
            Assert.AreEqual(LevelTwist.GoldGates, catalog.Worlds[0].world.Levels[6].Twist);
            Assert.AreEqual("GOLD GATES", LevelDebuts.RunDebut(catalog.Worlds, 0, 6));
            Assert.AreEqual(LevelTwist.GoldGates, catalog.Worlds[0].world.Levels[8].Twist);
            Assert.AreNotEqual("GOLD GATES", LevelDebuts.RunDebut(catalog.Worlds, 0, 8), "the second gold level is no debut");
            Assert.AreEqual("THE SWINGING LOG", LevelDebuts.RunDebut(catalog.Worlds, 0, 2));
            Assert.AreEqual("A WALL", LevelDebuts.AssaultDebut(catalog.Worlds, 0, 1));
            Assert.AreEqual("GOLD GATES! NO BAD GATES THIS RUN", LevelDebuts.TwistBanner(LevelTwist.GoldGates));
        }

        [Test]
        public void GoldGatesTurnTheBadGatesGoodWithinTheCrowdLimit()
        {
            WorldDefinition world1 = WorldContent.Worlds[0];
            LevelSpec plain = LevelGenerator.GenerateWorld(world1.Recipe, ArmyLimit.Units, world1.FixedLevels)[6];
            LevelSpec gold = WorldContent.Specs(world1)[6];
            Assert.AreEqual(LevelTwist.GoldGates, gold.twist);
            int turned = 0;
            for (int g = 0; g < gold.runGates.Length; g++)
            {
                foreach ((GateSpec before, GateSpec after) in new[] { (plain.runGates[g].left, gold.runGates[g].left), (plain.runGates[g].right, gold.runGates[g].right) })
                {
                    bool bad = before.operation == GateOperation.Subtract || before.operation == GateOperation.Divide;
                    if (!bad)
                    {
                        Assert.AreEqual(before.value, after.value, "the good gates stay");
                        Assert.AreEqual(before.operation, after.operation);
                    }
                    else if (after.operation == GateOperation.Add)
                    {
                        Assert.AreEqual(WorldContent.GoldBonus, after.value);
                        turned++;
                    }
                }
            }

            Assert.Greater(turned, 0, "the gold level turns its bad gates good");
            Assert.LessOrEqual(GateMath.HighestPromise(gold.startCount, gold.runGates, gold.crates, ArmyLimit.Units, out _), ArmyLimit.Units);
        }

        [Test]
        public void EachOfTheFourTwistsDebutsInItsWorldAndComesBack()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>("Assets/Claybreak/Content/Data/Catalog.asset");
            Assert.AreEqual("TURBO LAUNCH", LevelDebuts.RunDebut(catalog.Worlds, 1, 4));
            Assert.AreEqual("MYSTERY GATES", LevelDebuts.RunDebut(catalog.Worlds, 2, 4));
            Assert.AreEqual("THE WIND", LevelDebuts.RunDebut(catalog.Worlds, 3, 4));
            ClaybreakLevel turbo = catalog.Worlds[1].world.Levels[4];
            Assert.AreEqual(LevelTwist.Turbo, turbo.Twist);
            Assert.AreNotEqual("TURBO LAUNCH", LevelDebuts.RunDebut(catalog.Worlds, 1, 7), "the second turbo is no debut");
            Assert.LessOrEqual(Mathf.Abs(LevelDebuts.WindAt(1.7f)), LevelDebuts.WindSpeed);
            int twisted = 0, total = 0;
            foreach (WorldEntry entry in catalog.Worlds)
            {
                foreach (ClaybreakLevel level in entry.world.Levels)
                {
                    total++;
                    twisted += level.Twist != LevelTwist.None ? 1 : 0;
                }
            }

            Assert.AreEqual(40, total);
            Assert.AreEqual(14, twisted, "the twists fill the levels that only mixed");
        }
    }
}
