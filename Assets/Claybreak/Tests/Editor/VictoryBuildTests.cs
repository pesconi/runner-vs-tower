using Claybreak.Editor;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>D40: the leader's size steps and the victory build (a piece per survivor, in the giant's egg, bottom first).</summary>
    public sealed class VictoryBuildTests
    {
        // The Bibopzi crowd unit (Generated/Units/Bibopzi.asset bounds).
        private static readonly float3 Unit = new float3(0.592f, 0.787f, 0.451f);

        [Test]
        public void TheLeaderStepsUpWithTheArmyAndStartsAtItsRunSize()
        {
            Assert.AreEqual(CrowdLeader.Scale, LeaderTiers.ScaleFor(0));
            Assert.AreEqual(CrowdLeader.Scale, LeaderTiers.ScaleFor(24));
            Assert.AreEqual(2.25f, LeaderTiers.ScaleFor(25));
            Assert.AreEqual(2.6f, LeaderTiers.ScaleFor(100));
            Assert.AreEqual(LeaderTiers.Largest, LeaderTiers.ScaleFor(ArmyLimit.Units));
            for (int army = 1; army <= ArmyLimit.Units; army++)
            {
                Assert.GreaterOrEqual(LeaderTiers.ScaleFor(army), LeaderTiers.ScaleFor(army - 1), $"army {army}");
            }

            Assert.AreEqual(0f, LeaderTiers.ExtraClearance(CrowdLeader.Scale, 0.2f));
            Assert.Greater(LeaderTiers.ExtraClearance(LeaderTiers.Largest, 0.2f), 0f);
        }

        [Test]
        public void EverySurvivorBecomesOnePieceInsideTheGiant(
            [Values(1, 2, 5, 13, 25, 60, 100, 187, 300)] int survivors)
        {
            // D49: every survivor stands in one of the six parts of the giant, and no part is left empty.
            using var slots = new NativeArray<float3>(ArmyLimit.Units, Allocator.Temp);
            using var parts = new NativeArray<byte>(ArmyLimit.Units, Allocator.Temp);
            float giant = VictoryBuild.GiantScale(survivors);
            Assert.That(giant, Is.InRange(VictoryBuild.MinimumGiant, VictoryBuild.MaximumGiant));
            Assert.Greater(giant, LeaderTiers.Largest, "the giant is bigger than any run leader");
            float unitFigure = Unit.y * VictoryBuild.FigureInCell;
            float figure = giant * unitFigure;
            int written = VictoryBuild.Fill(survivors, figure, unitFigure, slots, parts, out float piece);
            Assert.AreEqual(survivors, written, "one piece per survivor");
            Assert.Greater(piece, 0.3f, "pieces stay readable as little robots");
            var inPart = new int[VictoryBuild.Parts];
            for (int i = 0; i < written; i++)
            {
                int part = parts[i];
                inPart[part]++;
                float4 box = VictoryBuild.Box(part, figure);
                float3 slot = slots[i];
                Assert.That(slot.x, Is.InRange(box.x - box.w * 0.5f - 1e-3f, box.x + box.w * 0.5f + 1e-3f), $"piece {i} beside its part");
                Assert.That(slot.y, Is.InRange(box.y - 1e-3f, box.z), $"piece {i} above or below its part");
            }

            if (survivors >= 60)
            {
                for (int part = 0; part < VictoryBuild.Parts; part++)
                {
                    Assert.Greater(inPart[part], 0, $"part {part} is empty");
                }
            }
        }

        [Test]
        public void ThePartsDockInOrderBeforeTheFlashAndTheGiantPosesBeforeTheCard([Values(false, true)] bool brief)
        {
            float previous = VictoryBuild.LockEnd(brief);
            Assert.Less(VictoryBuild.GatherEnd(brief), previous);
            for (int part = 0; part < VictoryBuild.Parts; part++)
            {
                Assert.GreaterOrEqual(VictoryBuild.DockStart(part, brief), VictoryBuild.LockEnd(brief), "a part leaves once it is locked");
                Assert.Greater(VictoryBuild.DockEnd(part, brief), VictoryBuild.DockStart(part, brief));
                Assert.GreaterOrEqual(VictoryBuild.DockEnd(part, brief), previous, "legs, torso, arms, head");
                previous = VictoryBuild.DockEnd(part, brief);
                Assert.AreEqual(0f, math.length(VictoryBuild.PartOffset(part, 1f, 5f)), 1e-5f, "a docked part is in its place");
                Assert.Greater(math.length(VictoryBuild.PartOffset(part, 0f, 5f).xz), 0.5f, "a part musters away from its place");
                Assert.AreEqual(0f, VictoryBuild.Box(part, 5f).y + VictoryBuild.PartOffset(part, 0f, 5f).y, 1e-5f, "a part musters on the ground");
            }

            Assert.AreEqual(previous, VictoryBuild.FlashStart(brief), "the flash follows the head");
            Assert.Less(VictoryBuild.FlashStart(brief), VictoryBuild.GiantAppears(brief));
            Assert.LessOrEqual(VictoryBuild.GiantAppears(brief), VictoryBuild.PoseStart(brief));
            Assert.Less(VictoryBuild.PoseStart(brief), VictoryBuild.ResultDelay(brief));
            Assert.AreEqual(brief ? 1.8f : 4.4f, VictoryBuild.ResultDelay(brief), "D49: 4.4 s in full, 1.8 s in three beats");
            Assert.Less(VictoryShowcase.SkipAfter, VictoryBuild.ResultDelay(true));
        }

        // The run's obstacles are hidden during the show (RunObstacleCourse.Hidden); the gates stay, so they must be behind
        // both result cameras in every level.
        [Test]
        public void NoGateStandsBetweenTheResultCamerasAndTheShow()
        {
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<ClaybreakCatalog>(WorldContent.CatalogPath);
            Assert.IsNotNull(catalog);
            int checkedLevels = 0;
            float tightest = float.MaxValue;
            foreach (WorldEntry entry in catalog.Worlds)
            {
                foreach (ClaybreakLevel level in entry.world.Levels)
                {
                    float line = level.FiringLineZ;
                    float camera = Mathf.Min(line + VictoryShowcase.GiantAhead - VictoryShowcase.ResultCameraBack,
                        line - VictoryShowcase.DefeatCameraBack);
                    foreach (RunGatePair pair in level.RunGates)
                    {
                        Assert.Less(pair.z, camera - 1f, $"{level.name}: a gate at z={pair.z} stands in front of a result camera at {camera}");
                        tightest = Mathf.Min(tightest, camera - pair.z);
                    }

                    checkedLevels++;
                }
            }

            Assert.Greater(checkedLevels, 0);
            Debug.Log($"[VictoryBuildTests] {checkedLevels} levels: the closest gate is {tightest:0.0} m before a result camera.");
        }

        [TestCase(VictoryShowcase.ResultCameraHeight, VictoryShowcase.ResultCameraBack, VictoryBuild.MaximumGiant)]
        [TestCase(VictoryShowcase.DefeatCameraHeight, VictoryShowcase.DefeatCameraBack, 2.6f)]
        public void TheWholeShowFitsAboveTheResultCard(float height, float back, float scale)
        {
            // The tallest figure: the chef's hat level (0.82 of a unit) and the hop (0.2 of a unit at the largest leader).
            float top = scale * 0.822f + 0.2f * LeaderTiers.Largest;
            var offset = new Vector3(0f, height, -back);
            float fov = VictoryShowcase.ResultFov;
            float drop = VictoryBuild.LookDrop(offset, fov, VictoryShowcase.ResultGroundFromTop);
            Vector3 axis = (new Vector3(0f, -drop, 0f) - offset).normalized;
            Vector3 toTop = (new Vector3(0f, top, 0f) - offset).normalized;
            float above = Vector3.SignedAngle(axis, toTop, Vector3.right) * -Mathf.Deg2Rad;
            float fromTop = 0.5f - Mathf.Tan(above) / (2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
            Assert.That(fromTop, Is.InRange(0.01f, VictoryShowcase.ResultGroundFromTop), $"the top sits at {fromTop:0.000} of the screen");
        }

        [Test]
        public void TheResultFramingPutsTheGroundWhereAsked()
        {
            var offset = new Vector3(0f, 2.5f, -20f);
            const float fov = 50f;
            float drop = VictoryBuild.LookDrop(offset, fov, 0.3f);
            // The camera looks at (0, -drop, 0) from the offset; the ground point is above the screen center by the angle
            // between the two directions: tan(angle) / tan(fov/2) = 2 * (0.5 - 0.3).
            Vector3 toLook = new Vector3(0f, -drop, 0f) - offset;
            Vector3 toGround = -offset;
            float angle = Vector3.Angle(toLook, toGround) * Mathf.Deg2Rad;
            Assert.AreEqual(0.4f, Mathf.Tan(angle) / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), 1e-3f);
            Assert.Greater(drop, 0f);
        }
    }
}
