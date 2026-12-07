using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Analytics;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using UnityEngine;

namespace Claybreak
{
    /// <summary>The game's own flow states (the kit only sees them as <see cref="RunPhase"/>).</summary>
    public enum FlowState
    {
        Menu,
        Run,
        Assault,
        Won,
        Lost,
        /// <summary>The army fell in the assault and a rewarded continue is offered (RT-7, once per level).</summary>
        ContinueOffer
    }

    /// <summary>
    /// Flow of the game: home menu (with the shop and the world list, RT-5), the short run through the math
    /// gates (and the special-unit crates of the loadout), the assault at the firing line (L1: drag to aim,
    /// hold to stream units; a special goes out every few launches), and the result, which saves the
    /// progress and offers NEXT / AGAIN in one tap. Upgrades, loadout and skin come from
    /// <see cref="Progression"/> when a level is prepared; the device gate runs the maximum loadout.
    /// Owns the run phase the kit reads: Menu is Menu, Run and Assault are Playing. RT-6t.4: the army on the track is
    /// the instanced crowd (<see cref="RunCrowd"/>, no object per unit, no leader); its formation center crosses the
    /// gates and crates. In the assault the crowd stays at the firing line (speed 0) and its sideways drag picks the
    /// lane; units are launched one by one from its outer ring into the assault field (still the kit's runner pool
    /// until RT-6t.7). The whole world lives in one scene: changing level re-places preallocated objects, never
    /// creates them.
    /// RT-7: the rewarded uses of GDD 7.2 (double the coins on the result, continue once per level after the army
    /// falls in the assault; both optional, gain written on the button, a clear NO THANKS), the interstitial
    /// between levels (off by configuration, D6), the daily reward on the home screen (D5), the privacy options
    /// entry point (UMP) and the minimum measurement events (D4, no SDK yet).
    /// </summary>
    // After the crowd moves (RunCrowd, -50) and before the swarm schedules its frame (0): counts and restarts made here are
    // drawn this same frame.
    [DefaultExecutionOrder(-40)]
    public sealed class ClaybreakFlow : RunPhaseSource
    {
        private const string RunHint = "DRAG TO PICK A GATE";
        private const string AssaultHint = "DRAG TO AIM - HOLD TO LAUNCH";
        // The device gate streams specials for as long as it runs (never written anywhere).
        private const int DeviceGateSpecials = 1_000_000;
        private const float WonResultDelay = 1.5f;
        private const float LostResultDelay = 0.8f;
        // D40: on the result screen the giant (or the sad leader) stands on the upper part, its feet this share of the screen
        // from the top, above the result card.
        private const float ResultGroundFromTop = VictoryShowcase.ResultGroundFromTop;
        // D40 device gate: the victory build replays this often with the army at its cap.
        private const float VictoryLoopSeconds = 4f;
        // D40.2: the opening close-up of the dressed leader lasts this long unless a tap skips it (after IntroSkipAfter, so
        // the PLAY tap itself does not).
        public const float IntroSeconds = 1.5f;
        private const float IntroSkipAfter = 0.2f;
        // Boss rule "overheat": each fallen floor makes the cannon and the sweeper this much quicker.
        private const float OverheatFactor = 0.75f;
        // The device-gate run loops back to the start this far before the tower (the scenery and the tower stay ahead).
        private const float RunGateTowerGap = 10f;
        // RT-6t.18: the units an obstacle kills are summed into one floating "-n" at most this often (s).
        private const float ObstacleLossInterval = 0.3f;
        // The obstacle lab (RT-6t.18) is asked for with this boolean intent extra (adb shell am start ... --ez obstacleLab true).
        private const string ObstacleLabExtra = "obstacleLab";
        // A trap never met is announced when the crowd is this close (m): it is on screen and still avoidable.
        private const float NewObstacleDistance = 24f;
        // The assault's notices wait for the camera to settle on the tower (s).
        private const float AssaultNewsDelay = 0.8f;
        private const float PointerLift = 2f;

        [SerializeField] private ClaybreakCatalog catalog;
        [Tooltip("Device-gate level per catalog world (300 units in flight, every defense at its limit, the world's heaviest tower, its scenery). Development and measurement builds pick it with `--ez stress true [--ei world N]` (N from 1); `--ez run true` measures its run instead (the crowd at its cap, looping, RT-6t.4).")]
        [SerializeField] private ClaybreakLevel[] stressLevels = new ClaybreakLevel[0];
        [SerializeField] private bool useStressLevelInEditor;
        [SerializeField, Min(1)] private int stressWorldInEditor = 1;
        [SerializeField] private WorldScenery scenery;
        [SerializeField] private ClaybreakTheme theme;
        [SerializeField] private Renderer track;
        [SerializeField] private RunCrowd crowd;
        [Tooltip("The camera rig's fixed shot of the assault (RT-6t.7): lanes, defenses and tower from behind the firing line.")]
        [SerializeField] private SwarmCameraShot assaultShot;
        [Tooltip("The assault shot of a boss level (higher and farther back: the boss tower is taller).")]
        [SerializeField] private SwarmCameraShot bossAssaultShot;
        [SerializeField] private RunGateCourse gates;
        [Tooltip("The run's obstacles (RT-6t.18), placed from each level's list.")]
        [SerializeField] private RunObstacleCourse obstacles;
        [Tooltip("The obstacle lab (RT-6t.18): one level with every obstacle kind, played in a loop without saving when the game is started with `--ez obstacleLab true`.")]
        [SerializeField] private ClaybreakLevel obstacleLab;
        [SerializeField] private AssaultField field;
        [SerializeField] private AssaultTower tower;
        [SerializeField] private CannonDefense cannon;
        [SerializeField] private ClaybreakHud hud;
        [SerializeField] private ClaybreakScreens screens;
        [Tooltip("The notice of a challenge the player has never met (once per save).")]
        [SerializeField] private MechanicCallout callouts;
        [Tooltip("The first level's tutorial: the hand that shows a gesture the save has not learned.")]
        [SerializeField] private GestureTutor tutor;
        [SerializeField] private Transform firingLine;
        [SerializeField] private Transform laneMarker;
        [SerializeField] private GameAudio gameAudio;
        [SerializeField] private FrameRateGovernor frameRateGovernor;
        [SerializeField] private ClaybreakMonetization monetization;
        [SerializeField] private ClaybreakAds ads;
        [Tooltip("RT-6v3.4b: the crowd's face, told what happens (gates, obstacles, the assault, the level's end).")]
        [SerializeField] private CrowdFace face;
        [Tooltip("D40: the victory build and the defeat pose (the leader and the skin on show at the end of a level).")]
        [SerializeField] private VictoryShowcase showcase;
        [Tooltip("D40: the camera while the survivors build the giant (looks at the giant's middle).")]
        [SerializeField] private SwarmCameraShot victoryBuildShot;
        [Tooltip("D40: the camera on the result screen: the giant above the card.")]
        [SerializeField] private SwarmCameraShot victoryResultShot;
        [Tooltip("D40: the camera at a defeat: the leader alone above the card.")]
        [SerializeField] private SwarmCameraShot defeatShot;
        [Tooltip("D40.2: the opening close-up: in front of the leader, looking at it and the army behind.")]
        [SerializeField] private SwarmCameraShot introShot;
        [Tooltip("D42.3: the three panels of the rescue, played before the first run on this device.")]
        [SerializeField] private OpeningStory opening;
        [Tooltip("D40.3: the fitting room camera (off until the shop shows the fitting room), drawing into the card's texture.")]
        [SerializeField] private Camera fittingCamera;

        private IAdGateway adGateway;
        private bool continueUsed;
        private int continueUnits;
        private bool continueAdPending;
        private bool resultBonusTaken;
        private bool resultAdOffered;
        private bool leavingResult;

        private Progression progression;
        private LevelOutcome lastOutcome;
        private string lastDetail;
        private string lastNext;
        private ClaybreakLevel activeLevel;
        private FlowState state = FlowState.Menu;
        private bool deviceGate;
        private bool deviceGateRun;
        private bool deviceGateVictory;
        private bool intro;
        private bool story;
        private bool fitting;
        private int trialIndex = -1;
        private ShopTab trialTab;
        private bool introPending = true;
        private string introLook;
        private bool obstacleLabMode;
        private readonly List<int> newObstacles = new List<int>(MechanicNews.Count);
        private readonly List<Mechanic> newDefenses = new List<Mechanic>(MechanicNews.Count);
        private int pendingLoss;
        private float lossTimer;
        private int deviceGateWorld;
        private bool resultShown;
        private float launchCredit;
        private int autoLane;
        private int launches;
        private readonly UnitType[] loadout = new UnitType[ClaybreakCatalog.MaximumLoadoutSlots];
        private readonly int[] specials = new int[ClaybreakCatalog.MaximumLoadoutSlots];
        private int loadoutCount;
        private int nextSpecialSlot;
        private RunLoadout runLoadout = RunLoadout.None;
        private int armyAtLine;
        private float holdTime;
        private float dragged, dragFrom;
        private bool dragging, teaching;
        private Gesture teachingGesture;

