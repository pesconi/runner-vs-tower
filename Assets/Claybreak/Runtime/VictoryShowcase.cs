using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak
{
    /// <summary>
    /// D40 (user decision 2026-11-29, "os robos se conectassem, como que para construir um megazord"): the end of a level as a
    /// show for the worn paint and hat. D49 = A (user, 2026-12-02): at a victory every survivor (the crowd at the firing line
    /// and the units still in the air) runs to its muster point and locks into one of six solid parts - legs, torso, arms,
    /// head - each on a plate in a dark tone of the paint with an ink border; the parts dock one after the other, each with
    /// a clunk, sparks and a light shake (<see cref="VictoryBuild"/>); then they glow white and the smooth giant, wearing
    /// the skin, replaces them, stomps into its pose and dances above the result card. The full show plays the first time
    /// and at a boss; afterwards the same choreography plays in three beats, and a tap skips it. At a defeat the leader
    /// stands alone, turned to the camera, with its sad face. The pieces are instances of the crowd's own mesh and material
    /// in one preallocated draw, the plates and the sparks two more instanced draws of one quad (no object per unit,
    /// nothing created while playing, rule 2.2.1); the giant is the <see cref="CrowdLeader"/> on a stage.
    /// </summary>
    public sealed class VictoryShowcase : MonoBehaviour
    {
        /// <summary>Where the giant stands, ahead of the firing line (meters), clear of the crowd and short of the tower.</summary>
        public const float GiantAhead = 10f;

        /// <summary>
        /// How far behind the giant the result camera stands (meters): with <see cref="GiantAhead"/> it stays this far minus
        /// that ahead of the run's last gates, which would stand between it and the giant (the levels keep that stretch
        /// free, <c>VictoryBuildTests</c>; the obstacles are hidden during the show). Far enough that the whole giant fits
        /// the top quarter of the screen, above the result card.
        /// </summary>
        public const float ResultCameraBack = 24f;

        /// <summary>
        /// Height of the result camera (meters): about half the largest giant with its hop, so the giant subtends the least
        /// angle and fits the top quarter of the screen whole.
        /// </summary>
        public const float ResultCameraHeight = 2.7f;

        /// <summary>How far behind the leader at the firing line the defeat camera stands (meters).</summary>
        public const float DefeatCameraBack = 11f;

        /// <summary>Height of the defeat camera (meters): about half the largest run leader with its hop.</summary>
        public const float DefeatCameraHeight = 1.25f;

        /// <summary>Vertical field of view of both result cameras (degrees).</summary>
        public const float ResultFov = 60f;

        /// <summary>Share of the screen height from the top where the show's ground sits on the result screen (the card's top edge on the tallest phones).</summary>
        public const float ResultGroundFromTop = 0.27f;

        /// <summary>Turn of a piece and of the staged leader that faces a camera behind the run (radians).</summary>
        public const float FacingCamera = math.PI;

        [SerializeField] private RunCrowd crowd;
        [SerializeField] private AssaultField field;
        [Tooltip("D42.3: the assault's target; a body that waits for the final blow (the Scrap King) gets it from the giant.")]
        [SerializeField] private AssaultTower tower;
        [Tooltip("StudioKit/ToonVinyl with the instances keyword (the crowd's material: the pieces wear the skin).")]
        [SerializeField] private Material bodyMaterial;
        [Tooltip("D49: unlit, instanced material of the parts' plates, their ink border and the sparks (its color is set per draw).")]
        [SerializeField] private Material plateMaterial;
        [Tooltip("D49: the quad of a plate and of a spark (facing the run's camera).")]
        [SerializeField] private Mesh plateMesh;
        [Tooltip("Pieces drawn at most (the army cap).")]
        [Min(1)] [SerializeField] private int capacity = ArmyLimit.Units;

        /// <summary>D42.3 (D43 X): the final blow - the giant stands a moment, leaps at the Scrap King and comes back to dance (seconds).</summary>
        public const float BlowWindup = 0.35f, BlowLeap = 0.4f, BlowReturn = 0.5f;

        /// <summary>How far short of the target the leap ends (meters): the punch lands in front of it.</summary>
        public const float BlowShort = 5f;

        /// <summary>D49: a tap skips the show from here on (seconds), once the full show was seen on this device.</summary>
        public const float SkipAfter = 0.8f;

        /// <summary>D49: a docked part sinks this far (giant figures) and comes back over this long (s): the weight of the clunk.</summary>
        public const float SettleDip = 0.025f, SettleSeconds = 0.14f;

        /// <summary>D49: the giant's stomp as it strikes its pose: it swells by this share over this long (s).</summary>
        public const float PosePunch = 0.1f, PoseSeconds = 0.3f;

        /// <summary>D49: sparks a clunk throws, how many can be alive, their life (s), speed and size (giant figures a second, giant figures).</summary>
        public const int SparksPerDock = 8, SparkCapacity = 32;
        public const float SparkLife = 0.3f, SparkSpeed = 0.9f, SparkSize = 0.04f;

        /// <summary>D49: how far behind the docked pieces a part's plate stands, and its margin and border (meters; giant figures).</summary>
        public const float PlateBehind = 0.7f, PlateMargin = 0.05f, PlateBorder = 0.035f;

        /// <summary>The ink of a plate's border and the color of a spark.</summary>
        public static readonly Color PlateInk = new Color32(0x3b, 0x2f, 0x4a, 255);
        public static readonly Color SparkColor = new Color(1f, 0.92f, 0.55f);

        /// <summary>The key of the device setting that remembers the full show was seen once.</summary>
        public const string SeenKey = "claybreak.blow.seen";

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        private bool blow;
        private bool blowLanded;
        private bool brief;
        private bool skippable;
        private bool skipped;
        private bool posed;
        private int docked;
        private NativeArray<byte> parts;
        private readonly float3[] partPlaces = new float3[VictoryBuild.Parts];
        private readonly Matrix4x4[] plateMatrices = new Matrix4x4[VictoryBuild.Parts];
        private readonly Matrix4x4[] borderMatrices = new Matrix4x4[VictoryBuild.Parts];
        private readonly Matrix4x4[] sparkMatrices = new Matrix4x4[SparkCapacity];
        private readonly Vector3[] sparkFrom = new Vector3[SparkCapacity];
        private readonly Vector2[] sparkVelocity = new Vector2[SparkCapacity];
        private readonly float[] sparkBorn = new float[SparkCapacity];
        private int sparkNext;
        private MaterialPropertyBlock plateProps;
        private MaterialPropertyBlock borderProps;
        private MaterialPropertyBlock sparkProps;
        private NativeArray<float3> slots;
        private NativeArray<float3> starts;
        private NativeArray<ToonInstance> instances;
        private NativeArray<float4> motions;
        private ToonInstanceDraw draw;
        private bool headless;
        private bool building;
        private float time;
        private int pieces;
        private float pieceScale = 1f;
        private float giantScale = VictoryBuild.MinimumGiant;
        private Vector3 giantGround;
        private float unitHeight = 1f;

        /// <summary>True from <see cref="Build"/> until <see cref="Clear"/>.</summary>
        public bool Building => building;

        /// <summary>Seconds since the build began.</summary>
        public float Time => time;

        /// <summary>Pieces in the build (the survivors, up to the cap).</summary>
        public int Pieces => pieces;

        /// <summary>Size of each piece against a crowd unit.</summary>
        public float PieceScale => pieceScale;

        /// <summary>Size of the smooth giant against a crowd unit.</summary>
        public float GiantScale => giantScale;

        /// <summary>Where the giant stands on the ground.</summary>
        public Vector3 GiantGround => giantGround;

        /// <summary>The giant's height (meters).</summary>
        public float GiantHeight => giantScale * unitHeight;

        /// <summary>The giant's drawn height (meters): what the parts are measured on.</summary>
        public float Figure => GiantHeight * VictoryBuild.FigureInCell;

        /// <summary>Parts docked so far (0..6).</summary>
        public int Docked => math.countbits(docked);

        /// <summary>True once the giant struck its pose in a show that was not skipped (the flow shows the title then).</summary>
        public bool Posed => posed && !skipped;

        /// <summary>
        /// D49: the camera of the show now - 0 the call (wide, from above), 1 the legs and torso (low, frontal), 2 the head
        /// (closer, lower), 3 the pose. The three beats start at 1.
        /// </summary>
        public int Shot => time >= VictoryBuild.PoseStart(brief) ? 3
            : time >= VictoryBuild.DockStart(VictoryBuild.Head, brief) ? 2
            : brief || time >= VictoryBuild.DockStart(VictoryBuild.LeftLeg, brief) ? 1 : 0;

        /// <summary>Where the camera of <paramref name="shot"/> stands and what it looks at (world).</summary>
        public void ShotPose(int shot, out Vector3 from, out Vector3 at)
        {
            float h = Figure;
            switch (shot)
            {
                case 0:
                    from = new Vector3(0f, 1f, -3.3f);
                    at = new Vector3(0f, 0.1f, -0.9f);
                    break;
                case 1:
                    from = new Vector3(0f, 0.25f, -2.3f);
                    at = new Vector3(0f, 0.38f, 0f);
                    break;
                case 2:
                    from = new Vector3(0.1f, 0.15f, -1.75f);
                    at = new Vector3(0f, 0.66f, 0f);
                    break;
                default:
                    // The giant in the lower two thirds: its title shows above its head.
                    from = new Vector3(-0.35f, 0.12f, -1.9f);
                    at = new Vector3(0f, 0.78f, 0f);
                    break;
            }

            from = giantGround + from * h;
            at = giantGround + at * h;
        }

        /// <summary>True when this build ends with the giant's final blow on the target.</summary>
        public bool Blow => blow;

        /// <summary>True once the final blow landed.</summary>
        public bool BlowLanded => blowLanded;

        /// <summary>Seconds from the build's start to the result card: the build, plus the final blow when there is one.</summary>
        public float ResultDelay => FullSeconds;

        /// <summary>Seconds the show takes: the build and the pose, plus the final blow when there is one.</summary>
        public float FullSeconds => VictoryBuild.ResultDelay(brief) + (blow ? BlowWindup + BlowLeap + BlowReturn : 0f);

        /// <summary>True when this build plays its three beats instead of the full show.</summary>
        public bool Short => brief;

        /// <summary>True when a tap ends the show now (the full show was seen before, and the show ran <see cref="SkipAfter"/>).</summary>
        public bool Skippable => building && skippable && time >= SkipAfter && time < FullSeconds;

        /// <summary>True until the full show was seen once on this device.</summary>
        public static bool Unseen => PlayerPrefs.GetInt(SeenKey, 0) == 0;

        /// <summary>Pieces drawn in the last frame (0 once the smooth giant replaced them).</summary>
        public int PiecesDrawn { get; private set; }

        /// <summary>Instanced draws of the last frame.</summary>
        public int DrawCalls { get; private set; }

        public int Capacity => capacity;

        public string Validate()
        {
            if (crowd == null || field == null || bodyMaterial == null || plateMaterial == null || plateMesh == null)
            {
                return "VictoryShowcase needs the crowd, the assault field, the crowd's material and the plates' material and quad.";
            }

            if (!plateMaterial.enableInstancing)
            {
                return "VictoryShowcase: the plates' material must have GPU instancing on.";
            }

            if (!bodyMaterial.IsKeywordEnabled(ToonShaderIds.InstancesKeyword))
            {
                return $"VictoryShowcase: the material must have {ToonShaderIds.InstancesKeyword} on.";
            }

            return ToonInstanceDraw.ValidateMaterial(bodyMaterial);
        }

        /// <summary>
        /// Starts the victory build at <paramref name="ground"/>: the survivors (the crowd's units and the units in flight) leave
        /// their places for the parts of the giant; the crowd and the flyers are emptied (their units are the pieces now) and
        /// the leader waits, hidden, to appear as the smooth giant. <paramref name="inBeats"/> plays the three beats instead
        /// of the full show; <paramref name="canSkip"/> lets a tap end it.
        /// </summary>
        public void Build(Vector3 ground, bool inBeats = false, bool canSkip = false)
        {
            SwarmRenderer swarm = crowd.Swarm;
            Mesh unit = swarm.UnitMesh;
            unitHeight = unit != null ? unit.bounds.size.y : 1f;
            int army = crowd.Army;
            LooseSwarmRenderer flyers = field.Flyers;
            int flying = flyers.Count;
            int wanted = math.min(army + flying, capacity);
            int count = 0;
            for (int i = 0; i < army && count < wanted; i++)
            {
                starts[count++] = swarm.UnitGroundPosition(i);
            }

            for (int i = 0; i < flying && count < wanted; i++)
            {
                Vector2 at = flyers.PositionOf(i);
                starts[count++] = new float3(at.x, ground.y, at.y);
            }

            giantScale = VictoryBuild.GiantScale(count);
            pieces = VictoryBuild.Fill(count, Figure, unitHeight * VictoryBuild.FigureInCell, slots, parts, out pieceScale);
            giantGround = ground;
            swarm.SetCount(0);
            swarm.ClearDying();
            field.ResetField();
            field.ShowGates(false);
            CrowdLeader leader = crowd.Leader;
            leader.Captain = false; // the giant is the crowd itself: it wears the crowd's paint, not the captain's
            leader.Stage(ground, giantScale, FacingCamera, 0f);
            leader.Visible = false;
            leader.Flash = 1f;
            time = 0f;
            building = true;
            blow = tower != null && tower.AwaitingBlow;
            if (blow)
            {
                tower.HoldForBlow();
            }

            blowLanded = false;
            // D42.4, D49: the full show the first time and at a boss (the flow decides); after that its three beats.
            brief = inBeats;
            skippable = canSkip;
            skipped = false;
            posed = false;
            docked = 0;
            for (int i = 0; i < SparkCapacity; i++)
            {
                sparkBorn[i] = float.NegativeInfinity;
            }

            if (!brief)
            {
                PlayerPrefs.SetInt(SeenKey, 1);
            }

            Debug.Log($"[Victory] Build: {pieces} pieces of {pieceScale:0.00}x into a {giantScale:0.00}x giant at z={ground.z:0.0}"
                + $"{(brief ? ", in three beats" : string.Empty)}.", this);
        }

        /// <summary>The defeat: the leader alone where it stands, turned to the camera, still (its face is the flow's).</summary>
        public void Mourn()
        {
            CrowdLeader leader = crowd.Leader;
            leader.Stage(leader.Ground, leader.CurrentScale, FacingCamera, 0f);
        }

        /// <summary>D42.4: jumps to the end of the show (a tap on its short version): the giant in place, the blow landed.</summary>
        public void Skip()
        {
            if (building)
            {
                time = Mathf.Max(time, FullSeconds);
                skipped = true;
            }
        }

        /// <summary>Ends the show: no pieces, the leader back to the run.</summary>
        public void Clear()
        {
            if (blow && !blowLanded)
            {
                tower.Knock(); // the show ended before its blow: the target does not stay standing
            }

            building = false;
            blow = false;
            blowLanded = false;
            brief = false;
            skippable = false;
            posed = false;
            docked = 0;
            pieces = 0;
            PiecesDrawn = 0;
            DrawCalls = 0;
            crowd.Leader.Captain = true;
            crowd.Leader.Unstage();
        }

        private void OnEnable()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[Victory] " + error, this);
                enabled = false;
                return;
            }

            slots = new NativeArray<float3>(capacity, Allocator.Persistent);
            starts = new NativeArray<float3>(capacity, Allocator.Persistent);
            instances = new NativeArray<ToonInstance>(capacity, Allocator.Persistent);
            motions = new NativeArray<float4>(capacity, Allocator.Persistent);
            parts = new NativeArray<byte>(capacity, Allocator.Persistent);
            plateProps = new MaterialPropertyBlock();
            borderProps = new MaterialPropertyBlock();
            sparkProps = new MaterialPropertyBlock();
            sparkProps.SetColor(BaseColor, SparkColor);
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (!headless)
            {
                CreateDraw();
            }
        }

        private void OnDisable()
        {
            draw?.Dispose();
            draw = null;
            if (slots.IsCreated)
            {
                slots.Dispose();
                starts.Dispose();
                instances.Dispose();
                motions.Dispose();
                parts.Dispose();
            }
        }

        private void LateUpdate()
        {
            if (!building)
            {
                return;
            }

            time += UnityEngine.Time.deltaTime;
            Advance();
            CrowdLeader leader = crowd.Leader;
            float appear = VictoryBuild.GiantAppears(brief);
            if (time >= appear)
            {
                leader.Visible = true;
                leader.Flash = 1f - math.saturate((time - appear) / VictoryBuild.GiantFade);
                PiecesDrawn = 0;
                DrawCalls = 0;
                StageGiant(leader);
                if (!headless)
                {
                    DrawSparks();
                }

                return;
            }

            if (headless || pieces == 0)
            {
                PiecesDrawn = 0;
                return;
            }

            if (draw.Stale)
            {
                draw.Dispose();
                CreateDraw();
            }

            Compose();
            Mesh unit = crowd.Swarm.UnitMesh;
            draw.Upload(instances, motions, pieces);
            draw.Draw(unit, pieces, ShowBounds());
            PiecesDrawn = pieces;
            DrawCalls = ToonInstanceDraw.Calls(draw.Route, pieces) + DrawPlates() + DrawSparks();
        }

        // The parts dock and the giant strikes its pose once each, with their clunk (none when the show was skipped).
        private void Advance()
        {
            float figure = Figure;
            for (int part = 0; part < VictoryBuild.Parts; part++)
            {
                float end = VictoryBuild.DockEnd(part, brief);
                float progress = VictoryBuild.DockProgress(part, time, brief);
                float3 place = VictoryBuild.PartOffset(part, progress, figure);
                place.y -= math.sin(math.PI * math.saturate((time - end) / SettleSeconds)) * SettleDip * figure;
                partPlaces[part] = place;
                int bit = 1 << part;
                if (time < end || (docked & bit) != 0)
                {
                    continue;
                }

                docked |= bit;
                if (!skipped)
                {
                    ClaybreakSfx.Play(part == VictoryBuild.Head ? ClaybreakSfx.Cue.DockHeavy : ClaybreakSfx.Cue.Dock);
                    crowd.Shake();
                    Spark(part, figure);
                }
            }

            if (!posed && time >= VictoryBuild.PoseStart(brief))
            {
                posed = true;
                if (!skipped)
                {
                    ClaybreakSfx.Play(ClaybreakSfx.Cue.DockHeavy);
                    crowd.Shake();
                }
            }
        }

        // The smooth giant: still as it appears, a stomp at its pose, then the final blow (when there is one) and the dance.
        private void StageGiant(CrowdLeader leader)
        {
            float sincePose = time - VictoryBuild.PoseStart(brief);
            float sinceResult = time - VictoryBuild.ResultDelay(brief);
            if (sinceResult < 0f)
            {
                float punch = sincePose < 0f ? 0f : math.sin(math.PI * math.saturate(sincePose / PoseSeconds)) * PosePunch;
                leader.Stage(giantGround, giantScale * (1f + punch), FacingCamera, 0f);
            }
            else if (blow)
            {
                StageBlow(leader, sinceResult);
            }
            else
            {
                leader.Stage(giantGround, giantScale, FacingCamera, 1f);
            }
        }

        private Bounds ShowBounds()
        {
            float reach = GiantHeight + 4f;
            return new Bounds(giantGround + new Vector3(0f, reach * 0.5f, -reach), new Vector3(reach * 3f, reach * 2f, reach * 4f));
        }

        // A burst from the joint a part just closed: the ground under a leg, the bottom of the torso and of the head, the
        // inner side of an arm.
        private void Spark(int part, float figure)
        {
            float4 box = VictoryBuild.Box(part, figure);
            bool arm = part == VictoryBuild.LeftArm || part == VictoryBuild.RightArm;
            float x = arm ? box.x - math.sign(box.x) * box.w * 0.5f : box.x;
            float y = arm ? (box.y + box.z) * 0.5f : box.y;
            Vector3 from = giantGround + new Vector3(x, y, -0.2f);
            for (int i = 0; i < SparksPerDock; i++)
            {
                // Fanned upward and outward, every other one slower.
                float angle = math.PI * (0.1f + 0.8f * (i + 0.5f) / SparksPerDock);
                float speed = SparkSpeed * figure * ((i & 1) == 0 ? 1f : 0.6f);
                sparkFrom[sparkNext] = from;
                sparkVelocity[sparkNext] = new Vector2(math.cos(angle), math.sin(angle)) * speed;
                sparkBorn[sparkNext] = time;
                sparkNext = (sparkNext + 1) % SparkCapacity;
            }
        }

        // One plate and its ink border behind each part, from the moment the parts lock: two instanced draws.
        private int DrawPlates()
        {
            float locked = math.saturate((time - VictoryBuild.GatherEnd(brief)) / (VictoryBuild.LockEnd(brief) - VictoryBuild.GatherEnd(brief)));
            if (locked <= 0f)
            {
                return 0;
            }

            float figure = Figure;
            float grown = math.smoothstep(0f, 1f, math.saturate(locked * 2f));
            for (int part = 0; part < VictoryBuild.Parts; part++)
            {
                float4 box = VictoryBuild.Box(part, figure);
                float3 center = new float3(box.x, (box.y + box.z) * 0.5f + 0.06f * figure, PlateBehind) + partPlaces[part];
                var size = new Vector3(box.w + PlateMargin * figure, box.z - box.y + PlateMargin * figure, 1f) * grown;
                Vector3 at = giantGround + (Vector3)center;
                plateMatrices[part] = Matrix4x4.TRS(at, Quaternion.identity, size);
                borderMatrices[part] = Matrix4x4.TRS(at + new Vector3(0f, 0f, 0.03f), Quaternion.identity,
                    size + new Vector3(PlateBorder, PlateBorder, 0f) * (figure * grown));
            }

            // A solid part in a dark tone of the paint, with a thick ink line: the robots are its texture.
            float flash = Flash();
            Color paint = crowd.Swarm.Tint;
            plateProps.SetColor(BaseColor, Color.Lerp(Color.Lerp(paint, PlateInk, 0.45f), Color.white, flash));
            borderProps.SetColor(BaseColor, Color.Lerp(PlateInk, Color.white, flash * 0.6f));
            Bounds bounds = ShowBounds();
            int layer = crowd.Swarm.gameObject.layer;
            var plates = new RenderParams(plateMaterial) { matProps = plateProps, worldBounds = bounds, layer = layer };
            var borders = new RenderParams(plateMaterial) { matProps = borderProps, worldBounds = bounds, layer = layer };
            Graphics.RenderMeshInstanced(borders, plateMesh, 0, borderMatrices, VictoryBuild.Parts);
            Graphics.RenderMeshInstanced(plates, plateMesh, 0, plateMatrices, VictoryBuild.Parts);
            return 2;
        }

        // The sparks alive now, falling and shrinking: one instanced draw.
        private int DrawSparks()
        {
            float figure = Figure;
            int alive = 0;
            for (int i = 0; i < SparkCapacity; i++)
            {
                float age = time - sparkBorn[i];
                if (age < 0f || age >= SparkLife)
                {
                    continue;
                }

                Vector2 velocity = sparkVelocity[i];
                Vector3 at = sparkFrom[i] + new Vector3(velocity.x * age, velocity.y * age - 2f * figure * age * age, 0f);
                float size = SparkSize * figure * (1f - age / SparkLife);
                sparkMatrices[alive++] = Matrix4x4.TRS(at, Quaternion.Euler(0f, 0f, 45f), new Vector3(size, size, 1f));
            }

            if (alive == 0)
            {
                return 0;
            }

            var sparks = new RenderParams(plateMaterial) { matProps = sparkProps, worldBounds = ShowBounds(), layer = crowd.Swarm.gameObject.layer };
            Graphics.RenderMeshInstanced(sparks, plateMesh, 0, sparkMatrices, alive);
            return 1;
        }

        // The glow of the parts: white in the first half of the flash, held until the smooth giant replaces them.
        private float Flash()
        {
            float start = VictoryBuild.FlashStart(brief);
            return math.saturate((time - start) / ((VictoryBuild.GiantAppears(brief) - start) * 0.5f));
        }

        // D42.3 (D43 X): the giant turns to the target, leaps, lands the blow (the target flies off) and hops back to face
        // the camera and dance above the result card.
        private void StageBlow(CrowdLeader leader, float since)
        {
            float leap = since - BlowWindup;
            if (leap < 0f)
            {
                return;
            }

            Vector3 target = new Vector3(giantGround.x, giantGround.y,
                Mathf.Max(giantGround.z, tower.transform.position.z - BlowShort - GiantHeight * 0.5f));
            if (leap < BlowLeap)
            {
                float k = leap / BlowLeap;
                Vector3 at = Vector3.Lerp(giantGround, target, k * k);
                at.y += Mathf.Sin(Mathf.PI * k) * GiantHeight * BlowArc;
                leader.Stage(at, giantScale, 0f, 0f);
                return;
            }

            if (!blowLanded)
            {
                blowLanded = true;
                tower.Knock();
            }

            float back = Mathf.Clamp01((leap - BlowLeap) / BlowReturn);
            Vector3 place = Vector3.Lerp(target, giantGround, Mathf.SmoothStep(0f, 1f, back));
            // The way back is walked, feet on the ground (2026-12-02: nothing bouncy left; before, a second hop).
            leader.Stage(place, giantScale, back < 0.4f ? 0f : FacingCamera, back >= 1f ? 1f : 0f);
        }

        // Each piece: a run from where it stood to its place in its part at the muster point, growing to the piece's size;
        // from there it is locked, facing the camera, and moves with its part; at the flash all of them glow white.
        private void Compose()
        {
            SwarmRenderer swarm = crowd.Swarm;
            SwarmExpression face = swarm.Expression;
            Color tint = Color.Lerp(swarm.Tint, Color.white, Flash()).linear;
            float figure = Figure;
            float gather = math.saturate(time / VictoryBuild.GatherEnd(brief));
            float run = math.smoothstep(0f, 1f, gather);
            float3 ground = giantGround;
            for (int i = 0; i < pieces; i++)
            {
                int part = parts[i];
                float3 slot = slots[i];
                float3 position;
                float size = pieceScale, yaw = FacingCamera;
                float4 motion;
                if (gather < 1f)
                {
                    float3 mustered = ground + slot + VictoryBuild.PartOffset(part, 0f, figure);
                    position = math.lerp(starts[i], mustered, run);
                    size = math.lerp(1f, pieceScale, math.saturate(gather * 1.5f));
                    yaw = 0f;
                    motion = ToonInstanceMotion.Hop(face.Cell, time, i * 0.7f, GatherStride, 0f);
                }
                else
                {
                    position = ground + slot + partPlaces[part];
                    // D41.1: a locked piece is held still (hands and feet at rest) so a part reads as one piece.
                    motion = ToonInstanceMotion.Pack(face.Cell, PieceRestPhase, 0f, 0f);
                }

                var instance = new ToonInstance { Tint = new float4(tint.r, tint.g, tint.b, size) };
                CrowdLeader.ComposeTurned(ref instance, position, yaw, 0f, 0f, size, size);
                instances[i] = instance;
                motions[i] = motion;
            }
        }

        /// <summary>D49: the stride of a piece running to its muster point (radians a second).</summary>
        public const float GatherStride = 12f;

        /// <summary>
        /// The top of the giant's leap at the target, in giant heights: a low, heavy lunge (2026-12-02, user: "robô é algo
        /// pesado e não saltitante"; before 0.45).
        /// </summary>
        public const float BlowArc = 0.22f;

        /// <summary>D41.1: the hop phase a flying piece is held at: |sin| = 0.5, the hands in their middle place.</summary>
        public const float PieceRestPhase = math.PI / 6f;

        private void CreateDraw()
        {
            draw = new ToonInstanceDraw(bodyMaterial, null, capacity, crowd.Swarm.gameObject.layer);
        }
    }
}
