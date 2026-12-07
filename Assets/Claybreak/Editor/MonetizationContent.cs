using JungleDegree.StudioKit.Ads;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// Writes the monetization asset (RT-7) on every scene build, like the catalog: the values below are the
    /// source of truth. The ad unit asset is created once and never overwritten, so the production units set in
    /// RT-9 (D7, by the user) survive rebuilds; until then it stays empty and every build uses Google's test units.
    /// </summary>
    public static class MonetizationContent
    {
        public const string AdUnitsPath = WorldContent.DataFolder + "/AdUnits.asset";
        public const string MonetizationPath = WorldContent.DataFolder + "/Monetization.asset";

        /// <summary>
        /// The interstitial switch: ON since the user's decision F9 = B of 2026-12-07 (docs/decisoes.md; it replaced D6,
        /// which kept it off). The game's limits that outlive a session are in ClaybreakInterstitial; turning it off again
        /// (the fallback rule of that decision) is this switch.
        /// </summary>
        public const bool InterstitialOn = true;

        // The kit's session pacing under F9 = B: nothing in the first 90 s of a session and 90 s between two. The level
        // counts stay at 1 here because the game counts levels in the save (ClaybreakInterstitial: from level 4 of the
        // game, every 3 levels), which a per-session count could not do.
        public static InterstitialPacing Pacing => new InterstitialPacing(1, 1, ClaybreakInterstitial.MinimumSeconds, ClaybreakInterstitial.MinimumSeconds);

        // Daily cycle [P] (D5): about a level of coins at first, up to three on day 7 of the cycle, so the gift helps
        // without replacing play. 2026-12-03: cut with the rest of the coin income (docs/rt6-economia.md).
        public static readonly int[] DailyRewards = { 20, 30, 40, 50, 60, 80, 120 };

        /// <summary>
        /// RT-8: public page of the privacy policy, opened from the settings page; the monetization validator refuses
        /// a production build without it. RT-9a (T-RT9a-2): the studio site's page for this game, same pattern as the
        /// other game's; the page itself is docs/store/site/gigabolt/privacy/index.html, published by the user (RT-9b).
        /// </summary>
        public const string PrivacyPolicyUrl = "https://jungledegree.com/gigabolt/privacy/";

        public static void Write()
        {
            var units = AssetDatabase.LoadAssetAtPath<AdUnitSettings>(AdUnitsPath);
            if (units == null)
            {
                units = ScriptableObject.CreateInstance<AdUnitSettings>();
                AssetDatabase.CreateAsset(units, AdUnitsPath);
            }

            var monetization = AssetDatabase.LoadAssetAtPath<ClaybreakMonetization>(MonetizationPath);
            if (monetization == null)
            {
                monetization = ScriptableObject.CreateInstance<ClaybreakMonetization>();
                AssetDatabase.CreateAsset(monetization, MonetizationPath);
            }

            monetization.Configure(units, true, true, 0.5f, 10, InterstitialOn, Pacing, (int[])DailyRewards.Clone());
            monetization.SetPrivacyPolicyUrl(PrivacyPolicyUrl);
            EditorUtility.SetDirty(monetization);
            AssetDatabase.SaveAssets();
        }
    }
}
