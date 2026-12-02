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
    /// show for the worn paint and hat. At a victory every survivor (the crowd at the firing line and the units still in the
    /// air) flies to its own place in a giant Bibopzi, bottom layer first, turning to face the camera, so the giant is visibly
    /// built from them (<see cref="VictoryBuild"/>); then the pieces glow white and the smooth giant leader, wearing the skin,
    /// replaces them and dances above the result card. At a defeat the leader stands alone, turned to the camera, with its
    /// sad face. The pieces are instances of the crowd's own mesh and material in one preallocated draw (no object per
    /// unit, nothing created while playing, rule 2.2.1); the giant is the <see cref="CrowdLeader"/> on a stage.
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
        [Tooltip("Pieces drawn at most (the army cap).")]
        [Min(1)] [SerializeField] private int capacity = ArmyLimit.Units;

        /// <summary>D42.3 (D43 X): the final blow - the giant stands a moment, leaps at the Scrap King and comes back to dance (seconds).</summary>
        public const float BlowWindup = 0.35f, BlowLeap = 0.4f, BlowReturn = 0.5f;

        /// <summary>How far short of the target the leap ends (meters): the punch lands in front of it.</summary>
        public const float BlowShort = 5f;

        /// <summary>D42.4 (D43 X): seconds the whole show takes in its short version (every victory after the first, bosses aside).</summary>
        public const float ShortSeconds = 1.5f;

        /// <summary>The key of the device setting that remembers the full show was seen once.</summary>
        public const string SeenKey = "claybreak.blow.seen";

        private bool blow;
        private bool blowLanded;
        private float speed = 1f;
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

        /// <summary>True when this build ends with the giant's final blow on the target.</summary>
        public bool Blow => blow;

        /// <summary>True once the final blow landed.</summary>
        public bool BlowLanded => blowLanded;

        /// <summary>Seconds from the build's start to the result card: the build, plus the final blow when there is one.</summary>
        public float ResultDelay => FullSeconds / speed;

        /// <summary>Seconds the show takes at its own pace: the build, plus the final blow when there is one.</summary>
        public float FullSeconds => VictoryBuild.ResultDelay + (blow ? BlowWindup + BlowLeap + BlowReturn : 0f);

        /// <summary>True when this build plays its short version (it can be skipped with a tap).</summary>
        public bool Short => speed > 1f;

        /// <summary>True until the full show was seen once on this device.</summary>
        public static bool Unseen => PlayerPrefs.GetInt(SeenKey, 0) == 0;

        /// <summary>Pieces drawn in the last frame (0 once the smooth giant replaced them).</summary>
        public int PiecesDrawn { get; private set; }

        /// <summary>Instanced draws of the last frame.</summary>
        public int DrawCalls { get; private set; }

        public int Capacity => capacity;

        public string Validate()
        {
            if (crowd == null || field == null || bodyMaterial == null)
            {
                return "VictoryShowcase needs the crowd, the assault field and the crowd's material.";
            }

            if (!bodyMaterial.IsKeywordEnabled(ToonShaderIds.InstancesKeyword))
            {
                return $"VictoryShowcase: the material must have {ToonShaderIds.InstancesKeyword} on.";
            }

            return ToonInstanceDraw.ValidateMaterial(bodyMaterial);
        }

        /// <summary>
        /// Starts the victory build at <paramref name="ground"/>: the survivors (the crowd's units and the units in flight) leave
        /// their places for the giant; the crowd and the flyers are emptied (their units are the pieces now) and the leader
        /// waits, hidden, to appear as the smooth giant.
        /// </summary>
        public void Build(Vector3 ground, bool brief = false)
        {
            SwarmRenderer swarm = crowd.Swarm;
            Mesh unit = swarm.UnitMesh;
            unitHeight = unit != null ? unit.bounds.size.y : 1f;
            float3 unitSize = unit != null ? (float3)unit.bounds.size : new float3(1f);
            // D42.2: a sticker is flat; it takes the room of the figure it draws (about as deep as half its width).
            unitSize.z = math.max(unitSize.z, unitSize.x * 0.5f);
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

            pieces = VictoryBuild.Fill(count, unitSize, slots, out pieceScale);
            giantScale = VictoryBuild.GiantScale(pieces);
            giantGround = ground;
            swarm.SetCount(0);
            swarm.ClearDying();
            field.ResetField();
            field.ShowGates(false);
            crowd.Leader.Stage(ground, giantScale, FacingCamera, 1f);
            crowd.Leader.Visible = false;
            crowd.Leader.Flash = 1f;
            time = 0f;
            building = true;
            blow = tower != null && tower.AwaitingBlow;
            blowLanded = false;
            // D42.4: the full show the first time and at a boss (the flow decides); after that it plays in ShortSeconds.
            speed = brief ? Mathf.Max(1f, FullSeconds / ShortSeconds) : 1f;
            if (!brief)
            {
                PlayerPrefs.SetInt(SeenKey, 1);
            }

            Debug.Log($"[Victory] Build: {pieces} pieces of {pieceScale:0.00}x into a {giantScale:0.00}x giant at z={ground.z:0.0}.", this);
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
            }
        }

        /// <summary>Ends the show: no pieces, the leader back to the run.</summary>
        public void Clear()
        {
            building = false;
            blow = false;
            blowLanded = false;
            speed = 1f;
            pieces = 0;
            PiecesDrawn = 0;
            DrawCalls = 0;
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
            }
        }

        private void LateUpdate()
        {
            if (!building)
            {
                return;
            }

            time += UnityEngine.Time.deltaTime * speed;
            CrowdLeader leader = crowd.Leader;
            float appear = VictoryBuild.GiantAppears;
            if (time >= appear)
            {
                leader.Visible = true;
                leader.Flash = 1f - math.saturate((time - appear) / VictoryBuild.GiantFade);
                PiecesDrawn = 0;
                DrawCalls = 0;
                if (blow)
                {
                    StageBlow(leader, time - appear);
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
            float reach = GiantHeight + 4f;
            var bounds = new Bounds(giantGround + new Vector3(0f, reach * 0.5f, -reach), new Vector3(reach * 3f, reach * 2f, reach * 4f));
            draw.Upload(instances, motions, pieces);
            draw.Draw(unit, pieces, bounds);
            PiecesDrawn = pieces;
            DrawCalls = ToonInstanceDraw.Calls(draw.Route, pieces);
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

        // Each piece: waiting where it stood (facing the run), then an arc to its place turning to the camera, a pop as it
        // lands; at the flash all of them glow white and swell a little.
        private void Compose()
        {
            SwarmRenderer swarm = crowd.Swarm;
            SwarmExpression face = swarm.Expression;
            // The glow reaches white in the first half of the flash and holds.
            float flash = math.saturate((time - VictoryBuild.FlashStart) / (VictoryBuild.FlashLength * 0.5f));
            Color tint = Color.Lerp(swarm.Tint, Color.white, flash).linear;
            float3 ground = giantGround;
            for (int i = 0; i < pieces; i++)
            {
                float launch = VictoryBuild.LaunchTime(i, pieces);
                float flight = math.saturate((time - launch) / VictoryBuild.Flight);
                float landed = math.saturate((time - launch - VictoryBuild.Flight) / VictoryBuild.Land);
                float3 slot = slots[i];
                float3 end = ground + slot;
                float eased = math.smoothstep(0f, 1f, flight);
                float3 position = math.lerp(starts[i], end, eased);
                position.y += math.sin(math.PI * flight) * (1.2f + slot.y * 0.5f);
                float pop = 1f + 0.25f * math.sin(math.PI * landed) + 0.1f * flash;
                float size = math.lerp(1f, pieceScale, eased) * pop;
                float yaw = FacingCamera * eased;
                var instance = new ToonInstance { Tint = new float4(tint.r, tint.g, tint.b, size) };
                CrowdLeader.ComposeTurned(ref instance, position, yaw, 0f, 0f, size, size);
                instances[i] = instance;
                // D41.1: a piece is held still (hands and feet at rest, no flapping) so 300 of them read as pieces, not as a
                // cloud of loose dots.
                motions[i] = ToonInstanceMotion.Pack(face.Cell, PieceRestPhase, 0f, 0f);
            }
        }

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