        /// <summary>The gesture the tutorial's hand is teaching right now, if any (tests).</summary>
        public bool Teaching(Gesture gesture) => teaching && teachingGesture == gesture;
        private float stateTime;
        private float levelTime;
#if DEVELOPMENT_BUILD || RELEASE_MEASUREMENT
        private float nextDevLog;
#endif
        private bool configured;

#if UNITY_EDITOR
        /// <summary>Editor only (PlayMode tests): the next flow to start runs the device-gate level.</summary>
        public static bool EditorUsesDeviceGateLevel { get; set; }

        /// <summary>Editor only (PlayMode tests): the device-gate level measures its run (the crowd at its cap, looping).</summary>
        public static bool EditorUsesDeviceGateRun { get; set; }

        /// <summary>
        /// Editor only (PlayMode tests): the level opens on the dressed leader (D40.2) also when a test presses PLAY by itself
        /// (<see cref="EditorStartsWithoutTap"/>); without it those tests start running at once, as before.
        /// </summary>
        public static bool EditorPlaysIntro { get; set; }

        /// <summary>Editor only (PlayMode tests): lets the opening story play in the Editor (it never does otherwise).</summary>
        public static bool EditorPlaysOpening { get; set; }

        /// <summary>Editor only (PlayMode tests): lets a victory after the first play its short show (the Editor plays the full one otherwise).</summary>
        public static bool EditorShortensVictory { get; set; }

        /// <summary>Editor only (PlayMode tests): the device-gate level measures the victory build (D40) in a loop, the army at its cap.</summary>
        public static bool EditorUsesDeviceGateVictory { get; set; }

        /// <summary>Editor only (PlayMode tests): the world (from 1) whose device-gate level runs.</summary>
        public static int EditorDeviceGateWorld { get; set; } = 1;

        /// <summary>Editor only (PlayMode tests): the next flow presses PLAY by itself.</summary>
        public static bool EditorStartsWithoutTap { get; set; }

        /// <summary>Editor only (PlayMode tests): the next flow plays the obstacle lab (RT-6t.18) in a loop.</summary>
        public static bool EditorUsesObstacleLab { get; set; }

        /// <summary>Editor only (PlayMode tests): the save is not read nor written.</summary>
        public static bool EditorUsesFreshSave { get; set; }

        /// <summary>Editor only (PlayMode tests): stands in for the scene's ads (the SDK has no ads in the Editor).</summary>
        public static IAdGateway EditorAds { get; set; }

        /// <summary>Editor only (PlayMode tests): stands in for the in-app review bridge (it does nothing in the Editor).</summary>
        public static IReviewPrompt EditorReview { get; set; }
#endif

        // Growth plan F5: the in-app review request, asked when NEXT is tapped after a win (ClaybreakReview).
        private IReviewPrompt reviewPrompt;
        private bool reviewWaiting;
        private float reviewWait;

        public FlowState State => state;
        public AssaultField Field => field;
        public RunCrowd Crowd => crowd;
        public RunGateCourse Gates => gates;
        public RunObstacleCourse Obstacles => obstacles;

        /// <summary>True when this session plays the obstacle lab (RT-6t.18) instead of the player's levels.</summary>
        public bool PlaysObstacleLab => obstacleLabMode;
        public ClaybreakHud Hud => hud;

        /// <summary>The end-of-level show (D40): the victory build and the defeat pose.</summary>
        public VictoryShowcase Showcase => showcase;

        /// <summary>D40.3: true while the shop's fitting room shows the leader (its camera on).</summary>
        public bool FittingRoomOn => fitting;

        /// <summary>D40.3: the fitting room camera (tests render it by hand: batchmode draws no camera by itself).</summary>
        public Camera FittingCamera => fittingCamera;

        /// <summary>D40.3: the shop row tried on now (-1 = none).</summary>
        public int TrialIndex => trialIndex;

        /// <summary>True while the level opens on the dressed leader (D40.2): the run waits.</summary>
        public bool InIntro => intro;

        /// <summary>True when the device gate measures the victory build (D40), replayed with the army at its cap.</summary>
        public bool MeasuresVictory => deviceGate && deviceGateVictory;

        /// <summary>True when the device gate measures the run (the crowd loops at its cap and never reaches the assault).</summary>
        public bool MeasuresRun => deviceGate && deviceGateRun;
        public CannonDefense Cannon => cannon;
        public AssaultTower Tower => tower;
        public ClaybreakLevel ActiveLevel => activeLevel;
        public Progression Progress => progression;
        public ClaybreakScreens Screens => screens;
        public WorldScenery Scenery => scenery;
        private ClaybreakLevel StressLevel => stressLevels[deviceGateWorld];
        public RunLoadout ActiveLoadout => runLoadout;
        public int LoadoutCount => loadoutCount;
        public LevelOutcome LastOutcome => lastOutcome;

        /// <summary>Special units still in the army (all loadout slots).</summary>
        public int Specials
        {
            get
            {
                int total = 0;
                for (int i = 0; i < loadoutCount; i++)
                {
                    total += specials[i];
                }

                return total;
            }
        }

        public override RunPhase CurrentPhase
        {
            get
            {
                switch (state)
                {
                    case FlowState.Menu: return RunPhase.Menu;
                    case FlowState.Won: return RunPhase.Won;
                    case FlowState.Lost: return RunPhase.Lost;
                    default: return RunPhase.Playing;
                }
            }
        }

        private void Start()
        {
            ApplyMeasurementExtras();
            deviceGate = PickDeviceGate(out deviceGateWorld, out deviceGateRun);
            deviceGateVictory = deviceGate && !deviceGateRun && PickDeviceGateVictory();
            obstacleLabMode = !deviceGate && PickObstacleLab();
            if (!Configure(out string error))
            {
                Debug.LogError("[Claybreak] The game cannot start: " + error, this);
                enabled = false;
                return;
            }

            configured = true;
            RunLoadout ready = progression.Loadout;
            Debug.Log($"[Claybreak] Ready: {catalog.Worlds.Count} world(s), {progression.World.WorldName}, next {progression.CurrentLevel.name}, "
                + $"coins {progression.Save.coins}, stars {progression.TotalStars}, army +{ready.StartingArmy}, damage x{ready.DamageMultiplier:0.##}, "
                + $"gates +{ready.GateBonus}, launch x{ready.LaunchRateMultiplier:0.##}, loadout [{string.Join(", ", progression.Save.loadout)}], "
                + $"skin {progression.Skin.id}, crowd cap {crowd.MaximumArmy} (shape {progression.Shape.id}), units in flight {field.FlightCapacity}"
                + (deviceGate ? $", DEVICE GATE world {deviceGateWorld + 1} {(deviceGateRun ? "RUN" : deviceGateVictory ? "VICTORY build" : "assault")} (maximum loadout)" : string.Empty) + ".", this);
            if (deviceGate)
            {
#if DEVELOPMENT_BUILD || RELEASE_MEASUREMENT
                // RT-8: the gate is measured with sound, music and vibration on, whatever the phone had saved.
                GameAudio.SetSoundMuted(false);
                GameAudio.SetMusicMuted(false);
                GameHaptics.SetEnabled(true);
#endif
                StartLevel(StressLevel);
            }
            else if (obstacleLabMode)
            {
                // No session, metrics nor save: the lab is a test bench for the obstacles (played with the player's loadout).
                Debug.Log("[Claybreak] OBSTACLE LAB: the obstacle level loops; nothing is saved.", this);
                StartLevel(obstacleLab);
            }
            else
            {
                StartSession();
                ShowMenu();
            }
        }

        // First launch day (D1/D7) and the session event; it waits for the consent answer before leaving the device (D4, D21).
        private void StartSession()
        {
            ClaybreakMetrics.Install();
            int today = DailyReward.Today();
            progression.RecordFirstDay(today);
            WriteSave();
            PlayerMetrics.SessionStarted(DailyReward.DaysSinceInstall(progression.Save, today));
        }

