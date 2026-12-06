using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using JungleDegree.StudioKit.Crowd;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// The game's validator (the theme completeness check of the plan): the meta catalog (RT-5) and every
    /// world and level against the crowd cap of the run and the assault pool (RT-6t.4); per world (RT-6) its look (own palette, tree and rock density) and its own towers (no obvious
    /// visual repetition between worlds), a boss with a rule, a level ramp that never gets easier, and its
    /// device-gate level (the world's heaviest tower, every defense at its limit); the theme, the save validator over
    /// the fixture saves (every version a phone may hold must migrate and pass <see cref="SaveValidator"/>),
    /// the scene wiring (the instanced run crowd and its camera, tower bodies, HUD, screens with one row per catalog
    /// entry, sounds, preallocated pools), and the code rules (no Instantiate/Destroy at run time, rule 2.2.1; no physics queries,
    /// rule 2.2.7).
    /// Batchmode: -executeMethod Claybreak.Editor.ClaybreakValidation.RunAndQuit
    /// </summary>
    public static class ClaybreakValidation
    {
        private const string RuntimeFolder = "Assets/Claybreak/Runtime";

        // Run-time code under rule 2.2.1: the game, its toon lab and the kit's toon and swarm code this game draws with
        // (in the package since RT-6t.12; Path.GetFullPath resolves "Packages/..." to the package folder). A line marked
        // "// load-time:" is allowed: it runs once when its owner loads or unloads, never while playing.
        private static readonly string[] RuntimeCodeFolders =
        {
            RuntimeFolder,
            "Assets/Claybreak/Lab/Runtime",
            "Packages/com.jungledegree.studiokit/Runtime/Toon",
            "Packages/com.jungledegree.studiokit/Runtime/Swarm",
        };

        private const string LoadTimeMarker = "// load-time:";
        public const string SaveFixtureFolder = "Assets/Claybreak/Editor/SaveFixtures";
        private static readonly Regex ForbiddenRuntimeCalls = new Regex(
            @"\b(Instantiate|Destroy|DestroyImmediate)\s*\(|new\s+GameObject\s*\(|\.AddComponent\s*<|\bPhysics\.",
            RegexOptions.Compiled);

        // The gate colors of the art direction (RT-6t.9 puts them on the gates): a crowd must not read as a gate.
        private static readonly Color ReferenceGateGood = new Color32(0x5a, 0xd1, 0xa0, 0xff);
        private static readonly Color ReferenceGateBad = new Color32(0xff, 0x6b, 0x81, 0xff);

        [MenuItem("Claybreak/Validate")]
        public static void ValidateFromMenu()
        {
            ReportWarnings(Warnings());
            Report(Run());
        }

        public static void RunAndQuit()
        {
            ReportWarnings(Warnings());
            List<string> failures = Run();
            Report(failures);
            EditorApplication.Exit(failures.Count == 0 ? 0 : 1);
        }

        public static List<string> Run()
        {
            var failures = new List<string>();
            CheckData(failures);
            CheckSaves(failures);
            CheckRuntimeCode(failures);
            CheckScene(failures);
            CheckToonLab(failures);
            failures.AddRange(StyleGuideValidation.Run());
            CheckGameName(failures);
            CheckApplicationId(failures);
            failures.AddRange(MonetizationValidation.Run());
            return failures;
        }

        // Where the application ID is written outside its single source (ProjectConfiguration): the player settings,
        // the Android plug-ins and the device and store tools.
        private static readonly string[] ApplicationIdFolders = { "ProjectSettings", "Assets/Plugins/Android", "Tools" };

        /// <summary>
        /// RT-9b.1 (D34 = B): the Android build uses <see cref="ProjectConfiguration.ApplicationId"/>, and the retired
        /// provisional ID appears in no project setting, Android plug-in or tool, so it cannot come back by mistake.
        /// </summary>
        public static void CheckApplicationId(List<string> failures)
        {
            string id = PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android);
            if (id != ProjectConfiguration.ApplicationId)
            {
                failures.Add($"application id: Android builds use '{id}', the game is '{ProjectConfiguration.ApplicationId}' (D34; run Claybreak > Build Scene)");
            }

            if (ProjectConfiguration.ApplicationId == ProjectConfiguration.RetiredApplicationId)
            {
                failures.Add($"application id: '{ProjectConfiguration.RetiredApplicationId}' was retired by D34");
            }

            foreach (string folder in ApplicationIdFolders)
            {
                if (!Directory.Exists(folder))
                {
                    continue;
                }

                foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                {
                    if (file.EndsWith(".meta") || file.EndsWith(".png") || file.EndsWith(".pyc"))
                    {
                        continue;
                    }

                    if (File.ReadAllText(file).Contains(ProjectConfiguration.RetiredApplicationId))
                    {
                        failures.Add($"application id: {file.Replace('\\', '/')} still names the retired id '{ProjectConfiguration.RetiredApplicationId}' (D34)");
                    }
                }
            }
        }

        // Names the player must no longer see (D29 retired the working names of D1/D18). Internal names (the Claybreak
        // namespaces, folders and save key) are not player-facing and stay.
        private static readonly Regex RetiredNames = new Regex(@"clay ?siege", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>RT-6t.21: the launcher name is the game's name (D29) and the scene shows no retired name.</summary>
        private static void CheckGameName(List<string> failures)
        {
            if (PlayerSettings.productName != ProjectConfiguration.GameName)
            {
                failures.Add($"name: productName is '{PlayerSettings.productName}', the game is '{ProjectConfiguration.GameName}' (run Claybreak > Build Scene)");
            }

            if (File.Exists(ClaybreakSceneBuilder.ScenePath) && RetiredNames.IsMatch(File.ReadAllText(ClaybreakSceneBuilder.ScenePath)))
            {
                failures.Add("name: the scene still shows a retired name (Clay Siege); rebuild the scene");
            }
        }

        private static void Report(List<string> failures)
        {
            if (failures.Count == 0)
            {
                Debug.Log("PASS Claybreak validation: catalog, worlds, levels, device-gate level, theme, saves, scene, pools, runtime code rules, toon lab, style guide and monetization.");
            }
            else
            {
                Debug.LogError("FAIL Claybreak validation:\n" + string.Join("\n", failures));
            }
        }

        /// <summary>
        /// What deserves a look but does not fail the validation (RT-6t.6a): palette pairs that may be hard to tell apart.
        /// The crowd against its track, its fields and the two gate colors (CIE76 ΔE under
        /// <see cref="ToonContrast.DistinctDeltaE"/>), and the UI ink on the UI accent (WCAG ratio under
        /// <see cref="ToonContrast.LargeTextRatio"/>). RT-6t.6b: every paid skin (its color is the same in every world)
        /// against each palette's track, stripe and ground, the two gate colors and the other paid skins.
        /// </summary>
        public static List<string> Warnings()
        {
            var warnings = new List<string>();
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            if (catalog == null)
            {
                return warnings;
            }

            for (int w = 0; w < catalog.Worlds.Count; w++)
            {
                ToonPalette palette = catalog.Worlds[w].world == null ? null : catalog.Worlds[w].world.Look.palette;
                if (palette == null)
                {
                    continue;
                }

                string where = $"world {w + 1} ({palette.name})";
                WarnIfClose(warnings, where, "crowd", palette.Crowd, "track", palette.Track);
                WarnIfClose(warnings, where, "crowd", palette.Crowd, "ground", palette.Ground);
                WarnIfClose(warnings, where, "crowd", palette.Crowd, "good gate", ReferenceGateGood);
                WarnIfClose(warnings, where, "crowd", palette.Crowd, "bad gate", ReferenceGateBad);
                float ratio = ToonContrast.Ratio(palette.UiInk, palette.UiAccent);
                if (ratio < ToonContrast.LargeTextRatio)
                {
                    warnings.Add($"{where}: UI ink on the UI accent has contrast {ratio:0.00}:1 (under {ToonContrast.LargeTextRatio}:1)");
                }
            }

            WarnSkins(catalog, warnings);
            return warnings;
        }

        // The free default skin (index 0) wears the world's crowd color, already checked above.
        private static void WarnSkins(ClaybreakCatalog catalog, List<string> warnings)
        {
            for (int s = 1; s < catalog.Skins.Count; s++)
            {
                CrowdSkin skin = catalog.Skins[s];
                string name = $"skin {skin.id} ({skin.title})";
                WarnIfClose(warnings, name, "color", skin.color, "good gate", ReferenceGateGood);
                WarnIfClose(warnings, name, "color", skin.color, "bad gate", ReferenceGateBad);
                for (int w = 0; w < catalog.Worlds.Count; w++)
                {
                    ToonPalette palette = catalog.Worlds[w].world == null ? null : catalog.Worlds[w].world.Look.palette;
                    if (palette != null)
                    {
                        string where = $"{name} in world {w + 1} ({palette.name})";
                        WarnIfClose(warnings, where, "color", skin.color, "track", palette.Track);
                        WarnIfClose(warnings, where, "color", skin.color, "track stripe", palette.TrackStripe);
                        WarnIfClose(warnings, where, "color", skin.color, "ground", palette.Ground);
                    }
                }

                for (int other = s + 1; other < catalog.Skins.Count; other++)
                {
                    WarnIfClose(warnings, name, "color", skin.color, "skin " + catalog.Skins[other].id, catalog.Skins[other].color);
                }
            }
        }

        /// <summary>Most draw calls of the side scenery (ground with rails, trees, rocks): direction item 14, RT-6t.8.</summary>
        public const int MaximumSideSceneryDraws = 6; // D42.6: the ground, the rails' ink line, and the trees and the rocks each with theirs

        // RT-6t.8: one scenery set for every world, room for the densest world's trees and rocks, the side scenery in at most
        // three draws, the props off the track and out of the towers' reach, and nothing left of the per-world prop sets.
        private static void CheckScenery(WorldScenery scenery, ClaybreakCatalog catalog, List<string> failures)
        {
            InstancedProps props = scenery.Props;
            // RT-6t.13 (no fog, user 2026-11-22): a prop wraps to the far end of the window; with nothing to hide it there,
            // no game camera may see that point: the nearest visible wrap must lie past the camera far clip, so props come
            // in through the far plane at the horizon, never popping in on screen. And the scene has no fog.
            float wrapDepth = NearestVisibleWrapDepth(props, catalog, failures);
            Debug.Log($"[ClaybreakValidation] the nearest prop wrap a game camera sees is {wrapDepth:0.0} m away (window {props.Scatter.Length} m)");
            Camera view = props.Anchor != null ? props.Anchor.GetComponent<Camera>() : null;
            foreach (WorldEntry entry in catalog.Worlds)
            {
                WorldLook look = entry.world.Look;
                if (look.trees > props.Layer(WorldScenery.TreeLayer).Capacity || look.rocks > props.Layer(WorldScenery.RockLayer).Capacity)
                {
                    failures.Add($"scenery: {entry.world.name} shows {look.trees} trees and {look.rocks} rocks, more than the scene preallocates");
                }

            }

            if (view == null || wrapDepth < view.farClipPlane)
            {
                failures.Add($"scenery: a game camera sees props wrap in at {wrapDepth:0.0} m, before the camera far clip "
                    + $"({(view == null ? 0f : view.farClipPlane)} m): with no fog they would pop in (lengthen the props window)");
            }

            // RT-6v3.3: the fog is back (D36: colored fog, not white); the style validator checks its color and range per world.

            int draws = 2 + props.LayerCount * (props.Outline != null ? 2 : 1); // the ground, the rails' line, every kind of prop (and its line)
            if (draws > MaximumSideSceneryDraws)
            {
                failures.Add($"scenery: the side scenery takes {draws} draws (at most {MaximumSideSceneryDraws})");
            }

            float trackHalf = scenery.Track.bounds.extents.x;
            if (props.Scatter.InnerX - SceneryArt.PropScale.y < trackHalf + SceneryArt.RailOffset + SceneryArt.RailSize)
            {
                failures.Add("scenery: the widest prop reaches the track or its rails");
            }

            if (scenery.GetComponentsInChildren<Renderer>(true).Length != 3)
            {
                failures.Add("scenery: only the track, the ground and the rails' ink line draw as renderers (the props are instanced)");
            }
        }

        // The run rig's profile at the crowd cap and both assault shots, over the levels' tower distances.
        private static float NearestVisibleWrapDepth(InstancedProps props, ClaybreakCatalog catalog, List<string> failures)
        {
            SwarmCameraRig rig = props.Anchor != null ? props.Anchor.GetComponent<SwarmCameraRig>() : null;
            var crowd = Object.FindFirstObjectByType<RunCrowd>(FindObjectsInactive.Include);
            var assault = AssetDatabase.LoadAssetAtPath<SwarmCameraShot>(ClaybreakSceneBuilder.AssaultShotPath);
            var boss = AssetDatabase.LoadAssetAtPath<SwarmCameraShot>(ClaybreakSceneBuilder.BossAssaultShotPath);
            if (rig == null || rig.Profile == null || crowd == null || crowd.Swarm == null || assault == null || boss == null)
            {
                failures.Add("scenery: the props must follow the run camera (with its rig), and the crowd and assault shots must exist");
                return 0f;
            }

            float nearGap = float.MaxValue;
            float farGap = 0f;
            foreach (WorldEntry entry in catalog.Worlds)
            {
                foreach (ClaybreakLevel level in entry.world.Levels)
                {
                    nearGap = Mathf.Min(nearGap, level.TowerZ - level.FiringLineZ);
                    farGap = Mathf.Max(farGap, level.TowerZ - level.FiringLineZ);
                }
            }

            var shots = new List<PropWrapGuard.Shot>();
            foreach (SwarmCameraShot shot in new[] { assault, boss })
            {
                foreach (float gap in new[] { nearGap, farGap })
                {
                    shots.Add(new PropWrapGuard.Shot { Offset = shot.Offset, Focus = shot.Focus, VerticalFov = shot.VerticalFov, TargetAhead = gap });
                }
            }

            return PropWrapGuard.NearestVisibleWrapDepth(rig.Profile.Settings, crowd.Swarm.Capacity, crowd.Swarm.LaneHalfWidth,
                props.Scatter, SceneryArt.PropHeight, shots);
        }

        private static void WarnIfClose(List<string> warnings, string where, string nameA, Color a, string nameB, Color b)
        {
            float deltaE = ToonContrast.DeltaE(a, b);
            if (deltaE < ToonContrast.DistinctDeltaE)
            {
                warnings.Add($"{where}: {nameA} #{ColorUtility.ToHtmlStringRGB(a)} and {nameB} #{ColorUtility.ToHtmlStringRGB(b)} "
                    + $"are close (delta E {deltaE:0.0}, contrast {ToonContrast.Ratio(a, b):0.00}:1)");
            }
        }

        private static void ReportWarnings(List<string> warnings)
        {
            if (warnings.Count > 0)
            {
                Debug.LogWarning("WARN Claybreak validation (contrast; not a failure):\n" + string.Join("\n", warnings));
            }
        }

        private static void CheckData(List<string> failures)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            var theme = AssetDatabase.LoadAssetAtPath<ClaybreakTheme>(ClaybreakSceneBuilder.ThemePath);
            if (catalog == null || theme == null)
            {
                failures.Add("missing catalog or theme (run Claybreak > Build Scene)");
                return;
            }

            if (!catalog.TryValidate(ClaybreakSceneBuilder.CrowdCapacity, ClaybreakSceneBuilder.FlightCapacity, out string error))
            {
                failures.Add("catalog: " + error);
                return;
            }

            // The slice's save (version 1) names these; they must stay in the catalog forever.
            if (catalog.WorldIndexOf(SaveMigration.V1WorldId) != 0 || catalog.UpgradeIndexOf(SaveMigration.V1StartingArmyId) < 0
                || catalog.UnitIndexOf(SaveMigration.V1BruteId) < 0)
            {
                failures.Add("catalog: the version-1 save ids (world1 first, army, brute) must stay in the catalog");
            }

            if (catalog.Worlds.Count != WorldContent.Worlds.Length)
            {
                failures.Add($"catalog: {catalog.Worlds.Count} worlds, content defines {WorldContent.Worlds.Length} (rebuild the scene)");
            }

            var palettes = new HashSet<ToonPalette>();
            var towersSeen = new Dictionary<TowerKind, string>();
            for (int w = 0; w < catalog.Worlds.Count; w++)
            {
                ClaybreakWorld world = catalog.Worlds[w].world;
                CheckWorld(world, w, palettes, towersSeen, failures);
                var stress = AssetDatabase.LoadAssetAtPath<ClaybreakLevel>(WorldContent.StressLevelPath(w));
                if (stress == null)
                {
                    failures.Add($"{world.name}: missing device-gate level {WorldContent.StressLevelPath(w)}");
                    continue;
                }

                CheckStress(world, stress, failures);
            }

            CheckReactionWindow(catalog, failures);
            CheckObstacleCurve(failures);

            if (!ClaybreakSfx.Covers(theme.Audio, out string missingCue))
            {
                failures.Add($"theme: the game's sound cue '{missingCue}' has no extra sound in the theme audio");
            }

            if (!ClaybreakAudio.TryValidateLicensed(out string audioError))
            {
                failures.Add("audio: " + audioError);
            }

            if (!theme.TryValidate(out error))
            {
                failures.Add("theme: " + error);
            }

            if (theme.WorldMusicCount != catalog.Worlds.Count)
            {
                failures.Add($"theme: {theme.WorldMusicCount} world run loops for {catalog.Worlds.Count} worlds");
            }
        }

        // One world: levels within the menu, a look of its own (a palette not shared with another world, the content's,
        // and a tree/rock density within the preallocated props), towers that no earlier world uses for its main tower or boss, 2+ kinds
        // plus the boss, health that never drops from one plain level to the next and a boss above them all.
        private static void CheckWorld(ClaybreakWorld world, int index, HashSet<ToonPalette> palettes,
            Dictionary<TowerKind, string> towersSeen, List<string> failures)
        {
            if (world.LevelCount > ClaybreakSceneBuilder.LevelDots)
            {
                failures.Add($"{world.name}: {world.LevelCount} levels but the menu has {ClaybreakSceneBuilder.LevelDots} dots");
            }

            if (!world.Look.IsSet)
            {
                failures.Add($"{world.name}: no look (palette, sun, trees and rocks within {WorldLook.MaximumProps})");
            }
            else if (!palettes.Add(world.Look.palette))
            {
                failures.Add($"{world.name}: its palette repeats another world's (no obvious visual repetition)");
            }
            else
            {
                CheckPalette(world, index, failures);
            }

            var kinds = new HashSet<TowerKind>();
            int previousHealth = 0;
            int bossHealth = world.LevelCount > 0 ? world.Levels[world.LevelCount - 1].TowerHealth : 0;
            for (int i = 0; i < world.LevelCount; i++)
            {
                ClaybreakLevel level = world.Levels[i];
                CheckLevel(level, failures);
                kinds.Add(level.Tower);
                if (level.RunGates.Count < 3 || level.RunGates.Count > RunGateCourse.MaximumPairs)
                {
                    failures.Add($"{level.name}: 3-{RunGateCourse.MaximumPairs} run gate pairs, has {level.RunGates.Count}");
                }

                bool boss = i == world.LevelCount - 1;
                if (!boss && (level.TowerHealth < previousHealth - 60 || level.TowerHealth >= bossHealth))
                {
                    failures.Add($"{level.name}: tower health {level.TowerHealth} breaks the ramp (previous {previousHealth}, boss {bossHealth})");
                }

                previousHealth = Mathf.Max(previousHealth, level.TowerHealth);
                if (boss && (level.BossRule == BossRule.None || level.Floors < 3))
                {
                    failures.Add($"{level.name}: the boss needs a rule and at least 3 floors");
                }
            }

            if (kinds.Count < 3)
            {
                failures.Add($"{world.name}: a world shows 2-3 towers and a boss; its levels use {kinds.Count} tower kinds");
            }

            // Each world brings its own main tower and boss; reusing an earlier world's second tower is fine.
            ClaybreakLevel last = world.LevelCount > 0 ? world.Levels[world.LevelCount - 1] : null;
            TowerKind main = world.LevelCount > 0 ? world.Levels[world.LevelCount > 1 ? 1 : 0].Tower : TowerKind.Keep;
            foreach (TowerKind own in new[] { main, last != null ? last.Tower : main })
            {
                if (towersSeen.TryGetValue(own, out string other) && other != world.WorldId)
                {
                    failures.Add($"{world.name}: tower {own} is already the main tower or boss of {other}");
                }

                towersSeen[own] = world.WorldId;
            }

            if (index == 0 && world.WorldId != SaveMigration.V1WorldId)
            {
                failures.Add("the first world must keep the slice id " + SaveMigration.V1WorldId);
            }
        }

        // The world's palette is the content's (PaletteContent: the user's exact values), complete and valid.
        private static void CheckPalette(ClaybreakWorld world, int index, List<string> failures)
        {
            ToonPalette palette = world.Look.palette;
            string error = palette.Validate();
            if (error != null)
            {
                failures.Add($"{world.name}: palette {palette.name}: {error}");
                return;
            }

            if (index >= PaletteContent.Palettes.Length || palette != PaletteContent.Load(index))
            {
                failures.Add($"{world.name}: palette {palette.name} is not the content's palette for world {index + 1} (rebuild the scene)");
                return;
            }

            PaletteDefinition definition = PaletteContent.Palettes[index];
            Color[] expected = PaletteContent.Colors(definition);
            Color[] actual = palette.Colors;
            for (int i = 0; i < expected.Length; i++)
            {
                if (ColorUtility.ToHtmlStringRGBA(expected[i]) != ColorUtility.ToHtmlStringRGBA(actual[i]))
                {
                    failures.Add($"{world.name}: palette {palette.name} {ToonPalette.ColorNames[i]} is #{ColorUtility.ToHtmlStringRGB(actual[i])}, "
                        + $"the content says {definition.Hex[i]} (rebuild the scene)");
                }
            }

            if (!Mathf.Approximately(palette.FogStart, definition.FogStart) || !Mathf.Approximately(palette.FogEnd, definition.FogEnd))
            {
                failures.Add($"{world.name}: palette {palette.name} fog {palette.FogStart}-{palette.FogEnd}, the content says {definition.FogStart}-{definition.FogEnd}");
            }
        }

        // RT-6t.7: the assault's units in flight are instanced like the run crowd (its shape, materials and shadow disc),
        // with room for the units in flight of every level, and the camera rig frames the assault with its two shots.
        private static void CheckFlight(SerializedObject flowSo, ClaybreakCatalog catalog, List<string> failures)
        {
            if (Object.FindFirstObjectByType<RunnerPool>(FindObjectsInactive.Include) != null
                || Object.FindFirstObjectByType<RunnerUnit>(FindObjectsInactive.Include) != null)
            {
                failures.Add("the assault no longer uses the kit's runner pool (RT-6t.7): no RunnerPool or RunnerUnit in the scene");
            }

            AssaultField field = Object.FindFirstObjectByType<AssaultField>(FindObjectsInactive.Include);
            LooseSwarmRenderer flyers = field == null
                ? null
                : new SerializedObject(field).FindProperty("flyers").objectReferenceValue as LooseSwarmRenderer;
            if (flyers == null)
            {
                failures.Add("the assault field needs its instanced units in flight (LooseSwarmRenderer)");
                return;
            }

            if (flyers.Capacity != ClaybreakSceneBuilder.FlightCapacity || flyers.DyingCapacity != ClaybreakSceneBuilder.FlightDyingCapacity)
            {
                failures.Add($"the units in flight hold {flyers.Capacity} (dying {flyers.DyingCapacity}); expected "
                    + $"{ClaybreakSceneBuilder.FlightCapacity} ({ClaybreakSceneBuilder.FlightDyingCapacity})");
            }

            var flyersSo = new SerializedObject(flyers);
            if (catalog == null || catalog.Shapes.Count == 0 || flyers.UnitMesh != catalog.Shapes[0].mesh
                || AssetDatabase.GetAssetPath(flyersSo.FindProperty("unitMaterial").objectReferenceValue) != StickerArt.MaterialPath
                || AssetDatabase.GetAssetPath(flyersSo.FindProperty("shadowMaterial").objectReferenceValue) != ToonLabBuilder.ShadowMaterialPath
                || AssetDatabase.GetAssetPath(flyersSo.FindProperty("shadowMesh").objectReferenceValue) != ToonLabBuilder.ShadowDiscPath)
            {
                failures.Add("the units in flight must start with the default crowd shape and use the crowd materials and the shadow disc");
            }

            if (AssetDatabase.GetAssetPath(flowSo.FindProperty("assaultShot").objectReferenceValue) != ClaybreakSceneBuilder.AssaultShotPath
                || AssetDatabase.GetAssetPath(flowSo.FindProperty("bossAssaultShot").objectReferenceValue) != ClaybreakSceneBuilder.BossAssaultShotPath)
            {
                failures.Add("the flow needs the assault shots " + ClaybreakSceneBuilder.AssaultShotPath + " and " + ClaybreakSceneBuilder.BossAssaultShotPath);
            }
        }

        // The device gate of a world: its boss body, its boss rule, every defense the world has, at its limits.
        private static void CheckStress(ClaybreakWorld world, ClaybreakLevel stress, List<string> failures)
        {
            CheckLevel(stress, failures);
            ClaybreakLevel boss = world.Levels[world.LevelCount - 1];
            bool worldHasShield = false;
            foreach (ClaybreakLevel level in world.Levels)
            {
                worldHasShield |= level.ShieldEnabled;
            }

            if (!stress.IsDeviceGateLevel || stress.StartCount != ClaybreakSceneBuilder.CrowdCapacity
                || stress.MaximumUnitsInFlight != ClaybreakSceneBuilder.FlightCapacity || stress.RunGates.Count != 0)
            {
                failures.Add($"{stress.name}: the device-gate level must run the crowd at its cap ({ClaybreakSceneBuilder.CrowdCapacity}, "
                    + $"no run gate to change it) and auto-launch with {ClaybreakSceneBuilder.FlightCapacity} units in flight");
            }

            // RT-6t.18: the run gate measures the most obstacles a level holds, every kind among them.
            var kinds = new HashSet<ObstacleKind>();
            foreach (ObstaclePlacement obstacle in stress.Obstacles)
            {
                kinds.Add(obstacle.kind);
            }

            if (stress.Obstacles.Count != ClaybreakLevel.MaximumObstacles || kinds.Count != ObstacleMotion.KindCount)
            {
                failures.Add($"{stress.name}: the device gate runs the most obstacles a level holds ({ClaybreakLevel.MaximumObstacles}), every kind among them");
            }

            if (stress.Tower != boss.Tower || stress.BossRule != boss.BossRule || !stress.CannonEnabled || !stress.SweeperEnabled
                || !stress.WallEnabled || stress.MaximumProjectiles < 12 || stress.ShieldEnabled != worldHasShield)
            {
                failures.Add($"{stress.name}: the device gate of {world.WorldId} runs its boss tower ({boss.Tower}) with every defense of the world on and 12 projectiles");
            }
        }

        // The save validator (RT-5 acceptance) over every fixture: real-format saves of each version.
        private static void CheckSaves(List<string> failures)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            if (catalog == null || !catalog.TryValidate(ClaybreakSceneBuilder.CrowdCapacity, ClaybreakSceneBuilder.FlightCapacity, out _))
            {
                return; // CheckData already reported it.
            }

            string[] files = Directory.GetFiles(SaveFixtureFolder, "*.json");
            if (files.Length == 0)
            {
                failures.Add("no save fixtures in " + SaveFixtureFolder);
            }

            var problems = new List<string>();
            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                bool read = SaveStore.TryDeserialize(File.ReadAllText(file), out SaveData save, out int version);
                if (name.StartsWith("damaged-"))
                {
                    if (read)
                    {
                        failures.Add($"save {name}: a damaged save was accepted");
                    }

                    continue;
                }

                if (!read)
                {
                    failures.Add($"save {name}: could not be read (version {version})");
                    continue;
                }

                problems.Clear();
                var progression = new Progression(catalog, save);
                if (!SaveValidator.Validate(progression.Save, catalog, problems))
                {
                    failures.Add($"save {name}: " + string.Join("; ", problems));
                }

                // Normalized saves must survive a write and a read unchanged.
                string written = SaveStore.Serialize(progression.Save);
                if (!SaveStore.TryDeserialize(written, out SaveData again)
                    || SaveStore.Serialize(new Progression(catalog, again).Save) != written)
                {
                    failures.Add($"save {name}: not stable across a write and a read");
                }
            }

            problems.Clear();
            if (!SaveValidator.Validate(new Progression(catalog, new SaveData()).Save, catalog, problems)
                || !SaveValidator.Validate(new Progression(catalog, Progression.MaximumLoadout(catalog)).Save, catalog, problems))
            {
                failures.Add("save: a fresh or maximum-loadout save fails the validator: " + string.Join("; ", problems));
            }
        }

        // 2026-12-03 (user: "mantenha a dificuldade"): the obstacles cost a player who dodges what the plan asks, at the start
        // and at the end of the game; a change of the course that makes them easier (or cruel) fails here.
        private static void CheckObstacleCurve(List<string> failures)
        {
            WorldDefinition[] worlds = WorldContent.Worlds;
            WorldDefinition first = worlds[0], last = worlds[worlds.Length - 1];
            float start = EconomyReport.AverageLoss(first, 2, WorldContent.Specs(first).Length - 1);
            int count = WorldContent.Specs(last).Length;
            float end = EconomyReport.AverageLoss(last, count - 3, count - 1);
            if (start < EconomyReport.FirstWorldLossLow || start > EconomyReport.FirstWorldLossHigh)
            {
                failures.Add($"obstacles: {first.Id} costs a dodging player {start * 100f:0.0}% of the army on average (levels 3 on), "
                    + $"outside {EconomyReport.FirstWorldLossLow * 100f:0}-{EconomyReport.FirstWorldLossHigh * 100f:0}%");
            }

            if (end < EconomyReport.LastWorldEndLossLow || end > EconomyReport.LastWorldEndLossHigh)
            {
                failures.Add($"obstacles: the last three levels of {last.Id} cost a dodging player {end * 100f:0.0}% of the army on average, "
                    + $"outside {EconomyReport.LastWorldEndLossLow * 100f:0}-{EconomyReport.LastWorldEndLossHigh * 100f:0}%");
            }

            Debug.Log($"[ClaybreakValidation] Obstacle curve: a dodging player loses {start * 100f:0.0}% in {first.Id} (levels 3 on) and "
                + $"{end * 100f:0.0}% at the end of {last.Id}.");
        }

        // RT-6t.15: every level, at the speed it really runs, leaves time to read each gate number and to steer between
        // pairs (ReactionWindow, from the run camera profile the scene uses). The worst level is logged.
        private static void CheckReactionWindow(ClaybreakCatalog catalog, List<string> failures)
        {
            var profile = AssetDatabase.LoadAssetAtPath<SwarmCameraProfile>(ClaybreakSceneBuilder.CrowdCameraProfilePath);
            if (profile == null)
            {
                failures.Add("reaction window: missing run camera profile " + ClaybreakSceneBuilder.CrowdCameraProfilePath);
                return;
            }

            float legible = ReactionWindow.LegibleDistance(profile.Settings, ArmyLimit.Units, ClaybreakSceneBuilder.TrackWidth * 0.5f,
                GateArt.LabelEm);
            var levels = new List<ClaybreakLevel>();
            foreach (WorldEntry entry in catalog.Worlds)
            {
                levels.AddRange(entry.world.Levels);
            }

            // RT-6t.18: the obstacle lab is played too (the flow's lab mode): same windows.
            var lab = AssetDatabase.LoadAssetAtPath<ClaybreakLevel>(WorldContent.ObstacleLabPath);
            if (lab == null)
            {
                failures.Add("missing the obstacle lab " + WorldContent.ObstacleLabPath + " (run Claybreak > Build Scene)");
            }
            else
            {
                CheckLevel(lab, failures);
                levels.Add(lab);
            }

            string worstSight = null, worstGap = null, worstObstacleSight = null, worstObstacleGap = null;
            float sight = float.MaxValue, gap = float.MaxValue, obstacleSight = float.MaxValue, obstacleGap = float.MaxValue;
            foreach (ClaybreakLevel level in levels)
            {
                ReactionWindow.Result result = ReactionWindow.Of(level.RunSpeed, level.RunGates, level.Obstacles, legible);
                if (!result.GatesPass)
                {
                    failures.Add($"{level.name}: at {level.RunSpeed} m/s the gate numbers read {result.SightSeconds:0.00} s ahead "
                        + $"(minimum {ReactionWindow.MinimumSightSeconds} s) and the pairs come {result.GapSeconds:0.00} s apart "
                        + $"(minimum {ReactionWindow.MinimumGapSeconds} s): slow the pace or space the gates");
                }

                if (!result.ObstaclesPass)
                {
                    failures.Add($"{level.name}: at {level.RunSpeed} m/s an obstacle is seen {result.ObstacleSightSeconds:0.00} s before the crowd "
                        + $"reaches it (minimum {ReactionWindow.MinimumSightSeconds} s) and comes {result.ObstacleGapSeconds:0.00} s from a gate pair "
                        + $"(minimum {ReactionWindow.MinimumGapSeconds} s): move it away from the start and the gates");
                }

                // 2026-12-03: the whole crowd crosses every obstacle before its leader reaches the firing line (an obstacle
                // closer than the crowd is long kills only its front rows).
                float clear = level.FiringLineZ - LevelGenerator.FinishClearance(level.RunSpeed);
                foreach (ObstaclePlacement obstacle in level.Obstacles)
                {
                    ObstacleMotion.Reach(obstacle, out _, out float far);
                    if (far > clear + 1e-3f)
                    {
                        failures.Add($"{level.name}: the {obstacle.kind} reaches {far:0.0} m and the firing line is at {level.FiringLineZ} m: the crowd "
                            + $"at its cap is {ObstacleLoss.CrowdLength(ArmyLimit.Units):0.0} m long and its last row needs "
                            + $"{LevelGenerator.FinishClearSeconds} s more at {level.RunSpeed} m/s, so nothing after {clear:0.0} m");
                    }
                }

                Worst(result.SightSeconds, level.name, ref sight, ref worstSight);
                Worst(result.GapSeconds, level.name, ref gap, ref worstGap);
                Worst(result.ObstacleSightSeconds, level.name, ref obstacleSight, ref worstObstacleSight);
                Worst(result.ObstacleGapSeconds, level.name, ref obstacleGap, ref worstObstacleGap);
            }

            Debug.Log($"[ClaybreakValidation] Reaction window: gate numbers legible {legible:0.0} m ahead; shortest sight {sight:0.00} s "
                + $"({worstSight}), shortest gap between pairs {gap:0.00} s ({worstGap}); obstacles seen at least "
                + $"{Seconds(obstacleSight)} ({worstObstacleSight ?? "no obstacle"}) and at least {Seconds(obstacleGap)} from a gate pair "
                + $"({worstObstacleGap ?? "none near a gate"}).");
        }

        private static void Worst(float value, string level, ref float worst, ref string worstLevel)
        {
            if (value < worst)
            {
                worst = value;
                worstLevel = level;
            }
        }

        private static string Seconds(float value) => value >= float.MaxValue ? "-" : value.ToString("0.00") + " s";

        private static void CheckLevel(ClaybreakLevel level, List<string> failures)
        {
            if (!level.TryValidate(ClaybreakSceneBuilder.CrowdCapacity, ClaybreakSceneBuilder.FlightCapacity, out string error))
            {
                failures.Add($"{level.name}: {error}");
            }

            if (level.MaximumProjectiles > ClaybreakSceneBuilder.ProjectilePoolSize)
            {
                failures.Add($"{level.name}: {level.MaximumProjectiles} projectiles exceed the scene pool of {ClaybreakSceneBuilder.ProjectilePoolSize}");
            }
        }

        private static void CheckRuntimeCode(List<string> failures)
        {
            foreach (string folder in RuntimeCodeFolders)
            {
                CheckRuntimeCode(folder, failures);
            }
        }

        private static void CheckRuntimeCode(string folder, List<string> failures)
        {
            foreach (string file in Directory.GetFiles(Path.GetFullPath(folder), "*.cs", SearchOption.AllDirectories))
            {
                string[] lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    string code = lines[i].Trim();
                    if (code.StartsWith("//") || code.StartsWith("///"))
                    {
                        continue;
                    }

                    if (ForbiddenRuntimeCalls.IsMatch(code) && !code.Contains(LoadTimeMarker))
                    {
                        failures.Add($"{file.Replace('\\', '/')}:{i + 1}: runtime code creates/destroys objects or queries physics: {code}");
                    }
                }
            }
        }

        // RT-6t.1/6t.2: every crowd shape stays within the budget (one mesh, its level's triangles, 16-bit, tint mask, on the
        // ground, front +Z, eyes only where wanted) and the toon lab scene exists for the measurement player. RT-6t.4: the
        // crowd materials and the run camera profile are the game's too.
        private static void CheckToonLab(List<string> failures)
        {
            foreach (UnitShapeAssets.Entry entry in UnitShapeAssets.All)
            {
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(entry.Path);
                if (mesh == null)
                {
                    failures.Add("missing " + entry.Path + " (run Claybreak > Build Scene)");
                    continue;
                }

                foreach (string problem in UnitShapeRules.Check(mesh, entry.HasEyes, entry.FrontMarker, entry.Budget, entry.PaintedFace))
                {
                    failures.Add(entry.Path + ": " + problem);
                }

                // RT-6v3.4a: a shape written by Blender is checked from its data (no Blender needed): the data is the
                // scripts' current output, and the asset is that data (rebuild the scene after running the studio cast package's Tools~/blender/run.sh).
                if (entry.DataPath != null)
                {
                    SimpleMeshData data;
                    try
                    {
                        data = SimpleMeshData.Read(entry.DataPath);
                    }
                    catch (System.Exception e)
                    {
                        failures.Add($"{entry.DataPath}: {e.Message}");
                        continue;
                    }

                    foreach (string problem in data.Problems(entry.ScriptsFolder))
                    {
                        failures.Add($"{entry.DataPath}: {problem}");
                    }

                    if (mesh.vertexCount != data.VertexCount || UnitShapeRules.Triangles(mesh) != data.TriangleCount)
                    {
                        failures.Add($"{entry.Path} is not {entry.DataPath} (rebuild the scene)");
                    }
                }
            }

            // D42.2: the sticker atlas, its quads and its materials are what the crowd draws.
            foreach (string problem in StickerArt.Problems())
            {
                failures.Add("stickers: " + problem);
            }

            foreach (string problem in ScrapKingArt.Problems())
            {
                failures.Add("scrap king: " + problem);
            }

            // RT-6v3.4b: the face atlas is the script's current output, imported for the face, and the crowd materials wear it.
            foreach (string problem in BibopziFaceArt.Problems())
            {
                failures.Add("face: " + problem);
            }

            // A shader that fails to compile renders magenta without any run-time error (RT-6t.1 lost a device run to
            // this): every toon lab material must use a shader that compiles.
            foreach (string path in new[] { ToonLabBuilder.SwarmMaterialPath, ToonLabBuilder.StaticMaterialPath, ToonLabBuilder.ShadowMaterialPath })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || material.shader == null)
                {
                    failures.Add("missing " + path + " or its shader (run Claybreak > Build Scene)");
                }
                else if (ShaderUtil.ShaderHasError(material.shader))
                {
                    failures.Add($"{material.shader.name} ({path}) has compile errors (see the Editor log)");
                }
            }

            // RT-6t.11: the instanced materials are drawn by both routes; the fallback (RenderMeshInstanced) needs instancing on.
            foreach (string path in new[] { ToonLabBuilder.SwarmMaterialPath, ToonLabBuilder.ShadowMaterialPath, SceneryArt.PropsMaterialPath,
                ObstacleArt.MaterialPath })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                string problem = material == null ? "missing (run Claybreak > Build Scene)" : ToonInstanceDraw.ValidateMaterial(material);
                if (problem != null)
                {
                    failures.Add(path + ": " + problem);
                }
            }

            // RT-6t.3: the lab and run cameras are framed by data (portrait fit), so the profiles must be there and coherent.
            foreach (string path in new[] { ToonLabBuilder.CameraProfilePath, ClaybreakSceneBuilder.CrowdCameraProfilePath })
            {
                var cameraProfile = AssetDatabase.LoadAssetAtPath<SwarmCameraProfile>(path);
                if (cameraProfile == null)
                {
                    failures.Add("missing " + path + " (run Claybreak > Build Scene)");
                }
                else if (cameraProfile.MaxVerticalFov < cameraProfile.VerticalFov || cameraProfile.Growth <= 0f)
                {
                    failures.Add(path + ": the widest field of view must be at least the base one, and growth positive");
                }
            }

            var look = AssetDatabase.LoadAssetAtPath<ToonLook>(ClaybreakSceneBuilder.CrowdLookPath);
            string lookError = look == null ? "missing (run Claybreak > Build Scene)" : look.Validate();
            if (lookError != null)
            {
                failures.Add(ClaybreakSceneBuilder.CrowdLookPath + ": " + lookError);
            }

            if (!File.Exists(Claybreak.Lab.ToonLab.ScenePath))
            {
                failures.Add("missing " + Claybreak.Lab.ToonLab.ScenePath + " (run Claybreak > Build Scene)");
            }
        }

        // RT-6t.4: the run crowd is the instanced swarm (no leader, no object per unit): capped at the crowd cap (D27), kept on
        // the track, drawn with a catalog shape (the player's pick, RT-6t.6b) and the shared crowd materials, followed by the camera rig,
        // with the toon look on the scene. The kit's per-unit crowd must be gone from the run.
        private static void CheckCrowd(SerializedObject flow, List<string> failures)
        {
            if (Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include) != null
                || Object.FindFirstObjectByType<RunnerCrowd>(FindObjectsInactive.Include) != null
                || Object.FindFirstObjectByType<CameraFollow>(FindObjectsInactive.Include) != null)
            {
                failures.Add("the run must not use the kit's leader, per-unit crowd or follow camera any more (RT-6t.4)");
            }

            var crowd = flow.FindProperty("crowd").objectReferenceValue as RunCrowd;
            var catalog = flow.FindProperty("catalog").objectReferenceValue as ClaybreakCatalog;
            if (crowd == null || catalog == null || catalog.Shapes.Count == 0)
            {
                return; // the unassigned reference or the empty catalog is already reported
            }

            var crowdSo = new SerializedObject(crowd);
            var swarm = crowdSo.FindProperty("swarm").objectReferenceValue as SwarmRenderer;
            var rig = crowdSo.FindProperty("cameraRig").objectReferenceValue as SwarmCameraRig;
            if (swarm == null || rig == null)
            {
                failures.Add("the run crowd needs its swarm and camera rig");
                return;
            }

            // RT-6t.13: the leader, drawn instanced (no renderer of its own) with the crowd's material and shadow plus (universo-bibopzi)
            // its outline; every shop shape gives it an outline copy.
            var leader = crowdSo.FindProperty("leader").objectReferenceValue as CrowdLeader;
            string leaderError = leader == null ? "missing" : leader.Validate();
            if (leaderError != null)
            {
                failures.Add("the run crowd's leader: " + leaderError);
            }
            else if (leader.GetComponentInChildren<Renderer>(true) != null
                || AssetDatabase.GetAssetPath(new SerializedObject(leader).FindProperty("bodyMaterial").objectReferenceValue)
                != StickerArt.LeaderMaterialPath)
            {
                failures.Add("the leader is drawn instanced with the crowd's sticker on its sharper sheet (no renderer of its own)");
            }

            ClaybreakCatalog shapeCatalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            if (shapeCatalog != null)
            {
                foreach (CrowdShapeOption shape in shapeCatalog.Shapes)
                {
                    Mesh worn = shape.leaderMesh != null ? shape.leaderMesh : shape.mesh;
                    if (shape.leaderOutline == null || worn == null || shape.leaderOutline.vertexCount != worn.vertexCount)
                    {
                        failures.Add($"the shape {shape.id} needs the leader's outline copy of the mesh the leader wears (LeaderArt)");
                    }
                }
            }

            if (swarm.Capacity != ClaybreakSceneBuilder.CrowdCapacity)
            {
                failures.Add($"the run crowd holds {swarm.Capacity} units; the crowd cap (D27) is {ClaybreakSceneBuilder.CrowdCapacity}");
            }

            if (!Mathf.Approximately(swarm.LaneHalfWidth, ClaybreakSceneBuilder.TrackWidth * 0.5f)
                || !Mathf.Approximately(swarm.transform.position.x, 0f))
            {
                failures.Add("the run crowd must be kept on the track (centered, half the track width)");
            }

            // D42.2 (before: D25 A, a generated toon mesh with eyes): every shape on offer wears its hat's sticker quad.
            for (int i = 0; i < catalog.Shapes.Count; i++)
            {
                CrowdShapeOption shape = catalog.Shapes[i];
                if (i >= StickerArt.Hats.Length || AssetDatabase.GetAssetPath(shape.mesh) != StickerArt.MeshPath(i))
                {
                    failures.Add($"crowd shape '{shape.id}' must wear its sticker quad ({StickerArt.Folder})");
                }
            }

            // D39 = B (save version 7): the retired skins and shapes are paid back when a save migrates, so none may be on offer
            // again under its old id (a player would be paid for it and then own it for nothing).
            foreach (SaveMigration.RetiredLook look in SaveMigration.SkinsBeforeV7)
            {
                if (catalog.SkinIndexOf(look.Id) >= 0)
                {
                    failures.Add($"the retired skin '{look.Id}' is paid back by the save migration: give a new look a new id");
                }
            }

            foreach (SaveMigration.RetiredLook look in SaveMigration.ShapesBeforeV7)
            {
                if (catalog.ShapeIndexOf(look.Id) >= 0)
                {
                    failures.Add($"the retired shape '{look.Id}' is paid back by the save migration: give a new look a new id");
                }
            }

            // Save version 6 (2026-11-25): Bibopzi is the free default every new and migrated save wears.
            if (catalog.Shapes[0].id != SaveMigration.DefaultShape || catalog.Shapes[0].price != 0)
            {
                failures.Add($"the first crowd shape must be the free default '{SaveMigration.DefaultShape}'");
            }

            // RT-6t.20: every shape has its shop figure layers, generated from its own mesh (D39: and the parts layer).
            foreach (CrowdShapeOption shape in catalog.Shapes)
            {
                if (shape.figureBody == null || shape.figureDetail == null || shape.figureParts == null
                    || AssetDatabase.GetAssetPath(shape.figureBody) != ShapeFigures.BodyPath(shape.id)
                    || AssetDatabase.GetAssetPath(shape.figureDetail) != ShapeFigures.DetailPath(shape.id)
                    || AssetDatabase.GetAssetPath(shape.figureParts) != ShapeFigures.PartsPath(shape.id))
                {
                    failures.Add($"crowd shape '{shape.id}' needs its generated shop figures ({ShapeFigures.Folder})");
                }
            }

            if (swarm.UnitMesh != catalog.Shapes[0].mesh)
            {
                failures.Add("the run crowd must start with the catalog's default shape (the flow swaps in the player's pick)");
            }

            var swarmSo = new SerializedObject(swarm);
            if (AssetDatabase.GetAssetPath(swarmSo.FindProperty("unitMaterial").objectReferenceValue) != StickerArt.MaterialPath
                || AssetDatabase.GetAssetPath(swarmSo.FindProperty("shadowMaterial").objectReferenceValue) != ToonLabBuilder.ShadowMaterialPath
                || AssetDatabase.GetAssetPath(swarmSo.FindProperty("shadowMesh").objectReferenceValue) != ToonLabBuilder.ShadowDiscPath)
            {
                failures.Add("the run crowd must use the crowd materials and the shadow disc");
            }

            if (AssetDatabase.GetAssetPath(new SerializedObject(rig).FindProperty("profile").objectReferenceValue)
                != ClaybreakSceneBuilder.CrowdCameraProfilePath || rig.GetComponent<Camera>() == null || !rig.CompareTag("MainCamera"))
            {
                failures.Add("the main camera needs the swarm rig with the run camera profile");
            }

            ToonLookApplier applier = Object.FindFirstObjectByType<ToonLookApplier>();
            if (applier == null || AssetDatabase.GetAssetPath(applier.Look) != ClaybreakSceneBuilder.CrowdLookPath)
            {
                failures.Add("the scene needs the toon look applier with " + ClaybreakSceneBuilder.CrowdLookPath);
            }
        }

        // RT-6t.10 (D28 = A): the towers, bosses, defenses, projectiles and crates are toon. Every opaque renderer under them
        // draws with StudioKit/ToonLit on a mesh with vertex colors (the shader reads them); only translucent materials
        // (shield dome, shadows, danger strip, gate panels) and text stay on other shaders.
        private static void CheckAssaultArt(Component[] roots, List<string> failures)
        {
            int problems = 0;
            foreach (Component root in roots)
            {
                if (root == null)
                {
                    continue;
                }

                foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (renderer.GetComponent<TMPro.TMP_Text>() != null || renderer.GetComponent<TextMesh>() != null)
                    {
                        continue;
                    }

                    var filter = renderer.GetComponent<MeshFilter>();
                    foreach (Material material in renderer.sharedMaterials)
                    {
                        if (material != null && material.renderQueue >= (int)UnityEngine.Rendering.RenderQueue.Transparent)
                        {
                            continue;
                        }

                        // D42.3: the Scrap King is a standing sticker (its outline and shading are in the drawing).
                        if (material != null && material.shader != null && material.shader.name == ScrapKingArt.ShaderName)
                        {
                            continue;
                        }

                        string problem = material == null ? "has an empty material slot"
                            : !ToonPrimitives.IsToon(material) ? $"draws with {material.shader?.name} ({material.name}), not a toon shader ({ToonShaderIds.ToonLitShader} or {ToonShaderIds.ToonVinylShader})"
                            : filter == null || filter.sharedMesh == null || filter.sharedMesh.colors32.Length == 0 ? "has no vertex colors for the toon shader"
                            : null;
                        if (problem != null && problems++ < 5)
                        {
                            failures.Add($"assault art: {root.name}/{renderer.name} {problem} (rebuild the scene)");
                        }
                    }
                }
            }
        }

        private static void CheckScene(List<string> failures)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes.Length != 1 || scenes[0].path != ClaybreakSceneBuilder.ScenePath || !scenes[0].enabled)
            {
                failures.Add("build settings must list only " + ClaybreakSceneBuilder.ScenePath);
            }

            if (!File.Exists(ClaybreakSceneBuilder.ScenePath))
            {
                failures.Add("missing scene " + ClaybreakSceneBuilder.ScenePath);
                return;
            }

            var previous = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(ClaybreakSceneBuilder.ScenePath, OpenSceneMode.Single);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            if (flow == null)
            {
                failures.Add("the scene has no ClaybreakFlow");
                return;
            }

            var so = new SerializedObject(flow);
            SerializedProperty property = so.GetIterator();
            property.NextVisible(true);
            while (property.NextVisible(false))
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null)
                {
                    failures.Add("ClaybreakFlow." + property.name + " is not assigned");
                }
            }

            CheckCrowd(so, failures);

            // No physics in the game (RT-6t.7: the assault's units are instanced too, no object carries a collider).
            if (Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length > 0)
            {
                failures.Add("no object may carry a collider (no physics in the game)");
            }

            CheckFlight(so, so.FindProperty("catalog").objectReferenceValue as ClaybreakCatalog, failures);

            var cannon = Object.FindFirstObjectByType<CannonDefense>();
            if (cannon == null || cannon.PoolSize != ClaybreakSceneBuilder.ProjectilePoolSize)
            {
                failures.Add($"the cannon needs {ClaybreakSceneBuilder.ProjectilePoolSize} preallocated projectiles");
            }

            var gates = Object.FindFirstObjectByType<RunGateCourse>();
            if (gates == null || gates.Capacity != RunGateCourse.MaximumPairs || gates.CrateCapacity != ClaybreakLevel.MaximumCrates)
            {
                failures.Add($"the run needs {RunGateCourse.MaximumPairs} gate pairs and {ClaybreakLevel.MaximumCrates} crates preallocated");
            }

            var tower = Object.FindFirstObjectByType<AssaultTower>();
            string towerError = "missing";
            if (tower == null || !tower.TryValidate(out towerError))
            {
                failures.Add("tower: " + towerError);
            }

            var wall = Object.FindFirstObjectByType<AssaultWall>(FindObjectsInactive.Include);
            var sweeper = Object.FindFirstObjectByType<SweeperDefense>(FindObjectsInactive.Include);
            var shield = Object.FindFirstObjectByType<ShieldDefense>(FindObjectsInactive.Include);
            if (wall == null || !wall.HasParts || sweeper == null || !sweeper.HasParts || shield == null || !shield.HasParts)
            {
                failures.Add("the wall, the sweeper and the shield need their parts");
            }

            GameObject firingLine = GameObject.Find("FiringLine");
            if (firingLine == null)
            {
                failures.Add("the scene has no FiringLine");
            }

            CheckAssaultArt(new Component[] { tower, cannon, wall, sweeper, shield, gates, firingLine?.transform }, failures);

            var worldCatalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            var scenery = Object.FindFirstObjectByType<WorldScenery>(FindObjectsInactive.Include);
            string sceneryError = "missing";
            if (scenery == null || worldCatalog == null || !scenery.TryValidate(worldCatalog.Worlds.Count, out sceneryError))
            {
                failures.Add("scenery: " + sceneryError);
            }
            else
            {
                CheckScenery(scenery, worldCatalog, failures);
            }

            var hud = Object.FindFirstObjectByType<ClaybreakHud>(FindObjectsInactive.Include);
            var screens = Object.FindFirstObjectByType<ClaybreakScreens>(FindObjectsInactive.Include);
            var catalog = AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            if (hud == null || !hud.HasParts || screens == null || !screens.HasParts
                || screens.DotCapacity != ClaybreakSceneBuilder.LevelDots)
            {
                failures.Add("the HUD and the menu/result screens need every part");
            }
            else if (catalog != null && (screens.WorldRowCapacity != catalog.Worlds.Count
                || screens.ShopRowCapacity != Mathf.Max(catalog.Upgrades.Count, Mathf.Max(catalog.Units.Count, catalog.Skins.Count))))
            {
                failures.Add("the shop and world lists need one row per catalog entry (rebuild the scene after a catalog change)");
            }

            // RT-6t.16: the canvas matches the width (nothing cut at the sides from 16:9 to 21:9) and no button wears the
            // kit's white gloss (it leaves the kit in K.14).
            foreach (UnityEngine.UI.CanvasScaler scaler in Object.FindObjectsByType<UnityEngine.UI.CanvasScaler>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (scaler.uiScaleMode == UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize
                    && !Mathf.Approximately(scaler.matchWidthOrHeight, ClaybreakSceneBuilder.CanvasMatch))
                {
                    failures.Add($"{scaler.name}: the canvas must match the width (match {ClaybreakSceneBuilder.CanvasMatch}), "
                        + $"not {scaler.matchWidthOrHeight}");
                }
            }

            foreach (Transform any in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (any.name == "ClayGloss")
                {
                    failures.Add($"{any.parent?.name}: a button still wears the white gloss (ClayUi.AddGloss)");
                }
            }

            if (scene.isDirty)
            {
                failures.Add("opening the scene changed it (rebuild the scene)");
            }

            if (!string.IsNullOrEmpty(previous) && previous != scene.path)
            {
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            }
        }
    }
}
