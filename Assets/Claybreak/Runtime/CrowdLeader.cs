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
    /// the crowd by its size and an outline in a color of its own (<see cref="OutlineColorFor"/>), an inverted hull of its own mesh (shader
    /// <c>Claybreak/LeaderOutline</c>, constant thickness on screen). Everything is drawn through the crowd's instanced
    /// pipeline (<see cref="ToonInstanceDraw"/>: one instance for the body and its blob shadow, one for the outline), so
    /// there is no object per unit and nothing is created while playing. It bounces and leans like the units
    /// (<see cref="SwarmMotion"/>, <see cref="SwarmAnimation"/>). Where it stands is decided by <see cref="RunCrowd"/>
    /// (<see cref="Place"/>); it is not part of the army. RT-6v3.4b: with the crowd's animated material it also sends its
    /// motion vector (hop phase and speed, the crowd's face and hands, <see cref="SwarmRenderer.Expression"/>), so its
    /// spring, hands, key and face move like the crowd's; the outline gets the same vector and moves with them.
    /// D40 (user decision 2026-11-29): its size steps up with the army (<see cref="LeaderTiers"/>, eased, <see cref="SetTier"/>),
    /// and the flow can put it on a stage (<see cref="Stage"/>): anywhere, at any size, turned toward the camera, dancing and
    /// flashing white, as the smooth giant of a victory or alone and sad at a defeat; the run's placement waits until
    /// <see cref="Unstage"/>.
    /// </summary>
    /// <summary>
    /// How the leader is told from its crowd besides its size (user, 2026-12-02: the gold rim "faz parecer bem simplístico";
    /// the alternatives are drawn side by side for the choice, the rim stays the default until it is made).
    /// </summary>
    public enum LeaderMark
    {
        /// <summary>The rim in a color of its own (gold, cyan on a gold-like crowd): the look until now.</summary>
        GoldRim,
        /// <summary>The same rim in the style guide's dark ink: a heavier line of the drawing, no second color.</summary>
        InkLine,
        /// <summary>No rim: a light ring on the ground under the leader.</summary>
        GroundRing,
        /// <summary>No rim, no ring: the size alone.</summary>
        SizeOnly,
    }

    public sealed class CrowdLeader : MonoBehaviour
    {
        /// <summary>
        /// How fast the sideways lean follows the steering (1/s): the lean comes in late and lingers after the leader stops,
        /// the weight of a robot (user, 2026-12-02: "robô é algo pesado e não saltitante").
        /// </summary>
        public const float LeanSharpness = 5f;

        /// <summary>How opaque the ground ring is (<see cref="LeaderMark.GroundRing"/>).</summary>
        public const float RingOpacity = 0.9f;

        private static readonly int RingColor = Shader.PropertyToID("_ShadowColor");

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

        /// <summary>The leader's outline color: a warm gold, apart from every world's track and from most crowd colors.</summary>
        public static readonly Color OutlineGold = new Color(1f, 0.82f, 0.25f);

        /// <summary>The outline color on a yellowish crowd (gold would melt into it): a light cyan.</summary>
        public static readonly Color OutlineCyan = new Color(0.45f, 0.95f, 1f);

        /// <summary>
        /// Squared sRGB distance under which a crowd counts as gold-like (orange and lime worlds, the coral and mango skins): the
        /// pink, violet, blue and teal crowds keep the gold at 0.37 or more.
        /// </summary>
        public const float GoldClearance = 0.3f;

        /// <summary>
        /// The outline color for a crowd of <paramref name="crowd"/> (sRGB): gold, the leader's own color, unless the crowd is
        /// gold-like (<see cref="GoldClearance"/>); then cyan, so the rim always stands out against the units around the leader.
        /// </summary>
        public static Color OutlineColorFor(Color crowd)
        {
            return Distance(crowd, OutlineGold) >= GoldClearance ? OutlineGold : OutlineCyan;
        }

        private static float Distance(Color a, Color b)
        {
            float r = a.r - b.r;
            float g = a.g - b.g;
            float bl = a.b - b.b;
            return r * r + g * g + bl * bl;
        }

        [Tooltip("The crowd: the leader wears its shape and tint and draws on its layer.")]
        [SerializeField] private SwarmRenderer swarm;
        [Tooltip("StudioKit/ToonVinyl with the instances keyword (the crowd's material).")]
        [SerializeField] private Material bodyMaterial;
        [Tooltip("StudioKit/BlobShadowInstanced (the crowd's shadow).")]
        [SerializeField] private Material shadowMaterial;
        [SerializeField] private Mesh shadowMesh;
        [Tooltip("Claybreak/LeaderOutline with the instances keyword and the body material's layout (animated or not).")]
        [SerializeField] private Material outlineMaterial;
        [SerializeField] private LeaderMark mark = LeaderMark.GoldRim;
        [Tooltip("StudioKit/BlobShadowInstanced in a light color, with the body material's layout (the ring of LeaderMark.GroundRing).")]
        [SerializeField] private Material ringMaterial;
        [SerializeField] private Mesh ringMesh;
        [SerializeField] private SwarmMotionSettings motion = SwarmMotionSettings.Default;
        [SerializeField] private SwarmAnimationSettings unitAnimation = SwarmAnimationSettings.Default;

        private ToonInstanceDraw bodyDraw;
        private ToonInstanceDraw outlineDraw;
        private ToonInstanceDraw ringDraw;
        private float lean;
        private NativeArray<ToonInstance> body;
        private NativeArray<ToonInstance> outline;
        private NativeArray<float4> bodyMotion;
        private bool headless;
        private Vector3 ground;
        private float lastX;
        private bool placed;
        private Color outlineColor = OutlineGold;
        private Mesh measuredMesh;
        private float unitHeight = 1f;
        private Mesh leaderMesh;
        private Mesh outlineMesh;
        private float currentScale = Scale;
        private float targetScale = Scale;
        private bool staged;
        private float stageScale = Scale;
        private float stageYaw;
        private float stageDance;

        /// <summary>How the leader is marked now (<see cref="LeaderMark"/>).</summary>
        public LeaderMark Mark
        {
            get => mark;
            set => mark = value;
        }

        /// <summary>The sideways lean drawn now (radians): the steering's, late (<see cref="LeanSharpness"/>).</summary>
        public float Lean => lean;

        /// <summary>The hop the leader draws with now (the worn shape's, RT-6t.20).</summary>
        public SwarmMotionSettings Motion => motion;

        /// <summary>
        /// The worn shape's hop (RT-6t.20): the leader hops like its crowd. RT-6v3.4a: <paramref name="mesh"/> is the shape's
        /// detailed level (null = the crowd's mesh); <paramref name="outlineCopy"/> its outline copy (smoothed normals, null =
        /// no outline: the size still tells the leader apart).
        /// </summary>
        public void UseShape(in SwarmMotionSettings hop, Mesh mesh, Mesh outlineCopy)
        {
            motion = hop;
            leaderMesh = mesh;
            outlineMesh = outlineCopy;
        }

        /// <summary>The mesh the leader draws now: the worn shape's detailed level, or the crowd's.</summary>
        public Mesh BodyMesh => leaderMesh != null ? leaderMesh : swarm.UnitMesh;

        /// <summary>The outline copy drawn now (null = none).</summary>
        public Mesh OutlineMesh => outlineMesh;

        /// <summary>Where the leader stands on the ground now.</summary>
        public Vector3 Ground => ground;

        /// <summary>The outline color drawn last (<see cref="OutlineColorFor"/> of the crowd's tint).</summary>
        public Color OutlineColor => outlineColor;

        /// <summary>Instanced draws of the last frame (body, shadow, outline).</summary>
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
            if (swarm == null || bodyMaterial == null || outlineMaterial == null)
            {
                return "CrowdLeader needs the crowd, its material and the outline material.";
            }

            if (!bodyMaterial.IsKeywordEnabled(ToonShaderIds.InstancesKeyword) || !outlineMaterial.IsKeywordEnabled(ToonShaderIds.InstancesKeyword))
            {
                return $"CrowdLeader: the body and outline materials must have {ToonShaderIds.InstancesKeyword} on.";
            }

            if (ToonInstanceMotion.LayoutOf(bodyMaterial) != ToonInstanceMotion.LayoutOf(outlineMaterial))
            {
                return "CrowdLeader: the outline material must have the body material's instance layout (the animated keyword on both or neither).";
            }

            return ToonInstanceDraw.ValidateMaterial(bodyMaterial) ?? ToonInstanceDraw.ValidateMaterial(outlineMaterial)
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
            outline = new NativeArray<ToonInstance>(1, Allocator.Persistent);
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (!headless)
            {
                CreateDraws();
            }
        }

        private void OnDisable()
        {
            bodyDraw?.Dispose();
            outlineDraw?.Dispose();
            ringDraw?.Dispose();
            bodyDraw = null;
            outlineDraw = null;
            ringDraw = null;
            if (body.IsCreated)
            {
                body.Dispose();
            }

            if (bodyMotion.IsCreated)
            {
                bodyMotion.Dispose();
            }

            if (outline.IsCreated)
            {
                outline.Dispose();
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

            if (bodyDraw.Stale || outlineDraw.Stale || (ringDraw != null && ringDraw.Stale))
            {
                // A route was forced (tests, measurement builds): the other route's draws.
                bodyDraw.Dispose();
                outlineDraw.Dispose();
                ringDraw?.Dispose();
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

            if (outlineMesh != null && (mark == LeaderMark.GoldRim || mark == LeaderMark.InkLine))
            {
                outlineDraw.Upload(outline, bodyMotion, 1);
                outlineDraw.Draw(outlineMesh, 1, drawBounds);
                calls++;
            }

            if (mark == LeaderMark.GroundRing && ringDraw != null && !staged)
            {
                // The body's own instance: the ring stands under the feet at the leader's size.
                if (ringDraw.Layout == ToonInstanceLayout.Animated)
                {
                    ringDraw.Upload(body, bodyMotion, 1);
                }
                else
                {
                    ringDraw.Upload(body, 1);
                }

                // The team's color (the crowd's paint): a white ring would vanish on a light track.
                Color team = swarm.Tint.linear;
                ringDraw.SetVector(RingColor, new Vector4(team.r, team.g, team.b, RingOpacity));
                ringDraw.Draw(ringMesh, 1, drawBounds);
                calls++;
            }

            DrawCalls = calls;
        }

        // Body: the unit's bounce, squash, lean and tilt at the leader's scale; outline: the same transform and motion, its own
        // color as the tint (the shader pushes the hull out on screen).
        private void Compose(float time, float tilt, float scale)
        {
            float bounce = SwarmMotion.Bounce(time, 0f, motion.Frequency);
            float sy = SwarmMotion.ScaleY(time, 0f, motion);
            SwarmExpression face = swarm.Expression;
            bodyMotion[0] = ToonInstanceMotion.Hop(face.Cell, time, 0f, motion.Frequency, face.HandsOpen);
            float sxz = SwarmMotion.SquashXZ(sy);
            Color skin = Color.Lerp(swarm.Tint, Color.white, Mathf.Clamp01(Flash)).linear;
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

            outlineColor = mark == LeaderMark.InkLine ? UiColors.Ink : OutlineColorFor(swarm.Tint);
            Color accent = outlineColor.linear;
            instance.Tint = new float4(accent.r, accent.g, accent.b, 0f);
            outline[0] = instance;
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
            outlineDraw = new ToonInstanceDraw(outlineMaterial, null, 1, layer);
            ringDraw = ringMaterial != null && ringMesh != null ? new ToonInstanceDraw(ringMaterial, null, 1, layer) : null;
        }
    }
}
