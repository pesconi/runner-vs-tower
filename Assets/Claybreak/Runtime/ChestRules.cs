using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D41.5a (user decision 2026-12-01, "A depois B depois C"): what one win did to the chest. The chest strip on the result
    /// card shows <see cref="Filled"/> of <see cref="ChestRules.WinsPerChest"/> dots; when <see cref="Opened"/> it opens with
    /// coins, or a paint or hat the player does not have yet (kept for good, worn from the shop).
    /// </summary>
    public readonly struct ChestOutcome
    {
        public ChestOutcome(int filled, bool opened, int coins, int skinGift, int shapeGift)
        {
            Filled = filled;
            Opened = opened;
            Coins = coins;
            SkinGift = skinGift;
            ShapeGift = shapeGift;
        }

        /// <summary>Dots full after this win (all of them when the chest opened).</summary>
        public int Filled { get; }
        public bool Opened { get; }
        /// <summary>Coins the chest gave (0 when it gave a look).</summary>
        public int Coins { get; }
        /// <summary>Catalog index of the paint the chest gave, or -1.</summary>
        public int SkinGift { get; }
        /// <summary>Catalog index of the hat (crowd shape) the chest gave, or -1.</summary>
        public int ShapeGift { get; }
        public bool GaveLook => SkinGift >= 0 || ShapeGift >= 0;
    }

    /// <summary>
    /// D41.5a: the chest rules, pure so the tests read them. The first win of a save opens a chest at once (whoever stops
    /// after level 1 still sees one); after that every <see cref="WinsPerChest"/> wins open the next. Every
    /// <see cref="LookEvery"/>-th chest gives the cheapest paint or hat the player does not own (coins when they own them
    /// all); the others give coins: <see cref="CoinsPerReward"/> times the level's reward, at least <see cref="MinimumCoins"/>.
    /// A loss changes nothing. Saved in <see cref="SaveData.chestWins"/> and <see cref="SaveData.chestsOpened"/>.
    /// </summary>
    public static class ChestRules
    {
        public const int WinsPerChest = 3;
        public const int LookEvery = 3;
        public const float CoinsPerReward = 3f;
        public const int MinimumCoins = 60;

        /// <summary>True when this win (the save's state before it counted) opens a chest.</summary>
        public static bool Opens(int chestWins, int chestsOpened) => chestsOpened <= 0 || chestWins + 1 >= WinsPerChest;

        /// <summary>
        /// Wins already counted toward the next chest, as the meter shows them: a save that never opened one is a win away
        /// from its first.
        /// </summary>
        public static int Progress(int chestWins, int chestsOpened)
        {
            return chestsOpened <= 0 ? WinsPerChest - 1 : System.Math.Clamp(chestWins, 0, WinsPerChest - 1);
        }

        /// <summary>True when the chest about to open (0-based count of chests opened before it) gives a look.</summary>
        public static bool GivesLook(int chestsOpened) => chestsOpened % LookEvery == LookEvery - 1;

        /// <summary>The coins of a coin chest for a level that rewards <paramref name="levelReward"/>, in steps of 10.</summary>
        public static int Coins(int levelReward)
        {
            int coins = Mathf.RoundToInt(Mathf.Max(0, levelReward) * CoinsPerReward / 10f) * 10;
            return Mathf.Max(MinimumCoins, coins);
        }
    }
}
