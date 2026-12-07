using System.Collections;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Claybreak.Tests
{
    /// <summary>
    /// Plays the real game scene in the Editor (fresh save: PlayerPrefs are never touched). Any error logged while it runs fails the test.
    /// Performance is never judged here: only the device gate on the OPPO approves it.
    /// </summary>
    public sealed class ClaybreakSceneTests
    {
        private const string ScenePath = "Assets/Claybreak/Content/Claybreak.unity";
        // ClaybreakSceneBuilder.TrackWidth (the play mode tests do not reference the Editor assembly).
        private const float TrackWidth = 8f;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesDeviceGateLevel = false;
            ClaybreakFlow.EditorUsesDeviceGateRun = false;
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        // RT-2 device bug: the track had no collider and the crowd fell through the floor while the run kept going.
        // RT-6t.4: the crowd is the instanced swarm (no physics): every unit stays on the track, on the ground, from the
        // start to the firing line, and the army that arrives is the one the gates made. RT-6t.5: every gate that shrinks
        // the army throws the removed outer ring out in the ballistic death.
        [UnityTest]
        public IEnumerator RunKeepsTheCrowdOnTheTrackUntilTheFiringLine()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            RunCrowd crowd = flow.Crowd;
            foreach (CharacterController controller in Object.FindObjectsByType<CharacterController>(FindObjectsSortMode.None))
            {
                Assert.IsFalse(controller.enabled, "a CharacterController moves something in the run");
            }

            float halfWidth = TrackWidth * 0.5f;
            float startZ = crowd.Position.z;
            float runStart = -1f;
            float widest = 0f;
            float deadline = Time.realtimeSinceStartup + 60f;
            int lastArmy = crowd.Army;
            int deathsSeen = 0;
            while (Time.realtimeSinceStartup < deadline && flow.State != FlowState.Assault)
            {
                if (flow.State == FlowState.Run && runStart < 0f)
                {
                    runStart = Time.time;
                }

                int army = crowd.Army;
                if (army < lastArmy && flow.State == FlowState.Run)
                {
                    Assert.GreaterOrEqual(crowd.Swarm.DyingCount, Mathf.Min(lastArmy - army, crowd.Swarm.DyingCapacity),
                        "a bad gate did not throw the outer ring out");
                    deathsSeen++;
                }

                lastArmy = army;

                for (int i = 0; i < crowd.Army; i++)
                {
                    Vector3 unit = crowd.Swarm.UnitGroundPosition(i);
                    widest = Mathf.Max(widest, Mathf.Abs(unit.x));
                }

                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            Assert.LessOrEqual(widest, halfWidth, "a unit left the track");
            Assert.Greater(crowd.Position.z - startZ, flow.ActiveLevel.FiringLineZ - 1f);
            Assert.Greater(crowd.Army, 0, "the army is empty at the firing line");
            Assert.AreEqual(0f, crowd.Speed, "the crowd kept running in the assault");
            float runSeconds = Time.time - runStart;
            Assert.That(runSeconds, Is.InRange(10f, 40f), "run length out of the GDD block (15-30 s)");

            // Level 1 untouched (no drag): the crowd runs down the middle, so it takes every right-hand gate.
            int expected = flow.ActiveLevel.StartCount;
            int badGates = 0;
            foreach (RunGatePair pair in flow.ActiveLevel.RunGates)
            {
                int next = GateMath.Apply(pair.right, expected, crowd.MaximumArmy);
                badGates += next < expected ? 1 : 0;
                expected = next;
            }

            Assert.AreEqual(badGates, deathsSeen, "deaths seen at the shrinking gates");

            Assert.AreEqual(expected, crowd.Army, "the gates did not make the army");
            Assert.AreEqual(expected, flow.Crowd.Swarm.Count);

            // RT-6t.7: the units sent off (level 1 sends while the player holds) are the instanced loose swarm, one instance per
            // unit in flight, on the track; the device-gate and end-to-end tests fill the field.
            for (float wait = 0f; wait < 1f; wait += Time.deltaTime)
            {
                Assert.AreEqual(flow.Field.InFlight, flow.Field.Flyers.Count, "the drawn units are not the units in flight");
                for (int i = 0; i < flow.Field.Flyers.Count; i++)
                {
                    Assert.LessOrEqual(Mathf.Abs(flow.Field.Flyers.PositionOf(i).x), halfWidth, "a unit in flight left the track");
                }

                yield return null;
            }

            // The camera rig holds the assault shot (a profile asset of the rig) with its own field of view (the run rig
            // widens it for the portrait fit), and goes back to the crowd on the next level.
            SwarmCameraRig rig = crowd.CameraRig;
            Assert.IsNotNull(rig.HeldShot, "the camera rig does not hold the assault shot");
            Assert.AreEqual(rig.HeldShot.VerticalFov, rig.GetComponent<Camera>().fieldOfView, 0.01f,
                "the assault shot kept the run rig's field of view");
        }

        // RT-6t.4: the run gate keeps the crowd at its cap on the track (looping before the tower), never assaulting.
        [UnityTest]
        public IEnumerator DeviceGateRunHoldsTheCrowdCapOnTheTrack()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesDeviceGateRun = true;
#endif
            yield return LoadScene(true);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Assert.IsTrue(flow.MeasuresRun);
            RunCrowd crowd = flow.Crowd;
            Assert.AreEqual(ArmyLimit.Units, crowd.MaximumArmy, "the crowd cap is the game limit (D27 revised: 300)");
            bool looped = false;
            float lastZ = crowd.Position.z;
            float deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && !looped)
            {
                Assert.AreEqual(FlowState.Run, flow.State, "the run gate left the run");
                Assert.AreEqual(crowd.MaximumArmy, crowd.Army, "the crowd is not at its cap");
                looped = crowd.Position.z < lastZ;
                lastZ = crowd.Position.z;
                yield return null;
            }

            Assert.IsTrue(looped, "the run gate never looped back to the start");
            for (int i = 0; i < 30; i++)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Run, flow.State);
            Assert.AreEqual(crowd.MaximumArmy, crowd.Swarm.Count);
        }

        [UnityTest]
        public IEnumerator GameOpensOnTheMenuWithTheFirstLevelReady()
        {
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsNotNull(flow);
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Assert.AreEqual(FlowState.Menu, flow.State);
            Assert.AreEqual(0, flow.Progress.LevelIndex);
            Assert.IsFalse(flow.ActiveLevel.IsDeviceGateLevel);
            Assert.IsTrue(GameObject.Find("Home") != null, "the home screen is not shown");

            Assert.AreEqual(flow.ActiveLevel.StartCount, flow.Crowd.Army);
            // RT-6t.6a: a fresh save wears the default skin, which takes world 1's palette color.
            Assert.IsTrue(flow.Progress.WearsDefaultSkin);
            Assert.AreEqual(flow.Progress.World.Look.palette.Crowd, flow.Crowd.Swarm.Tint, "the default skin does not wear the world's color");
        }

        [UnityTest]
        public IEnumerator DeviceGateLevelHolds300UnitsInFlightAndTheProjectileLimit()
        {
            yield return LoadScene(true);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Assert.IsTrue(flow.ActiveLevel.IsDeviceGateLevel);

            float deadline = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < deadline
                   && (flow.Field.PeakInFlight < 300 || flow.Cannon.PeakActive < flow.ActiveLevel.MaximumProjectiles))
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State);
            Assert.AreEqual(TowerKind.Boss, flow.ActiveLevel.Tower, "the gate runs the heaviest tower");
            Assert.AreEqual(300, flow.Field.PeakInFlight, "units in flight never reached the pool");
            Assert.AreEqual(flow.ActiveLevel.MaximumProjectiles, flow.Cannon.PeakActive, "the cannon never reached its limit");
            // RT-5: the gate runs the maximum loadout (every upgrade, both elite slots, the dearest skin).
            Assert.AreEqual(ClaybreakCatalog.MaximumLoadoutSlots, flow.LoadoutCount, "the loadout is not full");
            Assert.Greater(flow.ActiveLoadout.DamageMultiplier, 1f);
            Assert.Greater(flow.ActiveLoadout.LaunchRateMultiplier, 1f);
            Assert.Greater(flow.Field.SpecialsInFlight, 0, "no elite units in flight");

            // Recycled units keep the field full while the measurement runs.
            for (int i = 0; i < 60; i++)
            {
                yield return null;
            }

            Assert.AreEqual(300, flow.Field.InFlight);
            Assert.LessOrEqual(flow.Cannon.ActiveCount, flow.ActiveLevel.MaximumProjectiles);

            // RT-6t.7: one instance per unit in flight; the elites drawn at their own size; the units the defenses take die
            // through the ballistic death ring (the gate leaves a dying copy behind and sends the unit around again).
            LooseSwarmRenderer flyers = flow.Field.Flyers;
            Assert.AreEqual(300, flyers.Count);
            int resized = 0;
            for (int i = 0; i < flyers.Count; i++)
            {
                resized += Mathf.Approximately(flyers.SizeOf(i), 1f) ? 0 : 1;
            }

            Assert.Greater(resized, 0, "no elite is drawn at its own size");
            Assert.LessOrEqual(resized, flow.Field.SpecialsInFlight, "a plain unit is drawn resized");
            Assert.Greater(flyers.DyingCount, 0, "no unit dies through the ring in the heaviest assault");
        }

        // RT-5 end to end: the shop sells an upgrade, an elite and a skin through its buttons, and the next
        // run starts with them (bigger army, elite crates, new color).
        [UnityTest]
        public IEnumerator ShopPurchasesReachTheNextRun()
        {
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            RunCrowd crowd = flow.Crowd;
            Assert.AreEqual(FlowState.Menu, flow.State);
            flow.Progress.Save.coins = 5000;
            Press("/Ui/Screens/Home/Safe/ShopButton");
            Assert.IsTrue(flow.Screens.ShopShown, "the shop did not open");

            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row1/Action");
            Assert.AreEqual(1, flow.Progress.UpgradeLevel(0), "the army upgrade was not bought");
            Press("/Ui/Screens/Shop/Safe/TabELITES");
            Assert.AreEqual(ShopTab.Units, flow.Screens.Tab);
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row2/Action");
            Assert.IsTrue(flow.Progress.IsUnitEquipped(1), "the Sprinter was not bought into the loadout");
            Press("/Ui/Screens/Shop/Safe/TabPAINTS");
            yield return null;
            Assert.IsTrue(flow.FittingRoomOn && flow.Screens.FittingShown, "the PAINTS tab shows the fitting room (D40.3)");
            Assert.IsTrue(crowd.Leader.Staged, "the leader stands in the fitting room");
            int coins = flow.Progress.Save.coins;
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row2/Action");
            Assert.AreEqual(1, flow.TrialIndex, "a first tap tries the paint on");
            Assert.AreEqual(coins, flow.Progress.Save.coins, "trying on is free");
            Assert.AreEqual(flow.Progress.Catalog.Skins[1].color, crowd.Swarm.Tint, "the fitting room wears the paint tried on");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row2/Action");
            Assert.AreEqual(-1, flow.TrialIndex);
            Assert.AreEqual("mint-chip", flow.Progress.Skin.id, "the paint was not bought and worn");
            Assert.IsTrue(GameObject.Find("/Ui/Screens/Shop/Safe/ShopList/Content/Row2/FigureParts").activeSelf, "no parts layer on the paint row");
            Assert.Less(flow.Progress.Save.coins, 5000);

            Press("/Ui/Screens/Shop/Safe/Back");
            Assert.IsTrue(GameObject.Find("Home") != null, "BACK did not return home");
            Assert.AreEqual(flow.ActiveLevel.StartCount + flow.ActiveLoadout.StartingArmy, crowd.Army);
            Assert.AreEqual(flow.Progress.Skin.color, crowd.Swarm.Tint, "the crowd does not wear the new skin");
            Vector4 accent = Shader.GetGlobalVector(JungleDegree.StudioKit.Toon.ToonShaderIds.VinylAccent);
            Assert.AreEqual(1f, accent.w, "the paint's second color is not on the parts (D39)");
            Assert.AreEqual(5, flow.ActiveLoadout.StartingArmy);
            Assert.AreEqual(1, flow.LoadoutCount);

            Press("/Ui/Screens/Home/Safe/WorldsButton");
            Assert.IsTrue(flow.Screens.WorldsShown, "the world list did not open");
            Press("/Ui/Screens/Worlds/Safe/Back");
            Press("/Ui/Screens/Home/Safe/Play");
            Assert.AreEqual(FlowState.Run, flow.State);
            yield return null;
        }

        // RT-6t.20 (D31 A, D32 A), D39 = B: the home screen has no shape button; the shop's HATS tab sells the accessories. A
        // purchase charges the price and is worn at once: the crowd behind the menu, the assault and the next run change shape
        // and hop; an owned shape is worn again for free.
        [UnityTest]
        public IEnumerator ShapesAreBoughtInTheShopAndDrawTheRun()
        {
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            RunCrowd crowd = flow.Crowd;
            ClaybreakCatalog catalog = flow.Progress.Catalog;
            Assert.AreEqual(4, catalog.Shapes.Count, "BIBOPZI, CHEF BOP, HELI BOP, FIREBOP");
            Assert.IsNull(GameObject.Find("/Ui/Screens/Home/Safe/ShapeButton"), "the shape button left the home screen");
            Assert.AreEqual(catalog.Shapes[0].mesh, crowd.Swarm.UnitMesh, "a fresh save starts with the default shape");
            flow.Progress.Save.coins = 1500;

            Press("/Ui/Screens/Home/Safe/ShopButton");
            Press("/Ui/Screens/Shop/Safe/TabHATS");
            Assert.AreEqual(ShopTab.Shapes, flow.Screens.Tab);
            var price = GameObject.Find("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/Action").GetComponentInChildren<TMPro.TMP_Text>();
            StringAssert.Contains("1000", price.text, "the propeller row shows its price");
            Assert.IsTrue(GameObject.Find("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/FigureBody").activeSelf, "no figure on the row");

            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/Action");
            Assert.AreEqual(1500, flow.Progress.Save.coins, "a first tap only tries the hat on (D40.3)");
            Assert.AreEqual(catalog.Shapes[2].mesh, crowd.Swarm.UnitMesh, "the fitting room wears the hat tried on");
            Press("/Ui/Screens/Shop/Safe/TabPAINTS");
            yield return null;
            Assert.AreEqual(catalog.Shapes[0].mesh, crowd.Swarm.UnitMesh, "a tab change puts the worn hat back");
            Press("/Ui/Screens/Shop/Safe/TabHATS");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/Action");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/Action");
            Assert.AreEqual("heli", flow.Progress.Save.shape, "the propeller hat was not bought and worn");
            Assert.AreEqual(500, flow.Progress.Save.coins, "the propeller hat costs 1000");
            Assert.AreEqual(catalog.Shapes[2].mesh, crowd.Swarm.UnitMesh, "the crowd behind the menu did not change shape");
            Assert.AreEqual(catalog.Shapes[2].mesh, flow.Field.Flyers.UnitMesh, "the assault is not drawn with the bought shape");
            Assert.AreEqual(catalog.Shapes[2].motion.HopHeight, SwarmMotionBridge.Read(crowd.Swarm).HopHeight, "the crowd does not hop like its shape");
            Assert.AreEqual(catalog.Shapes[2].motion.HopHeight, crowd.Leader.Motion.HopHeight, "the leader does not hop like its crowd");

            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row1/Action");
            Assert.AreEqual("bibopzi", flow.Progress.Save.shape, "the free default (Bibopzi) was not worn again");
            Assert.AreEqual(500, flow.Progress.Save.coins, "wearing an owned shape is free");
            Press("/Ui/Screens/Shop/Safe/ShopList/Content/Row3/Action");
            Assert.AreEqual(500, flow.Progress.Save.coins);

            Press("/Ui/Screens/Shop/Safe/Back");
            Press("/Ui/Screens/Home/Safe/Play");
            Assert.AreEqual(FlowState.Run, flow.State);
            yield return null;
            Assert.AreEqual(catalog.Shapes[2].mesh, crowd.Swarm.UnitMesh, "the run is not drawn with the bought shape");
        }

        // RT-8: SETTINGS opens the settings page; its switches drive the kit's preferences and come back as they
        // were; the policy link says when it is not published yet; BACK returns home.
        [UnityTest]
        public IEnumerator SettingsPageDrivesTheKitSwitches()
        {
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            bool sound = GameAudio.SoundMuted;
            bool music = GameAudio.MusicMuted;
            bool vibration = GameHaptics.Enabled;
            try
            {
                Press("/Ui/Screens/Home/Safe/SettingsButton");
                Assert.IsTrue(flow.Screens.SettingsShown, "the settings page did not open");
                Press("/Ui/Screens/Settings/Safe/Sound");
                Assert.AreEqual(!sound, GameAudio.SoundMuted, "SOUND did not switch");
                Press("/Ui/Screens/Settings/Safe/Music");
                Assert.AreEqual(!music, GameAudio.MusicMuted, "MUSIC did not switch");
                Press("/Ui/Screens/Settings/Safe/Vibration");
                Assert.AreEqual(!vibration, GameHaptics.Enabled, "VIBRATION did not switch");
                // RT-9a: the link carries the published https page (pressing it would open a browser here).
                Assert.IsNotNull(GameObject.Find("/Ui/Screens/Settings/Safe/PrivacyPolicy"), "the policy link is missing");
                Assert.IsNotNull(GameObject.Find("/Ui/Screens/Settings/Safe/Rate"), "RATE is missing (growth plan F5)");
                Assert.IsTrue(ClaybreakMonetization.IsHttpsPage(flow.Screens.PrivacyPolicyUrl),
                    "the policy link has no https page: " + flow.Screens.PrivacyPolicyUrl);
                Press("/Ui/Screens/Settings/Safe/Back");
                Assert.IsFalse(flow.Screens.SettingsShown);
                Assert.IsTrue(GameObject.Find("Home") != null, "BACK did not return home");
            }
            finally
            {
                GameAudio.SetSoundMuted(sound);
                GameAudio.SetMusicMuted(music);
                GameHaptics.SetEnabled(vibration);
            }

            yield return null;
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            var button = target.GetComponent<UnityEngine.UI.Button>();
            Assert.IsTrue(button.interactable, path + " is disabled");
            button.onClick.Invoke();
        }

        // End to end without touch: reach the assault, bring the tower down, check the saved progress and
        // that one tap on the result's big button starts the next level.
        [UnityTest]
        public IEnumerator WinningMovesToTheNextLevelInOneTap()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            float deadline = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < deadline && flow.State != FlowState.Assault)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            flow.Tower.Hit(flow.Tower.Health);
            Assert.AreEqual(FlowState.Won, flow.State);
            Assert.AreEqual(1, flow.Progress.LevelIndex, "the win did not move the world forward");
            Assert.Greater(flow.Progress.Save.coins, 0, "the win paid nothing");
            deadline = Time.realtimeSinceStartup + 12f; // D49: the full show takes 4.4 s
            GameObject primary = null;
            while (Time.realtimeSinceStartup < deadline && (primary = GameObject.Find("Primary")) == null)
            {
                yield return null;
            }

            Assert.IsNotNull(primary, "the result screen never showed its button");
            primary.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.AreEqual(FlowState.Run, flow.State);
            Assert.AreEqual("Level02", flow.ActiveLevel.name);
        }

        // D40 crash on the phone: the unit whose hit brings the tower down does it from inside the field's loop, and the win
        // (the victory build) empties the field right there. The loop must stop: before the fix it went on removing units
        // the renderer no longer had, its count went below zero and the next frame's animation job read out of bounds.
        [UnityTest]
        public IEnumerator AUnitBringingTheTowerDownLeavesTheFieldEmptyAndWhole()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            float deadline = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < deadline && flow.State != FlowState.Assault)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            // A short stream in the middle lane (no wall there), spaced along the run: the first one's hit ends the level
            // while the others are still in flight behind it.
            float line = flow.ActiveLevel.FiringLineZ;
            for (int i = 0; i < 6; i++)
            {
                flow.Field.TryLaunch(1, new Vector3(0f, 0f, line + i * 1.5f), -1);
            }

            Assert.GreaterOrEqual(flow.Field.InFlight, 3, "no units in flight to bring the tower down");
            flow.Tower.Hit(flow.Tower.Health - 1); // the next unit to reach the tower brings it down
            deadline = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < deadline && flow.State == FlowState.Assault)
            {
                yield return null;
            }

            Assert.AreEqual(FlowState.Won, flow.State, "no unit brought the tower down");
            for (int frame = 0; frame < 10; frame++)
            {
                Assert.AreEqual(0, flow.Field.InFlight, "units left in flight after the win");
                Assert.AreEqual(0, flow.Field.Flyers.Count, "the renderer's units are not the field's after the win");
                yield return null;
            }
        }

        // RT-6: every world's device gate shows its own scenery and boss tower; from world 2 on the shield
        // stands over the tower for the whole measurement and takes part of every hit.
        [UnityTest]
        public IEnumerator EveryWorldDeviceGateRunsItsSceneryBossAndShield()
        {
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>("Assets/Claybreak/Content/Data/Catalog.asset");
            Assert.IsNotNull(catalog);
            for (int world = 1; world <= catalog.Worlds.Count; world++)
            {
                yield return LoadScene(true, world);
                var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
                Assert.IsTrue(flow.enabled, $"world {world}: the flow disabled itself (see the log)");
                ClaybreakWorld data = catalog.Worlds[world - 1].world;
                Assert.AreEqual(world - 1, flow.Scenery.Shown, "the world's scenery is shown");
                // RT-6t.8: the world's density and palette on the one instanced set, the side scenery in at most 3 draws.
                InstancedProps props = flow.Scenery.Props;
                Assert.AreEqual(data.Look.trees, props.Layer(WorldScenery.TreeLayer).Count, $"world {world}: tree density");
                Assert.AreEqual(data.Look.rocks, props.Layer(WorldScenery.RockLayer).Count, $"world {world}: rock density");
                Assert.AreEqual(data.Look.palette.FoliageDark, props.Layer(WorldScenery.TreeLayer).Slot1, $"world {world}: foliage color");
                Assert.AreEqual(data.Look.palette.Rock, props.Layer(WorldScenery.RockLayer).Slot0, $"world {world}: rock color");
                Assert.LessOrEqual(flow.Scenery.SideDrawCalls, 5, // D42.6: the ground, and the trees and the rocks each with their ink line
                    $"world {world}: side scenery draws");
                Assert.AreEqual(data.Levels[data.LevelCount - 1].Tower, flow.ActiveLevel.Tower, "the gate runs the world's boss tower");
                // RT-6t.6a: the world's palette is on screen and the default skin wears its crowd color.
                ToonPalette palette = data.Look.palette;
                // RT-6v3.3 (D36 revises RT-6t.13): the world's colored fog, its vinyl light and its post are on screen.
                Assert.IsTrue(RenderSettings.fog, $"world {world}: the fog is on");
                Assert.AreEqual(palette.Fog, RenderSettings.fogColor, $"world {world}: the fog is the palette's");
                var volume = flow.Scenery.GetComponentInChildren<UnityEngine.Rendering.Volume>();
                Assert.AreSame(flow.Scenery.PostOf(world - 1), volume.sharedProfile, $"world {world}: the world's post");
                Assert.AreSame(flow.Scenery.LightOf(world - 1), Object.FindFirstObjectByType<ToonVinylLookApplier>().Applied,
                    $"world {world}: the world's vinyl light");
                Assert.AreEqual(ToonShaderIds.SkyGradientShader, RenderSettings.skybox.shader.name, "the sky is the palette gradient");
                // The device gate wears the dearest skin (maximum loadout): its own color in every world.
                Assert.IsFalse(flow.Progress.WearsDefaultSkin);
                Assert.AreEqual(flow.Progress.Skin.color, flow.Progress.CrowdColorIn(world - 1));
                Assert.AreEqual(flow.Progress.CrowdColorIn(world - 1), flow.Crowd.Swarm.Tint, $"world {world}: the crowd does not wear its color");
                float deadline = Time.realtimeSinceStartup + 20f;
                while (Time.realtimeSinceStartup < deadline && flow.Field.PeakInFlight < 300)
                {
                    yield return null;
                }

                Assert.AreEqual(300, flow.Field.PeakInFlight, $"world {world}: units in flight never reached the pool");
                Assert.AreEqual(flow.ActiveLevel.ShieldEnabled, flow.Field.Shield.IsStanding, "the shield stands when the world has one");
                if (flow.ActiveLevel.ShieldEnabled)
                {
                    Assert.Greater(flow.Field.Shield.Block, 0f);
                }
            }

            ClaybreakFlow.EditorDeviceGateWorld = 1;
        }

        // RT-6t.8: the trees and rocks stand beside the track, never on it, in a window that follows the camera; as the army
        // runs, the props it passes come back at the far end (an endless roadside from a fixed set, nothing created).
        [UnityTest]
        public IEnumerator SidePropsFollowTheCameraBesideTheTrack()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            InstancedProps props = flow.Scenery.Props;
            Transform anchor = props.Anchor;
            Assert.AreSame(Camera.main.transform, anchor, "the props follow the main camera");
            float deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && flow.State != FlowState.Run)
            {
                yield return null;
            }

            // The rig settles (it may back away as it frames the crowd) before the run carries it forward.
            yield return new WaitForSeconds(1f);
            float startZ = anchor.position.z;
            float[] firstZ = PropDepths(props, WorldScenery.TreeLayer);
            float window = props.Scatter.Length;
            deadline = Time.realtimeSinceStartup + 30f;
            while (Time.realtimeSinceStartup < deadline && flow.State == FlowState.Run && anchor.position.z < startZ + 12f)
            {
                yield return null;
            }

            Assert.GreaterOrEqual(anchor.position.z, startZ + 12f, "the camera never moved on");
            float[] now = PropDepths(props, WorldScenery.TreeLayer);
            int wrapped = 0;
            for (int i = 0; i < now.Length; i++)
            {
                // A tree the camera passed comes back one whole window further on.
                wrapped += Mathf.Abs(now[i] - firstZ[i] - window) < 0.01f ? 1 : 0;
                Assert.IsTrue(Mathf.Abs(now[i] - firstZ[i]) < 0.01f || Mathf.Abs(now[i] - firstZ[i] - window) < 0.01f,
                    $"tree {i} moved without wrapping");
            }

            Assert.Greater(wrapped, 0, "no tree passed by the camera came back ahead");
            float start = anchor.position.z - props.Scatter.Behind;
            float trackHalf = flow.Scenery.Track.bounds.extents.x;
            for (int layer = 0; layer < props.LayerCount; layer++)
            {
                for (int i = 0; i < props.Layer(layer).Count; i++)
                {
                    Vector3 p = props.PropPosition(layer, i);
                    Assert.That(p.z, Is.InRange(start - 0.01f, start + window + 0.01f), $"prop {layer}/{i} out of the window");
                    Assert.Greater(Mathf.Abs(p.x) - 1.5f, trackHalf, $"prop {layer}/{i} reaches the track");
                }
            }
        }

        private static float[] PropDepths(InstancedProps props, int layer)
        {
            var depths = new float[props.Layer(layer).Count];
            for (int i = 0; i < depths.Length; i++)
            {
                depths[i] = props.PropPosition(layer, i).z;
            }

            return depths;
        }

        internal static IEnumerator LoadScene(bool deviceGate, int world = 1)
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorUsesDeviceGateLevel = deviceGate;
            ClaybreakFlow.EditorDeviceGateWorld = world;
            // The test runner swaps the build scene list, so the Editor loads the scene by path.
            AsyncOperation load = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            while (!load.isDone)
            {
                yield return null;
            }
#else
            Assert.Ignore("Editor only.");
#endif

            yield return null;
            yield return null;
        }
    }
}
