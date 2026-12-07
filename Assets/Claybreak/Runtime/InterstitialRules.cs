using System;

namespace Claybreak
{
    // Growth plan F9 = B (2026-12-07): the interstitial limits that outlive a session. Generic (no game, no theme, no save
    // type) and written to move to the studiokit beside its InterstitialPacing, which only counts within a session.

    /// <summary>
    /// Limits of an interstitial counted over the whole game, not per session: never before the player has won
    /// <see cref="WinsBeforeFirst"/> levels, then at least <see cref="LevelsBetween"/> levels finished and
    /// <see cref="SecondsBetween"/> seconds between two.
    /// </summary>
    public readonly struct InterstitialPolicy
    {
        public InterstitialPolicy(int winsBeforeFirst, int levelsBetween, int secondsBetween)
        {
            WinsBeforeFirst = Math.Max(1, winsBeforeFirst);
            LevelsBetween = Math.Max(1, levelsBetween);
            SecondsBetween = Math.Max(0, secondsBetween);
        }

        public int WinsBeforeFirst { get; }
        public int LevelsBetween { get; }
        public int SecondsBetween { get; }
    }

    /// <summary>What happened at one interstitial chance (the <c>interstitial_ad</c> measurement outcome).</summary>
    public enum InterstitialOutcome
    {
        /// <summary>The limits said no (too early in the game, too few levels or seconds since the last one, or the
        /// session's own pacing).</summary>
        NotDue,
        /// <summary>Due, but no ad was ready (not loaded yet, no fill, no consent to request ads).</summary>
        NotLoaded,
        /// <summary>An ad was shown and closed.</summary>
        Shown,
    }

    /// <summary>
    /// Pure rules over the levels won in the game, the levels finished since the last interstitial and the wall-clock
    /// second it showed (UTC Unix seconds; 0 = never). The caller passes the clock, so it is tested in EditMode.
    /// </summary>
    public static class InterstitialRules
    {
        public const string Shown = "shown";
        public const string NotLoaded = "not_loaded";
        public const string NotDue = "not_due";

        /// <summary>
        /// True when the saved limits allow an interstitial now. The seconds are measured both ways, so a phone clock moved
        /// back never shows one early, and one that once ran ahead never locks the interstitial for long.
        /// </summary>
        public static bool IsDue(int levelsWon, int levelsSinceLast, long lastShownUtc, long nowUtc, InterstitialPolicy policy)
        {
            if (levelsWon < policy.WinsBeforeFirst || levelsSinceLast < policy.LevelsBetween)
            {
                return false;
            }

            if (lastShownUtc <= 0)
            {
                return true;
            }

            long distance = nowUtc - lastShownUtc;
            return Math.Abs(distance) >= policy.SecondsBetween;
        }

        /// <summary>One level was finished (won or lost): one more toward the next interstitial.</summary>
        public static int CountLevel(int levelsSinceLast)
        {
            return levelsSinceLast >= int.MaxValue - 1 ? levelsSinceLast : Math.Max(0, levelsSinceLast) + 1;
        }

        /// <summary>The measurement name of an outcome.</summary>
        public static string Name(InterstitialOutcome outcome)
        {
            switch (outcome)
            {
                case InterstitialOutcome.Shown: return Shown;
                case InterstitialOutcome.NotLoaded: return NotLoaded;
                default: return NotDue;
            }
        }

        /// <summary>Wall-clock UTC Unix seconds now.</summary>
        public static long NowUtc()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