        private bool Configure(out string error)
        {
            if (catalog == null || stressLevels == null || scenery == null || theme == null || track == null || crowd == null
                || assaultShot == null || bossAssaultShot == null || gates == null || obstacles == null || obstacleLab == null || field == null
                || tower == null || cannon == null || hud == null || screens == null
                || firingLine == null || laneMarker == null || gameAudio == null || frameRateGovernor == null
                || monetization == null || ads == null || face == null
                || showcase == null || victoryBuildShot == null || victoryResultShot == null || defeatShot == null
                || introShot == null || fittingCamera == null)
            {
                error = "a scene reference is missing (rebuild the scene with Claybreak > Build Scene).";
                return false;
            }

            if (!crowd.TryValidate(out error) || !theme.TryValidate(out error))
            {
                return false;
            }

            error = face.Validate() ?? showcase.Validate() ?? (callouts == null ? "ClaybreakFlow needs the mechanic callout." : callouts.Validate())
                ?? (tutor == null ? "ClaybreakFlow needs the gesture tutor." : tutor.Validate());
            if (error != null)
            {
                return false;
            }

            if (!obstacles.TryInitialize(crowd.MaximumArmy, out error))
            {
                return false;
            }

            if (!field.Initialize(track, theme))
            {
                error = "the assault field did not configure (see the log above).";
                return false;
            }

            if (!catalog.TryValidate(crowd.MaximumArmy, field.FlightCapacity, out error) || !tower.TryValidate(out error)
                || !scenery.TryValidate(catalog.Worlds.Count, out error) || !monetization.TryValidate(out error))
            {
                return false;
            }

            if (stressLevels.Length != catalog.Worlds.Count)
            {
                error = $"one device-gate level per world is expected ({stressLevels.Length} for {catalog.Worlds.Count}).";
                return false;
            }

            foreach (ClaybreakLevel stress in stressLevels)
            {
                if (stress == null || !stress.TryValidate(crowd.MaximumArmy, field.FlightCapacity, out error))
                {
                    error = "device-gate level: " + (error ?? "missing");
                    return false;
                }
            }

            if (!obstacleLab.TryValidate(crowd.MaximumArmy, field.FlightCapacity, out error))
            {
                error = "obstacle lab: " + error;
                return false;
            }

            deviceGateWorld = Mathf.Clamp(deviceGateWorld, 0, stressLevels.Length - 1);

            progression = new Progression(catalog, LoadSave());
            UseShape(progression.Shape);
            DressArmy(progression.WorldIndex);
            gameAudio.Configure(this, theme.Audio);
            ClaybreakSfx.Configure(theme.Audio);
            frameRateGovernor.Configure(this);

            gates.GateCrossed += OnGateCrossed;
            gates.CratePicked += OnCratePicked;
            tower.Destroyed += OnTowerDestroyed;
            tower.FloorFallen += OnFloorFallen;
            tower.BlockDropped += OnBlockDropped;
            field.Shield.Fallen += OnShieldFallen;
            crowd.ArmyChanged += hud.SetArmy;
            screens.PlayPressed += () => StartLevel(progression.CurrentLevel);
            screens.ShopPressed += () => screens.ShowShop(progression);
            screens.WorldsPressed += () => screens.ShowWorlds(progression);
            screens.BackPressed += ShowMenu;
            screens.ShopItemPressed += OnShopItem;
            screens.WorldPressed += OnWorld;
            screens.PrimaryPressed += OnPrimary;
            screens.HomePressed += ShowMenu;
            screens.DailyPressed += OnDaily;
            screens.PrivacyPressed += () => adGateway.ShowPrivacyOptions();
            screens.SetPrivacyPolicyUrl(monetization.PrivacyPolicyUrl);
            screens.ResultAdPressed += OnResultAd;
            screens.ResultUpgradePressed += OnResultUpgrade;
            screens.PowerUpPressed += OnPowerUp;
            screens.ContinueAdPressed += OnContinueAd;
            screens.ContinueDeclined += OnContinueDeclined;
            adGateway = ads;
#if UNITY_EDITOR
            adGateway = EditorAds ?? adGateway;
#endif
            reviewPrompt = ClaybreakReview.Create();
#if UNITY_EDITOR
            reviewPrompt = EditorReview ?? reviewPrompt;
#endif
            adGateway.Changed += OnAdsChanged;
            error = null;
            return true;
        }

        private static bool PickDeviceGateVictory()
        {
#if UNITY_EDITOR
            return EditorUsesDeviceGateVictory;
#elif (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID
            try
            {
                using AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
                return intent.Call<bool>("getBooleanExtra", "victory", false);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Claybreak] Could not read the victory extra: " + exception.Message);
                return false;
            }
#else
            return false;
#endif
        }

        private bool PickDeviceGate(out int world, out bool run)
        {
#if UNITY_EDITOR
            world = (EditorUsesDeviceGateLevel ? EditorDeviceGateWorld : stressWorldInEditor) - 1;
            run = EditorUsesDeviceGateLevel && EditorUsesDeviceGateRun;
            return EditorUsesDeviceGateLevel || useStressLevelInEditor;
#elif (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID
            return ReadStressExtra(out world, out run);
#else
            world = 0;
            run = false;
            return false;
#endif
        }

        // RT-6t.18: the obstacle lab. Read in every build (the user plays it on the installed game): only a launch with the
        // extra (adb) asks for it, and the lab neither saves nor sends anything.
        private static bool PickObstacleLab()
        {
#if UNITY_EDITOR
            return EditorUsesObstacleLab;
#elif UNITY_ANDROID
            try
            {
                using AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
                return intent.Call<bool>("getBooleanExtra", ObstacleLabExtra, false);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Claybreak] Could not read the obstacle lab extra: " + exception.Message);
                return false;
            }
#else
            return false;
#endif
        }

        // Development and measurement builds: `--ei fps N` lifts the frame rate cap and attaches the kit's frame timing
        // probe ([DevTiming] CPU/GPU per window); `--ei profileAt S [--ei profileSeconds N]` records a profiler log. The
        // kit's per-unit crowd did this until RT-6t.4; the game owns it now. Release builds compile it to nothing.
        private void ApplyMeasurementExtras()
        {
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
                int frameRate = intent.Call<int>("getIntExtra", "fps", 0);
                if (frameRate <= 0)
                {
                    return;
                }

                FrameRateGovernor.ExternallyControlled = true;
                Application.targetFrameRate = frameRate;
                JungleDegree.StudioKit.Crowd.DevFrameTimingProbe probe = gameObject.AddComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>(); // load-time: measurement probe, once per scene (rule 2.2.1)
                int profileAt = intent.Call<int>("getIntExtra", "profileAt", -1);
                if (profileAt >= 0)
                {
                    probe.ConfigureProfileCapture(profileAt, Mathf.Max(1, intent.Call<int>("getIntExtra", "profileSeconds", 5)));
                }

                Debug.Log($"[Claybreak] Measurement: target frame rate {frameRate}, frame timing probe on.", this);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Claybreak] Could not read the measurement extras: " + exception.Message);
            }
#endif
        }

#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
        // Development builds only: `adb shell am start ... --ez stress true [--ei world N] [--ez run true]` runs the
        // device-gate level of world N (from 1; default 1), its assault or (run) its run.
        private static bool ReadStressExtra(out int world, out bool run)
        {
            world = 0;
            run = false;
            try
            {
                using AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
                world = intent.Call<int>("getIntExtra", "world", 1) - 1;
                run = intent.Call<bool>("getBooleanExtra", "run", false);
                return intent.Call<bool>("getBooleanExtra", "stress", false);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[Claybreak] Could not read the stress extra: " + exception.Message);
                return false;
            }
        }
