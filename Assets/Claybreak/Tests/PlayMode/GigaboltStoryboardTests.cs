using System;
using System.Collections;
using System.IO;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Claybreak.Tests
{
    /// <summary>
    /// D49 (user, 2026-12-02: "o se unir para construir o Gigabolt ainda ta bem simples e ruim"): the storyboard of a new
    /// victory build, drawn in the game's own scene before anything changes in the game. The survivors lock into six blocks
    /// (two legs, torso, two arms, head: the proportions of the giant's own drawing), each block a rigid module on a dark
    /// plate, and the blocks dock one after the other; then the flash and the smooth giant, as today. This is a sketch: the
    /// pieces are the crowd's own instanced stickers and the giant is the staged leader, but the blocks, their plates and the
    /// cameras live only here. Eight panels, written as <c>gigabolt-storyboard-quadros.png</c>.
    /// Runs only when asked and with a GPU (batchmode without -nographics):
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.GigaboltStoryboardTests -gigaboltStoryboardDir &lt;folder&gt;</c>.
    /// </summary>
    public sealed class GigaboltStoryboardTests
    {
        private const string FolderArgument = "-gigaboltStoryboardDir";
        private const string CrowdMaterialPath = "Assets/Claybreak/Content/Generated/Stickers/CrowdSticker.mat";
        private const int Width = 540;
        private const int Height = 1177;
        private const int Panels = 9;
        private const int SmallArmy = 40;

        /// <summary>Share of the sticker's cell the figure fills (height), and the figure's width against its height.</summary>
        private const float FigureInCell = 0.82f;

        // The six blocks in the giant's own proportions (shares of the giant's height): center x, bottom, top, width.
        private static readonly float4[] Blocks =
        {
            new float4(-0.075f, 0f, 0.33f, 0.115f), // left leg
            new float4(0.075f, 0f, 0.33f, 0.115f), // right leg
            new float4(0f, 0.33f, 0.61f, 0.27f), // torso
            new float4(-0.215f, 0.3f, 0.62f, 0.115f), // left arm
            new float4(0.215f, 0.3f, 0.62f, 0.115f), // right arm
            new float4(0f, 0.62f, 0.92f, 0.42f), // head
        };

        // Where each block is put together on the ground before it docks (meters from its docked place: x, z).
        private static readonly float2[] Muster =
        {
            new float2(-0.9f, -2f), new float2(0.9f, -2f), new float2(-2.9f, -3.2f),
            new float2(-3.5f, -0.8f), new float2(3.5f, -0.8f), new float2(2.9f, -3.2f),
        };

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator DrawTheStoryboard()
        {
            string folder = ShapeSkinCaptureTests.Argument(FolderArgument);
            if (folder == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore($"capture only with a GPU and {FolderArgument} <folder>");
            }

            Directory.CreateDirectory(folder);
#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = UnityEngine.Object.FindFirstObjectByType<ClaybreakFlow>();
            Assert.IsTrue(flow.enabled, "the flow disabled itself (see the log)");
            yield return WaitFor(() => flow.State == FlowState.Assault, 60f);
            Assert.AreEqual(FlowState.Assault, flow.State, "the run never reached the firing line");
            RunCrowd crowd = flow.Crowd;
            crowd.SetArmy(crowd.MaximumArmy);
            yield return new WaitForSeconds(1.2f);
            flow.EditorEndLevel(true);
            VictoryShowcase showcase = flow.Showcase;
            Assert.IsTrue(showcase.Building);
            int pieces = showcase.Pieces;
            yield return WaitFor(() => showcase.Time > showcase.FullSeconds + 0.4f, 15f);

            // The game's show is over: the sketch takes the stage (the giant stays the staged leader).
            showcase.enabled = false;
            Time.timeScale = 0f;
            CrowdLeader leader = crowd.Leader;
            SwarmRenderer swarm = crowd.Swarm;
            Mesh unit = swarm.UnitMesh;
            Vector3 ground = showcase.GiantGround;
            float giantScale = showcase.GiantScale;
            float figure = giantScale * unit.bounds.size.y * FigureInCell; // the giant's drawn height (m)
            var material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(CrowdMaterialPath);
            Camera main = crowd.CameraRig.GetComponent<Camera>();
            var cameraObject = new GameObject("StoryboardCamera");
            Camera view = cameraObject.AddComponent<Camera>();
            view.CopyFrom(main);
            view.fieldOfView = VictoryShowcase.ResultFov;
            main.enabled = false;

            var stage = new GameObject("StoryboardStage").AddComponent<Stage>();
            stage.Create(material, unit, pieces, swarm.gameObject.layer, view, ground, figure, unit.bounds.size.y * FigureInCell,
                swarm.Tint, swarm.Expression.Cell);
            Debug.Log($"[GigaboltStoryboard] pieces={pieces} piece scale={stage.PieceScale:0.00} giant={giantScale:0.00} figure={figure:0.00} m ground={ground}");

            using var shot = new ShapeSkinCaptureTests.Shot(view, Width, Height);
            using var sheet = new ShapeSkinCaptureTests.Sheet(Panels, 1, Width, Height);
            float h = figure;
            Stage small = null;
            for (int panel = 0; panel < Panels; panel++)
            {
                if (panel != 8)
                {
                    leader.Visible = false;
                }

                stage.White = 0f;
                stage.Plates = panel >= 1;
                Vector3 from, at;
                switch (panel)
                {
                    case 0: // the call: the crowd runs to six muster points
                        stage.Pose(0.45f, 0f, 0f, 0f, 0f, 0f, 0f);
                        from = new Vector3(0f, 1.0f * h, -3.3f * h);
                        at = new Vector3(0f, 0.1f * h, -0.9f * h);
                        break;
                    case 1: // six blocks stand on the ground
                        stage.Pose(1f, 0f, 0f, 0f, 0f, 0f, 0f);
                        from = new Vector3(0f, 0.75f * h, -3.0f * h);
                        at = new Vector3(0f, 0.12f * h, -0.9f * h);
                        break;
                    case 2: // the legs are in, the torso is on its way
                        stage.Pose(1f, 1f, 1f, 0.55f, 0f, 0f, 0f);
                        from = new Vector3(-0.25f * h, 0.2f * h, -2.3f * h);
                        at = new Vector3(0f, 0.36f * h, 0f);
                        break;
                    case 3: // the torso is in, the camera goes around
                        stage.Pose(1f, 1f, 1f, 1f, 0.25f, 0.1f, 0f);
                        from = new Vector3(0.2f * h, 0.25f * h, -2.1f * h);
                        at = new Vector3(0f, 0.4f * h, 0f);
                        break;
                    case 4: // the arms slide in from the sides
                        stage.Pose(1f, 1f, 1f, 1f, 1f, 0.6f, 0f);
                        from = new Vector3(0f, 0.3f * h, -2.0f * h);
                        at = new Vector3(0f, 0.45f * h, 0f);
                        break;
                    case 5: // slow motion: the head comes down
                        stage.Pose(1f, 1f, 1f, 1f, 1f, 1f, 0.8f);
                        from = new Vector3(0.1f * h, 0.15f * h, -1.75f * h);
                        at = new Vector3(0f, 0.66f * h, 0f);
                        break;
                    case 6: // the flash
                        stage.Pose(1f, 1f, 1f, 1f, 1f, 1f, 1f);
                        stage.White = 1f;
                        from = new Vector3(0f, 0.3f * h, -1.9f * h);
                        at = new Vector3(0f, 0.5f * h, 0f);
                        break;
                    case 8: // the same build with a small army: fewer, bigger pieces in the same blocks
                        leader.Visible = false;
                        stage.Hide();
                        small = new GameObject("StoryboardStageSmall").AddComponent<Stage>();
                        small.Create(material, unit, SmallArmy, swarm.gameObject.layer, view, ground, figure, unit.bounds.size.y * FigureInCell,
                            swarm.Tint, swarm.Expression.Cell);
                        small.Plates = true;
                        small.Pose(1f, 1f, 1f, 1f, 1f, 1f, 0.8f);
                        Debug.Log($"[GigaboltStoryboard] small army {SmallArmy}: piece scale={small.PieceScale:0.00}");
                        from = new Vector3(0.1f * h, 0.15f * h, -1.75f * h);
                        at = new Vector3(0f, 0.62f * h, 0f);
                        break;
                    default: // the smooth giant, its pose
                        stage.Hide();
                        leader.Mark = LeaderMark.SizeOnly;
                        leader.Stage(ground, giantScale, VictoryShowcase.FacingCamera, 0f);
                        leader.Flash = 0f;
                        leader.Visible = true;
                        from = new Vector3(-0.5f * h, 0.12f * h, -1.75f * h);
                        at = new Vector3(0f, 0.52f * h, 0f);
                        break;
                }

                cameraObject.transform.position = ground + from;
                cameraObject.transform.LookAt(ground + at);
                yield return null;
                yield return null;
                yield return shot.Take();
                sheet.Put(panel, 0, shot.Panel);
            }

            sheet.Save(Path.Combine(folder, "gigabolt-storyboard-quadros.png"));
            leader.Mark = LeaderMark.GoldRim;
            UnityEngine.Object.Destroy(stage.gameObject);
            if (small != null)
            {
                UnityEngine.Object.Destroy(small.gameObject);
            }

            UnityEngine.Object.Destroy(cameraObject);
            main.enabled = true;
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds)
        {
            float deadline = Time.realtimeSinceStartup + seconds;
            while (!condition() && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            yield return null;
        }

        /// <summary>The sketch's own stage: the pieces as one instanced draw and a dark plate behind each block.</summary>
        private sealed class Stage : MonoBehaviour
        {
            private const float PlateBack = 0.25f;
            private static readonly Color Ink = new Color32(0x3b, 0x2f, 0x4a, 255);

            private ToonInstanceDraw draw;
            private NativeArray<ToonInstance> instances;
            private NativeArray<float4> motions;
            private NativeArray<float3> slots; // each piece's docked feet point, relative to the giant's ground
            private NativeArray<float3> scatter; // where it stood in the crowd
            private int[] blockOf;
            private Transform[] plates;
            private Transform[] borders;
            private Material plateMaterial;
            private Material borderMaterial;
            private Mesh mesh;
            private Camera view;
            private Vector3 ground;
            private float figure;
            private Color tint;
            private float cell;
            private int count;
            private readonly float[] progress = new float[Blocks.Length];
            private float gather;
            private bool hidden;

            public float PieceScale { get; private set; }

            public float White { get; set; }

            public bool Plates { get; set; }

            public void Create(Material material, Mesh unit, int pieces, int layer, Camera camera, Vector3 giantGround, float giantFigure,
                float unitFigure, Color crowdTint, float faceCell)
            {
                mesh = unit;
                view = camera;
                ground = giantGround;
                figure = giantFigure;
                tint = crowdTint;
                cell = faceCell;
                draw = new ToonInstanceDraw(material, null, pieces, layer);
                instances = new NativeArray<ToonInstance>(pieces, Allocator.Persistent);
                motions = new NativeArray<float4>(pieces, Allocator.Persistent);
                slots = new NativeArray<float3>(pieces, Allocator.Persistent);
                scatter = new NativeArray<float3>(pieces, Allocator.Persistent);
                blockOf = new int[pieces];

                // The largest piece that still leaves a place for every survivor.
                float low = 0.2f, high = 6f;
                for (int step = 0; step < 24; step++)
                {
                    float mid = (low + high) * 0.5f;
                    if (Fill(mid * unitFigure, pieces, false) >= pieces)
                    {
                        low = mid;
                    }
                    else
                    {
                        high = mid;
                    }
                }

                PieceScale = low;
                count = Fill(low * unitFigure, pieces, true);
                for (int i = 0; i < count; i++)
                {
                    // A sunflower disc behind the build, where the crowd stood.
                    float radius = 4.2f * math.sqrt((i + 0.5f) / count);
                    float angle = i * 2.39996f;
                    scatter[i] = new float3(math.cos(angle) * radius, 0f, -6.5f + math.sin(angle) * radius * 0.8f);
                }

                plateMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                borderMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                plates = new Transform[Blocks.Length];
                borders = new Transform[Blocks.Length];
                for (int b = 0; b < Blocks.Length; b++)
                {
                    plates[b] = Plate("BlockPlate" + b, plateMaterial);
                    borders[b] = Plate("BlockBorder" + b, borderMaterial);
                }
            }

            private Transform Plate(string plateName, Material material)
            {
                GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Quad);
                plate.name = plateName;
                plate.GetComponent<MeshRenderer>().sharedMaterial = material;
                plate.transform.SetParent(transform, false);
                return plate.transform;
            }

            /// <summary>How far the crowd got to its muster points, and how far each block got from there to its place (0..1).</summary>
            public void Pose(float gathered, float leftLeg, float rightLeg, float torso, float leftArm, float rightArm, float head)
            {
                hidden = false;
                gather = gathered;
                progress[0] = leftLeg;
                progress[1] = rightLeg;
                progress[2] = torso;
                progress[3] = leftArm;
                progress[4] = rightArm;
                progress[5] = head;
            }

            public void Hide()
            {
                hidden = true;
            }

            // Rows of pieces from the bottom of each block up, shoulder to shoulder.
            private int Fill(float pieceFigure, int limit, bool write)
            {
                float stepX = pieceFigure * 0.36f;
                float stepY = pieceFigure * 0.6f;
                int total = 0;
                for (int b = 0; b < Blocks.Length; b++)
                {
                    float4 block = Blocks[b] * figure;
                    int columns = math.max(1, (int)math.round(block.w / stepX));
                    int rows = math.max(1, (int)math.round((block.z - block.y) / stepY));
                    // Two layers deep: the back one fills the gaps of the front one (the blocks are solid, not a curtain).
                    for (int layer = 0; layer < 2; layer++)
                    {
                        for (int row = 0; row < rows; row++)
                        {
                            for (int column = 0; column < columns - layer; column++)
                            {
                                if (write && total < limit)
                                {
                                    float x = block.x + (column - (columns - 1 - layer) * 0.5f) * (block.w / columns);
                                    float y = block.y + row * ((block.z - block.y) / rows);
                                    // The lower rows a little nearer the camera: each row overlaps the feet of the one above.
                                    slots[total] = new float3(x, y, row * 0.03f + layer * 0.3f);
                                    blockOf[total] = b;
                                }

                                total++;
                            }
                        }
                    }
                }

                return write ? math.min(total, limit) : total;
            }

            // A block's place now: on the ground at its muster point, then an arc (or a slide from the side for the arms) home.
            private float3 BlockOffset(int b)
            {
                float t = math.smoothstep(0f, 1f, progress[b]);
                float bottom = Blocks[b].y * figure;
                var start = new float3(Muster[b].x, -bottom, Muster[b].y);
                if (b == 3 || b == 4)
                {
                    // Up beside the torso first, then in.
                    float side = b == 3 ? -1f : 1f;
                    var beside = new float3(side * 0.28f * figure, 0f, 0f);
                    return t < 0.5f ? math.lerp(start, beside, t * 2f) : math.lerp(beside, float3.zero, t * 2f - 1f);
                }

                float3 offset = math.lerp(start, float3.zero, t);
                offset.y += math.sin(math.PI * t) * 0.18f * figure + (b == 5 ? (1f - t) * 0.5f * figure * math.step(0.01f, t) : 0f);
                return offset;
            }

            private void LateUpdate()
            {
                for (int b = 0; b < plates.Length; b++)
                {
                    plates[b].gameObject.SetActive(!hidden && Plates && gather >= 1f);
                    borders[b].gameObject.SetActive(!hidden && Plates && gather >= 1f);
                }

                if (hidden || draw == null)
                {
                    return;
                }

                Color paint = Color.Lerp(tint, Color.white, White).linear;
                // A solid part in a dark tone of the paint, with a thick ink line: the robots are its texture.
                plateMaterial.color = Color.Lerp(Color.Lerp(tint, Ink, 0.45f), Color.white, White);
                borderMaterial.color = Color.Lerp(Ink, Color.white, White * 0.6f);
                float3 origin = ground;
                for (int i = 0; i < count; i++)
                {
                    int b = blockOf[i];
                    float3 bottomUp = slots[i];
                    float3 inBlock = bottomUp + BlockOffset(b);
                    float3 mustered = bottomUp + new float3(Muster[b].x, -Blocks[b].y * figure, Muster[b].y);
                    float3 position = gather >= 1f ? inBlock : math.lerp(scatter[i], mustered, math.smoothstep(0f, 1f, gather));
                    float size = math.lerp(1f, PieceScale, math.saturate(gather * 1.5f));
                    var instance = new ToonInstance { Tint = new float4(paint.r, paint.g, paint.b, size) };
                    CrowdLeader.ComposeTurned(ref instance, origin + position, gather >= 1f ? VictoryShowcase.FacingCamera : 0f, 0f, 0f, size, size);
                    instances[i] = instance;
                    motions[i] = gather >= 1f
                        ? ToonInstanceMotion.Pack(cell, VictoryShowcase.PieceRestPhase, 0f, 0f)
                        : ToonInstanceMotion.Pack(cell, i * 0.7f, 5.8f, 0f);
                }

                for (int b = 0; b < Blocks.Length; b++)
                {
                    float4 block = Blocks[b] * figure;
                    float3 center = new float3(block.x, (block.y + block.z) * 0.5f + 0.06f * figure, 0f) + BlockOffset(b);
                    // In the blocks' own plane (the build faces the run's camera), behind the back layer.
                    plates[b].position = (Vector3)(origin + center) + new Vector3(0f, 0f, PlateBack + 0.45f);
                    plates[b].rotation = Quaternion.identity;
                    plates[b].localScale = new Vector3(block.w + 0.05f * figure, block.z - block.y + 0.05f * figure, 1f);
                    borders[b].position = plates[b].position + new Vector3(0f, 0f, 0.03f);
                    borders[b].rotation = Quaternion.identity;
                    borders[b].localScale = plates[b].localScale + new Vector3(0.035f * figure, 0.035f * figure, 0f);
                }

                draw.Upload(instances, motions, count);
                draw.Draw(mesh, count, new Bounds(ground, Vector3.one * 200f));
            }

            private void OnDestroy()
            {
                draw?.Dispose();
                if (instances.IsCreated)
                {
                    instances.Dispose();
                    motions.Dispose();
                    slots.Dispose();
                    scatter.Dispose();
                }

                Destroy(plateMaterial);
                Destroy(borderMaterial);
            }
        }
    }
}
