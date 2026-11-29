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
    /// </summary>
    public sealed class CrowdLeader : MonoBehaviour
    {
        /// <summary>
        /// The leader's size against a crowd unit: 1.6× with the crown (RT-6t.13), 1.9× without it (universo-bibopzi), so the
        /// size alone keeps it apart from the front row.
        /// </summary>
        public const float Scale = 1.9f;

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
        [SerializeField] private SwarmMotionSettings motion = SwarmMotionSettings.Default;
        [SerializeField] private SwarmAnimationSettings unitAnimation = SwarmAnimationSettings.Default;

        private ToonInstanceDraw bodyDraw;
        private ToonInstanceDraw outlineDraw;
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
            ground = position;
            if (snap || !placed)
            {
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
            bodyDraw = null;
            outlineDraw = null;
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
            if (headless || !placed)
            {
                return;
            }

            if (bodyDraw.Stale || outlineDraw.Stale)
            {
                // A route was forced (tests, measurement builds): the other route's draws.
                bodyDraw.Dispose();
                outlineDraw.Dispose();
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
            Compose(Time.time, acrossSpeed);
            bodyDraw.Upload(body, bodyMotion, 1);
            var drawBounds = new Bounds(ground + new Vector3(0f, unitHeight * Scale, 0f), new Vector3(3f, unitHeight * Scale * 2f + 2f, 3f));
            bodyDraw.Draw(unit, 1, drawBounds);
            int calls = 1;
            if (shadowMaterial != null && shadowMesh != null)
            {
                bodyDraw.DrawShadows(shadowMesh, 1, drawBounds);
                calls++;
            }

            if (outlineMesh != null)
            {
                outlineDraw.Upload(outline, bodyMotion, 1);
                outlineDraw.Draw(outlineMesh, 1, drawBounds);
                calls++;
            }

            DrawCalls = calls;
        }

        // Body: the unit's bounce, squash, lean and tilt at the leader's scale; outline: the same transform and motion, its own
        // color as the tint (the shader pushes the hull out on screen).
        private void Compose(float time, float acrossSpeed)
        {
            float bounce = SwarmMotion.Bounce(time, 0f, motion.Frequency);
            float sy = SwarmMotion.ScaleY(time, 0f, motion);
            SwarmExpression face = swarm.Expression;
            bodyMotion[0] = ToonInstanceMotion.Hop(face.Cell, time, 0f, motion.Frequency, face.HandsOpen);
            float sxz = SwarmMotion.SquashXZ(sy);
            float tilt = SwarmAnimation.Tilt(acrossSpeed, unitAnimation);
            Color skin = swarm.Tint.linear;
            var instance = new ToonInstance
            {
                Tint = new float4(skin.r, skin.g, skin.b, Scale * SwarmAnimation.ShadowScale(bounce, 1f, unitAnimation)),
            };
            var position = new float3(ground.x, bounce * motion.HopHeight * Scale, ground.z);
            SwarmAnimation.Compose(ref instance, position, motion.ForwardLean, tilt, sxz * Scale, sy * Scale);
            body[0] = instance;

            outlineColor = OutlineColorFor(swarm.Tint);
            Color accent = outlineColor.linear;
            instance.Tint = new float4(accent.r, accent.g, accent.b, 0f);
            outline[0] = instance;
        }

        private void CreateDraws()
        {
            int layer = swarm.gameObject.layer;
            bodyDraw = new ToonInstanceDraw(bodyMaterial, shadowMaterial, 1, layer);
            outlineDraw = new ToonInstanceDraw(outlineMaterial, null, 1, layer);
        }
    }
}