#endif

        // The device gate always runs the maximum loadout (RT-5) and never reads nor writes the player's save.
        private SaveData LoadSave()
        {
            if (deviceGate)
            {
                return Progression.MaximumLoadout(catalog);
            }
#if UNITY_EDITOR
            if (EditorUsesFreshSave)
            {
                return new SaveData();
            }
#endif
            return SaveStore.Load();
        }

        private void WriteSave()
        {
#if UNITY_EDITOR
            if (EditorUsesFreshSave)
            {
                return;
            }
#endif
            // The device gate and the obstacle lab never write the player's save.
            if (!deviceGate && !obstacleLabMode)
            {
                SaveStore.Save(progression.Save);
            }
        }

        // ---------- screens ----------

        private void ShowMenu()
        {
            PrepareLevel(progression.CurrentLevel);
            hud.Show(false);
            screens.ShowHome(progression);
            int today = DailyReward.Today();
            screens.SetDaily(!deviceGate && progression.CanClaimDaily(today)
                ? DailyReward.NextAmount(progression.Save, monetization.DailyRewards) : 0);
            screens.SetPrivacyVisible(adGateway.PrivacyOptionsRequired);
            Enter(FlowState.Menu);
        }

        private void OnDaily()
        {
            if (state != FlowState.Menu || deviceGate
                || !progression.TryClaimDaily(DailyReward.Today(), monetization.DailyRewards, out int coins))
            {
                return;
            }

            GameAudio.Play(GameSound.AdReward);
            WriteSave();
            Debug.Log($"[Claybreak] Daily reward: +{coins} coins (claim {progression.Save.dailyClaims}), total {progression.Save.coins}.", this);
            ShowMenu();
        }

        // ---------- rewarded and interstitial (RT-7) ----------

        private void OnAdsChanged()
        {
            if (state == FlowState.Menu)
            {
                screens.SetPrivacyVisible(adGateway.PrivacyOptionsRequired);
            }

            RefreshResultAd();
        }

        private bool OnResult => (state == FlowState.Won || state == FlowState.Lost) && resultShown;

        // Double the coins of the level: offered only on a result that paid coins, once, and only when an ad is loaded.
        private void RefreshResultAd()
        {
            if (!OnResult)
            {
                return;
            }

            bool offer = !deviceGate && monetization.DoubleCoins && !resultBonusTaken && !leavingResult && lastOutcome.Coins > 0
                && adGateway.RewardedReady;
            screens.SetResultAd(offer ? $"WATCH AD:  x2 COINS  +{UiIcons.Coins(lastOutcome.Coins)}" : null);
            if (offer && !resultAdOffered)
            {
                resultAdOffered = true;
                PlayerMetrics.RewardedAd(ClaybreakMetrics.DoubleCoinsPlacement, PlayerMetrics.Offered);
            }
        }

        private void OnResultAd()
        {
            if (!OnResult || resultBonusTaken || leavingResult)
            {
                return;
            }

            resultBonusTaken = true;
            screens.SetResultAd(null);
            PlayerMetrics.RewardedAd(ClaybreakMetrics.DoubleCoinsPlacement, PlayerMetrics.Accepted);
            ShowRewarded(earned =>
            {
                PlayerMetrics.RewardedAd(ClaybreakMetrics.DoubleCoinsPlacement, earned ? PlayerMetrics.Earned : PlayerMetrics.NotEarned);
                if (!earned)
                {
                    resultBonusTaken = false;
                    RefreshResultAd();
                    return;
                }

                progression.GrantBonusCoins(lastOutcome.Coins);
                WriteSave();
                hud.SetCoins(progression.Save.coins);
                screens.SetResultReward($"+{UiIcons.Coins(lastOutcome.Coins * 2)}  (x2)");
                screens.SetResultUpgrade(progression, !lastOutcome.Won);
                GameAudio.Play(GameSound.AdReward);
                Debug.Log($"[Claybreak] Rewarded: coins doubled (+{lastOutcome.Coins}), total {progression.Save.coins}.", this);
            });
        }

        // Continue: the army fell in the assault; offered once per level, only with an ad loaded and a real army.
        // Without a loaded ad the defeat screen comes straight away (RETRY one tap away, GDD 3): never offer what
        // cannot play (T-RT7-3). The log says why no offer was made (T-ANUNCIO-2: diagnosis on the phone).
        private bool TryOfferContinue()
        {
            string skipped = ContinueSkipReason();
            if (skipped != null)
            {
                Debug.Log($"[Claybreak] Continue not offered: {skipped}.", this);
                return false;
            }

            continueUsed = true;
            continueUnits = Mathf.Min(monetization.ContinueArmy(armyAtLine), crowd.MaximumArmy);
            Enter(FlowState.ContinueOffer);
            return true;
        }

        // Null when the continue can be offered; otherwise the first rule that refuses it.
        private string ContinueSkipReason()
        {
            if (deviceGate || obstacleLabMode)
            {
                return "measurement or obstacle lab level";
            }

            if (!monetization.ContinueOnce)
            {
                return "continue is off in the monetization settings";
            }

            if (continueUsed)
            {
                return "already used in this level";
            }

            if (armyAtLine < monetization.ContinueMinimumArmy)
            {
                return $"army at the line {armyAtLine} < {monetization.ContinueMinimumArmy}";
            }

            return adGateway.RewardedReady ? null : "no rewarded ad loaded (see the ads log)";
        }

        private void OnContinueAd()
        {
            // One ad per offer: a second tap before the ad covers the screen must not end the offer while the
            // first ad plays (its reward would then be lost).
            if (state != FlowState.ContinueOffer || continueAdPending)
            {
                return;
            }

            continueAdPending = true;
            PlayerMetrics.RewardedAd(ClaybreakMetrics.ContinuePlacement, PlayerMetrics.Accepted);
            ShowRewarded(earned =>
            {
                continueAdPending = false;
                if (state != FlowState.ContinueOffer)
                {
                    return;
                }

                PlayerMetrics.RewardedAd(ClaybreakMetrics.ContinuePlacement, earned ? PlayerMetrics.Earned : PlayerMetrics.NotEarned);
                if (earned)
                {
                    ResumeAssault();
                }
                else
                {
                    Enter(FlowState.Lost);
                }
            });
        }

        private void OnContinueDeclined()
        {
            if (state == FlowState.ContinueOffer && !continueAdPending)
            {
                Enter(FlowState.Lost);
            }
        }

        // Back to the firing line with the units of the continue; the tower keeps its damage, the stars still count
        // the army that first reached the line.
        private void ResumeAssault()
        {
            screens.HideAll();
            hud.Show(true);
            crowd.SetArmy(continueUnits);
            crowd.Steering = true;
            face.ResetFace();
            face.Trigger(FaceEvent.Assault);
            state = FlowState.Assault;
            stateTime = 0f;
            launchCredit = 0f;
            holdTime = 0f;
            field.Running = true;
            cannon.Armed = activeLevel.CannonEnabled;
            laneMarker.gameObject.SetActive(true);
            hud.Banner("BACK IN THE FIGHT!");
            Debug.Log($"[Claybreak] Continue: +{continueUnits} units at the firing line.", this);
            RaisePhaseChanged(CurrentPhase);
        }

        private void ShowRewarded(Action<bool> earned)
        {
            gameAudio.SetExternalPause(true);
            adGateway.ShowRewarded(result =>
            {
                gameAudio.SetExternalPause(false);
                earned(result);
            });
        }

        // Shop rows: buy, equip or wear (ShopTab says which list the index belongs to).
        private void OnShopItem(ShopTab tab, int index)
        {
            if (state != FlowState.Menu)
            {
                return;
            }

            // D40.3: a paint or hat not owned is tried on first (the fitting room shows it); tapping it again buys it.
            if (FittingRoom.Shows(tab))
            {
                bool owned = tab == ShopTab.Skins ? progression.IsSkinOwned(index) : progression.IsShapeOwned(index);
                if (!owned && (trialTab != tab || trialIndex != index))
                {
                    TryOn(tab, index);
                    return;
                }
            }

            bool changed;
            bool bought;
            switch (tab)
            {
                case ShopTab.Upgrades:
                    changed = bought = progression.TryBuyUpgrade(index);
                    break;
                case ShopTab.Units:
                    bought = progression.TryBuyUnit(index);
                    changed = bought || progression.TryToggleUnit(index);
                    break;
                case ShopTab.Skins:
                    bought = progression.TryBuySkin(index);
                    // The level prepared below dresses the army in the new color.
                    changed = bought || progression.TryWearSkin(index);
                    break;
                default:
                    // RT-6t.20 (D31 A): a shape bought is worn at once; the crowd behind the menu changes shape and hop now
                    // (a mesh reference swap, nothing created).
                    bought = progression.TryBuyShape(index);
                    changed = bought || progression.TryWearShape(index);
                    if (changed)
                    {
                        UseShape(progression.Shape);
                    }

                    break;
            }

            if (!changed)
            {
                return;
            }

            GameAudio.Play(bought ? GameSound.Coin : GameSound.ButtonClick);
            ClearTrial();
            WriteSave();
            Debug.Log($"[Claybreak] Shop: {tab} #{index} {(bought ? "bought" : "toggled")}; coins {progression.Save.coins}, "
                + $"loadout [{string.Join(", ", progression.Save.loadout)}], skin {progression.Save.skin}, shape {progression.Save.shape}.", this);
            PrepareLevel(progression.CurrentLevel);
            screens.ShowShop(progression);
        }

        private void OnWorld(int index)
        {
            if (state == FlowState.Menu && progression.TrySelectWorld(index))
            {
                WriteSave();
                ShowMenu();
            }
        }

        // The army's color in the world shown (RT-6t.6a: the default skin wears the world's palette color, any other skin
        // its own): the run crowd wears it as its tint and the assault's plain units as theirs (RT-6t.7, per instance).
        // The leader wears the crowd's color (universo-bibopzi: its outline color follows from it; the crown in the world's UI
        // accent is gone).
        private void DressArmy(int world)
        {
            Color color = progression.CrowdColorIn(world);
            crowd.Wear(color);
            field.Wear(color);
            // D39 = B: a paint also colors the parts (spring or accessory, hands, feet, gear) of every unit, leader and flyer
            // (the crowd material's accent); the world color keeps their own orange.
            Color parts = progression.PartsColorIn(world);
            if (parts.a > 0f)
            {
                ToonVinylAccent.Wear(parts);
            }
            else
            {
                ToonVinylAccent.Clear();
            }
            ToonPalette palette = catalog.Worlds[world].world.Look.palette;
            if (palette != null)
            {
                obstacles.Dress(palette.Defense);
            }
        }

        // The crowd shape worn (bought in the shop, RT-6t.20), with its hop, in the run and in the assault alike (RT-6t.7).
        private void UseShape(CrowdShapeOption shape)
        {
            crowd.UseShape(shape);
            field.UseShape(shape);
            obstacles.UseShape(shape);
        }

        // A falling tower floor throws units off where each block stood (the crowd's ballistic death).
        private void OnBlockDropped(Vector3 position)
        {
            field.ThrowOff(position, AssaultTower.UnitsPerBlock);
        }

        // The result card's one-tap upgrade (user, 2026-12-03): the cheapest next step, bought where the player feels the need.
        // The next level started from here is prepared with the new loadout.
        private void OnResultUpgrade()
        {
            if (!OnResult || leavingResult || deviceGate)
            {
                return;
            }

            int track = progression.CheapestUpgrade;
            if (!progression.TryBuyUpgrade(track))
            {
                return;
            }

            GameAudio.Play(GameSound.Coin);
            WriteSave();
            hud.SetCoins(progression.Save.coins);
            screens.SetResultUpgrade(progression, !lastOutcome.Won);
            Debug.Log($"[Claybreak] Result card: upgrade #{track} bought; coins {progression.Save.coins}.", this);
        }

        // POWER UP after a lost level: the menu state with the shop open on UPGRADES (its back button leads home).
        private void OnPowerUp()
        {
            if (!OnResult || leavingResult)
            {
                return;
            }

            ShowMenu();
            screens.ShowUpgrades(progression);
        }

        private void OnPrimary()
        {
            if (!OnResult || leavingResult)
            {
                return;
            }

            // After a win the progress already points at the next level; after a loss, the same one. Between two
            // levels after a win the interstitial may show (growth plan F9 = B: ClaybreakInterstitial; never right after a
            // rewarded ad the player chose to watch on this result). The review request (growth plan F5) takes that place
            // when it is due: never both on one tap.
            if (!lastOutcome.Won)
            {
                StartLevel(progression.CurrentLevel);
                return;
            }

            if (TryRequestReview())
            {
                return;
            }

            if (resultBonusTaken)
            {
                StartLevel(progression.CurrentLevel);
                return;
            }

            long now = InterstitialRules.NowUtc();
            if (deviceGate || !ClaybreakInterstitial.IsDue(progression.Save, now))
            {
                ClaybreakMetrics.InterstitialAd(InterstitialOutcome.NotDue);
                StartLevel(progression.CurrentLevel);
                return;
            }

            leavingResult = true;
            screens.SetResultAd(null);
            gameAudio.SetExternalPause(true);
            adGateway.ShowInterstitialIfDue(outcome =>
            {
                ClaybreakMetrics.InterstitialAd(outcome);
                if (outcome == InterstitialOutcome.Shown)
                {
                    ClaybreakInterstitial.RecordShown(progression.Save, InterstitialRules.NowUtc());
                    WriteSave();
                }

                gameAudio.SetExternalPause(false);
                StartLevel(progression.CurrentLevel);
            });
        }

        // Growth plan F5: Google Play's review card on NEXT after a win, when ClaybreakReview says it is due. The request is
        // counted in the save before the card is asked for; the next level starts when the flow calls back (the card shows
        // only for a Play Store install, so most calls come back at once) or after ClaybreakReview.CallbackTimeout.
        private bool TryRequestReview()
        {
            int today = DailyReward.Today();
            if (deviceGate || obstacleLabMode || reviewWaiting || !ClaybreakReview.IsDue(progression.Save, today))
            {
                return false;
            }

            ClaybreakReview.Record(progression.Save, today);
            WriteSave();
            leavingResult = true;
            reviewWaiting = true;
            reviewWait = 0f;
            screens.SetResultAd(null);
            gameAudio.SetExternalPause(true);
            Debug.Log($"[Claybreak] Review requested ({progression.Save.reviewAsks} of {ClaybreakReview.Policy.MaximumAsks}).", this);
            reviewPrompt.Request(FinishReview);
            return true;
        }

        private void FinishReview()
        {
            if (!reviewWaiting)
            {
                return;
            }

            reviewWaiting = false;
            gameAudio.SetExternalPause(false);
            if (OnResult)
            {
                StartLevel(progression.CurrentLevel);
            }
        }

        // Seconds in front only (a frame after the card is closed counts at most a tenth), so the card is never cut short.
        private void WaitForReview()
        {
            if (!reviewWaiting)
            {
                return;
            }

            reviewWait += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (reviewWait >= ClaybreakReview.CallbackTimeout)
            {
                Debug.LogWarning("[Claybreak] The review flow did not call back; going on.", this);
                FinishReview();
            }
        }

        // ---------- level ----------

        // Places the level (tower, defenses, gates, army) behind the menu, so the home screen shows it.
        private void PrepareLevel(ClaybreakLevel level)
        {
            activeLevel = level;
            bool played = !level.IsDeviceGateLevel;
            runLoadout = progression.Loadout;
            loadoutCount = progression.FillLoadout(loadout);
            int world = played ? progression.WorldIndex : deviceGateWorld;
            field.ConfigureLoadout(loadout, progression.CrowdColorIn(world), runLoadout.DamageMultiplier);
            int towerHealth = played ? progression.ScaleHealth(level.TowerHealth) : level.TowerHealth;
            int wallHealth = played ? progression.ScaleHealth(level.WallHealth) : level.WallHealth;
            int shieldHealth = played ? progression.ScaleHealth(level.ShieldHealth) : level.ShieldHealth;
            scenery.Apply(world, catalog.Worlds[world].world.Look);
            field.ResetField();
            DressArmy(world);
            field.Configure(level, track, wallHealth, shieldHealth, level.DamagePerUnit);
            tower.ResetTower(level.Tower, towerHealth, level.Floors);
            if (!cannon.Configure(level, field, tower.Muzzle)
                || !gates.Configure(level, track, played && loadoutCount > 0, runLoadout.GateBonus))
            {
                Debug.LogError("[Claybreak] The cannon or the run gates did not configure for " + level.name, this);
            }

            if (!obstacles.Configure(level, track.bounds.center.x, crowd.TrackHalfWidth))
            {
                Debug.LogError("[Claybreak] The run obstacles did not configure for " + level.name, this);
            }

            pendingLoss = 0;
            lossTimer = 0f;
            showcase.Clear();
            fitting = false;
            fittingCamera.enabled = false;
            crowd.FollowWithCamera();
            crowd.ResetRun(level.StartCount + (played ? runLoadout.StartingArmy : 0));
            for (int i = 0; i < specials.Length; i++)
            {
                specials[i] = played || i >= loadoutCount ? 0 : DeviceGateSpecials;
            }

            nextSpecialSlot = 0;
            launches = 0;
            holdTime = 0f;
            Vector3 line = firingLine.position;
            firingLine.position = new Vector3(line.x, line.y, level.FiringLineZ);
            Vector3 marker = laneMarker.position;
            laneMarker.position = new Vector3(marker.x, marker.y, level.FiringLineZ + laneMarker.localScale.z * 0.5f);
            laneMarker.gameObject.SetActive(false);
            hud.SetLevel(level.Title);
            hud.SetCoins(progression.Save.coins);
            hud.SetArmy(crowd.Army);
            hud.SetSpecials(0, false);
            hud.ClearBanner();
            levelTime = 0f;
        }

        private void StartLevel(ClaybreakLevel level)
        {
            PrepareLevel(level);
            continueUsed = false;
            continueAdPending = false;
            leavingResult = false;
            screens.HideAll();
            hud.Show(true);
            if (!deviceGate && !obstacleLabMode)
            {
                PlayerMetrics.LevelStarted(ClaybreakMetrics.LevelId(progression.World.WorldId, progression.LevelIndex),
                    progression.WorldIndex + 1, progression.LevelIndex + 1);
            }

            crowd.Speed = level.RunSpeed;
            crowd.Steering = true;
            intro = false;
            theme.SelectWorldMusic(progression.WorldIndex);
            ClaybreakSfx.Play(ClaybreakSfx.Cue.KeyWind);
            Debug.Log($"[Claybreak] Level '{level.name}' starts: army {crowd.Army}, {level.RunGates.Count} gate pairs, {level.Obstacles.Count} obstacles, "
                + $"tower {level.Tower} {tower.MaximumHealth} in {level.Floors} floor(s), projectile limit {level.MaximumProjectiles}, "
                + $"sweeper {(level.SweeperEnabled ? "on" : "off")}, wall {(level.WallEnabled ? "on" : "off")}.", this);
            Enter(FlowState.Run);
            if (MaybeBeginOpening())
            {
                return;
            }

            MaybeBeginIntro();
            if (!intro)
            {
                ShowRunNews();
            }
        }

        // D42.3 (D44 = A): the three panels of the rescue, before the first run on this device (and never on the gate, the
        // lab, or an Editor run that starts without a tap). The run waits for it.
        private bool MaybeBeginOpening()
        {
            story = false;
            if (deviceGate || obstacleLabMode || opening == null || !OpeningStory.Unseen)
            {
                return false;
            }
#if UNITY_EDITOR
            if (!EditorPlaysOpening)
            {
                return false;
            }
#endif

            story = true;
            crowd.Speed = 0f;
            crowd.Steering = false;
            opening.Play();
            return true;
        }

        private void EndOpening()
        {
            story = false;
            stateTime = 0f;
            crowd.Speed = activeLevel.RunSpeed;
            crowd.Steering = true;
            MaybeBeginIntro();
            if (!intro)
            {
                ShowRunNews();
            }
        }

        // The level's twist: a notice the first time the save meets it, its banner (D41.5c) every time after. The traps
        // never met are noted here and announced as the crowd reaches each one.
        private void ShowRunNews()
        {
            newObstacles.Clear();
            if (!AnnouncesNews)
            {
                return;
            }

            if (MechanicNews.TryOf(activeLevel.Twist, out Mechanic twist))
            {
                if (MechanicNews.Seen(progression.Save.seenMechanics, twist))
                {
                    hud.Banner(LevelDebuts.TwistBanner(activeLevel.Twist));
                }
                else
                {
                    Announce(twist, default, false);
                }
            }

            MechanicNews.UnseenObstacles(activeLevel, progression.Save.seenMechanics, newObstacles);
        }

        // Never on the gate or in the lab; the first level of the game teaches by its hints.
        private bool AnnouncesNews => !deviceGate && !obstacleLabMode && (progression.WorldIndex > 0 || progression.LevelIndex > 0);

        private void Announce(Mechanic mechanic, Vector3 point, bool pointed, float delay = 0f)
        {
            callouts.Announce(mechanic, point, pointed, delay);
            progression.Save.seenMechanics |= MechanicNews.Bit(mechanic);
            WriteSave();
        }

        private void AnnounceObstacleAhead(float z)
        {
            if (newObstacles.Count == 0 || newObstacles[0] >= obstacles.Count)
            {
                return;
            }

            ObstacleMotion.Pose pose = obstacles.PoseOf(newObstacles[0]);
            if (z >= pose.Hazard.z - NewObstacleDistance)
            {
                Announce(MechanicNews.Of(obstacles.PlacementOf(newObstacles[0]).kind), pose.Hazard + Vector3.up * PointerLift, true);
                newObstacles.RemoveAt(0);
            }
        }

        // The boss's rule (every time) and the defenses the save has never met, each with the arrow on it.
        private bool AnnounceAssault()
        {
            bool any = false;
            if (activeLevel.IsBoss)
            {
                bool shield = activeLevel.BossRule == BossRule.ShieldReturns && activeLevel.ShieldEnabled;
                callouts.AnnounceBoss(BossRules.Title, BossRules.Rule(activeLevel.BossRule), shield ? PointOf(Mechanic.Shield) : PointOf(Mechanic.Cannon),
                    AssaultNewsDelay);
                ClaybreakSfx.Play(ClaybreakSfx.Cue.Boss);
                any = true;
            }

            if (!AnnouncesNews)
            {
                return any;
            }

            MechanicNews.UnseenDefenses(activeLevel, progression.Save.seenMechanics, newDefenses);
            for (int i = 0; i < newDefenses.Count; i++)
            {
                Announce(newDefenses[i], PointOf(newDefenses[i]), true, AssaultNewsDelay);
            }

            return any || newDefenses.Count > 0;
        }

        private Vector3 PointOf(Mechanic defense)
        {
            switch (defense)
            {
                case Mechanic.Wall: return field.Wall.transform.position + Vector3.up * PointerLift;
                case Mechanic.Sweeper: return field.Sweeper.Arm.position + Vector3.up * PointerLift;
                case Mechanic.Shield: return field.Shield.Generator + Vector3.up * PointerLift;
                default: return tower.Muzzle.position;
            }
        }

        private void Update()
        {
            if (!configured)
            {
                return;
            }

            stateTime += Time.deltaTime;
            WaitForReview();
            if ((state == FlowState.Run && !intro) || state == FlowState.Assault)
            {
                levelTime += Time.deltaTime;
            }

            PoseTutor();
            switch (state)
            {
                case FlowState.Menu:
                    if (StartsWithoutTap && stateTime > 0.5f)
                    {
                        StartLevel(progression.CurrentLevel);
                        break;
                    }

                    UpdateFittingRoom();

                    break;
                case FlowState.Run:
                    // The hint line stays while the hand still teaches the drag; otherwise it goes after a moment.
                    if (stateTime > 2.5f && progression.LevelIndex == 0 && !teaching)
                    {
                        hud.SetHint(null);
                    }

                    WatchDrag();

                    if (story)
                    {
                        if (!opening.Playing)
                        {
                            EndOpening();
                        }

                        break;
                    }

                    if (intro)
                    {
                        if (stateTime >= IntroSeconds || (stateTime >= IntroSkipAfter && PointerInput.WasPressedThisFrame))
                        {
                            EndIntro();
                        }

                        break;
                    }

                    if (MeasuresVictory)
                    {
                        // D40 device gate: straight to the victory build with the army at its cap.
                        if (stateTime > 0.3f)
                        {
                            crowd.Speed = 0f;
                            crowd.SetArmy(crowd.MaximumArmy);
                            Enter(FlowState.Won);
                        }

                        break;
                    }

                    Vector3 center = crowd.Position;
                    int hit = obstacles.Track(crowd);
                    if (MeasuresRun)
                    {
                        // The device gate keeps the crowd at its cap on the track (the obstacles throw their kills out but the
                        // army stays): back to the start before the tower, the obstacles ready to hit the same slots again.
                        if (center.z >= activeLevel.TowerZ - RunGateTowerGap)
                        {
                            crowd.RestartRun();
                            obstacles.ClearMarks();
                        }

                        break;
                    }

                    if (!deviceGate && OnObstacleHit(hit))
                    {
                        break;
                    }

                    gates.Track(center);
                    AnnounceObstacleAhead(center.z);
                    crowd.Wind = activeLevel.Twist == LevelTwist.Wind && state == FlowState.Run ? LevelDebuts.WindAt(stateTime) : 0f;
                    if (state == FlowState.Run && center.z >= activeLevel.FiringLineZ)
                    {
                        Enter(FlowState.Assault);
                    }

                    break;
                case FlowState.Assault:
                    UpdateAssault();
                    break;
                case FlowState.Won:
                case FlowState.Lost:
                    if (MeasuresVictory)
                    {
                        if (stateTime >= VictoryLoopSeconds)
                        {
                            crowd.SetArmy(crowd.MaximumArmy);
                            stateTime = 0f;
                            BeginVictoryShow();
                        }

                        break;
                    }

                    if (!resultShown && state == FlowState.Won && showcase.Building)
                    {
                        FollowVictoryShow();
                    }

                    if (!resultShown && stateTime >= ResultDelay)
                    {
                        resultShown = true;
                        if (state == FlowState.Won && showcase.Building)
                        {
                            Frame(victoryResultShot, showcase.GiantGround);
                        }

                        if (deviceGate)
                        {
                            StartLevel(StressLevel);
                        }
                        else if (obstacleLabMode)
                        {
                            StartLevel(obstacleLab);
                        }
                        else
                        {
                            hud.Show(false);
                            screens.ShowResult(lastOutcome, lastDetail, progression.CurrentLevel.IsBoss, lastNext, progression.Catalog);
                            screens.SetResultUpgrade(progression, !lastOutcome.Won);
                            resultBonusTaken = false;
                            resultAdOffered = false;
                            RefreshResultAd();
                        }
                    }

                    break;
            }

            LogDeviceGateSample();
        }

        // The tutorial's hand: shown for a gesture this save has never done (never on the gate or in the lab).
        private void Teach(Gesture gesture)
        {
            if (!deviceGate && !obstacleLabMode && !GestureRules.Learned(progression.Save.gesturesLearned, gesture))
            {
                teaching = true;
                teachingGesture = gesture;
            }
        }

        // The hand steps aside while a notice card is up (they share the bottom of the screen) and comes back after it.
        private void PoseTutor()
        {
            bool show = teaching && !callouts.Showing;
            if (show == tutor.Showing)
            {
                return;
            }

            if (show)
            {
                tutor.Show(teachingGesture);
            }
            else
            {
                tutor.Hide();
            }
        }

        private void Learn(Gesture gesture)
        {
            teaching = false;
            tutor.Hide();
            progression.Save.gesturesLearned |= GestureRules.Bit(gesture);
            WriteSave();
        }

        // The drag counts once the held finger has travelled far enough sideways.
        private void WatchDrag()
        {
            if (!teaching || teachingGesture != Gesture.Drag)
            {
                return;
            }

            if (!PointerInput.TryGetHeld(out Vector2 pointer, out bool _))
            {
                dragging = false;
                return;
            }

            if (dragging)
            {
                dragged += Mathf.Abs(pointer.x - dragFrom);
            }

            dragging = true;
            dragFrom = pointer.x;
            if (GestureRules.DragDone(dragged, Screen.width))
            {
                Learn(Gesture.Drag);
                hud.SetHint(null);
            }
        }

        private void UpdateAssault()
        {
            int lane = field.GetNearestLane(crowd.Position.x);
            Vector3 marker = laneMarker.position;
            laneMarker.position = new Vector3(field.GetLaneX(lane), marker.y, marker.z);

            if (PointerInput.IsHeld || activeLevel.AutoLaunch)
            {
                holdTime += Time.deltaTime;
                if (holdTime > 1.5f)
                {
                    hud.SetHint(null);
                }

                if (teaching && PointerInput.IsHeld && GestureRules.HoldDone(holdTime))
                {
                    Learn(Gesture.Hold);
                }

                launchCredit += activeLevel.LaunchRate * runLoadout.LaunchRateMultiplier * Time.deltaTime;
                while (launchCredit >= 1f && LaunchOne(activeLevel.AutoLaunch ? autoLane++ % ClaybreakLevel.LaneCount : lane))
                {
                    launchCredit -= 1f;
                }
            }

            launchCredit = Mathf.Min(launchCredit, 1f);
            if (tower.IsStanding && crowd.Army == 0 && field.InFlight == 0 && !TryOfferContinue())
            {
                Enter(FlowState.Lost);
            }
        }

        private bool LaunchOne(int lane)
        {
            if (field.InFlight >= field.Capacity || !crowd.TryTakeOuterUnit(out Vector3 from))
            {
                return false;
            }

            int slot = launches % catalog.SpecialEvery == 0 ? TakeSpecial() : -1;
            launches++;
            return field.TryLaunch(lane, new Vector3(from.x, from.y, Mathf.Max(from.z, activeLevel.FiringLineZ)), slot);
        }

        // Round robin over the loadout slots that still hold specials; -1 when none is left.
        private int TakeSpecial()
        {
            for (int tried = 0; tried < loadoutCount; tried++)
            {
                int slot = nextSpecialSlot;
                nextSpecialSlot = (nextSpecialSlot + 1) % loadoutCount;
                if (specials[slot] > 0)
                {
                    specials[slot]--;
                    hud.SetSpecials(Specials, true);
                    return slot;
                }
            }

            return -1;
        }

        // RT-6t.18: units an obstacle killed leave the army (they were thrown out by the course); the loss floats as one
        // "-n" every ObstacleLossInterval. True when the army is gone (the level is lost).
        private bool OnObstacleHit(int killed)
        {
            lossTimer += Time.deltaTime;
            if (killed > 0)
            {
                int army = Mathf.Max(0, crowd.Army - killed);
                crowd.SetArmy(army);
                face.Trigger(FaceEvent.ObstacleHit);
                pendingLoss += killed;
                if (Specials > army)
                {
                    TrimSpecials(army);
                }
            }

            if (pendingLoss > 0 && (lossTimer >= ObstacleLossInterval || crowd.Army == 0))
            {
                hud.FloatGate(new GateSpec(GateOperation.Subtract, pendingLoss));
                GameAudio.Play(GameSound.GateBad);
                pendingLoss = 0;
                lossTimer = 0f;
            }

            if (crowd.Army > 0)
            {
                return false;
            }

            TrimSpecials(0);
            Enter(FlowState.Lost);
            return true;
        }

        private void OnGateCrossed(GateSpec gate)
        {
            int before = crowd.Army;
            int army = GateMath.Apply(gate, before, crowd.MaximumArmy);
            hud.FloatGate(gate);
            if (gate.IsGood)
            {
                ClaybreakSfx.Play(ClaybreakSfx.Cue.NumberPop);
            }

            // A bad gate throws the outer ring out in the ballistic death and shakes the camera.
            crowd.SetArmy(army, SwarmRemoval.Die);
            if (army < before)
            {
                crowd.Shake();
                face.Trigger(FaceEvent.BadGate);
            }
            else if (gate.IsGood)
            {
                face.Trigger(FaceEvent.GoodGate);
            }

            if (army == 0)
            {
                TrimSpecials(0);
                Enter(FlowState.Lost);
                return;
            }

            // Specials are part of the army: a gate that shrinks it below them takes specials too.
            if (Specials > army)
            {
                TrimSpecials(army);
            }
        }

        // Takes specials away (the largest slot first) until at most <paramref name="army"/> are left.
        private void TrimSpecials(int army)
        {
            int total = Specials;
            while (total > army)
            {
                int largest = 0;
                for (int i = 1; i < loadoutCount; i++)
                {
                    largest = specials[i] > specials[largest] ? i : largest;
                }

                specials[largest]--;
                total--;
            }

            hud.SetSpecials(total, loadoutCount > 0);
        }

        // A crate holds specials of one loadout slot: crates alternate between the equipped types.
        private void OnCratePicked(int crate, int units)
        {
            int army = crowd.Army;
            int added = Mathf.Min(units, crowd.MaximumArmy - army);
            if (added <= 0 || loadoutCount == 0)
            {
                return;
            }

            int slot = crate % loadoutCount;
            crowd.SetArmy(army + added);
            specials[slot] += added;
            hud.SetSpecials(Specials, true);
            hud.Banner("+" + added + " " + loadout[slot].title);
        }

        // The boss rule of the level (GDD 4.4), one per world; a plain tower just loses the floor.
        private void OnFloorFallen(int floorsLeft)
        {
            switch (activeLevel.BossRule)
            {
                case BossRule.ShiftGates:
                    field.ShiftGates();
                    break;
                case BossRule.ShieldReturns:
                    field.RaiseShield();
                    break;
                case BossRule.Overheat:
                    cannon.Overheat(OverheatFactor);
                    field.SpeedUpSweeper(OverheatFactor);
                    break;
                case BossRule.TurnGate:
                    field.TurnBestGate();
                    break;
                default:
                    hud.Banner(BossRules.Cracked);
                    return;
            }

            hud.Banner(BossRules.FloorBanner(activeLevel.BossRule));
            ClaybreakSfx.Play(ClaybreakSfx.Cue.Boss);
        }

        private void OnShieldFallen()
        {
            if (state == FlowState.Assault)
            {
                hud.Banner("SHIELD DOWN!");
            }
        }

        private void OnTowerDestroyed()
        {
            if (state == FlowState.Assault)
            {
                Enter(FlowState.Won);
            }
        }

        private void Enter(FlowState next)
        {
            state = next;
            if (next != FlowState.Assault)
            {
                callouts.Clear();
            }

            tutor.Hide();
            teaching = false;
            dragged = 0f;
            dragging = false;

            stateTime = 0f;
            switch (next)
            {
                case FlowState.Menu:
                    hud.SetHint(null);
                    face.ResetFace();
                    break;
                case FlowState.Run:
                    hud.SetHint(progression.LevelIndex == 0 && !deviceGate ? RunHint : null);
                    Teach(Gesture.Drag);
                    face.ResetFace();
                    break;
                case FlowState.Assault:
                    BeginAssault();
                    face.Trigger(FaceEvent.Assault);
                    break;
                case FlowState.Won:
                case FlowState.Lost:
                    EndLevel(next == FlowState.Won);
                    face.Trigger(next == FlowState.Won ? FaceEvent.Victory : FaceEvent.Defeat);
                    // D40: the end-of-level cameras look back over the run; a run lost before the assault still shows its obstacles.
                    obstacles.Hidden = true;
                    if (next == FlowState.Won)
                    {
                        BeginVictoryShow();
                    }
                    else
                    {
                        showcase.Mourn();
                        Frame(defeatShot, crowd.Leader.Ground);
                    }

                    break;
                case FlowState.ContinueOffer:
                    crowd.Steering = false;
                    cannon.Armed = false;
                    laneMarker.gameObject.SetActive(false);
                    hud.SetHint(null);
                    hud.Show(false);
                    screens.ShowContinue(continueUnits);
                    PlayerMetrics.RewardedAd(ClaybreakMetrics.ContinuePlacement, PlayerMetrics.Offered);
                    break;
            }

            RaisePhaseChanged(CurrentPhase);
        }

        private static bool StartsWithoutTap
        {
            get
            {
#if UNITY_EDITOR
                return EditorStartsWithoutTap;
#else
                return false;
#endif
            }
        }

        // D40.3: the fitting room follows the shop: on while it shows the PAINTS or HATS tab (the leader spins on its stage,
        // its camera draws the card), off otherwise; a tab change or leaving the shop puts the worn look back.
        private void UpdateFittingRoom()
        {
            bool shown = screens.ShopShown && FittingRoom.Shows(screens.Tab);
            if (trialIndex >= 0 && (!shown || screens.Tab != trialTab))
            {
                ClearTrial();
            }

            if (shown)
            {
                fitting = true;
                fittingCamera.enabled = true;
                crowd.Leader.Captain = false; // the fitting room shows the paint tried on, not the captain's own
                crowd.Leader.Stage(FittingRoom.Spot, FittingRoom.Scale, Time.time * FittingRoom.Spin, 0.3f);
            }
            else if (fitting)
            {
                fitting = false;
                fittingCamera.enabled = false;
                crowd.Leader.Captain = true;
                crowd.Leader.Unstage();
            }
        }

        // The crowd (and so the leader on the fitting stage) wears the tried look; the save does not change.
        private void TryOn(ShopTab tab, int index)
        {
            if (trialIndex >= 0 && trialTab != tab)
            {
                // A try-on from the other tab (a tab change and a tap in the same frame): back to the worn look first.
                ClearTrial();
            }

            trialTab = tab;
            trialIndex = index;
            if (tab == ShopTab.Skins)
            {
                CrowdSkin skin = catalog.Skins[index];
                crowd.Wear(index == 0 ? progression.WorldCrowdColor(progression.WorldIndex) : skin.color);
                Color trialParts = index == 0 ? progression.WorldPartsColor(progression.WorldIndex) : skin.partsColor;
                if (trialParts.a > 0f)
                {
                    ToonVinylAccent.Wear(trialParts);
                }
                else
                {
                    ToonVinylAccent.Clear();
                }
            }
            else
            {
                crowd.UseShape(catalog.Shapes[index]);
            }

            GameAudio.Play(GameSound.ButtonClick);
            screens.TrialIndex = index;
            screens.ShowShop(progression);
            Debug.Log($"[Claybreak] Shop: trying on {tab} #{index}.", this);
        }

        // Back to the worn look (paint, parts and hat) after a try-on.
        private void ClearTrial()
        {
            if (trialIndex < 0)
            {
                return;
            }

            trialIndex = -1;
            screens.TrialIndex = -1;
            DressArmy(progression.WorldIndex);
            UseShape(progression.Shape);
        }

        // D40.2: the first level of a session, and the first after the paint or hat changed, opens on the dressed leader
        // seen by a camera in front of it; the run starts when it ends (or on a tap).
        private void MaybeBeginIntro()
        {
            if (deviceGate || obstacleLabMode)
            {
                return;
            }
#if UNITY_EDITOR
            if (EditorStartsWithoutTap && !EditorPlaysIntro)
            {
                return;
            }
#endif

            string look = progression.Skin.id + "/" + progression.Shape.id;
            if (!introPending && look == introLook)
            {
                return;
            }

            introPending = false;
            introLook = look;
            intro = true;
            stateTime = 0f;
            crowd.Speed = 0f;
            crowd.Steering = false;
            CrowdLeader leader = crowd.Leader;
            // The camera is in front of the run here: the leader keeps its heading (its face is already toward it).
            leader.Stage(leader.Ground, leader.CurrentScale, 0f, 0.6f);
            Vector3 ground = leader.Ground;
            crowd.FrameWithCamera(introShot, ground, ground + Vector3.up * (leader.CurrentScale * 0.45f));
            face.Trigger(FaceEvent.GoodGate);
        }

        private void EndIntro()
        {
            intro = false;
            stateTime = 0f;
            crowd.Leader.Unstage();
            crowd.FollowWithCamera();
            crowd.Speed = activeLevel.RunSpeed;
            crowd.Steering = true;
            ShowRunNews();
        }

        private float ResultDelay => state == FlowState.Won ? (showcase.Building ? showcase.ResultDelay : WonResultDelay) : LostResultDelay;

        // D40: the survivors build the giant ahead of the firing line, the camera on its middle.
        private void BeginVictoryShow()
        {
            Vector3 ground = new Vector3(track.bounds.center.x, track.bounds.max.y, activeLevel.FiringLineZ + VictoryShowcase.GiantAhead);
            // D42.4 (D43 X): the full show the first time on this device and at every boss; short and skippable otherwise.
            // D49: afterwards the same choreography in three beats, and a tap skips either.
            bool seen = !VictoryShowcase.Unseen && !deviceGate;
            bool brief = seen && !activeLevel.IsBoss;
#if UNITY_EDITOR
            brief = brief && EditorShortensVictory; // the Editor and its tests play the full show unless asked
            seen = seen && EditorShortensVictory;
#endif
            showcase.Build(ground, brief, seen);
            victoryShot = showcase.Shot;
            victoryTitled = false;
            hud.StepAside();
            showcase.ShotPose(victoryShot, out Vector3 from, out Vector3 at);
            crowd.FrameWithCamera(victoryBuildShot, from, at);
        }

        // D49: the show's camera goes from one of its shots to the next, its title shows at the pose, and a tap ends it
        // once the full show was seen on this device (the first time it plays through).
        private void FollowVictoryShow()
        {
            if (showcase.Skippable && PointerInput.WasPressedThisFrame)
            {
                showcase.Skip();
                stateTime = ResultDelay;
                return;
            }

            if (showcase.Shot != victoryShot)
            {
                victoryShot = showcase.Shot;
                showcase.ShotPose(victoryShot, out Vector3 from, out Vector3 at);
                crowd.FrameWithCamera(victoryBuildShot, from, at);
            }

            if (showcase.Posed && !victoryTitled)
            {
                victoryTitled = true;
                hud.Title(StoryTexts.GiantPose);
            }
        }

        private int victoryShot;
        private bool victoryTitled;

        // D40: a result framing: the camera's shot from `ground`, looking low enough that `ground` sits at
        // ResultGroundFromTop of the screen (the card below it).
        private void Frame(SwarmCameraShot shot, Vector3 ground)
        {
            float drop = VictoryBuild.LookDrop(shot.Offset, shot.VerticalFov, ResultGroundFromTop);
            crowd.FrameWithCamera(shot, ground, ground + Vector3.down * drop);
        }

