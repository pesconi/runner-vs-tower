namespace Claybreak
{
    /// <summary>
    /// The game's interstitial limits (growth plan F9 = B, 2026-12-07; replaces D6, which kept it off): only on NEXT after a
    /// win, from level 4 of the game (the earliest chance is NEXT after the 4th win, counted in the save, not per session),
    /// at most once every 3 levels and at least 90 s apart; never after a rewarded ad the player chose on that result and
    /// never on the NEXT that requests the review card (F5). The session limits of the kit's InterstitialPacing still apply
    /// on top (nothing in the first 90 s of a session: <c>MonetizationContent.Pacing</c>).
    /// Counted in the save: <see cref="SaveData.interstitialLevels"/> and <see cref="SaveData.interstitialLastShown"/>.
    /// </summary>
    public static class ClaybreakInterstitial
    {
        public const int FromLevel = 4;
        public const int EveryLevels = 3;
        public const int MinimumSeconds = 90;

        public static readonly InterstitialPolicy Policy = new InterstitialPolicy(FromLevel, EveryLevels, MinimumSeconds);

        /// <summary>True when the saved limits allow an interstitial on this NEXT.</summary>
        public static bool IsDue(SaveData save, long nowUtc)
        {
            return save != null && InterstitialRules.IsDue(save.levelsWon, save.interstitialLevels, save.interstitialLastShown, nowUtc, Policy);
        }

        /// <summary>An interstitial was shown: the count of levels and the clock start again.</summary>
        public static void RecordShown(SaveData save, long nowUtc)
        {
            if (save != null)
            {
                save.interstitialLevels = 0;
                save.interstitialLastShown = nowUtc > 0 ? nowUtc : 0;
            }
        }
    }
}
