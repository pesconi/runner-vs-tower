using System;
using JungleDegree.StudioKit.Swarm;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// The army on the track (RT-6t.4): an instanced <see cref="SwarmRenderer"/> (no object per unit) led by a
    /// <see cref="CrowdLeader"/> (RT-6t.13). The leader runs forward at the course speed and a finger drag steers it across
    /// the track (the reference drag: target at the press plus the drag in screen widths, kept inside the track); the
    /// sunflower formation follows behind it (its center kept the disc's depth plus a clearance behind the leader, eased
    /// as the army grows or shrinks) and the camera rig follows the formation. The count is the army itself: the leader is
    /// not a unit, never dies at a gate and is never launched. The gates and crates read <see cref="Position"/> (the
    /// leader); the assault takes its units from the outer ring (<see cref="TryTakeOuterUnit"/>).
    /// Runs before the flow and the swarm each frame (the flow runs before the swarm too), so the swarm draws where the
    /// crowd is and how many it holds this frame. No allocation while playing.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class RunCrowd : MonoBehaviour
    {
        [SerializeField] private SwarmRenderer swarm;
        [SerializeField] private SwarmCameraRig cameraRig;
        [SerializeField] private CrowdLeader leader;
        [Tooltip("Gap between the front of the formation and the leader (m).")]
        [Min(0f)] [SerializeField] private float leaderClearance = 0.9f;
        [Tooltip("How fast the formation's distance behind the leader follows the army's size (1/s).")]
        [Min(0.1f)] [SerializeField] private float formationSharpness = 4f;
        [SerializeField] private SwarmDragSettings drag = SwarmDragSettings.Default;
        [Tooltip("Where the run starts along the track (m).")]
        [SerializeField] private float startZ;

        private bool steering;
        private bool dragging;
        private float pressX;
        private float targetAtPress;
        private float leaderZ;
        private float behind;

        /// <summary>Raised with the new army when it changes.</summary>
        public event Action<int> ArmyChanged;

        public SwarmRenderer Swarm => swarm;
        public SwarmCameraRig CameraRig => cameraRig;
        public CrowdLeader Leader => leader;

        /// <summary>Units in the army now.</summary>
        public int Army => swarm.Count;

        /// <summary>The largest army (the swarm capacity: the crowd cap of decision D27).</summary>
        public int MaximumArmy => swarm.Capacity;

        /// <summary>Forward speed along the track (m/s); 0 stands still. The stride follows it (<see cref="StridePace"/>).</summary>
        public float Speed
        {
            get => speed;
            set
            {
                bool paced = !Mathf.Approximately(StridePace(speed), StridePace(value));
                speed = value;
                if (paced)
                {
                    ApplyStride();
                }
            }
        }

        /// <summary>
        /// 2026-12-03 (user: "o andar dele parece que ele está deslizando ao invés de correndo"): the run speed a shape's own
        /// cadence is drawn for (m/s). A faster level steps faster and a slower one slower, in step with the ground, within
        /// <see cref="StridePaceLow"/>..<see cref="StridePaceHigh"/> (no crawl, no blur of legs).
        /// </summary>
        public const float StrideSpeed = 7f;
        public const float StridePaceLow = 0.8f, StridePaceHigh = 2.2f;

        /// <summary>How much faster than its own cadence a shape steps at <paramref name="speed"/> (1 when standing).</summary>
        public static float StridePace(float speed)
        {
            return speed <= 0f ? 1f : Mathf.Clamp(speed / StrideSpeed, StridePaceLow, StridePaceHigh);
        }

        /// <summary>
        /// 2026-12-03 (user: "quando passo por portão que adiciona muitos a crowd tem tipo um congelamento que dura 0.1s"):
        /// the grown formation backs off the leader at most this share of the run speed, so the crowd (and the camera
        /// that follows it) keeps moving forward through a gate that adds many.
        /// </summary>
        public const float BackOffShare = 0.35f;

        private float speed;
        private SwarmMotionSettings stride;
        private bool hasStride;

        private void ApplyStride()
        {
            if (!hasStride)
            {
                return;
            }

            SwarmMotionSettings paced = stride;
            paced.Frequency *= StridePace(speed);
            SwarmMotionBridge.Apply(swarm, paced);
            leader.UseStride(paced);
        }

        /// <summary>D41.5c2: a sideways push on the steering (meters per second, right positive; 0 = calm).</summary>
        public float Wind { get; set; }

        /// <summary>True while a drag steers the crowd (run and assault).</summary>
        public bool Steering
        {
            get => steering;
            set
            {
                steering = value;
                dragging = false;
            }
        }

        /// <summary>
        /// The leader on the ground (RT-6t.13): across where the steering has it now, along where the run is. The gates,
        /// the crates, the firing line and the assault lane read it.
        /// </summary>
        public Vector3 Position => new Vector3(swarm.CenterX, swarm.transform.position.y, leaderZ);

        /// <summary>The formation center on the ground (behind the leader).</summary>
        public Vector3 FormationCenter
        {
            get
            {
                Vector3 origin = swarm.transform.position;
                return new Vector3(swarm.CenterX, origin.y, origin.z);
            }
        }

        /// <summary>How far the formation center stands behind the leader for <paramref name="army"/> units (settled).</summary>
        public float FormationBehind(int army)
        {
            SwarmFormationSettings formation = swarm.Formation;
            // D40: a bigger leader step keeps the front row that much farther behind it.
            Mesh unit = swarm.UnitMesh;
            float halfDepth = unit != null ? unit.bounds.extents.z : 0f;
            return formation.DepthStretch * SunflowerFormation.Radius(army, formation.Spacing) + leaderClearance
                + LeaderTiers.ExtraClearance(LeaderTiers.ScaleFor(army), halfDepth);
        }

        /// <summary>Center of the track across (the swarm keeps its units inside it).</summary>
        public float TrackCenterX => swarm.transform.position.x;

        /// <summary>Half width of the track the crowd is kept in.</summary>
        public float TrackHalfWidth => swarm.LaneHalfWidth;

        /// <summary>Checks the wiring (the flow calls it once at start).</summary>
        public bool TryValidate(out string error)
        {
            if (swarm == null || cameraRig == null || leader == null)
            {
                error = "RunCrowd needs its swarm, camera rig and leader.";
                return false;
            }

            if (!swarm.isActiveAndEnabled)
            {
                error = "the crowd swarm did not start (see the log above).";
                return false;
            }

            if (!leader.isActiveAndEnabled)
            {
                error = "the crowd leader did not start (see the log above).";
                return false;
            }

            if (swarm.LaneHalfWidth <= drag.EdgeMargin)
            {
                error = $"the crowd lane ({swarm.LaneHalfWidth} m half width) must be wider than the drag margin ({drag.EdgeMargin} m).";
                return false;
            }

            error = null;
            return true;
        }

        /// <summary>
        /// Back to the start of the track with <paramref name="army"/> units standing in their formation slots, centered,
        /// still and not steering; the camera jumps to its settled framing.
        /// </summary>
        public void ResetRun(int army)
        {
            Speed = 0f;
            Steering = false;
            PlaceAtStart();
            int next = Mathf.Clamp(army, 0, MaximumArmy);
            swarm.ResetCount(next);
            SnapFormation();
            ArmyChanged?.Invoke(next);
            cameraRig.Snap();
        }

        /// <summary>The same army back to the start of the track, running on (the device gate loops the run).</summary>
        public void RestartRun()
        {
            int army = Army;
            PlaceAtStart();
            swarm.ResetCount(army);
            SnapFormation();
            cameraRig.Snap();
        }

        /// <summary>
        /// Sets the army (clamped to 0..<see cref="MaximumArmy"/>); new units pop in their slots, removed ones are the outer
        /// ring and vanish or, with <see cref="SwarmRemoval.Die"/> (a bad gate), fly out in the ballistic death.
        /// </summary>
        public void SetArmy(int army, SwarmRemoval removal = SwarmRemoval.Vanish)
        {
            int next = Mathf.Clamp(army, 0, MaximumArmy);
            if (next == swarm.Count)
            {
                return;
            }

            swarm.SetCount(next, removal);
            ArmyChanged?.Invoke(next);
        }

        /// <summary>Takes the outermost unit out of the army; <paramref name="position"/> is where it stood. False when empty.</summary>
        public bool TryTakeOuterUnit(out Vector3 position)
        {
            int army = Army;
            if (army == 0)
            {
                position = default;
                return false;
            }

            position = swarm.UnitGroundPosition(army - 1);
            SetArmy(army - 1);
            return true;
        }

        /// <summary>Body color of every unit (the equipped skin).</summary>
        public void Wear(Color color)
        {
            swarm.SetTint(color);
        }

        /// <summary>
        /// The unit shape the crowd (and its leader) is drawn with (one of the generated crowd shapes), with its own hop
        /// (RT-6t.20) and the leader's detailed mesh and outline copy.
        /// </summary>
        public void UseShape(CrowdShapeOption shape)
        {
            swarm.SetUnitMesh(shape.mesh);
            stride = shape.motion;
            hasStride = true;
            leader.UseShape(shape.motion, shape.leaderMesh);
            ApplyStride();
        }

        /// <summary>Shakes the run camera (a bad gate).</summary>
        public void Shake()
        {
            cameraRig.Shake();
        }

        /// <summary>The camera rig follows the crowd again (from its settled framing at once).</summary>
        public void FollowWithCamera()
        {
            cameraRig.ReleaseShot();
        }

        /// <summary>
        /// The camera rig leaves the crowd for a fixed <paramref name="shot"/> of <paramref name="anchor"/> looking toward
        /// <paramref name="target"/> (the assault at the firing line, RT-6t.7), until <see cref="FollowWithCamera"/>.
        /// </summary>
        public void FrameWithCamera(SwarmCameraShot shot, Vector3 anchor, Vector3 target)
        {
            cameraRig.HoldShot(shot, anchor, target);
        }

        private void PlaceAtStart()
        {
            leaderZ = startZ;
            swarm.PlaceCenter(swarm.transform.position.x);
            dragging = false;
        }

        // The formation settled behind the leader for the army now (start, restart): no easing.
        private void SnapFormation()
        {
            leader.SetTier(LeaderTiers.ScaleFor(Army), true);
            behind = FormationBehind(Army);
            PlaceFormation();
            leader.Place(Position, true);
        }

        private void PlaceFormation()
        {
            Transform swarmTransform = swarm.transform;
            Vector3 origin = swarmTransform.position;
            swarmTransform.position = new Vector3(origin.x, origin.y, leaderZ - behind);
        }

        private void Update()
        {
            if (steering)
            {
                ReadDrag();
                Blow(Time.deltaTime);
            }

            leaderZ += Speed * Time.deltaTime;
            // A multiplying gate grows the disc at once: the formation backs off three times faster than it closes up, so
            // the new outer ring does not stay ahead of the leader. But never faster than a share of the run speed: the
            // camera follows the formation, and a crowd that backs off as fast as it runs stands still on the ground.
            float target = FormationBehind(Army);
            behind = target > behind
                ? SwarmCameraMath.Smooth(behind, target, formationSharpness * 3f, Time.deltaTime, BackOffShare * Speed)
                : SwarmCameraMath.Smooth(behind, target, formationSharpness, Time.deltaTime);
            PlaceFormation();
        }

        // The leader is drawn where the steering has it this frame (the swarm moved its center in its Update).
        private void LateUpdate()
        {
            leader.SetTier(LeaderTiers.ScaleFor(Army));
            leader.Place(Position);
        }

        // D41.5c2: the wind moves the steering target (and the press point of a drag, so the finger fights it), kept on the track.
        private void Blow(float seconds)
        {
            if (Wind == 0f)
            {
                return;
            }

            float push = Wind * seconds;
            targetAtPress += push;
            swarm.SteerTo(SwarmSteering.Clamp(swarm.TargetX + push, drag, TrackCenterX, TrackHalfWidth));
        }

        private void ReadDrag()
        {
            if (!PointerInput.TryGetHeld(out Vector2 pointer, out bool pressed))
            {
                dragging = false;
                return;
            }

            if (pressed || !dragging)
            {
                dragging = true;
                pressX = pointer.x;
                targetAtPress = swarm.TargetX;
            }

            swarm.SteerTo(SwarmSteering.DragTarget(targetAtPress, pressX, pointer.x, Screen.width, drag,
                TrackCenterX, TrackHalfWidth));
        }
    }
}
