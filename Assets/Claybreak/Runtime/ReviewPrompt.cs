using System;
using System.Threading;
using UnityEngine;

namespace Claybreak
{
    // Growth plan F5 (2026-12-07): the in-app review request. Everything in this file is generic (no game, no theme, no save
    // type) and is written to move to the studiokit as it is: the frequency rules (ReviewPolicy, ReviewRules) and the
    // bridge to Google Play's In-App Review API (IReviewPrompt, PlayInAppReview). The game decides when a player has earned
    // the request and where the count is kept (ClaybreakReview).

    /// <summary>How often a game may ask for a review: at most <see cref="MaximumAsks"/> times in all, <see cref="DaysBetween"/> days apart.</summary>
    public readonly struct ReviewPolicy
    {
        public ReviewPolicy(int maximumAsks, int daysBetween)
        {
            MaximumAsks = Math.Max(0, maximumAsks);
            DaysBetween = Math.Max(1, daysBetween);
        }

        public int MaximumAsks { get; }
        public int DaysBetween { get; }
    }

    /// <summary>
    /// When the review card may be requested. Pure rules over the asks made so far and the local day number of the last one
    /// (0 = never). There is no reward for reviewing and no "do you like the game?" question before the card: Google Play
    /// forbids both, and the card itself never says whether the player reviewed.
    /// </summary>
    public static class ReviewRules
    {
        /// <summary>
        /// True when a request is due: the player has <paramref name="earned"/> it (the game's milestone), fewer than the
        /// policy's asks were made and the last one is at least the policy's days away. The distance is measured both ways,
        /// so a phone clock moved back a little never asks again early, and a clock that once ran years ahead never locks the
        /// request for good.
        /// </summary>
        public static bool IsDue(int asks, int lastAskDay, int today, bool earned, ReviewPolicy policy)
        {
            if (!earned || today <= 0 || asks < 0 || asks >= policy.MaximumAsks)
            {
                return false;
            }

            return lastAskDay <= 0 || Math.Abs((long)today - lastAskDay) >= policy.DaysBetween;
        }

        /// <summary>Counts one request made on <paramref name="today"/> (the count never passes the policy's maximum).</summary>
        public static void Record(ref int asks, ref int lastAskDay, int today, ReviewPolicy policy)
        {
            asks = Math.Min(Math.Max(0, asks) + 1, policy.MaximumAsks);
            lastAskDay = Math.Max(0, today);
        }
    }

    /// <summary>Shows the platform's review card, or nothing; <c>finished</c> runs once on the main thread either way.</summary>
    public interface IReviewPrompt
    {
        void Request(Action finished);
    }

    /// <summary>
    /// Google Play's In-App Review API (<c>com.google.android.play:review</c>, the native library from Google's Maven
    /// repository, added by an Android library module of the game). The card shows only for an app installed from the Play
    /// Store and only within Google's own quota; otherwise the flow completes without showing anything, which is not an
    /// error. Outside an Android player (the Editor included) <see cref="Request"/> calls back at once and does nothing.
    /// With <c>fake</c> the library's <c>FakeReviewManager</c> answers (development builds: proves the bridge on a phone
    /// that did not install the app from the store; it never shows a card).
    /// </summary>
    public sealed class PlayInAppReview : IReviewPrompt
    {
        public const string ManagerFactoryClass = "com.google.android.play.core.review.ReviewManagerFactory";
        public const string FakeManagerClass = "com.google.android.play.core.review.testing.FakeReviewManager";
        public const string TaskListenerInterface = "com.google.android.gms.tasks.OnCompleteListener";

        private readonly bool fake;

        public PlayInAppReview(bool fake = false)
        {
            this.fake = fake;
        }

        public void Request(Action finished)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            SynchronizationContext main = SynchronizationContext.Current;
            int done = 0;

            void Finish(string what)
            {
                if (Interlocked.Exchange(ref done, 1) != 0)
                {
                    return;
                }

                Debug.Log("[Review] " + what);
                if (main != null)
                {
                    main.Post(_ => finished?.Invoke(), null);
                }
                else
                {
                    finished?.Invoke();
                }
            }

            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                // Kept alive by the callbacks below (not disposed here): the flow outlives this call.
                AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject manager;
                if (fake)
                {
                    manager = new AndroidJavaObject(FakeManagerClass, activity);
                }
                else
                {
                    using var factory = new AndroidJavaClass(ManagerFactoryClass);
                    manager = factory.CallStatic<AndroidJavaObject>("create", activity);
                }

                using AndroidJavaObject request = manager.Call<AndroidJavaObject>("requestReviewFlow");
                request.Call<AndroidJavaObject>("addOnCompleteListener", new TaskListener(task =>
                {
                    if (!task.Call<bool>("isSuccessful"))
                    {
                        Finish("request not granted (normal outside a Play Store install or past Google's quota)");
                        return;
                    }

                    AndroidJavaObject info = task.Call<AndroidJavaObject>("getResult");
                    using AndroidJavaObject launch = manager.Call<AndroidJavaObject>("launchReviewFlow", activity, info);
                    launch.Call<AndroidJavaObject>("addOnCompleteListener",
                        new TaskListener(_ => Finish(fake ? "flow finished (fake manager)" : "flow finished"), Finish));
                }, Finish));
                Debug.Log(fake ? "[Review] requested (fake manager)" : "[Review] requested");
            }
            catch (Exception exception)
            {
                Finish("not available: " + exception.Message);
            }
#else
            finished?.Invoke();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        // com.google.android.gms.tasks.OnCompleteListener, called on Android's main thread.
        private sealed class TaskListener : AndroidJavaProxy
        {
            private readonly Action<AndroidJavaObject> complete;
            private readonly Action<string> failed;

            public TaskListener(Action<AndroidJavaObject> complete, Action<string> failed = null) : base(TaskListenerInterface)
            {
                this.complete = complete;
                this.failed = failed;
            }

            // The Java name (lower case) is the interface's.
            public void onComplete(AndroidJavaObject task)
            {
                try
                {
                    complete(task);
                }
                catch (Exception exception)
                {
                    failed?.Invoke("failed: " + exception.Message);
                }
            }
        }
#endif
    }
}
