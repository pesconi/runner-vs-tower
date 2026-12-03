using System;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// 2026-12-03 (user: "Estamos distribuindo muita moeda, ajustar economia"): how many coins a result and a chest pay,
    /// as data in the catalog asset (the world content writes it with the prices). The level's own reward is in each
    /// level; these turn it, the survivors and the stars into coins. Coins already saved are never touched.
    /// </summary>
    [Serializable]
    public sealed class CoinRules
    {
        [Tooltip("A win pays one coin for every this many units left alive.")]
        [Min(1)] public int survivorsPerCoin = 10;
        [Tooltip("Each star of a win pays the level reward divided by this.")]
        [Min(1)] public int starDivisor = 4;
        [Tooltip("A loss pays the level reward divided by this.")]
        [Min(1)] public int defeatDivisor = 8;
        [Tooltip("A coin chest pays the level reward times this, in steps of 5.")]
        [Min(0f)] public float chestPerReward = 1.5f;
        [Tooltip("The least a coin chest pays.")]
        [Min(0)] public int chestMinimum = 20;

        /// <summary>Coins for a result: a win pays the level reward, a share of the survivors and a bonus per star; a loss pays a little.</summary>
        public int For(bool won, int reward, int armyLeft, int stars)
        {
            if (!won)
            {
                return reward / defeatDivisor;
            }

            return reward + Mathf.Max(0, armyLeft) / survivorsPerCoin + stars * reward / starDivisor;
        }

        /// <summary>The coins of a coin chest for a level that rewards <paramref name="levelReward"/>.</summary>
        public int Chest(int levelReward)
        {
            int coins = Mathf.RoundToInt(Mathf.Max(0, levelReward) * chestPerReward / 5f) * 5;
            return Mathf.Max(chestMinimum, coins);
        }

        public bool IsValid => survivorsPerCoin >= 1 && starDivisor >= 1 && defeatDivisor >= 1 && chestPerReward >= 0f && chestMinimum >= 0;
    }
}
