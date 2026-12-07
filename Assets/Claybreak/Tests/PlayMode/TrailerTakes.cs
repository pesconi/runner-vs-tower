using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using UnityEngine.UI;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.Toon;
#if UNITY_EDITOR
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
#endif

namespace Claybreak.Tests
{
    /// <summary>
    /// F6 (growth plan, docs/store/crescimento-organico.md section 4): the trailer mode. A bot plays real levels of the
    /// game from the PLAY button to the result card (and the chest) while the Unity Recorder (Editor-only package) writes a
    /// 1080×1920, 60 fps MP4 "take" with the game's sound effects; the music is switched off during the take, because
    /// <c>Tools/video/make_videos.py</c> lays the world's music under the finished cut, without jumps at the cuts. Next to each
    /// take goes <c>&lt;take&gt;.json</c>: the moments (each gate with the army before and after, the assault, the win or
    /// the defeat, the giant's pose and blow, the chest) in seconds of the take, which the cuts are made from.
    /// The bot reads the next pair of gates and takes the side that leaves the bigger army (or the smaller one, for the
    /// failure videos), holds the middle of the screen in the assault and taps the notice cards closed, as a player does.
    /// The game runs on a fixed step (the Recorder's capped frame rate), so a take comes out the same every time.
    /// Every take has a frame limit and a real-time limit (an assault that never ends stops the take, and the test fails).
    /// Runs only when asked, in the Editor with a window (the Recorder needs the end of the frame, which batchmode never
    /// reaches): <c>Tools/video/record-takes.sh</c>, or
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.TrailerTakes -trailerDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class TrailerTakes
    {
        private const string FolderArgument = "-trailerDir";
        private const string OnlyArgument = "-trailerTakes";
        private const int Fps = 60;
        private const int Width = 1080;
        private const int Height = 1920;
        /// <summary>Game seconds a take may last at most (the longest level, assault and show included, is ~70 s).</summary>
        private const float LongestTake = 110f;
        /// <summary>Real seconds a take may last at most, whatever the frame rate of the machine.</summary>
        private const float LongestReal = 900f;
        /// <summary>Seconds kept after the result card (or the chest) is on screen.</summary>
        private const float Tail = 2.5f;
        /// <summary>Seconds each look lasts in a take that changes looks during the run.</summary>
        private const float LookEvery = 2.2f;

        /// <summary>One recorded play.</summary>
        public sealed class Take
        {
            public string name;
            public int world;      // 0-based
            public int level;      // 0-based
            public bool worst;     // the bot takes the gate that leaves the smaller army
            public string skin;    // catalog skin id worn (null: the world's color)
            public string shape;   // catalog shape id worn (null: the plain figure)
            public string[] looks; // "skin/shape" pairs worn in turn during the run (null: one look)
            public bool chest;     // the win opens the chest (and it gives a look)
            /// <summary>
            /// Boss and late levels: each real hit on the machine counts this many times (1 = the game as it is). A video
            /// of 15-30 s cannot show the retries and power-ups a player spends on a boss; the hits, the units and the
            /// machine falling are the game's own, only sooner. Written in the take's JSON.
            /// </summary>
            public float assist = 1f;
            public override string ToString() => name;
        }

        public static readonly Take[] Takes =
        {
            new Take { name = "w1-l6-best", world = 0, level = 5, chest = true },
            new Take { name = "w2-l4-worst", world = 1, level = 3, worst = true },
            new Take { name = "w2-l10-boss", world = 1, level = 9, chest = true, skin = "mint-chip", shape = "chef", assist = 3f },
            new Take { name = "w3-l8-looks", world = 2, level = 7, assist = 2f,
                looks = new[] { "mint-chip/chef", "sorbet/heli", "blueprint/fire", "banana/-", "grape/chef", "bubble-pop/heli" } },
            new Take { name = "w3-l5-best", world = 2, level = 4 },
            new Take { name = "w4-l10-boss", world = 3, level = 9, assist = 10f },
        };

        public static IEnumerable<Take> AllTakes() => Takes;

        private Mouse finger;
        private bool inputChanged;
        private InputSettings.BackgroundBehavior oldBackground;
        private InputSettings.EditorInputBehaviorInPlayMode oldEditorInput;
        private bool audioChanged;
        private bool oldMusicMuted;
        private bool oldSoundMuted;
        private int oldBlowSeen;
#if UNITY_EDITOR
        private RecorderController recorder;
#endif

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            if (recorder != null)
            {
                if (recorder.IsRecording())
                {
                    recorder.StopRecording();
                }

                recorder = null;
            }

            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
            if (finger != null)
            {
                InputSystem.RemoveDevice(finger);
                finger = null;
            }

            if (inputChanged)
            {
                InputSystem.settings.backgroundBehavior = oldBackground;
                InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorInput;
                inputChanged = false;
            }

            if (audioChanged)
            {
                GameAudio.SetMusicMuted(oldMusicMuted);
                GameAudio.SetSoundMuted(oldSoundMuted);
                PlayerPrefs.SetInt(VictoryShowcase.SeenKey, oldBlowSeen);
                audioChanged = false;
            }

            Time.timeScale = 1f;
            Time.captureFramerate = 0;
        }

