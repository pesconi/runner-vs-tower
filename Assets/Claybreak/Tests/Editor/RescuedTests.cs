using NUnit.Framework;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>D42.5 (D44 = A): every machine beaten frees the Bibopzis trapped in it; the save keeps the count.</summary>
    public sealed class RescuedTests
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

        [Test]
        public void AWinFreesTheOnesInTheMachineAndALossFreesNone()
        {
            Progression progression = new Progression(content.Catalog, new SaveData());
            int held = Progression.RescuedIn(progression.CurrentLevel);
            Assert.GreaterOrEqual(held, 5);

            Assert.AreEqual(0, progression.Complete(false, 0, 0).Rescued);
            Assert.AreEqual(0, progression.Save.rescued);

            LevelOutcome won = progression.Complete(true, 100, 60);
            Assert.AreEqual(held, won.Rescued);
            Assert.AreEqual(held, progression.Save.rescued);
        }

        [Test]
        public void ASaveWithoutTheCountStartsAtZeroAndABadCountIsMadeSafe()
        {
            SaveData old = JsonUtility.FromJson<SaveData>("{\"version\":7,\"coins\":10}");
            Assert.AreEqual(0, old.rescued);

            Progression progression = new Progression(content.Catalog, new SaveData());
            progression.Save.rescued = Progression.MaximumRescued;
            progression.Complete(true, 100, 60);
            Assert.AreEqual(Progression.MaximumRescued, progression.Save.rescued);
        }
    }
}
