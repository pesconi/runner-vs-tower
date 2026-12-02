using Claybreak.Editor;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using NUnit.Framework;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>
    /// RT-6t.13: the guard that replaced "the fog ends before the props' window" (it finds where a game camera sees props
    /// wrap in), the shipped numbers against it (no fog: the wraps must lie past the camera far clip), and (universo-bibopzi)
    /// the leader's outline copies that replaced the crown.
    /// </summary>
    public sealed class LeaderAndFogTests
    {
        private const float LaneHalfWidth = ClaybreakSceneBuilder.TrackWidth * 0.5f;

        private static PropScatterSettings Window(float length)
        {
            return new PropScatterSettings
            {
                Behind = PropScatterSettings.Default.Behind,
                Length = length,
                CenterX = 0f,
                InnerX = LaneHalfWidth + SceneryArt.PropMarginFromTrack,
                BandWidth = PropScatterSettings.Default.BandWidth,
            };
        }

        private static float Nearest(float length)
        {
            return PropWrapGuard.NearestVisibleWrapDepth(SwarmCameraSettings.Default, ClaybreakSceneBuilder.CrowdCapacity,
                LaneHalfWidth, Window(length), SceneryArt.PropHeight, null);
        }

        [Test]
        public void TheReferenceWindowWouldPopPropsInWithoutFog()
        {
            // Up to RT-6t.12 the 90 m window hid its wraps in a fog ending at 75 m; with no fog they would be seen.
            float nearest = Nearest(PropScatterSettings.Default.Length);
            Assert.Less(nearest, ClaybreakSceneBuilder.CameraFarClip);
            Assert.Greater(nearest, 75f, "the old rule held for the old fog");
        }

        [Test]
        public void TheShippedWindowWrapsPropsPastTheFarClip()
        {
            // No fog (RT-6t.13): a prop comes in through the far plane at the horizon, never where the camera sees clear.
            float nearest = Nearest(SceneryArt.PropWindowLength);
            Assert.GreaterOrEqual(nearest, ClaybreakSceneBuilder.CameraFarClip);
        }

        [Test]
        public void AWrapPointOutOfEveryViewIsNeverSeen()
        {
            // A window that ends behind the camera has no wrap point on screen.
            var behind = Window(1f);
            behind.Behind = 10f;
            Assert.AreEqual(float.MaxValue, PropWrapGuard.NearestVisibleWrapDepth(SwarmCameraSettings.Default, 300, LaneHalfWidth,
                behind, SceneryArt.PropHeight, null));
        }

        [Test]
        public void TheOutlineCopyKeepsTheMeshAndSmoothsEveryHardEdge()
        {
            // A flat-shaded cube: 24 vertices, three normals per corner. The copy keeps them and the marks, and every copy of a
            // corner points the same way, out along the diagonal (no crack when the hull is pushed along the normals).
            var source = new LowPolyMeshBuilder();
            source.AddBox(LowPolyMeshBuilder.Place(Vector3.zero, Vector3.one), new Color32(255, 255, 255, 255));
            Mesh cube = source.ToMesh("Cube");
            var marks = new System.Collections.Generic.List<Vector4>();
            for (int i = 0; i < cube.vertexCount; i++)
            {
                marks.Add(new Vector4(i, 0f, 0f, 0f));
            }

            cube.SetUVs(1, marks);
            Mesh outline = LeaderArt.OutlineMesh(cube);
            try
            {
                Assert.AreEqual(cube.vertexCount, outline.vertexCount);
                CollectionAssert.AreEqual(cube.triangles, outline.triangles);
                var copied = new System.Collections.Generic.List<Vector4>();
                outline.GetUVs(1, copied);
                CollectionAssert.AreEqual(marks, copied, "the motion marks go with the copy");
                Vector3[] vertices = outline.vertices;
                Vector3[] normals = outline.normals;
                for (int i = 0; i < vertices.Length; i++)
                {
                    Assert.Greater(Vector3.Dot(normals[i], vertices[i].normalized), 0.999f, $"vertex {i} points out along its corner");
                }
            }
            finally
            {
                Object.DestroyImmediate(cube);
                Object.DestroyImmediate(outline);
            }
        }

        [Test]
        public void TheCaptainStandsOutAgainstEveryCrowdColor()
        {
            // Every world's crowd color and every paid skin: the captain's body is slate, or gold on a dark crowd, never close to the units around it.
            var crowds = new System.Collections.Generic.List<Color>();
            foreach (PaletteDefinition palette in PaletteContent.Palettes)
            {
                crowds.Add(Hex(palette.Crowd));
            }

            foreach (WorldContent.SkinDefinition skin in WorldContent.Skins)
            {
                crowds.Add(Hex(skin.Hex));
            }

            foreach (Color crowd in crowds)
            {
                Color body = CrowdLeader.CaptainColorFor(crowd);
                Assert.That(body == CrowdLeader.CaptainGold || body == CrowdLeader.CaptainSlate);
                Vector3 gap = new Vector3(body.r - crowd.r, body.g - crowd.g, body.b - crowd.b);
                Assert.GreaterOrEqual(gap.sqrMagnitude, CrowdLeader.PaintClearance, $"the captain melts into the crowd {crowd}");
            }

            Assert.AreEqual(CrowdLeader.CaptainSlate, CrowdLeader.CaptainColorFor(Hex("#ff2e9a")), "the pink world keeps the slate captain");
            Assert.AreEqual(CrowdLeader.CaptainGold, CrowdLeader.CaptainColorFor(Hex("#3b2f4a")), "a dark crowd gets the gold captain");
            Assert.AreEqual(CrowdLeader.CaptainSlate, CrowdLeader.CaptainColorFor(Hex("#ffc61f"), CrowdLeader.CaptainGold), "a paint near the crowd falls back to the slate");
        }

        private static Color Hex(string hex)
        {
            Assert.IsTrue(ColorUtility.TryParseHtmlString(hex, out Color color), hex);
            return color;
        }

        [Test]
        public void EveryShopShapeGivesTheLeaderAnOutlineCopy()
        {
            foreach (WorldContent.ShapeDefinition shape in WorldContent.Shapes)
            {
                UnitShapeAssets.Entry source = shape.LeaderAsset ?? shape.Asset;
                string path = LeaderArt.OutlinePath(source);
                Assert.AreSame(source, LeaderArt.SourceOfOutline(path), path);
                var copy = UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(path);
                Assert.IsNotNull(copy, $"{path} (run the scene builder)");
                Assert.AreEqual(UnitShapeAssets.Load(source).vertexCount, copy.vertexCount, path);
            }

            Assert.IsNull(LeaderArt.SourceOfOutline(UnitShapeAssets.Folder + "/Bibopzi.asset"));
        }
    }
}