        [UnityTest]
        [Timeout(1_000_000)]
        public IEnumerator Record([ValueSource(nameof(AllTakes))] Take take)
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"trailer takes only with a GPU and {FolderArgument} <folder>");
            }

            string only = ShapeSkinCaptureTests.Argument(OnlyArgument);
            if (only != null && Array.IndexOf(only.Split(','), take.name) < 0)
            {
                Assert.Ignore($"{take.name} is not in {OnlyArgument} {only}");
            }
#if !UNITY_EDITOR
            Assert.Ignore("the Unity Recorder runs in the Editor only");
            yield break;
#else
            Directory.CreateDirectory(folder);
            ClaybreakFlow flow = null;
            yield return LoadMidGame(take, loaded => flow = loaded);
            Camera view = flow.Crowd.CameraRig.GetComponent<Camera>();
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 1 };
            view.targetTexture = target;
            UiOnCamera(view);
            var callout = UnityEngine.Object.FindFirstObjectByType<MechanicCallout>(FindObjectsInactive.Include);
            var chestBadge = UnityEngine.Object.FindFirstObjectByType<ChestBadge>(FindObjectsInactive.Include);

            // The sound effects on, the music off (laid under the cut), the giant's full build show.
            oldMusicMuted = GameAudio.MusicMuted;
            oldSoundMuted = GameAudio.SoundMuted;
            oldBlowSeen = PlayerPrefs.GetInt(VictoryShowcase.SeenKey, 0);
            audioChanged = true;
            GameAudio.SetSoundMuted(false);
            GameAudio.SetMusicMuted(true);
            PlayerPrefs.SetInt(VictoryShowcase.SeenKey, 0);

            oldBackground = InputSystem.settings.backgroundBehavior;
            oldEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            inputChanged = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            finger = InputSystem.AddDevice<Mouse>();

            string moviePath = Path.Combine(folder, take.name);
            recorder = StartRecorder(target, moviePath);
            yield return null;
            int startFrame = Time.frameCount;
            float realStart = Time.realtimeSinceStartup;
            var log = new TakeLog(take, flow, () => (Time.frameCount - startFrame) / (float)Fps);
            Press("/Ui/Screens/Home/Safe/Play");
            log.Moment("play");

            FlowState last = flow.State;
            int nextGate = 0;
            float nextLook = LookEvery;
            int look = 0;
            bool calloutOpen = false;
            bool posed = false, blow = false, result = false, chestOpen = false;
            float endAt = float.MaxValue;
            int peakFlight = 0;
            int lastHealth = -1;
            float sampleAt = 0f;
            bool timedOut = false;
            while (true)
            {
                float t = log.Now;
                if (t > LongestTake || Time.realtimeSinceStartup - realStart > LongestReal)
                {
                    timedOut = true;
                    break;
                }

                FlowState state = flow.State;
                if (state != last)
                {
                    log.Moment(state.ToString().ToLowerInvariant());
                    last = state;
                }

                Hold(state == FlowState.Assault);
                if (callout != null && callout.Showing != calloutOpen)
                {
                    calloutOpen = callout.Showing;
                    log.Moment(calloutOpen ? "card-open" : "card-closed");
                }

                if (callout != null && callout.Showing && callout.CanClose)
                {
                    callout.Close();
                }

                if (state == FlowState.Run || state == FlowState.Assault)
                {
                    log.Army(flow.Crowd.Army);
                }

                if (state == FlowState.Run)
                {
                    nextGate = PassGates(flow, log, nextGate);
                    Steer(flow, take.worst);
                    if (take.looks != null && t >= nextLook)
                    {
                        Wear(flow, take.looks[look % take.looks.Length]);
                        log.Moment("look", take.looks[look % take.looks.Length]);
                        look++;
                        nextLook = t + LookEvery;
                    }
                }

                if (state == FlowState.Assault)
                {
                    if (!take.worst)
                    {
                        Aim(flow);
                    }

                    // Boss takes: each real hit on the machine counts `assist` times (see Take.assist).
                    int health = flow.Tower.Health;
                    if (take.assist > 1f && lastHealth >= 0 && health < lastHealth && flow.Tower.IsStanding)
                    {
                        flow.Tower.Hit(Mathf.RoundToInt((take.assist - 1f) * (lastHealth - health)));
                    }

                    lastHealth = flow.Tower.Health;

                    if (flow.Field.InFlight > peakFlight)
                    {
                        peakFlight = flow.Field.InFlight;
                    }

                    if (t >= sampleAt)
                    {
                        log.Moment("assault-sample", $"flying={flow.Field.InFlight} army={flow.Crowd.Army} health={flow.Tower.Health}");
                        sampleAt = t + 0.5f;
                    }
                }

                if (state == FlowState.Won)
                {
                    VictoryShowcase show = flow.Showcase;
                    if (!posed && show.Posed)
                    {
                        posed = true;
                        log.Moment("giant-pose");
                    }

                    if (!blow && show.BlowLanded)
                    {
                        blow = true;
                        log.Moment("giant-blow");
                    }

                    // The result card comes when the show's full length is over (the show stays "building" under it).
                    if (!result && show.Time >= show.FullSeconds)
                    {
                        result = true;
                        log.Moment("result");
                        endAt = t + (take.chest ? ChestBadge.AutoOpenSeconds + ChestBadge.FillSeconds + 1f : Tail);
                    }

                    if (!chestOpen && chestBadge != null && chestBadge.Open)
                    {
                        chestOpen = true;
                        log.Moment("chest-open");
                        endAt = Mathf.Min(endAt, t + Tail);
                    }
                }

                if ((state == FlowState.Lost || state == FlowState.ContinueOffer) && endAt == float.MaxValue)
                {
                    endAt = t + Tail;
                }

                if (t >= endAt)
                {
                    break;
                }

                yield return null;
            }

            Hold(false);
            log.Moment("end", $"peak-flying={peakFlight}");
            recorder.StopRecording();
            recorder = null;
            yield return null;
            view.targetTexture = null;
            UnityEngine.Object.Destroy(target);
            File.WriteAllText(moviePath + ".json", log.Json(), new UTF8Encoding(false));
            Debug.Log($"[Trailer] {take.name}: {log.Now:0.0} s, state {flow.State}, real {Time.realtimeSinceStartup - realStart:0} s");
            Assert.IsFalse(timedOut, $"{take.name} ran past its limit ({LongestTake} s of game or {LongestReal} s real) in state {flow.State}");
