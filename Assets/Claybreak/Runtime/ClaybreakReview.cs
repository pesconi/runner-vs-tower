using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// The game's side of the review request (growth plan F5 = A, 2026-12-07): the card is requested when the player taps NEXT
    /// after a win, the first time once the boss of world 1 is beaten or at the 7th win (whichever comes first), then at most
    /// once a month and 3 times in all, counted in the save (<see cref="SaveData.reviewAsks"/>, <see cref="SaveData.reviewLastDay"/>).
    /// The rules and the bridge to Google Play are generic (<see cref="ReviewRules"/>, <see cref="PlayInAppReview"/>).
    /// </summary>
    public static class ClaybreakReview
    {
        /// <summary>The win that earns the first request when the boss of world 1 has not been beaten before it.</summary>
        public const int FirstAfterWins = 7;

        /// <summary>3 requests in all, 30 days apart ("at most once a month").</summary>
        public static readonly ReviewPolicy Policy = new ReviewPolicy(3, 30);

        /// <summary>
        /// The longest the result waits for the review flow to call back (seconds the game is in front, not while the card
        /// covers it), so a flow that never answers can never hold the player on the result.
        /// </summary>
        public const float CallbackTimeout = 8f;

        /// <summary>The game's page on Google Play, opened by RATE on the settings page.</summary>
        public static string StorePage(string applicationId) => "https://play.google.com/store/apps/details?id=" + applicationId;

        /// <summary>True once the boss of world 1 is beaten (the world was cleared once) or the player has 7 wins.</summary>
        public static bool Earned(SaveData save)
        {
            if (save == null)
            {
                return false;
            }

            bool world1Cleared = save.worlds != null && save.worlds.Length > 0 && save.worlds[0] != null && save.worlds[0].loop > 0;
            return world1Cleared || save.levelsWon >= FirstAfterWins;
        }

        /// <summary>True when tapping NEXT after a win should request the card today.</summary>
        public static bool IsDue(SaveData save, int today)
        {
            return save != null && ReviewRules.IsDue(save.reviewAsks, save.reviewLastDay, today, Earned(save), Policy);
        }

        /// <summary>Counts a request made today (before the card is asked for, so a crash can never make it ask twice).</summary>
        public static void Record(SaveData save, int today)
        {
            if (save != null)
            {
                ReviewRules.Record(ref save.reviewAsks, ref save.reviewLastDay, today, Policy);
            }
        }

        /// <summary>
        /// The review bridge for this build. Development and measurement builds launched with <c>--ez fakeReview true</c> use
        /// the library's FakeReviewManager (it proves the bridge on a phone that did not install the game from the store).
        /// </summary>
        public static IReviewPrompt Create()
        {
            return new PlayInAppReview(ReadFakeExtra());
        }

        private static bool ReadFakeExtra()
        {
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
                return intent.Call<bool>("getBooleanExtra", "fakeReview", false);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("[Claybreak] Could not read the fakeReview extra: " + exception.Message);
                return false;
            }
#else
            return false;
#endif
        }
    }
}
