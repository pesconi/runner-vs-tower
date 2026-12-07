using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.Analytics;

namespace Claybreak
{
    /// <summary>
    /// The game's side of the minimum measurement (D4, tool D21 = A: Firebase Analytics, minimal setup). Events go
    /// to Firebase when the build carries its configuration (otherwise nowhere); development and measurement
    /// builds also write them to the device log (logcat). Nothing is forwarded, and Firebase's own collection
    /// stays off (manifest flag), until the consent flow ends and <see cref="MeasurementConsent"/> allows it. The
    /// studio is established in the EU (Portugal), so the GDPR applies to every player: measurement needs explicit
    /// consent everywhere. In the EEA and the UK that is the player's "yes" in the UMP form; elsewhere the game has
    /// no consent request of its own yet (<see cref="GameConsentGiven"/>, ficha D23), so nothing is measured there.
    /// The answer is read again each time the flow ends (also after the privacy options form).
    /// In the Editor events only go to the console.
    /// </summary>
    public static class ClaybreakMetrics
    {
        public const string DoubleCoinsPlacement = "double_coins";
        public const string ContinuePlacement = "continue";

        /// <summary>
        /// Growth plan F9 = B: the interstitial chance on NEXT after a win, with outcome shown / not_loaded / not_due. The
        /// game's own event until the kit's closed list (PlayerMetrics.Events) takes it; it goes through the same sink and
        /// the same consent rule as the kit's events.
        /// </summary>
        public const string InterstitialAdEvent = "interstitial_ad";

        /// <summary>Sends <see cref="InterstitialAdEvent"/> when measurement is allowed (never otherwise).</summary>
        public static void InterstitialAd(InterstitialOutcome outcome)
        {
            if (!PlayerMetrics.CollectionAllowed || PlayerMetrics.Sink == null)
            {
                return;
            }

            try
            {
                PlayerMetrics.Sink.Send(InterstitialAdEvent, new[] { new MetricParameter("outcome", InterstitialRules.Name(outcome)) });
            }
            catch (System.Exception exception)
            {
                // Measurement must never break the game.
                UnityEngine.Debug.LogWarning($"Metrics sink failed on {InterstitialAdEvent}: {exception.Message}");
            }
        }

        /// <summary>
        /// The game's own explicit consent where the UMP form does not ask (outside the EEA and the UK). The game does
        /// not ask yet (ficha D23), so it is never given and nothing is measured there.
        /// </summary>
        public static bool GameConsentGiven => false;

        public static void Install()
        {
#if UNITY_EDITOR
            PlayerMetrics.Install(new LogMetricsSink());
            PlayerMetrics.SetCollectionAllowed(true);
#else
            IMetricsSink firebase = FirebaseAnalyticsSink.TryCreate();
#if DEVELOPMENT_BUILD || RELEASE_MEASUREMENT
            PlayerMetrics.Install(firebase == null ? new LogMetricsSink() : new TeeMetricsSink(new LogMetricsSink(), firebase));
#else
            PlayerMetrics.Install(firebase);
#endif
            PlayerMetrics.SetCollectionAllowed(false);
            MobileAdsGate.ConsentFlowFinished -= RefreshConsent;
            MobileAdsGate.ConsentFlowFinished += RefreshConsent;
            RefreshConsent();
#endif
        }

        /// <summary>Reads the player's answer again and switches collection to match.</summary>
        public static void RefreshConsent()
        {
            PlayerMetrics.SetCollectionAllowed(MeasurementConsent.FromDevice(GameConsentGiven));
        }

        /// <summary>The level id the events carry: world id and level number (from 1).</summary>
        public static string LevelId(string worldId, int level)
        {
            return worldId + "_l" + (level + 1);
        }
    }
}