#if UNITY_EDITOR
        /// <summary>Editor only (PlayMode tests): ends the level now as a victory or a defeat, as the assault would.</summary>
        public void EditorEndLevel(bool won)
        {
            if (state == FlowState.Run || state == FlowState.Assault)
            {
                Enter(won ? FlowState.Won : FlowState.Lost);
            }
        }
#endif

        private void BeginAssault()
        {
            armyAtLine = crowd.Army;
            Vector3 center = crowd.Position;
            Debug.Log($"[Claybreak] Run reached the firing line in {levelTime:0.0} s: army {armyAtLine} ({Specials} specials), "
                + $"leader x={center.x:0.00} z={center.z:0.0} (track top {track.bounds.max.y:0.00}).", this);
            crowd.Speed = 0f;
            // The run is over: its obstacles can no longer touch the crowd, so none keeps moving behind the assault.
            obstacles.Hidden = true;
            launchCredit = 0f;
            holdTime = 0f;
            GameAudio.Play(GameSound.Finish);
            Vector3 line = new Vector3(track.bounds.center.x, track.bounds.max.y, activeLevel.FiringLineZ);
            crowd.FrameWithCamera(activeLevel.IsBoss ? bossAssaultShot : assaultShot, line, new Vector3(line.x, line.y, activeLevel.TowerZ));
            laneMarker.gameObject.SetActive(true);
            field.Running = true;
            cannon.Armed = activeLevel.CannonEnabled;
            hud.SetHint(deviceGate ? null : AssaultHint);
            Teach(Gesture.Hold);
            if (!deviceGate && !obstacleLabMode && !AnnounceAssault() && progression.WorldProgress.loop == 0)
            {
                // D41.5c: with no notice to show (a new tower, or a level played again), the plain line.
                string debut = LevelDebuts.AssaultDebut(progression.Catalog.Worlds, progression.WorldIndex, progression.LevelIndex);
                if (debut != null)
                {
                    hud.Banner($"NEW: {debut}!");
                }
            }
        }

        private void EndLevel(bool won)
        {
            resultShown = false;
            crowd.Speed = 0f;
            crowd.Steering = false;
            cannon.Armed = false;
            laneMarker.gameObject.SetActive(false);
            hud.SetHint(null);
            int armyLeft = crowd.Army + field.InFlight;
            Debug.Log($"[Claybreak] Level {activeLevel.name} {(won ? "WON" : "LOST")} in {levelTime:0.0} s; army at line {armyAtLine}, "
                + $"left {armyLeft}, tower {tower.Health}/{tower.MaximumHealth}, hits {field.TowerHits}, peak in flight {field.PeakInFlight}, "
                + $"peak projectiles {cannon.PeakActive}/{activeLevel.MaximumProjectiles}, obstacle kills {obstacles.Kills}.", this);
            if (deviceGate || obstacleLabMode)
            {
                return;
            }

            string levelId = ClaybreakMetrics.LevelId(progression.World.WorldId, progression.LevelIndex);
            int worldNumber = progression.WorldIndex + 1;
            int levelNumber = progression.LevelIndex + 1;
            LevelOutcome outcome = progression.Complete(won, armyAtLine, armyLeft);
            adGateway.LevelFinished();
            PlayerMetrics.LevelEnded(levelId, worldNumber, levelNumber, won, Mathf.RoundToInt(levelTime));
            WriteSave();
            hud.SetCoins(progression.Save.coins);
            lastOutcome = outcome;
            lastDetail = won ? string.Format(StoryTexts.RescuedNow, outcome.Rescued) + "  ·  " + armyLeft + " left standing" : "the machine holds";
            // D41.5a: the next real novelty of the world, from the level the next PLAY starts.
            lastNext = won ? NextNovelty.Describe(progression.Catalog.Worlds, progression.WorldIndex, progression.LevelIndex, progression.WorldProgress.loop) : null;
            Debug.Log($"[Claybreak] Result: {outcome.Stars} stars, +{outcome.Coins} coins (total {progression.Save.coins}), "
                + $"next {progression.World.WorldId}/{progression.CurrentLevel.name}, loop {progression.WorldProgress.loop}, stars {progression.TotalStars}"
                + (outcome.UnlockedUnit != null ? ", UNIT UNLOCKED " + outcome.UnlockedUnit.id : string.Empty)
                + (outcome.ClearedWorld ? ", WORLD CLEARED" : string.Empty)
                + (outcome.OpenedWorld != null ? ", WORLD OPENED " + outcome.OpenedWorld.WorldId : string.Empty) + ".", this);
        }

        // Development builds: one line every 2 s with what the device gate needs on record (units in
        // flight and projectiles in the air), next to the kit's frame timing probe output.
        private void LogDeviceGateSample()
        {
#if DEVELOPMENT_BUILD || RELEASE_MEASUREMENT
            if (Time.unscaledTime < nextDevLog)
            {
                return;
            }

            nextDevLog = Time.unscaledTime + 2f;
            if (state == FlowState.Run)
            {
                Vector3 center = crowd.Position;
                Debug.Log($"[ClaybreakGate] t={levelTime:0.0} run army={crowd.Army} crowd z={center.z:0.0} x={center.x:0.00} "
                    + $"obstacles={obstacles.Count} kills={obstacles.Kills} dying={obstacles.DyingCount} calls={obstacles.DrawCalls}");
            }
            else if (state == FlowState.Assault)
            {
                Debug.Log($"[ClaybreakGate] t={levelTime:0.0} tower={activeLevel.Tower} inFlight={field.InFlight} specials={field.SpecialsInFlight} dying={field.Flyers.DyingCount} "
                    + $"projectiles={cannon.ActiveCount}/{activeLevel.MaximumProjectiles} reserve={crowd.Army} towerHealth={tower.Health} "
                    + $"loadout={loadoutCount} damage=x{runLoadout.DamageMultiplier:0.##} launch=x{runLoadout.LaunchRateMultiplier:0.##}");
            }
#endif
        }
    }
}
