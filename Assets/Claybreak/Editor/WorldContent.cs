using System.Collections.Generic;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Swarm;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>One world of the content: identity, look, difficulty profile, hand-made levels and unlock rule.</summary>
    public sealed class WorldDefinition
    {
        public string Id;
        public string Name;
        public WorldLook Look;
        public WorldRecipe Recipe;
        /// <summary>Hand-made levels by index (null entries are generated from the recipe).</summary>
        public LevelSpec[] FixedLevels;
        /// <summary>D41.5c: each level's twist by index (missing or None = no twist).</summary>
        public LevelTwist[] Twists;
        public int StarsToUnlock;
        public float HealthPerLoop = 0.25f;
        public float CoinsPerLoop = 0.25f;

        /// <summary>Art options compared for the user (docs/art/rt6); index 0 is the recommendation in use until approved.</summary>
        public WorldLook[] LookOptions;
        public string[] LookNames;
        public TowerStyle[] TowerOptions;
        public TowerStyle[] BossOptions;
        public int ChosenLook;
        public int ChosenTower;
        public int ChosenBoss;

        /// <summary>Sets <see cref="Look"/> from the chosen palette option.</summary>
        public WorldDefinition WithChosenLook()
        {
            Look = LookOptions[ChosenLook];
            return this;
        }
    }

    /// <summary>
    /// The game's content as code (RT-6): every world (identity, look, difficulty profile and the levels
    /// generated from it by <see cref="LevelGenerator"/>, plus a few hand-made ones), one device-gate level per
    /// world (its heaviest tower, its scenery, every defense at its limit) and the meta catalog (upgrades,
    /// special units, skins, world list). The scene builder rewrites the assets from here on every build, so
    /// tuning is a reviewed code change, not an Inspector edit that a rebuild loses. Prices are [P] (D19 A:
    /// the RT-5 table is the starting point; RT-6 calibrates world pay and the shop total together).
    /// </summary>
    public static class WorldContent
    {
        public const string DataFolder = ClaybreakSceneBuilder.Root + "/Data";
        public const string CatalogPath = DataFolder + "/Catalog.asset";

        /// <summary>World 1 keeps the slice's asset names (Level01..., World1, DeviceGateLevel).</summary>
        public static string WorldPath(int world) => $"{DataFolder}/World{world + 1}.asset";

        public static string LevelPath(int world, int index) =>
            world == 0 ? $"{DataFolder}/Level{index + 1:00}.asset" : $"{DataFolder}/World{world + 1}Level{index + 1:00}.asset";

        public static string StressLevelPath(int world) =>
            world == 0 ? $"{DataFolder}/DeviceGateLevel.asset" : $"{DataFolder}/DeviceGateLevelWorld{world + 1}.asset";

        /// <summary>RT-6t.18: the obstacle lab (every obstacle kind in one played level, outside the worlds).</summary>
        public const string ObstacleLabPath = DataFolder + "/ObstacleLab.asset";

        /// <summary>
        /// Every world in catalog order, each look (and each art option's look) on the world's palette
        /// (<see cref="PaletteContent"/>; null before the palettes are first written).
        /// </summary>
        public static WorldDefinition[] Worlds
        {
            get
            {
                WorldDefinition[] worlds = { World1(), World2(), World3(), World4() };
                for (int w = 0; w < worlds.Length; w++)
                {
                    JungleDegree.StudioKit.Toon.ToonPalette palette = PaletteContent.Load(w);
                    Color parts = PaletteContent.PartsOf(w);
                    worlds[w].Look.palette = palette;
                    worlds[w].Look.parts = parts;
                    for (int i = 0; worlds[w].LookOptions != null && i < worlds[w].LookOptions.Length; i++)
                    {
                        worlds[w].LookOptions[i].palette = palette;
                        worlds[w].LookOptions[i].parts = parts;
                    }
                }

                return worlds;
            }
        }

        /// <summary>The palette asset of the world with id <paramref name="worldId"/> (null when there is none).</summary>
        public static JungleDegree.StudioKit.Toon.ToonPalette PaletteOf(string worldId)
        {
            WorldDefinition[] worlds = { World1(), World2(), World3(), World4() };
            for (int w = 0; w < worlds.Length; w++)
            {
                if (worlds[w].Id == worldId)
                {
                    return PaletteContent.Load(w);
                }
            }

            return null;
        }

        /// <summary>The art style in use for a world's own tower (TowerArt.StyleFor).</summary>
        public static TowerStyle ChosenTowerStyle(int world)
        {
            WorldDefinition definition = Worlds[world];
            return definition.TowerOptions[definition.ChosenTower];
        }

        /// <summary>The art style in use for a world's boss.</summary>
        public static TowerStyle ChosenBossStyle(int world)
        {
            WorldDefinition definition = Worlds[world];
            return definition.BossOptions[definition.ChosenBoss];
        }

        /// <summary>Writes every level, the device-gate levels, the worlds and the catalog. Returns the catalog.</summary>
        public static ClaybreakCatalog Write()
        {
            WorldDefinition[] definitions = Worlds;
            var worlds = new ClaybreakWorld[definitions.Length];
            for (int w = 0; w < definitions.Length; w++)
            {
                WorldDefinition definition = definitions[w];
                LevelSpec[] specs = Specs(definition);
                var levels = new ClaybreakLevel[specs.Length];
                for (int i = 0; i < specs.Length; i++)
                {
                    levels[i] = WriteLevel(LevelPath(w, i), specs[i]);
                }

                var world = LoadOrCreate<ClaybreakWorld>(WorldPath(w));
                world.EditorAssign(definition.Id, definition.Name, levels, definition.Look, definition.Recipe.expectedDamage,
                    definition.HealthPerLoop, definition.CoinsPerLoop);
                EditorUtility.SetDirty(world);
                worlds[w] = world;
                WriteLevel(StressLevelPath(w), DeviceGateLevel(definition));
            }

            WriteLevel(ObstacleLabPath, ObstacleLab());
            return WriteCatalog(worlds, definitions);
        }

        /// <summary>
        /// The levels of a world as they are written (reports and tests read them without writing assets): generated under
        /// the crowd limit, then run at the game's pace (<see cref="RunPace"/>, RT-6t.15; the recipes and the hand-made levels
        /// state the course pace).
        /// </summary>
        public static LevelSpec[] Specs(WorldDefinition definition) =>
            ApplyTwists(RunPace.Apply(LevelGenerator.GenerateWorld(definition.Recipe, ArmyLimit.Units, definition.FixedLevels)),
                definition.Twists);

        /// <summary>
        /// D41.5c (user decision 2026-12-02, C): writes each level's twist and what it changes. Gold gates: no bad gate in the
        /// run, every "-" and "/" becomes a small "+" (<see cref="GoldBonus"/>), so each pair is a good choice and the level is
        /// a breather in the middle of the world (the tower keeps its health). The best path stays the course's, so no label
        /// promises past the crowd limit (RT-6t.14); a pair that would is kept as it was.
        /// </summary>
        public static LevelSpec[] ApplyTwists(LevelSpec[] specs, LevelTwist[] twists)
        {
            for (int i = 0; twists != null && i < specs.Length && i < twists.Length; i++)
            {
                LevelTwist twist = twists[i];
                if (twist == LevelTwist.None)
                {
                    continue;
                }

                LevelSpec spec = specs[i].ShallowCopy();
                spec.twist = twist;
                if (twist == LevelTwist.GoldGates)
                {
                    var gates = (RunGatePair[])spec.runGates.Clone();
                    for (int g = 0; g < gates.Length; g++)
                    {
                        gates[g].left = Gold(gates[g].left);
                        gates[g].right = Gold(gates[g].right);
                    }

                    spec.runGates = gates;
                    // Honest labels: while a pair promises past the limit, undo the last changed pair at or before it.
                    while (GateMath.HighestPromise(spec.startCount, spec.runGates, spec.crates, ArmyLimit.Units, out int pair) > ArmyLimit.Units)
                    {
                        int undo = pair;
                        while (undo >= 0 && gates[undo].Equals(specs[i].runGates[undo]))
                        {
                            undo--;
                        }

                        if (undo < 0)
                        {
                            break;
                        }

                        gates[undo] = specs[i].runGates[undo];
                    }
                }

                specs[i] = spec;
            }

            return specs;
        }

        /// <summary>D41.5c: what a bad gate becomes on a gold-gates level.</summary>
        public const int GoldBonus = 5;

        private static GateSpec Gold(GateSpec gate) =>
            gate.operation == GateOperation.Subtract || gate.operation == GateOperation.Divide ? new GateSpec(GateOperation.Add, GoldBonus) : gate;

        // ---------- world 1: the marches (RT-4 slice, 7 -> 10 levels) ----------

        // Levels 1-6 and the boss are the slice's, played and tuned on the OPPO (unchanged numbers); levels 7-9
        // are generated from the profile and ramp between level 6 and the boss.
        private static WorldDefinition World1()
        {
            var fixedLevels = new LevelSpec[10];

            // 1: learn the run and the hold-to-launch. Cannon only, slow. Good path: 10>20>60>80.
            fixedLevels[0] = Spec("LEVEL 1", 10, 5f, 117f,
                new[] { Pair(30f, Add(10), Mul(2)), Pair(60f, Mul(3), Sub(8)), Pair(90f, Sub(15), Add(20)) }, null,
                Row(Mul(2), Div(2), Mul(2)), TowerKind.Keep, 110, 1, 30f, 10,
                s => { Wall(s, false, 2, 18f, 40); Cannon(s, 3f, 1f, 1f, 2); });

            // 2: the RT-2 level (tested on the OPPO): the wall guards the x3 lane.
            fixedLevels[1] = Spec("LEVEL 2", 10, 5f, 144f,
                new[] { Pair(30f, Add(10), Mul(2)), Pair(60f, Mul(3), Sub(8)), Pair(90f, Sub(15), Add(20)), Pair(120f, Div(2), Mul(2)) }, null,
                Row(Mul(2), Div(2), Mul(3)), TowerKind.Keep, 250, 1, 32f, 15,
                s => { Wall(s, true, 2, 20f, 60); Cannon(s, 2.2f, 0.9f, 1.1f, 4); });

            // RT-6t.19: world 1 teaches the run obstacles one at a time (levels 1 and 2 have none, so the first win comes on
            // the first try, GDD 3): a slow swinging log on levels 3 and 4, a slow hammer alone on level 5, both from level 6
            // on. Each level's health then follows the army the obstacles are expected to leave (LevelGenerator.RetuneForLosses).

            // 3: the forge and the sweeper (third defense). Its first win unlocks the Brute.
            fixedLevels[2] = WithObstacles(Spec("LEVEL 3", 12, 5.5f, 147f,
                new[] { Pair(27f, Mul(2), Add(8)), Pair(57f, Sub(10), Mul(3)), Pair(87f, Add(25), Div(2)), Pair(120f, Mul(2), Sub(20)) }, null,
                Row(Div(2), Mul(3), Mul(2)), TowerKind.Forge, 300, 2, 32f, 20,
                s => { Wall(s, false, 0, 22f, 60); Cannon(s, 2.3f, 0.9f, 1.1f, 4); Sweeper(s, 16f, 3.4f); }),
                Beat(ObstacleKind.SwingingLog, 3, LevelGenerator.IntroSlowdown));

            // 4: first crates; the wall now sits on the left x3 lane.
            fixedLevels[3] = WithObstacles(Spec("LEVEL 4", 12, 5.5f, 150f,
                new[] { Pair(27f, Add(12), Sub(5)), Pair(57f, Mul(2), Mul(3)), Pair(90f, Sub(20), Add(15)), Pair(123f, Mul(2), Div(2)) },
                new[] { Crate(42f, true, 3), Crate(105f, false, 3) },
                Row(Mul(3), Div(2), Mul(2)), TowerKind.Keep, 320, 2, 32f, 20,
                s => { Wall(s, true, 0, 20f, 70); Cannon(s, 2f, 0.9f, 1.15f, 4); }),
                Beat(ObstacleKind.SwingingLog, 1, 1.15f, 0f, 0.25f));

            // 5: forge with three floors, sweeper and a faster cannon. RT-6t.14: the fourth pair was "+30 | x2", and x2
            // promised 314 (crates taken) past the crowd limit; it is now a trap against "+130" (best path 284, not 298),
            // and the health follows the potential at the same share (440 -> 420).
            fixedLevels[4] = WithObstacles(Spec("LEVEL 5", 14, 5.5f, 156f,
                new[]
                {
                    Pair(27f, Mul(2), Add(10)), Pair(57f, Add(20), Sub(15)), Pair(87f, Div(2), Mul(3)),
                    Pair(120f, Sub(20), Add(130)), Pair(141f, Sub(25), Add(10))
                },
                new[] { Crate(42f, false, 3), Crate(102f, true, 4) },
                Row(Mul(2), Mul(3), Div(2)), TowerKind.Forge, 420, 3, 34f, 25,
                s => { Wall(s, false, 1, 22f, 60); Cannon(s, 1.9f, 0.85f, 1.15f, 5); Sweeper(s, 17f, 3f); }),
                Beat(ObstacleKind.Hammer, 4, LevelGenerator.IntroSlowdown, -1f));

            // 6: every defense at once before the new levels.
            fixedLevels[5] = WithObstacles(Spec("LEVEL 6", 15, 6f, 162f,
                new[]
                {
                    Pair(27f, Add(15), Mul(2)), Pair(57f, Mul(3), Div(2)), Pair(87f, Sub(30), Add(20)),
                    Pair(120f, Mul(2), Sub(10)), Pair(144f, Add(25), Div(3))
                },
                new[] { Crate(42f, true, 4), Crate(72f, false, 3), Crate(105f, true, 4) },
                Row(Mul(2), Div(2), Mul(3)), TowerKind.Keep, 470, 3, 34f, 30,
                s => { Wall(s, true, 2, 24f, 90); Cannon(s, 1.8f, 0.85f, 1.2f, 5); Sweeper(s, 16f, 3f); }),
                Beat(ObstacleKind.Hammer, 4, 1.15f, 1f), Beat(ObstacleKind.SwingingLog, 2, 1.1f, 0f, 0.5f));

            // Boss (level 10): four floors; each fallen floor turns the gate row (GDD 4.4). RT-6t.14: the fourth pair was
            // "+30 | x2", and x2 promised 398 past the crowd limit; it is now "/2 | +75" (best path 266, was capped at
            // 300), and the health follows the potential at the same share (600 -> 530).
            fixedLevels[9] = WithObstacles(Spec("BOSS", 16, 6f, 168f,
                new[]
                {
                    Pair(27f, Mul(2), Add(15)), Pair(57f, Add(25), Sub(10)), Pair(87f, Div(2), Mul(3)),
                    Pair(120f, Div(2), Add(75)), Pair(150f, Sub(30), Add(20))
                },
                new[] { Crate(42f, false, 4), Crate(72f, true, 4), Crate(105f, false, 4), Crate(135f, true, 4) },
                Row(Mul(3), Div(2), Mul(2)), TowerKind.Boss, 530, 4, 36f, 60,
                s =>
                {
                    s.bossRule = BossRule.ShiftGates;
                    Wall(s, true, 1, 24f, 100);
                    Cannon(s, 1.6f, 0.85f, 1.2f, 6);
                    Sweeper(s, 17f, 2.8f);
                }),
                Beat(ObstacleKind.Hammer, 4, 1f, -1f), Beat(ObstacleKind.SwingingLog, 2, 1f, 0f, 0.4f));

            return new WorldDefinition
            {
                Id = SaveMigration.V1WorldId,
                // D41.5c: the first twist starts in the middle of world 1 (levels 7 and 9), where players who stop early are.
                Twists = new[]
                {
                    LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.None,
                    LevelTwist.GoldGates, LevelTwist.None, LevelTwist.GoldGates, LevelTwist.None,
                },
                Name = "WORLD 1",
                // Approved art (D17): bastion and citadel; the forge is the world's second tower.
                TowerOptions = new[] { TowerArt.ChosenTower },
                BossOptions = new[] { TowerArt.ChosenBoss },
                FixedLevels = fixedLevels,
                StarsToUnlock = 0,
                LookNames = new[] { "dusk marches (RT-4)" },
                Look = new WorldLook
                {
                    // Trees and rocks per props window (RT-6t.13: scaled with the 200 m window, 200/90 of the reference's, same density).
                    trees = 144,
                    rocks = 64,
                    ambient = new Color(0.42f, 0.36f, 0.34f),
                    sun = new Color(1f, 0.86f, 0.7f),
                    sunIntensity = 1.2f,
                },
                Recipe = new WorldRecipe
                {
                    worldId = SaveMigration.V1WorldId,
                    seed = 101,
                    levelCount = 10,
                    mainTower = TowerKind.Keep,
                    secondTower = TowerKind.Forge,
                    secondTowerEvery = 3,
                    bossTower = TowerKind.Boss,
                    bossRule = BossRule.ShiftGates,
                    expectedDamage = 1f,
                    startFirst = 10,
                    startLast = 16,
                    runSpeedFirst = 5f,
                    runSpeedLast = 6f,
                    shareFirst = 0.5f,
                    shareLast = 0.62f,
                    bossShare = 0.67f,
                    addFirst = 8,
                    addLast = 30,
                    wallFrom = 1,
                    sweeperFrom = 2,
                    shieldFrom = -1,
                    cratesFrom = 3,
                    cannonIntervalFirst = 2.4f,
                    cannonIntervalLast = 1.6f,
                    projectilesFirst = 3,
                    projectilesLast = 6,
                    rewardFirst = 10,
                    rewardLast = 40,
                    bossReward = 60,
                    // Levels 7-9 (generated) run the two kinds the hand-made levels taught.
                    obstacleKinds = new[] { ObstacleKind.SwingingLog, ObstacleKind.Hammer },
                    obstaclesFrom = 2,
                    obstaclesFirst = 1,
                    obstaclesLast = 2,
                    obstacleSlowFirst = 1.2f,
                    obstacleSlowLast = 1.1f
                }
            };
        }

        // ---------- world 2: the mire (shield world) ----------

        // Swamp ruins at night. Teaches the shield from level 3; the boss raises it again at every floor.
        private static WorldDefinition World2()
        {
            return new WorldDefinition
            {
                Id = "world2",
                // D41.5c2: the turbo run debuts on level 5; gold gates come back on level 7.
                Twists = new[]
                {
                    LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.Turbo,
                    LevelTwist.None, LevelTwist.GoldGates, LevelTwist.Turbo, LevelTwist.None, LevelTwist.None,
                },
                Name = "WORLD 2",
                StarsToUnlock = 10,
                LookNames = new[] { "night mire (teal, lantern green)", "amber bog (ochre, orange lamps)" },
                LookOptions = new[]
                {
                    new WorldLook
                    {
                        trees = 116,
                        rocks = 80,
                        ambient = new Color(0.3f, 0.38f, 0.36f),
                        sun = new Color(0.72f, 0.88f, 0.82f),
                        sunIntensity = 1.05f,
                    },
                    new WorldLook
                    {
                        trees = 116,
                        rocks = 80,
                        ambient = new Color(0.44f, 0.36f, 0.26f),
                        sun = new Color(1f, 0.78f, 0.5f),
                        sunIntensity = 1.15f,
                    }
                },
                TowerOptions = new[] { TowerStyle.StiltFort, TowerStyle.ClayRuin },
                BossOptions = new[] { TowerStyle.SunkenBell, TowerStyle.ClayTotem },
                Recipe = new WorldRecipe
                {
                    worldId = "world2",
                    seed = 202,
                    levelCount = 10,
                    mainTower = TowerKind.World2Tower,
                    secondTower = TowerKind.Forge,
                    secondTowerEvery = 4,
                    bossTower = TowerKind.World2Boss,
                    bossRule = BossRule.ShieldReturns,
                    expectedDamage = 1.3f,
                    startFirst = 14,
                    startLast = 20,
                    runSpeedFirst = 5.5f,
                    runSpeedLast = 6.5f,
                    shareFirst = 0.52f,
                    shareLast = 0.64f,
                    bossShare = 0.68f,
                    addFirst = 10,
                    addLast = 35,
                    wallFrom = 0,
                    sweeperFrom = 1,
                    shieldFrom = 2,
                    cratesFrom = 1,
                    cannonIntervalFirst = 2.2f,
                    cannonIntervalLast = 1.5f,
                    projectilesFirst = 4,
                    projectilesLast = 7,
                    shieldBlockFirst = 0.4f,
                    shieldBlockLast = 0.6f,
                    rewardFirst = 35,
                    rewardLast = 55,
                    bossReward = 110,
                    // The saw is world 2's new obstacle (alone and slow on level 2).
                    obstacleKinds = new[] { ObstacleKind.SwingingLog, ObstacleKind.Hammer, ObstacleKind.Saw },
                    newObstacleAt = 1,
                    obstaclesFrom = 0,
                    obstaclesFirst = 1,
                    obstaclesLast = 2,
                    bossObstacles = new[] { ObstacleKind.Saw, ObstacleKind.Hammer },
                    obstacleSlowFirst = 1.15f,
                    obstacleSlowLast = 1f
                }
            }.WithChosenLook();
        }

        // ---------- world 3: the foundry (overheat boss) ----------

        // Ironworks at night. Harder cannons and sweepers; the boss heats its guns at every floor.
        private static WorldDefinition World3()
        {
            return new WorldDefinition
            {
                Id = "world3",
                // D41.5c2: the mystery gates debut on level 5; the other twists come back in the levels that only mixed.
                Twists = new[]
                {
                    LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.GoldGates, LevelTwist.MysteryGates,
                    LevelTwist.None, LevelTwist.Turbo, LevelTwist.MysteryGates, LevelTwist.None, LevelTwist.None,
                },
                Name = "WORLD 3",
                StarsToUnlock = 25,
                LookNames = new[] { "soot and ember (black-red, molten orange)", "smog (yellow haze, white-blue lamps)" },
                LookOptions = new[]
                {
                    new WorldLook
                    {
                        trees = 173,
                        rocks = 49,
                        ambient = new Color(0.4f, 0.3f, 0.28f),
                        sun = new Color(1f, 0.62f, 0.42f),
                        sunIntensity = 1.15f,
                    },
                    new WorldLook
                    {
                        trees = 173,
                        rocks = 49,
                        ambient = new Color(0.46f, 0.46f, 0.38f),
                        sun = new Color(0.95f, 0.95f, 0.8f),
                        sunIntensity = 1f,
                    }
                },
                // Palette B in use: A (soot and ember) repeats world 1's brown and orange (second opinion, D20).
                ChosenLook = 1,
                TowerOptions = new[] { TowerStyle.SmokestackMill, TowerStyle.Gasholder },
                BossOptions = new[] { TowerStyle.PistonHammer, TowerStyle.ForgeColossus },
                Recipe = new WorldRecipe
                {
                    worldId = "world3",
                    seed = 303,
                    levelCount = 10,
                    mainTower = TowerKind.World3Tower,
                    secondTower = TowerKind.World2Tower,
                    secondTowerEvery = 4,
                    bossTower = TowerKind.World3Boss,
                    bossRule = BossRule.Overheat,
                    expectedDamage = 1.5f,
                    startFirst = 18,
                    startLast = 24,
                    runSpeedFirst = 6f,
                    runSpeedLast = 7f,
                    shareFirst = 0.54f,
                    shareLast = 0.66f,
                    bossShare = 0.7f,
                    addFirst = 12,
                    addLast = 40,
                    wallFrom = 0,
                    sweeperFrom = 0,
                    shieldFrom = 3,
                    cratesFrom = 0,
                    cannonIntervalFirst = 1.9f,
                    cannonIntervalLast = 1.3f,
                    projectilesFirst = 5,
                    projectilesLast = 8,
                    sweeperPeriodFirst = 3.1f,
                    sweeperPeriodLast = 2.5f,
                    shieldBlockFirst = 0.45f,
                    shieldBlockLast = 0.6f,
                    rewardFirst = 55,
                    rewardLast = 75,
                    bossReward = 160,
                    // The hole is world 3's new obstacle (alone and slow on level 2).
                    obstacleKinds = new[] { ObstacleKind.SwingingLog, ObstacleKind.Hammer, ObstacleKind.Saw, ObstacleKind.Hole },
                    newObstacleAt = 1,
                    obstaclesFrom = 0,
                    obstaclesFirst = 1,
                    obstaclesLast = 2,
                    bossObstacles = new[] { ObstacleKind.Hole, ObstacleKind.Saw, ObstacleKind.SwingingLog },
                    obstacleSlowFirst = 1.1f,
                    obstacleSlowLast = 0.95f
                }
            }.WithChosenLook();
        }

        // ---------- world 4: the peaks (turn-gate boss) ----------

        // A frozen range at night. Every defense from the start; the boss turns its best gate at every floor.
        private static WorldDefinition World4()
        {
            return new WorldDefinition
            {
                Id = "world4",
                // D41.5c2: the wind debuts on level 5; every twist comes back before the boss.
                Twists = new[]
                {
                    LevelTwist.None, LevelTwist.None, LevelTwist.None, LevelTwist.MysteryGates, LevelTwist.Wind,
                    LevelTwist.None, LevelTwist.GoldGates, LevelTwist.Wind, LevelTwist.Turbo, LevelTwist.None,
                },
                Name = "WORLD 4",
                StarsToUnlock = 45,
                LookNames = new[] { "frost night (blue snow, ice light)", "ash peaks (black-violet, magenta glow)" },
                LookOptions = new[]
                {
                    new WorldLook
                    {
                        trees = 98,
                        rocks = 98,
                        ambient = new Color(0.4f, 0.45f, 0.56f),
                        sun = new Color(0.78f, 0.86f, 1f),
                        sunIntensity = 1f,
                    },
                    new WorldLook
                    {
                        trees = 98,
                        rocks = 98,
                        ambient = new Color(0.38f, 0.32f, 0.42f),
                        sun = new Color(1f, 0.78f, 0.9f),
                        sunIntensity = 1.05f,
                    }
                },
                TowerOptions = new[] { TowerStyle.FrostSpire, TowerStyle.BoneBastion },
                BossOptions = new[] { TowerStyle.CrownSpire, TowerStyle.BoneHorns },
                Recipe = new WorldRecipe
                {
                    worldId = "world4",
                    seed = 404,
                    levelCount = 10,
                    mainTower = TowerKind.World4Tower,
                    secondTower = TowerKind.World3Tower,
                    secondTowerEvery = 4,
                    bossTower = TowerKind.World4Boss,
                    bossRule = BossRule.TurnGate,
                    expectedDamage = 1.75f,
                    startFirst = 22,
                    startLast = 30,
                    runSpeedFirst = 6.5f,
                    runSpeedLast = 7.5f,
                    shareFirst = 0.56f,
                    shareLast = 0.68f,
                    bossShare = 0.72f,
                    addFirst = 15,
                    addLast = 45,
                    wallFrom = 0,
                    sweeperFrom = 0,
                    shieldFrom = 1,
                    cratesFrom = 0,
                    cannonIntervalFirst = 1.7f,
                    cannonIntervalLast = 1.15f,
                    projectilesFirst = 6,
                    projectilesLast = 9,
                    sweeperPeriodFirst = 2.9f,
                    sweeperPeriodLast = 2.3f,
                    shieldBlockFirst = 0.5f,
                    shieldBlockLast = 0.65f,
                    rewardFirst = 75,
                    rewardLast = 100,
                    bossReward = 220,
                    // The roller is world 4's new obstacle (alone and slow on level 2); 2 to 3 per level by the end.
                    obstacleKinds = new[]
                    {
                        ObstacleKind.SwingingLog, ObstacleKind.Hammer, ObstacleKind.Saw, ObstacleKind.Hole, ObstacleKind.Roller
                    },
                    newObstacleAt = 1,
                    obstaclesFrom = 0,
                    obstaclesFirst = 2,
                    obstaclesLast = 3,
                    bossObstacles = new[] { ObstacleKind.Roller, ObstacleKind.Saw, ObstacleKind.SwingingLog },
                    obstacleSlowFirst = 1.05f,
                    obstacleSlowLast = 0.85f
                }
            }.WithChosenLook();
        }

        // ---------- device gate (reuso-tecnico 6.3), one per world ----------

        // The world's heaviest tower (its boss body), every defense the world has, 300 units in flight and 12
        // projectiles, held for as long as the measurement runs, in the world's scenery.
        private static LevelSpec DeviceGateLevel(WorldDefinition world)
        {
            bool shield = world.Recipe.shieldFrom >= 0 || world.Recipe.bossRule == BossRule.ShieldReturns;
            return new LevelSpec
            {
                title = "DEVICE GATE",
                // The crowd at its cap: the run gate measures it on the track (RT-6t.4), the assault gate launches it.
                startCount = ClaybreakSceneBuilder.CrowdCapacity,
                runSpeed = 18f,
                firingLineZ = 24f,
                runGates = new RunGatePair[0],
                launchRate = 150f,
                unitSpeed = 5f,
                laneSpread = 1.1f,
                assaultGates = Row(Mul(1), Mul(1), Mul(1)),
                autoLaunch = true,
                recycleUnits = true,
                tower = world.Recipe.bossTower,
                towerHealth = NumberLabels.CachedMaximum,
                floors = 4,
                towerDistance = 62f,
                bossRule = world.Recipe.bossRule,
                wallEnabled = true,
                wallLane = 2,
                wallDistance = 20f,
                wallHealth = 1,
                cannonEnabled = true,
                cannonInterval = 0.05f,
                projectileFlightTime = 1f,
                blastRadius = 1.2f,
                maximumProjectiles = 12,
                sweeperEnabled = true,
                sweeperDistance = 30f,
                sweeperPeriod = 3f,
                // The shield stands for the whole measurement: its dome is drawn over the tower all along.
                shieldEnabled = shield,
                shieldLane = 0,
                shieldDistance = 56f,
                shieldHealth = NumberLabels.CachedMaximum,
                shieldBlock = 0.5f,
                obstacles = DeviceGateObstacles()
            };
        }

        /// <summary>
        /// RT-6t.18: the most obstacles a level holds (<see cref="ClaybreakLevel.MaximumObstacles"/>), every kind, all in the
        /// device gate's short run (before its firing line): the run gate measures them drawn and killing with the crowd at its
        /// cap, the saws' slots riding with the hole (3 pits in one call).
        /// </summary>
        public static ObstaclePlacement[] DeviceGateObstacles() => new[]
        {
            new ObstaclePlacement(ObstacleKind.SwingingLog, 6f),
            new ObstaclePlacement(ObstacleKind.Saw, 9.5f),
            new ObstaclePlacement(ObstacleKind.Hammer, 12f, -1f),
            new ObstaclePlacement(ObstacleKind.Hole, 15f, 0.6f),
            new ObstaclePlacement(ObstacleKind.Saw, 17.5f, 0f, 0f, 0.5f),
            new ObstaclePlacement(ObstacleKind.Roller, 19f, 0.5f)
        };

        /// <summary>
        /// RT-6t.18: the obstacle lab, played with the player's loadout in a loop and never saved (the flow's lab mode): one
        /// gate pair to grow the crowd, then the five kinds one after the other at the kinds' default rhythm, each far
        /// enough from the start, the gate and the next to be read (the validator's reaction window), then an easy tower.
        /// Run at the game's pace (world 2's opening course pace).
        /// </summary>
        public static LevelSpec ObstacleLab()
        {
            LevelSpec spec = Spec("OBSTACLE LAB", 150, RunPace.Of(6.5f), 216f,
                new[] { Pair(27f, Add(40), Add(60)) }, null,
                Row(Mul(2), Div(2), Mul(2)), TowerKind.Keep, 150, 1, 30f, 0,
                s => Cannon(s, 2.2f, 0.9f, 1.1f, 3));
            spec.obstacles = new[]
            {
                new ObstaclePlacement(ObstacleKind.SwingingLog, 54f),
                new ObstaclePlacement(ObstacleKind.Saw, 81f),
                new ObstaclePlacement(ObstacleKind.Hammer, 105f, -1f),
                new ObstaclePlacement(ObstacleKind.Hole, 129f, 0.6f),
                new ObstaclePlacement(ObstacleKind.Roller, 171f, -0.4f)
            };
            return spec;
        }

        // ---------- meta (RT-5), prices [P] (D19 A) ----------

        // Coins [P] (2026-12-03, user: "Estamos distribuindo muita moeda"): a win pays the level reward, one coin per 10
        // survivors (was one each) and a quarter of the reward per star; a coin chest pays 1.5 rewards (was 3). The level
        // rewards themselves fell to about 30% (the recipes and the hand-made levels). Prices did not change.
        public static CoinRules Coins => new CoinRules
        {
            survivorsPerCoin = 10, starDivisor = 4, defeatDivisor = 8, chestPerReward = 1.5f, chestMinimum = 20
        };

        // Prices grow about 1.5x per step (docs/rt5-economia.md and docs/rt6-economia.md, written by EconomyReport).
        private static ClaybreakCatalog WriteCatalog(ClaybreakWorld[] worlds, WorldDefinition[] definitions)
        {
            var catalog = LoadOrCreate<ClaybreakCatalog>(CatalogPath);
            UpgradeTrack[] upgrades =
            {
                // The slice's starting-army track, unchanged: a migrated save keeps the same bonus.
                Track(SaveMigration.V1StartingArmyId, "ARMY", UpgradeKind.StartingArmy,
                    (60, 5), (120, 10), (200, 16), (320, 24), (480, 34), (700, 46)),
                Track("damage", "DAMAGE", UpgradeKind.Damage,
                    (80, 15), (150, 30), (250, 45), (400, 60), (600, 80), (900, 100)),
                Track("gates", "GATE BOOST", UpgradeKind.GateBonus,
                    (100, 1), (180, 2), (300, 3), (450, 5), (650, 7), (950, 10)),
                Track("launch", "LAUNCH SPEED", UpgradeKind.LaunchRate,
                    (70, 10), (130, 20), (220, 30), (350, 45), (520, 60), (750, 80))
            };
            UnitType[] units =
            {
                // The slice's Brute, unchanged: free when level 3 of world 1 falls.
                new UnitType
                {
                    id = SaveMigration.V1BruteId, title = "BRUTE", description = "Heavy hitter, slow to fall.",
                    color = new Color(0.5f, 0.14f, 0.1f), scale = 1.45f, damage = 4, armor = 1, speed = 1f,
                    price = 0, unlockWorld = SaveMigration.V1WorldId, unlockLevel = 2
                },
                new UnitType
                {
                    id = "sprinter", title = "SPRINTER", description = "Light and fast: first to the machine.",
                    color = new Color(0.98f, 0.82f, 0.22f), scale = 0.9f, damage = 2, armor = 0, speed = 1.6f,
                    price = 600
                },
                new UnitType
                {
                    id = "warden", title = "WARDEN", description = "Shield bearer: walks through blasts.",
                    color = new Color(0.33f, 0.52f, 0.78f), scale = 1.25f, damage = 2, armor = 3, speed = 0.85f,
                    price = 900
                }
            };
            var skins = new List<CrowdSkin>
            {
                // The free default wears each world's palette color (RT-6t.6a, D26 A); its own color is never drawn.
                new CrowdSkin { id = "clay", title = "WORLD COLOR", color = new Color(0.95f, 0.55f, 0.18f), price = 0 },
            };
            foreach (SkinDefinition skin in Skins)
            {
                skins.Add(new CrowdSkin
                {
                    id = skin.Id, title = skin.Title, color = Hex(skin.Hex), partsColor = Hex(skin.PartsHex), price = skin.Price
                });
            }

            // D42.2: the crowd, the leader and its rim draw the shape's sticker quad (StickerArt, one per hat, in this order);
            // the old toon meshes of the shapes stay as the source of the shop figures until those are redrawn.
            var shapes = new List<CrowdShapeOption>();
            for (int i = 0; i < Shapes.Length; i++)
            {
                ShapeDefinition shape = Shapes[i];
                Mesh sticker = StickerArt.LoadMesh(i);
                shapes.Add(new CrowdShapeOption
                {
                    id = shape.Id, title = shape.Title, mesh = sticker, price = shape.Price, motion = shape.Motion,
                    leaderMesh = null,
                    leaderOutline = sticker,
                    figureBody = ShapeFigures.LoadBody(shape.Id), figureDetail = ShapeFigures.LoadDetail(shape.Id),
                    figureParts = ShapeFigures.LoadParts(shape.Id),
                    partsOwnColor = BibopziStickers.Accent
                });
            }
            var entries = new WorldEntry[worlds.Length];
            for (int w = 0; w < worlds.Length; w++)
            {
                entries[w] = new WorldEntry { world = worlds[w], starsToUnlock = definitions[w].StarsToUnlock };
            }

            catalog.EditorAssign(entries, upgrades, units, skins.ToArray(), shapes.ToArray(), ClaybreakCatalog.MaximumLoadoutSlots, 3, Coins);
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        /// <summary>A paid crowd skin (a paint, D39): stable save id, shop title, sRGB body and parts colors and price in coins.</summary>
        public readonly struct SkinDefinition
        {
            public SkinDefinition(string id, string title, string hex, string partsHex, int price)
            {
                Id = id;
                Title = title;
                Hex = hex;
                PartsHex = partsHex;
                Price = price;
            }

            public string Id { get; }
            public string Title { get; }
            public string Hex { get; }

            /// <summary>The parts' color (spring or accessory, hands, feet, gear: the crowd material's accent).</summary>
            public string PartsHex { get; }
            public int Price { get; }
        }

        /// <summary>
        /// The 6 paid paints (D39 = B, 2026-11-29; before, the 8 one-color skins of D26 A, retired with their coins given back by
        /// <see cref="SaveMigration.RetireOldLooks"/>): the Bibopzi's body in one vinyl color and its parts (spring or
        /// accessory, hands, feet, gear) in a second; the belly stays cream. Colors of the D39 concept renders
        /// (Tools/art/bibopzi_skin_concepts.py), prices of the first six old skins. Each body color stays apart (CIE76 delta E
        /// of 20 or more) from every palette's track, stripe and ground, from both gate colors and from the other paints; the
        /// validator warns if a change breaks that.
        /// </summary>
        public static readonly SkinDefinition[] Skins =
        {
            new SkinDefinition("mint-chip", "MINT CHIP", "#8fe3d6", "#6b4232", 150), // lighter than the concept #7fdcc0: delta E 25 from the good gate
            new SkinDefinition("blueprint", "BLUEPRINT", "#4c78f0", "#ffd23f", 300),
            new SkinDefinition("grape", "GRAPE", "#9c6bff", "#ffd23f", 500),
            new SkinDefinition("sorbet", "SORBET", "#ffb48a", "#2fb3c4", 800),
            new SkinDefinition("banana", "BANANA", "#ffd84a", "#3f8cff", 1200),
            new SkinDefinition("bubble-pop", "BUBBLE POP", "#c49bff", "#7fe3b8", 1600),
        };

        /// <summary>
        /// A crowd shape in the shop: stable save id, shop title, the generated mesh it draws, price in coins, its own hop
        /// (the leader's crown seat went with the crown, universo-bibopzi); RT-6v3.4a: the detailed mesh the leader wears (null = the
        /// crowd mesh; only the Bibopzi has one, direcao-visual-v3.md 3.1).
        /// </summary>
        public readonly struct ShapeDefinition
        {
            public ShapeDefinition(string id, string title, UnitShapeAssets.Entry asset, int price, SwarmMotionSettings motion,
                UnitShapeAssets.Entry leaderAsset = null)
            {
                Id = id;
                Title = title;
                Asset = asset;
                Price = price;
                Motion = motion;
                LeaderAsset = leaderAsset;
            }

            public UnitShapeAssets.Entry LeaderAsset { get; }

            public string Id { get; }
            public string Title { get; }
            public UnitShapeAssets.Entry Asset { get; }
            public int Price { get; }
            public SwarmMotionSettings Motion { get; }
        }

        /// <summary>
        /// The crowd shapes of the shop's HATS tab (D39 = B, 2026-11-29: the Bibopzi's accessories; before, the animal shapes of
        /// D31 A / D32 A, retired with their coins given back by <see cref="SaveMigration.RetireOldLooks"/>). The first is the
        /// default since 2026-11-25, Bibopzi, free and owned by everyone; the others are the same robot with a piece in place of
        /// the spring, in the same three levels (the studio cast package's bibopzi.py), at the first three old shape prices. All bounce like
        /// the Bibopzi.
        /// </summary>
        public static readonly ShapeDefinition[] Shapes =
        {
            new ShapeDefinition(SaveMigration.DefaultShape, "BIBOPZI", UnitShapeAssets.Named("Bibopzi"), 0, BibopziHop,
                UnitShapeAssets.Named("BibopziDetail")),
            new ShapeDefinition("chef", "CHEF BOP", UnitShapeAssets.Named("BibopziChef"), 300, BibopziHop,
                UnitShapeAssets.Named("BibopziChefDetail")),
            new ShapeDefinition("heli", "HELI BOP", UnitShapeAssets.Named("BibopziHeli"), 1000, BibopziHop,
                UnitShapeAssets.Named("BibopziHeliDetail")),
            new ShapeDefinition("fire", "FIREBOP", UnitShapeAssets.Named("BibopziFire"), 1600, BibopziHop,
                UnitShapeAssets.Named("BibopziFireDetail")),
        };

        /// <summary>
        /// D41.1 (the user: "o robô pula como se fosse uma bola"): a lower, slower trot with little give. Before: 8 rad/s
        /// (~2.5 hops a second), 0.24 m, squash 0.86–1.10 plus 12% at each landing and 10% while rising (rubber ball).
        /// Then: 6.5 rad/s (~2 hops a second), 0.12 m, 0.95–1.02 plus 4% and 3%.
        /// User, 2026-12-02 ("ele continua pulando muito, robô é algo pesado e não saltitante"): no hop at all, a heavy stride -
        /// the feet never leave the ground (height 0), the body sinks at each footfall (0.93 at the contact, back to full height
        /// between steps, plus 5% of impact that is gone in a fifth of the step) and nothing stretches; a slower cadence
        /// (5.8 rad/s, ~1.85 steps a second) and a little more lean into the run.
        /// </summary>
        private static SwarmMotionSettings BibopziHop => Hop(BibopziCadence, BibopziStepHeight, 0.93f, 0.07f, 0.08f, BibopziLandSquash, BibopziRiseStretch);

        /// <summary>
        /// A Bibopzi's cadence at <see cref="RunCrowd.StrideSpeed"/> (radians a second; 2π is two steps): about 2.7 steps a
        /// second. User, 2026-12-03 ("parece que ele está deslizando ao invés de correndo"): at 5.8 the ground went by much
        /// faster than the feet; the run paces it to each level's speed, and the frames got a longer stride.
        /// </summary>
        public const float BibopziCadence = 8.5f;

        /// <summary>How high a Bibopzi leaves the ground at each step (meters): never (the heavy stride).</summary>
        public const float BibopziStepHeight = 0f;

        /// <summary>
        /// RT-6v3.4b (D36, "estica e achata no pulo"): the Bibopzi squashes a little more at each landing and stretches a
        /// little more while rising, the volume kept (<see cref="SwarmMotion.ScaleY"/>). D41.1: 12% → 4% and 10% → 3%.
        /// </summary>
        public const float BibopziLandSquash = 0.05f;

        public const float BibopziRiseStretch = 0f;

        private static SwarmMotionSettings Hop(float frequency, float height, float squashBase, float squashAmount, float lean,
            float landSquash = 0f, float riseStretch = 0f)
        {
            return new SwarmMotionSettings
            {
                Frequency = frequency, HopHeight = height, SquashBase = squashBase, SquashAmount = squashAmount, ForwardLean = lean,
                LandSquash = landSquash, RiseStretch = riseStretch
            };
        }

        private static Color Hex(string hex)
        {
            if (!ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                throw new System.FormatException($"'{hex}' is not a color");
            }

            return color;
        }

        private static UpgradeTrack Track(string id, string title, UpgradeKind kind, params (int cost, int bonus)[] steps)
        {
            var track = new UpgradeTrack { id = id, title = title, kind = kind, steps = new UpgradeStep[steps.Length] };
            for (int i = 0; i < steps.Length; i++)
            {
                track.steps[i] = new UpgradeStep { cost = steps[i].cost, bonus = steps[i].bonus };
            }

            return track;
        }

        // ---------- helpers ----------

        private static ClaybreakLevel WriteLevel(string path, LevelSpec spec)
        {
            var level = LoadOrCreate<ClaybreakLevel>(path);
            level.name = System.IO.Path.GetFileNameWithoutExtension(path);
            level.EditorAssign(spec);
            EditorUtility.SetDirty(level);
            return level;
        }

        private static LevelSpec Spec(string title, int start, float speed, float firingLine, RunGatePair[] pairs,
            CratePlacement[] crates, GateSpec[] row, TowerKind tower, int health, int floors, float towerDistance, int reward,
            System.Action<LevelSpec> defenses)
        {
            var spec = new LevelSpec
            {
                title = title,
                startCount = start,
                runSpeed = speed,
                firingLineZ = firingLine,
                runGates = pairs,
                crates = crates ?? new CratePlacement[0],
                assaultGates = row,
                tower = tower,
                towerHealth = health,
                floors = floors,
                towerDistance = towerDistance,
                coinReward = reward
            };
            defenses(spec);
            return spec;
        }

        // RT-6t.19: a hand-made level's obstacles, placed by the generator's rule, and its health after the expected losses.
        private static LevelSpec WithObstacles(LevelSpec spec, params ObstacleBeat[] beats)
        {
            LevelGenerator.PlaceObstacles(spec, beats);
            LevelGenerator.RetuneForLosses(spec, ArmyLimit.Units);
            return spec;
        }

        // An obstacle after run gate pair afterPair, its cycle slow times the kind's own.
        private static ObstacleBeat Beat(ObstacleKind kind, int afterPair, float slow = 1f, float across = 0f, float phase = 0f)
        {
            float period = ObstacleMotion.Moves(kind) ? Mathf.Round(ObstacleMotion.DefaultPeriod(kind) * slow * 20f) / 20f : 0f;
            return new ObstacleBeat(new ObstaclePlacement(kind, 0f, across, period, phase), afterPair);
        }

        private static void Wall(LevelSpec s, bool enabled, int lane, float distance, int health)
        {
            s.wallEnabled = enabled;
            s.wallLane = lane;
            s.wallDistance = distance;
            s.wallHealth = health;
        }

        private static void Cannon(LevelSpec s, float interval, float flight, float radius, int projectiles)
        {
            s.cannonEnabled = true;
            s.cannonInterval = interval;
            s.projectileFlightTime = flight;
            s.blastRadius = radius;
            s.maximumProjectiles = projectiles;
        }

        private static void Sweeper(LevelSpec s, float distance, float period)
        {
            s.sweeperEnabled = true;
            s.sweeperDistance = distance;
            s.sweeperPeriod = period;
        }

        private static GateSpec[] Row(GateSpec a, GateSpec b, GateSpec c) => new[] { a, b, c };
        private static GateSpec Add(int v) => new GateSpec(GateOperation.Add, v);
        private static GateSpec Sub(int v) => new GateSpec(GateOperation.Subtract, v);
        private static GateSpec Mul(int v) => new GateSpec(GateOperation.Multiply, v);
        private static GateSpec Div(int v) => new GateSpec(GateOperation.Divide, v);
        private static RunGatePair Pair(float z, GateSpec left, GateSpec right) => new RunGatePair { z = z, left = left, right = right };
        private static CratePlacement Crate(float z, bool right, int units) => new CratePlacement { z = z, right = right, units = units };

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}