#endif
        }

#if UNITY_EDITOR
        private static RecorderController StartRecorder(RenderTexture target, string path)
        {
            var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = "Trailer take";
            movie.Enabled = true;
            movie.EncoderSettings = new CoreEncoderSettings
            {
                Codec = CoreEncoderSettings.OutputCodec.MP4,
                EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High,
            };
            movie.ImageInputSettings = new RenderTextureInputSettings { RenderTexture = target };
            movie.AudioInputSettings.PreserveAudio = true;
            movie.OutputFile = path;
            settings.AddRecorderSettings(movie);
            settings.SetRecordModeToManual();
            settings.FrameRate = Fps;
            settings.FrameRatePlayback = FrameRatePlayback.Constant;
            settings.CapFrameRate = true;
            var controller = new RecorderController(settings);
            controller.PrepareRecording();
            Assert.IsTrue(controller.StartRecording(), "the Recorder did not start");
            return controller;
        }
#endif

        // The pairs of gates the crowd went through this frame, with the army after them (read a frame later by the log).
        private static int PassGates(ClaybreakFlow flow, TakeLog log, int next)
        {
            var gates = flow.ActiveLevel.RunGates;
            float z = flow.Crowd.Position.z;
            while (next < gates.Count && gates[next].z <= z)
            {
                log.Gate(next, gates[next].left.Label, gates[next].right.Label, flow.Crowd.Position.x > flow.Crowd.TrackCenterX);
                next++;
            }

            return next;
        }

        // A player reads the next pair of gates and takes the side that leaves the bigger army (the smaller, for a failure).
        private static void Steer(ClaybreakFlow flow, bool worst)
        {
            RunCrowd crowd = flow.Crowd;
            var gates = flow.ActiveLevel.RunGates;
            float z = crowd.Position.z;
            for (int i = 0; i < gates.Count; i++)
            {
                if (gates[i].z < z + 0.5f)
                {
                    continue;
                }

                int army = crowd.Army;
                int right = GateMath.Apply(gates[i].right, army, ArmyLimit.Units);
                int left = GateMath.Apply(gates[i].left, army, ArmyLimit.Units);
                bool goRight = worst ? right < left : right > left;
                crowd.Swarm.SteerTo(crowd.TrackCenterX + (goRight ? 0.5f : -0.5f) * crowd.TrackHalfWidth);
                return;
            }
        }

        // A player drags the army to the lane whose assault gate lets the most units through (the gates shift during
        // the assault, so this is read every frame).
        private static void Aim(ClaybreakFlow flow)
        {
            AssaultField field = flow.Field;
            int best = 0;
            float most = -1f;
            for (int lane = 0; lane < ClaybreakLevel.LaneCount; lane++)
            {
                GateSpec gate = field.GateIn(lane);
                float through = gate.operation == GateOperation.Multiply ? gate.value : 1f / Mathf.Max(1, gate.value);
                if (through > most)
                {
                    most = through;
                    best = lane;
                }
            }

            flow.Crowd.Swarm.SteerTo(field.GetLaneX(best));
        }

        // A paint and a hat ("skin/shape", "-" keeps the plain one), worn on the whole army at once, as the shop's fitting does.
        private static void Wear(ClaybreakFlow flow, string pair)
        {
            string[] parts = pair.Split('/');
            ClaybreakCatalog catalog = flow.Progress.Catalog;
            int world = flow.Progress.WorldIndex;
            int skin = parts[0] == "-" ? 0 : catalog.SkinIndexOf(parts[0]);
            int shape = parts[1] == "-" ? 0 : catalog.ShapeIndexOf(parts[1]);
            Assert.GreaterOrEqual(skin, 0, $"no skin {parts[0]} in the catalog");
            Assert.GreaterOrEqual(shape, 0, $"no shape {parts[1]} in the catalog");
            CrowdSkin worn = catalog.Skins[skin];
            Color color = skin == 0 ? flow.Progress.WorldCrowdColor(world) : worn.color;
            Color accent = skin == 0 ? flow.Progress.WorldPartsColor(world) : worn.partsColor;
            flow.Crowd.Wear(color);
            flow.Field.Wear(color);
            if (accent.a > 0f)
            {
                ToonVinylAccent.Wear(accent);
            }
            else
            {
                ToonVinylAccent.Clear();
            }

            CrowdShapeOption option = catalog.Shapes[shape];
            flow.Crowd.UseShape(option);
            flow.Field.UseShape(option);
            flow.Obstacles.UseShape(option);
        }

        // Earlier worlds cleared with stars, this world's earlier levels won, the upgrades and elites a player has there,
        // the notices and gesture hands already seen; the take's look worn and, for a chest take, the chest one win away.
        private static IEnumerator LoadMidGame(Take take, Action<ClaybreakFlow> loaded)
        {
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            Assert.IsFalse(flow.Crowd.Swarm.Headless, "no GPU: nothing to record");
            Progression progress = flow.Progress;
            SaveData save = progress.Save;
            int world = take.world;
            int level = take.level;
            for (int w = 0; w <= world; w++)
            {
                WorldSave entry = save.worlds[w];
                int won = w < world ? entry.stars.Length : level;
                for (int i = 0; i < won; i++)
                {
                    entry.stars[i] = w < world || i % 3 != 1 ? 3 : 2;
                }

                entry.loop = w < world ? 1 : 0;
                entry.nextLevel = w < world ? 0 : level;
            }

            Assert.IsTrue(progress.TrySelectWorld(world), $"world {world + 1} did not open");
            save.coins = 1000000;
            int tracks = progress.Catalog.Upgrades.Count;
            for (int t = 0; t < tracks; t++)
            {
                // A winning take shows a player who kept upgrading (every step); a failure take, one fifth per world.
                UpgradeTrack track = progress.Catalog.Upgrades[t];
                int steps = take.worst ? track.steps.Length * (world + 1) / 5 : track.steps.Length;
                for (int s = 0; s < steps; s++)
                {
                    progress.TryBuyUpgrade(t);
                }
            }

            for (int u = 0; u < progress.Catalog.Units.Count && (u <= world || !take.worst); u++)
            {
                progress.TryBuyUnit(u);
            }

            if (take.skin != null)
            {
                int skin = progress.Catalog.SkinIndexOf(take.skin);
                Assert.GreaterOrEqual(skin, 0, $"no skin {take.skin}");
                Assert.IsTrue(progress.TryBuySkin(skin) || progress.TryWearSkin(skin), $"skin {take.skin} not worn");
            }

            if (take.shape != null)
            {
                int shape = progress.Catalog.ShapeIndexOf(take.shape);
                Assert.GreaterOrEqual(shape, 0, $"no shape {take.shape}");
                Assert.IsTrue(progress.TryBuyShape(shape) || progress.TryWearShape(shape), $"shape {take.shape} not worn");
            }

            save.coins = 640 + 1730 * world;
            save.levelsWon = world * 10 + level;
            save.seenMechanics = MechanicNews.All;
            save.gesturesLearned = GestureRules.All;
            if (take.chest)
            {
                save.chestsOpened = ChestRules.LookEvery - 1;
                save.chestWins = ChestRules.WinsPerChest - 1;
            }

            flow.Crowd.UseShape(progress.Shape);
            flow.Screens.ShowHome(progress);
            yield return null;
            yield return null;
            loaded(flow);
        }

        private void Hold(bool held)
        {
            var state = new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.35f) };
            if (held)
            {
                state = state.WithButton(MouseButton.Left);
            }

            InputSystem.QueueStateEvent(finger, state);
        }

        private static void UiOnCamera(Camera view)
        {
            var canvas = GameObject.Find("/Ui").GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = view;
            canvas.planeDistance = 1f;
        }

        private static void Press(string path)
        {
            GameObject target = GameObject.Find(path);
            Assert.IsNotNull(target, path + " is not on screen");
            target.GetComponent<Button>().onClick.Invoke();
        }

        /// <summary>The moments of a take, in seconds of the take, written as JSON for the cutting script.</summary>
        private sealed class TakeLog
        {
            private readonly StringBuilder moments = new StringBuilder();
            private readonly Func<float> clock;
            private readonly Take take;
            private readonly ClaybreakFlow flow;
            private readonly StringBuilder army = new StringBuilder();
            private float nextSample;
            private int count;

            public TakeLog(Take take, ClaybreakFlow flow, Func<float> clock)
            {
                this.take = take;
                this.flow = flow;
                this.clock = clock;
            }

            public float Now => clock();

            public void Moment(string kind, string detail = null)
            {
                Add($"{{\"t\": {Number(Now)}, \"kind\": \"{kind}\"{(detail == null ? string.Empty : $", \"detail\": \"{detail}\"")}}}");
            }

            // The leader reaches a pair of gates; the units stream through over the next second (see the army samples).
            public void Gate(int index, string left, string right, bool tookRight)
            {
                Add($"{{\"t\": {Number(Now)}, \"kind\": \"gate\", \"index\": {index}, \"left\": \"{left}\", \"right\": \"{right}\", "
                    + $"\"took\": \"{(tookRight ? "right" : "left")}\", \"before\": {flow.Crowd.Army}}}");
            }

            /// <summary>The army on the track every tenth of a second, as [seconds, units].</summary>
            public void Army(int units)
            {
                if (Now < nextSample)
                {
                    return;
                }

                army.Append(army.Length == 0 ? string.Empty : ", ").Append('[').Append(Number(Now)).Append(", ").Append(units).Append(']');
                nextSample = Now + 0.1f;
            }

            private void Add(string line)
            {
                moments.Append(count++ == 0 ? "\n    " : ",\n    ").Append(line);
            }

            public string Json()
            {
                ClaybreakCatalog catalog = flow.Progress.Catalog;
                return "{\n"
                    + $"  \"take\": \"{take.name}\",\n  \"world\": {take.world + 1},\n  \"level\": {take.level + 1},\n"
                    + $"  \"fps\": {Fps},\n  \"width\": {Width},\n  \"height\": {Height},\n  \"worst\": {(take.worst ? "true" : "false")},\n"
                    + $"  \"won\": {(flow.LastOutcome.Won ? "true" : "false")},\n  \"stars\": {flow.LastOutcome.Stars},\n"
                    + $"  \"skin\": \"{catalog.Skins[Mathf.Max(0, catalog.SkinIndexOf(flow.Progress.Save.skin))].id}\",\n"
                    + $"  \"assist\": {Number(take.assist)},\n"
                    + $"  \"duration\": {Number(Now)},\n"
                    + $"  \"army\": [{army}],\n"
                    + $"  \"moments\": [{moments}\n  ]\n}}\n";
            }

            private static string Number(float value) => value.ToString("0.000", CultureInfo.InvariantCulture);
        }
    }
}
