using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

namespace Claybreak.Tests
{
    /// <summary>The notices of new challenges: what is new by the save, once, and what each one says.</summary>
    public sealed class MechanicNewsTests
    {
        private static ClaybreakCatalog Catalog => AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>("Assets/Claybreak/Content/Data/Catalog.asset");

        [Test]
        public void EveryMechanicHasAShortNameAndAShortTip()
        {
            for (int i = 0; i < MechanicNews.Count; i++)
            {
                var mechanic = (Mechanic)i;
                foreach (string text in new[] { MechanicNews.Title(mechanic), MechanicNews.Tip(mechanic) })
                {
                    Assert.IsFalse(string.IsNullOrEmpty(text), $"{mechanic} says something");
                    int words = text.Split(' ').Length;
                    Assert.That(words, Is.InRange(2, 5), $"'{text}' is read at a glance");
                    Assert.AreEqual(text.ToUpperInvariant(), text, "in the game's capitals");
                }
            }
        }

        [Test]
        public void TheBitsAreTheSaveFormat()
        {
            Assert.AreEqual(1, MechanicNews.Bit(Mechanic.Cannon));
            Assert.AreEqual(8, MechanicNews.Bit(Mechanic.Shield));
            Assert.AreEqual(1 << 12, MechanicNews.Bit(Mechanic.Wind));
            Assert.AreEqual(13, MechanicNews.Count);
            Assert.AreEqual(0x1fff, MechanicNews.All);
        }

        [Test]
        public void ADefenseIsNewUntilTheSaveHasSeenIt()
        {
            ClaybreakLevel shielded = Catalog.Worlds[1].world.Levels[2];
            Assert.IsTrue(shielded.ShieldEnabled && shielded.WallEnabled && shielded.CannonEnabled, "world 2 level 3 brings the shield");
            var news = new List<Mechanic>();
            MechanicNews.UnseenDefenses(shielded, 0, news);
            CollectionAssert.AreEqual(new[] { Mechanic.Cannon, Mechanic.Wall, Mechanic.Shield }, news, "an old save meets each one once");
            MechanicNews.UnseenDefenses(shielded, MechanicNews.Bit(Mechanic.Cannon) | MechanicNews.Bit(Mechanic.Wall), news);
            CollectionAssert.AreEqual(new[] { Mechanic.Shield }, news);
            MechanicNews.UnseenDefenses(shielded, MechanicNews.All, news);
            CollectionAssert.IsEmpty(news);
        }

        [Test]
        public void TheFirstTrapOfEachUnseenKindIsNotedNearestFirst()
        {
            foreach (WorldEntry entry in Catalog.Worlds)
            {
                foreach (ClaybreakLevel level in entry.world.Levels)
                {
                    var found = new List<int>();
                    MechanicNews.UnseenObstacles(level, 0, found);
                    var kinds = new HashSet<ObstacleKind>();
                    float last = float.MinValue;
                    foreach (int index in found)
                    {
                        ObstaclePlacement placed = level.Obstacles[index];
                        Assert.IsTrue(kinds.Add(placed.kind), $"{level.name}: one notice per kind");
                        Assert.GreaterOrEqual(placed.z, last, $"{level.name}: in the order the crowd meets them");
                        last = placed.z;
                        for (int i = 0; i < level.Obstacles.Count; i++)
                        {
                            Assert.IsFalse(level.Obstacles[i].kind == placed.kind && level.Obstacles[i].z < placed.z, $"{level.name}: the first of its kind");
                        }
                    }

                    var all = new HashSet<ObstacleKind>();
                    foreach (ObstaclePlacement placed in level.Obstacles)
                    {
                        all.Add(placed.kind);
                    }

                    Assert.AreEqual(all.Count, found.Count, $"{level.name}: every kind of the level");
                    MechanicNews.UnseenObstacles(level, MechanicNews.All, found);
                    CollectionAssert.IsEmpty(found, "nothing is new to a save that saw it all");
                }
            }
        }

