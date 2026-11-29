using System.Collections.Generic;
using Claybreak.Editor;
using JungleDegree.StudioKit.Swarm;
using NUnit.Framework;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>
    /// RT-6t.20 (D31 A, D32 A): the three new crowd shapes (budget, outline apart from the others), the hop bridge to the
    /// kit's swarm renderers, the shapes on offer with prices and hops, and the shop figures drawn from the meshes.
    /// </summary>
    public sealed class ShapeShopEditTests
    {
        private readonly List<Object> made = new List<Object>();

        [TearDown]
        public void Release()
        {
            foreach (Object item in made)
            {
                Object.DestroyImmediate(item);
            }

            made.Clear();
        }

        private Mesh Keep(Mesh mesh)
        {
            made.Add(mesh);
            return mesh;
        }

        private static int Triangles(Mesh mesh) => (int)(mesh.GetIndexCount(0) / 3);

        [TestCase(true, 488)]
        [TestCase(false, 416)]
        public void CoelhinhoTriangles(bool eyes, int expected)
        {
            Assert.AreEqual(expected, Triangles(Keep(UnitShapeRecipes.Coelhinho(eyes))));
        }

        [TestCase(true, 488)]
        [TestCase(false, 416)]
        public void SapinhoTriangles(bool eyes, int expected)
        {
            Assert.AreEqual(expected, Triangles(Keep(UnitShapeRecipes.Sapinho(eyes))));
        }

        [TestCase(true, 476)]
        [TestCase(false, 404)]
        public void PinguimTriangles(bool eyes, int expected)
        {
            Assert.AreEqual(expected, Triangles(Keep(UnitShapeRecipes.Pinguim(eyes))));
        }

        // No shape sold passes its level's budget, and the heaviest one is the chef hat (D39 = B: 1144 of 1200, what the 3x device
        // gate of 2026-11-29 measured with 300 units; before, the crowd Bibopzi's 1028): a heavier shape needs a new gate.
        [Test]
        public void NoShapeOnOfferPassesItsBudgetAndTheGatedOneIsTheHeaviest()
        {
            int heaviest = 0;
            string heaviestId = null;
            foreach (WorldContent.ShapeDefinition shape in WorldContent.Shapes)
            {
                int triangles = Triangles(Keep(shape.Asset.Build()));
                Assert.LessOrEqual(triangles, shape.Asset.Budget.y, shape.Id);
                if (triangles > heaviest)
                {
                    heaviest = triangles;
                    heaviestId = shape.Id;
                }
            }

            Assert.AreEqual("chef", heaviestId, "the gated shape is the heaviest on offer");
            Assert.LessOrEqual(heaviest, UnitShapeAssets.Budget(UnitShapeAssets.ShapeLevel.Crowd).y);
        }

        // The user's criterion (D31 A), for the accessories of D39 = B: the body is the same robot, so the piece on the head must
        // read from afar. Above the head line every pair of shapes differs in width, height or height-to-width by 15% or more.
        public const float HeadPieceFrom = 0.6f;

        [Test]
        public void EveryPairOfShapesHasADifferentHeadPiece()
        {
            var sizes = new List<(string id, Vector2 size)>();
            foreach (WorldContent.ShapeDefinition shape in WorldContent.Shapes)
            {
                Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
                Vector2 max = new Vector2(float.MinValue, HeadPieceFrom);
                foreach (Vector3 v in Keep(shape.Asset.Build()).vertices)
                {
                    if (v.y > HeadPieceFrom)
                    {
                        min = Vector2.Min(min, new Vector2(v.x, v.y));
                        max = Vector2.Max(max, new Vector2(v.x, v.y));
                    }
                }

                sizes.Add((shape.Id, new Vector2(max.x - min.x, max.y - HeadPieceFrom)));
            }

            for (int a = 0; a < sizes.Count; a++)
            {
                for (int b = a + 1; b < sizes.Count; b++)
                {
                    float width = Ratio(sizes[a].size.x, sizes[b].size.x);
                    float height = Ratio(sizes[a].size.y, sizes[b].size.y);
                    float aspect = Ratio(sizes[a].size.y / sizes[a].size.x, sizes[b].size.y / sizes[b].size.x);
                    float best = Mathf.Max(height, Mathf.Max(width, aspect));
                    Debug.Log($"[ShapeOutline] {sizes[a].id} vs {sizes[b].id}: head width x{width:0.00}, height x{height:0.00}, aspect x{aspect:0.00}");
                    Assert.GreaterOrEqual(best, 1.15f, $"{sizes[a].id} and {sizes[b].id} wear the same outline on the head ({sizes[a].size} vs {sizes[b].size})");
                }
            }
        }

        private static float Ratio(float a, float b) => Mathf.Max(a, b) / Mathf.Max(1e-4f, Mathf.Min(a, b));

        // D39 = B: the accessories are the Bibopzi, so they hop like it (the ficha says the animals' own hops are lost).
        [Test]
        public void EveryAccessoryHopsLikeTheBibopzi()
        {
            SwarmMotionSettings bibopzi = WorldContent.Shapes[0].Motion;
            foreach (WorldContent.ShapeDefinition shape in WorldContent.Shapes)
            {
                Assert.AreEqual(bibopzi.Frequency, shape.Motion.Frequency, shape.Id);
                Assert.AreEqual(bibopzi.HopHeight, shape.Motion.HopHeight, shape.Id);
                Assert.AreEqual(bibopzi.LandSquash, shape.Motion.LandSquash, shape.Id);
            }
        }

        // D39 = B (2026-11-29): BIBOPZI free and first, then CHEF BOP 300, HELI BOP 1000, FIREBOP 1600 (the first three old
        // shape prices); the paints at the first six old skin prices.
        [Test]
        public void PricesAreTheUsersDecision()
        {
            CollectionAssert.AreEqual(new[] { "bibopzi", "chef", "heli", "fire" }, System.Array.ConvertAll(WorldContent.Shapes, s => s.Id));
            CollectionAssert.AreEqual(new[] { 0, 300, 1000, 1600 }, System.Array.ConvertAll(WorldContent.Shapes, s => s.Price));
            CollectionAssert.AreEqual(new[] { "mint-chip", "blueprint", "grape", "sorbet", "banana", "bubble-pop" },
                System.Array.ConvertAll(WorldContent.Skins, s => s.Id));
            CollectionAssert.AreEqual(new[] { 150, 300, 500, 800, 1200, 1600 }, System.Array.ConvertAll(WorldContent.Skins, s => s.Price));
            Assert.AreEqual(SaveMigration.DefaultShape, WorldContent.Shapes[0].Id);
        }

        // The bridge writes the kit renderers' serialized hop; it fails if the kit renames the field (the hop would silently stop).
        [Test]
        public void TheHopBridgeReachesBothKitRenderers()
        {
            var hop = new SwarmMotionSettings { Frequency = 6.5f, HopHeight = 0.42f, SquashBase = 0.7f, SquashAmount = 0.5f, ForwardLean = 0.08f };
            var host = new GameObject("bridge");
            made.Add(host);
            host.SetActive(false);
            SwarmRenderer swarm = host.AddComponent<SwarmRenderer>();
            LooseSwarmRenderer loose = host.AddComponent<LooseSwarmRenderer>();
            int capacity = swarm.Capacity;
            SwarmMotionBridge.Apply(swarm, hop);
            SwarmMotionBridge.Apply(loose, hop);
            foreach (MonoBehaviour renderer in new MonoBehaviour[] { swarm, loose })
            {
                SwarmMotionSettings read = SwarmMotionBridge.Read(renderer);
                string name = renderer.GetType().Name;
                Assert.AreEqual(hop.Frequency, read.Frequency, name);
                Assert.AreEqual(hop.HopHeight, read.HopHeight, name);
                Assert.AreEqual(hop.SquashBase, read.SquashBase, name);
                Assert.AreEqual(hop.SquashAmount, read.SquashAmount, name);
                Assert.AreEqual(hop.ForwardLean, read.ForwardLean, name);
                var so = new UnityEditor.SerializedObject(renderer);
                Assert.IsNotNull(so.FindProperty("motion.HopHeight"), $"the kit renamed {name}.motion: the bridge writes nothing");
                Assert.AreEqual(0.42f, so.FindProperty("motion.HopHeight").floatValue, 1e-6f, name);
            }

            Assert.AreEqual(capacity, swarm.Capacity, "only the hop may change");
        }

        // The figure is drawn from the mesh: both layers have pixels, the body layer is grey shading only (the shop tints it),
        // and the same mesh gives the same pixels (a rebuild never churns git).
        [Test]
        public void TheShopFigureIsDrawnFromTheMesh()
        {
            Mesh mesh = Keep(UnitShapeRecipes.Pinguim(true));
            ShapeFigures.Render(mesh, 64, out Color32[] body, out Color32[] detail);
            int bodyPixels = 0;
            int detailPixels = 0;
            foreach (Color32 c in body)
            {
                if (c.a > 0)
                {
                    bodyPixels++;
                    Assert.IsTrue(c.r == c.g && c.g == c.b, "the body layer is grey shading only");
                }
            }

            foreach (Color32 c in detail)
            {
                detailPixels += c.a > 0 ? 1 : 0;
            }

            Assert.Greater(bodyPixels, 64 * 64 / 10, "the body is too small in the figure");
            Assert.Greater(detailPixels, 64 * 4, "no outline or details");
            ShapeFigures.Render(mesh, 64, out Color32[] again, out _);
            CollectionAssert.AreEqual(body, again);
        }
    }
}
