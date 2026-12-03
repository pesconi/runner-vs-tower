using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak
{
    /// <summary>
    /// The crowd's leader (RT-6t.13, user decision 2026-11-22): one unit of the crowd's shape and color, <see cref="Scale"/>
    /// times bigger, drawn at the front of the formation. Since universo-bibopzi (2026-11-29, user's direction: "ao invés do
    /// player ter uma coroa, talvez só por ele ser maior, talvez ter um contorno diferente") it wears no crown: it is told from
    /// the crowd by its size and, since D48 = C (2026-12-02), by the captain's own body paint with the team's color on its trim
    /// (<see cref="CaptainColorFor(Color)"/>; before, a rim in gold). Everything is drawn through the crowd's instanced
    /// pipeline (<see cref="ToonInstanceDraw"/>: one instance for the body and its blob shadow), so
    /// there is no object per unit and nothing is created while playing. It bounces and leans like the units
    /// (<see cref="SwarmMotion"/>, <see cref="SwarmAnimation"/>). Where it stands is decided by <see cref="RunCrowd"/>
    /// (<see cref="Place"/>); it is not part of the army. RT-6v3.4b: with the crowd's animated material it also sends its
    /// motion vector (hop phase and speed, the crowd's face and hands, <see cref="SwarmRenderer.Expression"/>), so its
    /// spring, hands, key and face move like the crowd's.
    /// D40 (user decision 2026-11-29): its size steps up with the army (<see cref="LeaderTiers"/>, eased, <see cref="SetTier"/>),
    /// and the flow can put it on a stage (<see cref="Stage"/>): anywhere, at any size, turned toward the camera, dancing and
    /// flashing white, as the smooth giant of a victory or alone and sad at a defeat; the run's placement waits until
    /// <see cref="Unstage"/>.
    /// </summary>
    public sealed class CrowdLeader : MonoBehaviour
    {
        /// <summary>
        /// How fast the sideways lean follows the steering (1/s): the lean comes in late and lingers after the leader stops,
        /// the weight of a robot (user, 2026-12-02: "robô é algo pesado e não saltitante").
        /// </summary>
        public const float LeanSharpness = 5f;

        /// <summary>
        /// The leader's size against a crowd unit with a small army: 1.6× with the crown (RT-6t.13), 1.9× without it
        /// (universo-bibopzi), so the size alone keeps it apart from the front row. D40: bigger armies step it up
        /// (<see cref="LeaderTiers"/>).
        /// </summary>
        public const float Scale = 1.9f;

        /// <summary>How fast the drawn size follows a new step (1/s).</summary>
        public const float TierSharpness = 6f;

        /// <summary>D41.1: the staged dance's sway around the vertical at full dance (radians, ~13°).</summary>
        public const float DanceYaw = 0.22f;

        /// <summary>D41.1: the staged dance's side rock at full dance (radians, ~6°), with the sway.</summary>
        public const float DanceRock = 0.1f;

        /// <summary>
        /// D48 = C (user, 2026-12-02: "colocar algo que diferencie o robô chefe, a crowd não precisa necessariamente ser igual
        /// a ele"): no rim. The leader is the captain: its body in a paint of its own (the dark slate: the user's pick of four, "4"; a white one melts into the pale track), its trim (band, joints,
        /// antenna) in the team's color, so it belongs to its crowd and is never one of it.
        /// </summary>
        public static readonly Color CaptainSlate = new Color(0.29f, 0.25f, 0.36f);

        /// <summary>The captain's body on a crowd that is itself dark, near the slate: gold.</summary>
        public static readonly Color CaptainGold = new Color(1f, 0.77f, 0.16f);

        /// <summary>Squared sRGB distance under which a crowd counts as near the captain's paint (it would melt into it).</summary>
        public const float PaintClearance = 0.12f;

        /// <summary>The captain's body color for a crowd of <paramref name="crowd"/> (sRGB) and a wanted <paramref name="paint"/>.</summary>
        public static Color CaptainColorFor(Color crowd, Color paint)
        {
            if (Distance(crowd, paint) >= PaintClearance)
            {
                return paint;
            }

            return Distance(crowd, CaptainSlate) >= PaintClearance ? CaptainSlate : CaptainGold;
        }

        /// <summary>The captain's body color for a crowd of <paramref name="crowd"/> (sRGB): slate, gold on a dark crowd.</summary>
        public static Color CaptainColorFor(Color crowd) => CaptainColorFor(crowd, CaptainSlate);

        private static float Distance(Color a, Color b)
        {
            float r = a.r - b.r;
            float g = a.g - b.g;
            float bl = a.b - b.b;
            return r * r + g * g + bl * bl;
        }

        private static readonly int AccentColor = Shader.PropertyToID("_AccentColor");

        [Tooltip("The crowd: the leader wears its shape and tint and draws on its layer.")]
        [SerializeField] private SwarmRenderer swarm;
        [Tooltip("StudioKit/ToonVinyl with the instances keyword (the crowd's material).")]
        [SerializeField] private Material bodyMaterial;
        [Tooltip("StudioKit/BlobShadowInstanced (the crowd's shadow).")]
        [SerializeField] private Material shadowMaterial;
        [SerializeField] private Mesh shadowMesh;
        [Tooltip("The captain's body paint (its trim takes the team's color).")]
        [SerializeField] private Color captainPaint = new Color(1f, 0.96f, 0.9f);
        [SerializeField] private SwarmMotionSettings motion = SwarmMotionSettings.Default;
        [SerializeField] private SwarmAnimationSettings unitAnimation = SwarmAnimationSettings.Default;

        private ToonInstanceDraw bodyDraw;
        private float lean;
        private NativeArray<ToonInstance> body;
        private NativeArray<float4> bodyMotion;
        private bool headless;
        private Vector3 ground;
        private float lastX;
        private bool placed;
        private Color bodyColor = Color.white;
        private Color ownAccent = Color.white;
        private Mesh measuredMesh;
        private float unitHeight = 1f;
        private Mesh leaderMesh;
        private float currentScale = Scale;
        private float targetScale = Scale;
        private bool staged;
        private float stageScale = Scale;
        private float stageYaw;
        private float stageDance;

        /// <summary>
        /// True (the default): the captain's look. False: the crowd's own paint on the leader (the shop's fitting room shows
        /// a paint on it).
        /// </summary>
        public bool Captain { get; set; } = true;

        /// <summary>The captain's body paint (data; <see cref="CaptainColorFor(Color, Color)"/> keeps it apart from the crowd).</summary>
        public Color CaptainPaint
        {
            get => captainPaint;
            set => captainPaint = value;
        }

        /// <summary>The body color drawn last (sRGB, before the flash).</summary>
        public Color BodyColor => bodyColor;

        /// <summary>The sideways lean drawn now (radians): the steering's, late (<see cref="LeanSharpness"/>).</summary>
        public float Lean => lean;

        /// <summary>The hop the leader draws with now (the worn shape's, RT-6t.20).</summary>
        public SwarmMotionSettings Motion => motion;

        /// <summary>
        /// The worn shape's hop (RT-6t.20): the leader steps like its crowd. RT-6v3.4a: <paramref name="mesh"/> is the shape's
        /// detailed level (null = the crowd's mesh).
        /// </summary>
        public void UseShape(in SwarmMotionSettings hop, Mesh mesh)
        {
            motion = hop;
            leaderMesh = mesh;
        }

        /// <summary>The stride the leader steps with from now on (the crowd's, paced to the run speed).</summary>
        public void UseStride(in SwarmMotionSettings hop)
        {
            motion = hop;
        }

        /// <summary>The mesh the leader draws now: the worn shape's detailed level, or the crowd's.</summary>
        public Mesh BodyMesh => leaderMesh != null ? leaderMesh : swarm.UnitMesh;

        /// <summary>Where the leader stands on the ground now.</summary>
        public Vector3 Ground => ground;

        /// <summary>Instanced draws of the last frame (body, shadow).</summary>
        public int DrawCalls { get; private set; }

        /// <summary>The size drawn now against a crowd unit (the step's, eased; the stage's while staged).</summary>
        public float CurrentScale => staged ? stageScale : currentScale;

        /// <summary>The size of the step the leader is growing (or shrinking) to.</summary>
        public float TargetScale => targetScale;

        /// <summary>True while the flow holds the leader on a stage (<see cref="Stage"/>).</summary>
        public bool Staged => staged;

        /// <summary>False hides the leader (its pieces are flying to build the giant).</summary>
        public bool Visible { get; set; } = true;

        /// <summary>0..1: the body glows from its skin to white (the flash of the victory build).</summary>
        public float Flash { get; set; }

        /// <summary>The size step to grow to (<see cref="LeaderTiers.ScaleFor"/> of the army); <paramref name="snap"/> jumps there.</summary>
        public void SetTier(float scale, bool snap = false)
        {
            targetScale = scale;
            if (snap)
            {
                currentScale = scale;
            }
        }

        /// <summary>
        /// Holds the leader on <paramref name="position"/> (ground) at <paramref name="scale"/>, turned by <paramref name="yaw"/>
        /// (radians; π faces a camera behind the run), swaying and stepping with <paramref name="dance"/> (0 = still, 1 = a
        /// victory dance) until <see cref="Unstage"/>.
        /// </summary>
        public void Stage(Vector3 position, float scale, float yaw, float dance)
        {
            staged = true;
            ground = position;
            lastX = position.x;
            placed = true;
            stageScale = scale;
            stageYaw = yaw;
            stageDance = dance;
        }

        /// <summary>Back to the run: placed by the crowd again, visible, not flashing, at its step's size.</summary>
        public void Unstage()
        {
            staged = false;
            Visible = true;
            Flash = 0f;
            currentScale = targetScale;
        }

        public string Validate()
        {
            if (swarm == null || bodyMaterial == null)
            {
                return "CrowdLeader needs the crowd and its material.";
            }

            if (!bodyMaterial.IsKeywordEnabled(ToonShaderIds.InstancesKeyword))
            {
                return $"CrowdLeader: the body material must have {ToonShaderIds.InstancesKeyword} on.";
            }

            return ToonInstanceDraw.ValidateMaterial(bodyMaterial)
                ?? (shadowMaterial != null ? ToonInstanceDraw.ValidateMaterial(shadowMaterial) : null);
        }

        /// <summary>Puts the leader on the ground at <paramref name="position"/>; <paramref name="snap"/> skips the lean.</summary>
        public void Place(Vector3 position, bool snap = false)
        {
            if (staged)
            {
                return;
            }

            ground = position;
            if (snap || !placed)
            {
                lean = 0f;
                lastX = position.x;
                placed = true;
            }
        }

        private void OnEnable()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[Leader] " + error, this);
                enabled = false;
                return;
            }

            body = new NativeArray<ToonInstance>(1, Allocator.Persistent);
            bodyMotion = new NativeArray<float4>(1, Allocator.Persistent);
            ownAccent = bodyMaterial.HasProperty(AccentColor) ? bodyMaterial.GetColor(AccentColor) : Color.white;
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (!headless)
            {
                CreateDraws();
            }
        }

        private void OnDisable()
        {
            bodyDraw?.Dispose();
            bodyDraw = null;
            if (body.IsCreated)
            {
                body.Dispose();
            }

            if (bodyMotion.IsCreated)
            {
                bodyMotion.Dispose();
            }

            DrawCalls = 0;
        }

        // The leader reads the crowd's shape and tint, not its instances: no ordering with the swarm's own LateUpdate.
        private void LateUpdate()
        {
            currentScale = JungleDegree.StudioKit.Swarm.SwarmCameraMath.Smooth(currentScale, targetScale, TierSharpness,
                Mathf.Max(Time.deltaTime, 1e-4f));
            if (headless || !placed || !Visible)
            {
                DrawCalls = 0;
                return;
            }

            if (bodyDraw.Stale)
            {
                // A route was forced (tests, measurement builds): the other route's draws.
                bodyDraw.Dispose();
                CreateDraws();
            }

            Mesh unit = BodyMesh;
            if (unit != measuredMesh)
            {
                unitHeight = unit.bounds.max.y;
                measuredMesh = unit;
            }

            float deltaTime = Mathf.Max(Time.deltaTime, 1e-4f);
            float acrossSpeed = (ground.x - lastX) / deltaTime;
            lastX = ground.x;
            float scale = CurrentScale;
            lean = JungleDegree.StudioKit.Swarm.SwarmCameraMath.Smooth(lean, SwarmAnimation.Tilt(acrossSpeed, unitAnimation), LeanSharpness, deltaTime);
            Compose(Time.time, lean, scale);
            // The captain's trim in the team's color; the crowd's own look keeps the material's trim.
            Color trim = Captain ? swarm.Tint : ownAccent;
            bodyDraw.SetVector(AccentColor, new Vector4(trim.r, trim.g, trim.b, 1f));
            bodyDraw.Upload(body, bodyMotion, 1);
            float extent = unitHeight * scale;
            var drawBounds = new Bounds(ground + new Vector3(0f, extent, 0f), new Vector3(extent + 3f, extent * 2f + 2f, extent + 3f));
            bodyDraw.Draw(unit, 1, drawBounds);
            int calls = 1;
            if (shadowMaterial != null && shadowMesh != null)
            {
                bodyDraw.DrawShadows(shadowMesh, 1, drawBounds);
                calls++;
            }

            DrawCalls = calls;
        }

        // Body: the unit's stride, squash, lean and tilt at the leader's scale, in the captain's paint.
        private void Compose(float time, float tilt, float scale)
        {
            float bounce = SwarmMotion.Bounce(time, 0f, motion.Frequency);
            float sy = SwarmMotion.ScaleY(time, 0f, motion);
            SwarmExpression face = swarm.Expression;
            bodyMotion[0] = ToonInstanceMotion.Hop(face.Cell, time, 0f, motion.Frequency, face.HandsOpen);
            float sxz = SwarmMotion.SquashXZ(sy);
            bodyColor = Captain ? CaptainColorFor(swarm.Tint, captainPaint) : swarm.Tint;
            Color skin = Color.Lerp(bodyColor, Color.white, Mathf.Clamp01(Flash)).linear;
            var instance = new ToonInstance
            {
                Tint = new float4(skin.r, skin.g, skin.b, scale * SwarmAnimation.ShadowScale(bounce, 1f, unitAnimation)),
            };
            // The hop grows with the size up to the largest run leader (a giant does not jump out of its framing).
            var position = new float3(ground.x, bounce * motion.HopHeight * Mathf.Min(scale, LeaderTiers.Largest), ground.z);
            if (staged)
            {
                // A dance: a sway around the turn toward the camera and a side rock together, one side per hop (D41.1: the
                // bounce is |sin(t·f)|, so sin(t·f) crosses the middle at each landing and peaks in the air; before, a stray π
                // made it 4 sways and 8 rocks a second, off the hop's beat).
                float beat = time * motion.Frequency;
                float sway = Mathf.Sin(beat) * stageDance;
                float yaw = stageYaw + sway * DanceYaw;
                float rock = sway * DanceRock;
                ComposeTurned(ref instance, position, yaw, motion.ForwardLean * (1f - stageDance), rock, sxz * scale, sy * scale);
            }
            else
            {
                SwarmAnimation.Compose(ref instance, position, motion.ForwardLean, tilt, sxz * scale, sy * scale);
            }

            body[0] = instance;
        }

        /// <summary>
        /// <see cref="SwarmAnimation.Compose"/> turned by <paramref name="yaw"/> about the vertical (radians): turn · lean (x) ·
        /// tilt (z) · scale (x and z by <paramref name="scaleXZ"/>, y by <paramref name="scaleY"/>), at <paramref name="position"/>.
        /// </summary>
        public static void ComposeTurned(ref ToonInstance instance, float3 position, float yaw, float lean, float tilt, float scaleXZ, float scaleY)
        {
            float3x3 r = math.mul(float3x3.RotateY(yaw), math.mul(float3x3.RotateX(lean), float3x3.RotateZ(tilt)));
            instance.Row0 = new float4(r.c0.x * scaleXZ, r.c1.x * scaleY, r.c2.x * scaleXZ, position.x);
            instance.Row1 = new float4(r.c0.y * scaleXZ, r.c1.y * scaleY, r.c2.y * scaleXZ, position.y);
            instance.Row2 = new float4(r.c0.z * scaleXZ, r.c1.z * scaleY, r.c2.z * scaleXZ, position.z);
        }

        private void CreateDraws()
        {
            int layer = swarm.gameObject.layer;
            bodyDraw = new ToonInstanceDraw(bodyMaterial, shadowMaterial, 1, layer);
        }
    }
}