        [Test]
        public void EveryTwistIsAMechanicAndNoTwistIsNone()
        {
            Assert.IsFalse(MechanicNews.TryOf(LevelTwist.None, out _));
            foreach (LevelTwist twist in new[] { LevelTwist.GoldGates, LevelTwist.Turbo, LevelTwist.MysteryGates, LevelTwist.Wind })
            {
                Assert.IsTrue(MechanicNews.TryOf(twist, out Mechanic mechanic));
                Assert.AreEqual(LevelDebuts.TwistName(twist), MechanicNews.Title(mechanic));
                Assert.IsNotNull(LevelDebuts.TwistBanner(twist));
            }
        }

        [Test]
        public void AGestureIsLearnedByDoingItAndTheSaveKeepsOnlyKnownGestures()
        {
            Assert.IsFalse(GestureRules.DragDone(50f, 1080f), "a twitch counted as a drag");
            Assert.IsTrue(GestureRules.DragDone(GestureRules.DragShare * 1080f + 1f, 1080f));
            Assert.IsFalse(GestureRules.DragDone(500f, 0f));
            Assert.IsFalse(GestureRules.HoldDone(0.2f), "a tap counted as a hold");
            Assert.IsTrue(GestureRules.HoldDone(GestureRules.HoldSeconds));
            Assert.IsFalse(GestureRules.Learned(GestureRules.Bit(Gesture.Drag), Gesture.Hold));
            Assert.IsTrue(GestureRules.Learned(GestureRules.All, Gesture.Hold));
            Assert.AreEqual(0f, GestureTutor.PressAmount(0f), 1e-4f);
            Assert.AreEqual(1f, GestureTutor.PressAmount(GestureTutor.PressDown + 0.5f * GestureTutor.PressStay), 1e-4f, "the finger does not stay down");

            var save = new SaveData { gesturesLearned = -1 };
            var progression = new Progression(Catalog, save);
            Assert.AreEqual(GestureRules.All, progression.Save.gesturesLearned);
            var problems = new List<string>();
            Assert.IsTrue(SaveValidator.Validate(progression.Save, Catalog, problems), string.Join("; ", problems));
            progression.Save.gesturesLearned = 1 << 9;
            Assert.IsFalse(SaveValidator.Validate(progression.Save, Catalog, problems));
        }

        [Test]
        public void TheSettingsWayOutIsOkOnlyAfterAChange()
        {
            Assert.AreEqual("BACK", ClaybreakScreens.SettingsExitLabel(false));
            Assert.AreEqual("OK", ClaybreakScreens.SettingsExitLabel(true));
        }

        [Test]
        public void TheSaveKeepsOnlyKnownBits()
        {
            var save = new SaveData { seenMechanics = -1 };
            var progression = new Progression(Catalog, save);
            Assert.AreEqual(MechanicNews.All, progression.Save.seenMechanics);
            var problems = new List<string>();
            Assert.IsTrue(SaveValidator.Validate(progression.Save, Catalog, problems), string.Join("; ", problems));
            progression.Save.seenMechanics = 1 << 20;
            Assert.IsFalse(SaveValidator.Validate(progression.Save, Catalog, problems));
        }

        [Test]
        public void TheCardPopsPastItsSizeAndSettles()
        {
            Assert.Less(MechanicCallout.PopScale(0f), 1f);
            Assert.Greater(MechanicCallout.PopScale(0.7f), 1f);
            Assert.AreEqual(1f, MechanicCallout.PopScale(1f), 1e-4f);
        }

        [TestCase(0, 0, 2, TestName = "before the first chest the bar is one win short")]
        [TestCase(0, 1, 0)]
        [TestCase(2, 4, 2)]
        [TestCase(9, 4, 2, TestName = "a hand-edited count stays on the bar")]
        public void TheChestBarShowsTheWinsTowardTheNextChest(int wins, int opened, int shown)
        {
            Assert.AreEqual(shown, ChestRules.Progress(wins, opened));
            Assert.AreEqual($"{shown}/3", ChestBadge.ValueLine(shown));
        }
    }
}
