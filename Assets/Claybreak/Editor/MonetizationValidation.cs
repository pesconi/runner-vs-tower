using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.Analytics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// The monetization validator (RT-7 acceptance): the monetization asset and its decisions (D5 daily reward,
    /// D6 rewarded + interstitial OFF + no in-app purchase, D4 + D21 minimum measurement through Firebase Analytics in
    /// its minimal setup), the ad
    /// units (the committed assets hold only Google's sample app and no unit: the studio's IDs live outside the
    /// repository and enter only the game build, D35; when that file is present it must be a production pair), the
    /// scene wiring (both ad services on the game's units, no forced test ads, the gateway complete), the
    /// packages (no billing, no other analytics SDK), the Firebase module (one pinned dependency, collection off and
    /// no advertising ID in its manifest, the configuration file outside the repository) and the privacy documents.
    /// Batchmode: -executeMethod Claybreak.Editor.MonetizationValidation.RunAndQuit (also part of ClaybreakValidation).
    /// </summary>
    public static class MonetizationValidation
    {

        public const string PrivacyPolicyPath = "docs/politica-de-privacidade.md";
        public const string DataSafetyPath = "docs/data-safety.md";
        private const string ManifestPath = "Packages/manifest.json";
        private const string AdsSettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        private const string MainGradleTemplatePath = "Assets/Plugins/Android/mainTemplate.gradle";
        private const string ConfigFileName = "google-services.json";

        /// <summary>Manifest flags of the minimal Firebase setup (D21 = A); each must be present and "false".</summary>
        public static readonly string[] FirebaseFlagsOff =
        {
            "firebase_analytics_collection_enabled", "google_analytics_adid_collection_enabled",
            "google_analytics_ssaid_collection_enabled", "google_analytics_default_allow_ad_personalization_signals",
            "google_analytics_default_allow_analytics_storage", "google_analytics_default_allow_ad_storage",
            "google_analytics_default_allow_ad_user_data", "google_analytics_default_allow_ad_personalization",
            "google_analytics_automatic_screen_reporting_enabled"
        };

        // Packages that would add billing or another analytics SDK (D6: no IAP; D21: Firebase Analytics only, through
        // the native module below, never the heavier Unity Firebase packages).
        private static readonly string[] ForbiddenPackages =
        {
            "com.unity.purchasing", "com.android.billingclient", "com.google.firebase", "com.gameanalytics",
            "com.unity.services.analytics", "com.unity.analytics"
        };

        [MenuItem("Claybreak/Validate Monetization")]
        public static void ValidateFromMenu()
        {
            Report(Run());
        }

        public static void RunAndQuit()
        {
            List<string> failures = Run();
            Report(failures);
            EditorApplication.Exit(failures.Count == 0 ? 0 : 1);
        }

        public static List<string> Run()
        {
            var failures = new List<string>();
            var monetization = AssetDatabase.LoadAssetAtPath<ClaybreakMonetization>(MonetizationContent.MonetizationPath);
            if (monetization == null)
            {
                failures.Add("monetization: missing " + MonetizationContent.MonetizationPath + " (rebuild the scene)");
                return failures;
            }

            CheckDecisions(monetization, failures);
            CheckUnits(monetization.AdUnits, failures);
            Check(monetization.PrivacyPolicyUrl.Length > 0,
                "privacy: a production build needs the public privacy policy link (MonetizationContent.PrivacyPolicyUrl)", failures);
            CheckPackages(failures);
            CheckFirebaseModule(failures);
            CheckPlayReviewModule(failures);
            CheckDocuments(failures);
            CheckScene(monetization, failures);
            return failures;
        }

        private static void Report(List<string> failures)
        {
            if (failures.Count == 0)
            {
                Debug.Log("PASS Claybreak monetization validation: decisions D4/D5/D6/D21/D35, no real AdMob ID in the repository, scene wiring, packages, "
                    + "minimal Firebase module, In-App Review module and privacy documents.");
            }
            else
            {
                Debug.LogError("FAIL Claybreak monetization validation:\n" + string.Join("\n", failures));
            }
        }

        private static void CheckDecisions(ClaybreakMonetization monetization, List<string> failures)
        {
            if (!monetization.TryValidate(out string error))
            {
                failures.Add("monetization: " + error);
            }

            // Growth plan F9 = B (2026-12-07, replaces D6): the interstitial is on with the light limits the user chose.
            Check(monetization.InterstitialOn == MonetizationContent.InterstitialOn,
                "monetization: the asset's interstitial switch differs from MonetizationContent (rebuild the scene)", failures);
            Check(ClaybreakInterstitial.FromLevel >= 4 && ClaybreakInterstitial.EveryLevels >= 3 && ClaybreakInterstitial.MinimumSeconds >= 90
                && ClaybreakInterstitial.Policy.WinsBeforeFirst == ClaybreakInterstitial.FromLevel
                && ClaybreakInterstitial.Policy.LevelsBetween == ClaybreakInterstitial.EveryLevels
                && ClaybreakInterstitial.Policy.SecondsBetween == ClaybreakInterstitial.MinimumSeconds,
                "monetization: F9 = B limits the interstitial to level 4 of the game on, at most 1 in 3 levels, at least 90 s apart", failures);
            Check(monetization.DoubleCoins && monetization.ContinueOnce,
                "monetization: the two rewarded uses of GDD 7.2 (double coins, continue once) are expected on", failures);
            Check(monetization.InterstitialPacing != null && monetization.InterstitialPacing.SecondsBeforeFirst >= ClaybreakInterstitial.MinimumSeconds
                && monetization.InterstitialPacing.SecondsBetween >= ClaybreakInterstitial.MinimumSeconds,
                "monetization: no interstitial in the first 90 s of a session nor within 90 s of the last (F9 = B)", failures);
            Check(PlayerMetrics.Events.Count == 4 && ClaybreakMetrics.InterstitialAdEvent == "interstitial_ad",
                "metrics: only session start, level start/end, the rewarded ad (kit) and the interstitial (game, F9 = B) are measured (D4)", failures);
            CheckInterstitialPlacement(failures);
        }

        // F9 = B: the interstitial is asked for in one place only (NEXT after a win, ClaybreakFlow.OnPrimary), after the saved
        // limits and after the review request (F5) had their turn on that tap.
        private static void CheckInterstitialPlacement(List<string> failures)
        {
            const string flowPath = "Assets/Claybreak/Runtime/ClaybreakFlow.cs";
            string flow = File.Exists(flowPath) ? File.ReadAllText(flowPath) : string.Empty;
            int calls = flow.Split(new[] { "ShowInterstitialIfDue(" }, System.StringSplitOptions.None).Length - 1;
            int review = flow.IndexOf("if (TryRequestReview())", System.StringComparison.Ordinal);
            int limits = flow.IndexOf("ClaybreakInterstitial.IsDue(", System.StringComparison.Ordinal);
            int call = flow.IndexOf("ShowInterstitialIfDue(", System.StringComparison.Ordinal);
            Check(calls == 1 && review >= 0 && limits > review && call > limits,
                "monetization: the interstitial is asked for once, on NEXT after a win, after the review request and the saved limits (F9 = B)",
                failures);
        }

        private static void CheckUnits(AdUnitSettings units, List<string> failures)
        {
            if (units == null)
            {
                failures.Add("ads: the monetization asset has no ad unit settings");
                return;
            }

            // D35: the committed assets never hold the studio's IDs (a build that stopped half way could leave them).
            Check(units.AndroidRewardedUnitId.Length == 0 && units.AndroidInterstitialUnitId.Length == 0,
                $"ads: {MonetizationContent.AdUnitsPath} holds an ad unit; the real IDs stay outside the repository (D35): restore it with git",
                failures);
            Check(ReadAppId() == ProjectConfiguration.SampleAdMobAppId,
                $"ads: {AdsSettingsPath} must keep Google's sample app id; the real one stays outside the repository (D35): restore it with git",
                failures);

            string privateIds = ClaybreakAdMob.ConfigPath();
            if (File.Exists(privateIds))
            {
                try
                {
                    // The app and rewarded IDs must always be right. The interstitial unit (F9 = B) is the user's pending step
                    // until they create it in AdMob: a warning here, while the store build itself stops without it.
                    ClaybreakAdMob.Ids ids = ClaybreakAdMob.Load(privateIds, false);
                    try
                    {
                        ClaybreakAdMob.Load(privateIds);
                    }
                    catch (System.InvalidOperationException interstitial)
                    {
                        if (interstitial.Message.Contains("interstitialAdUnitId is missing"))
                        {
                            Debug.LogWarning("ads (user step pending, the store AAB will not build until it is done): " + interstitial.Message);
                        }
                        else
                        {
                            failures.Add("ads: " + interstitial.Message);
                        }
                    }

                    Check(ids.AppId.Length > 0, "ads: the private AdMob IDs have no app ID", failures);
                }
                catch (System.Exception exception) when (exception is System.InvalidOperationException || exception is IOException
                    || exception is System.UnauthorizedAccessException)
                {
                    failures.Add("ads: " + exception.Message);
                }
            }
        }

        private static string ReadAppId()
        {
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsSettingsPath);
            if (settings == null)
            {
                return null;
            }

            SerializedProperty appId = new SerializedObject(settings).FindProperty("adMobAndroidAppId");
            return appId?.stringValue;
        }

        private static void CheckPackages(List<string> failures)
        {
            string manifest = File.Exists(ManifestPath) ? File.ReadAllText(ManifestPath) : string.Empty;
            foreach (string package in ForbiddenPackages)
            {
                Check(!manifest.Contains("\"" + package), $"packages: '{package}' would add billing or another analytics SDK (D6/D21)", failures);
            }

            foreach (string file in Directory.GetFiles("Assets", "*.xml", SearchOption.AllDirectories))
            {
                if (file.Replace('\\', '/').Contains("/Plugins/Android/"))
                {
                    Check(!File.ReadAllText(file).Contains("BILLING"), $"android: {file} asks for the billing permission (D6)", failures);
                }
            }
        }

        /// <summary>Growth plan F5: the module of Google Play's In-App Review API.</summary>
        public const string PlayReviewModulePath = "Assets/Plugins/Android/PlayReview.androidlib";
        public const string PlayReviewDependency = "implementation 'com.google.android.play:review:2.0.2'";

        // Growth plan F5: the In-App Review API comes only from the native module (one pinned Google library, no permission);
        // never from the Unity plug-in packages, whose second dependency manager would clash with the AdMob one.
        private static void CheckPlayReviewModule(List<string> failures)
        {
            string gradlePath = PlayReviewModulePath + "/build.gradle";
            string manifestPath = PlayReviewModulePath + "/AndroidManifest.xml";
            if (!File.Exists(gradlePath) || !File.Exists(manifestPath))
            {
                failures.Add("review: missing " + PlayReviewModulePath + " (build.gradle and AndroidManifest.xml)");
                return;
            }

            var dependencies = new List<string>();
            foreach (string line in File.ReadAllLines(gradlePath))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("implementation") || trimmed.StartsWith("api") || trimmed.StartsWith("runtimeOnly"))
                {
                    dependencies.Add(trimmed);
                }
            }

            Check(dependencies.Count == 1 && dependencies[0] == PlayReviewDependency,
                "review: the module must depend only on " + PlayReviewDependency, failures);
            Check(!File.ReadAllText(manifestPath).Contains("uses-permission"), "review: the module asks for no permission", failures);
            string template = File.Exists(MainGradleTemplatePath) ? File.ReadAllText(MainGradleTemplatePath) : string.Empty;
            Check(!template.Contains("com.google.android.play:"), "review: no Play library outside the module (mainTemplate.gradle)", failures);
            string manifest = File.Exists(ManifestPath) ? File.ReadAllText(ManifestPath) : string.Empty;
            Check(!manifest.Contains("\"com.google.play.") && !manifest.Contains("\"com.google.external-dependency-manager"),
                "review: the Unity Play plug-ins bring a second dependency manager; use the native module", failures);
        }

        private static void CheckFirebaseModule(List<string> failures)
        {
            string gradlePath = ClaybreakFirebase.ModulePath + "/build.gradle";
            string manifestPath = ClaybreakFirebase.ModulePath + "/AndroidManifest.xml";
            if (!File.Exists(gradlePath) || !File.Exists(manifestPath))
            {
                failures.Add("firebase: missing " + ClaybreakFirebase.ModulePath + " (build.gradle and AndroidManifest.xml)");
                return;
            }

            var dependencies = new List<string>();
            foreach (string line in File.ReadAllLines(gradlePath))
            {
                string trimmed = line.Trim();
                if (trimmed.StartsWith("implementation") || trimmed.StartsWith("api") || trimmed.StartsWith("runtimeOnly"))
                {
                    dependencies.Add(trimmed);
                }
            }

            Check(dependencies.Count == 1
                && dependencies[0] == "implementation 'com.google.firebase:firebase-analytics:" + ClaybreakFirebase.FirebaseAnalyticsVersion + "'",
                "firebase: the module must depend only on firebase-analytics " + ClaybreakFirebase.FirebaseAnalyticsVersion
                + " (pinned, no other Firebase product)", failures);
            string template = File.Exists(MainGradleTemplatePath) ? File.ReadAllText(MainGradleTemplatePath) : string.Empty;
            Check(!template.Contains("com.google.firebase"), "firebase: no Firebase dependency outside the module (mainTemplate.gradle)", failures);

            string manifest = File.ReadAllText(manifestPath);
            foreach (string flag in FirebaseFlagsOff)
            {
                Check(manifest.Contains("android:name=\"" + flag + "\" android:value=\"false\""),
                    $"firebase: the manifest must set {flag} to false (D21 minimal setup)", failures);
            }

            Check(!manifest.Contains("collection_deactivated"), "firebase: collection must be switchable by consent, not deactivated", failures);

            foreach (string folder in new[] { "Assets", "ProjectSettings", "Packages" })
            {
                foreach (string file in Directory.GetFiles(folder, ConfigFileName, SearchOption.AllDirectories))
                {
                    failures.Add($"firebase: {file} must not be in the repository (keep it in {ClaybreakFirebase.DefaultPath})");
                }
            }

            string ignore = File.Exists(".gitignore") ? File.ReadAllText(".gitignore") : string.Empty;
            Check(ignore.Contains(ConfigFileName), "firebase: .gitignore must refuse " + ConfigFileName, failures);
        }

        private static void CheckDocuments(List<string> failures)
        {
            foreach (string path in new[] { PrivacyPolicyPath, DataSafetyPath })
            {
                string text = File.Exists(path) ? File.ReadAllText(path) : null;
                if (text == null)
                {
                    failures.Add("docs: missing " + path);
                    continue;
                }

                foreach (string must in new[] { "AdMob", "UMP", "analytics", "Firebase" })
                {
                    Check(text.Contains(must), $"docs: {path} does not mention {must}", failures);
                }
            }
        }

        private static void CheckScene(ClaybreakMonetization monetization, List<string> failures)
        {
            string previous = EditorSceneManager.GetActiveScene().path;
            if (!File.Exists(ClaybreakSceneBuilder.ScenePath))
            {
                failures.Add("scene: missing " + ClaybreakSceneBuilder.ScenePath);
                return;
            }

            var scene = EditorSceneManager.OpenScene(ClaybreakSceneBuilder.ScenePath, OpenSceneMode.Single);
            var ads = Object.FindFirstObjectByType<ClaybreakAds>(FindObjectsInactive.Include);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>(FindObjectsInactive.Include);
            RewardedAdService[] rewarded = Object.FindObjectsByType<RewardedAdService>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            InterstitialAdService[] interstitial = Object.FindObjectsByType<InterstitialAdService>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Check(ads != null && ads.HasParts, "scene: ClaybreakAds needs the monetization asset and both ad services", failures);
            Check(rewarded.Length == 1 && interstitial.Length == 1, "scene: exactly one rewarded and one interstitial service", failures);
            if (flow != null)
            {
                var so = new SerializedObject(flow);
                Check(so.FindProperty("monetization").objectReferenceValue == monetization && so.FindProperty("ads").objectReferenceValue == ads,
                    "scene: the flow must use the monetization asset and the scene's ads", failures);
            }

            foreach (Object service in new Object[] { rewarded.Length > 0 ? rewarded[0] : null, interstitial.Length > 0 ? interstitial[0] : null })
            {
                if (service == null)
                {
                    continue;
                }

                var so = new SerializedObject(service);
                Check(so.FindProperty("units").objectReferenceValue == monetization.AdUnits,
                    $"scene: {service.GetType().Name} must read the game's ad units", failures);
                Check(!so.FindProperty("forceTestAds").boolValue, $"scene: {service.GetType().Name} forces test ads", failures);
            }

            if (!string.IsNullOrEmpty(previous) && previous != scene.path)
            {
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            }
        }

        private static void Check(bool ok, string failure, List<string> failures)
        {
            if (!ok)
            {
                failures.Add(failure);
            }
        }
    }
}
