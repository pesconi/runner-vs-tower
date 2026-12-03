using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>
    /// 2026-12-03 (user: "quando passo por portão que adiciona muitos a crowd tem tipo um congelamento que dura 0.1s"): a
    /// measuring tool, not a gate. It plays the first level by itself and, around every change of the army, logs the main
    /// thread time and the managed allocation of each frame (<c>[GateHitch]</c> lines), so the frame a gate costs can be
    /// compared before and after a change. Runs only when asked:
    /// <c>-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.GateHitchTests -gateHitch 1</c>.
    /// </summary>
    public sealed class GateHitchTests
    {
        private const string Argument = "-gateHitch";
        private const int Before = 3, After = 8;

        [TearDown]
        public void TearDown()
        {
#if UNITY_EDITOR
            ClaybreakFlow.EditorStartsWithoutTap = false;
            ClaybreakFlow.EditorUsesFreshSave = false;
#endif
        }

        [UnityEngine.TestTools.UnityTest]
        public IEnumerator LogTheFramesAroundEveryGate()
        {
            if (ShapeSkinCaptureTests.Argument(Argument) == null)
            {
                Assert.Ignore($"measures only with {Argument} 1");
            }

#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            using ProfilerRecorder main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            using ProfilerRecorder allocated = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
            string[] names =
            {
                "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.PlayerUpdateCanvases",
                "Canvas.SendWillRenderCanvases", "UGUI.Rendering.UpdateBatches", "Canvas.BuildBatch", "Layout", "Render.Mesh",
                "TMP_Text.GenerateText", "TMP.GenerateText", "AudioManager.Update", "PostLateUpdate.FinishFrameRendering", "GC.Collect",
                "ClaybreakFlow.Update", "RunGateCourse.Update", "FixedUpdate.PhysicsFixedUpdate", "Shader.CreateGPUProgram",
            };
            var markers = new ProfilerRecorder[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                markers[i] = new ProfilerRecorder(names[i], 1, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.SumAllSamplesInFrame);
                markers[i].Start();
            }

            var history = new List<(float ms, long bytes, int army)>(4096);
            int since = -1, at = 0, gates = 0;
            float deadline = Time.realtimeSinceStartup + 60f;
            while (flow.State != FlowState.Assault && flow.State != FlowState.Lost && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
                int army = flow.Crowd.Army;
                history.Add((main.LastValue * 1e-6f, allocated.LastValue, army));
                int n = history.Count;
                if (since >= 0 && since < 2)
                {
                    var parts = new System.Text.StringBuilder();
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (markers[i].Valid && markers[i].LastValue > 200000)
                        {
                            parts.Append(' ').Append(names[i]).Append('=').Append((markers[i].LastValue * 1e-6f).ToString("0.0"));
                        }
                    }

                    Debug.Log($"[GateHitch] parts of frame +{since + 1} ({main.LastValue * 1e-6f:0.0} ms):{parts}");
                }

                if (since < 0 && n > 1 && history[n - 2].army != army && history[n - 2].army > 0)
                {
                    since = 0;
                    at = n - 1;
                }
                else if (since >= 0 && ++since >= After)
                {
                    var line = new System.Text.StringBuilder();
                    float worst = 0f;
                    for (int i = Mathf.Max(0, at - Before); i < n; i++)
                    {
                        line.Append(i == at ? " [" : " ").Append(history[i].ms.ToString("0.0")).Append("ms/").Append(history[i].bytes / 1024).Append("KB")
                            .Append(i == at ? "]" : string.Empty);
                        worst = Mathf.Max(worst, history[i].ms);
                    }

                    Debug.Log($"[GateHitch] gate {++gates}: army {history[at - 1].army} -> {history[at].army}, worst {worst:0.0} ms, frames:{line}");
                    since = -1;
                }
            }

            // A big addition, three times: 10 units become the cap at once, as a multiplying gate does late in a run.
            for (int round = 0; round < 3 && flow.State == FlowState.Assault; round++)
            {
                flow.Crowd.SetArmy(10);
                for (int i = 0; i < 40; i++)
                {
                    yield return null;
                }

                flow.Hud.FloatGate(new GateSpec(GateOperation.Multiply, 30));
                flow.Crowd.SetArmy(flow.Crowd.MaximumArmy);
                var line = new System.Text.StringBuilder();
                float worst = 0f;
                for (int i = 0; i < 40; i++)
                {
                    yield return null;
                    float ms = main.LastValue * 1e-6f;
                    worst = Mathf.Max(worst, ms);
                    if (i < 14)
                    {
                        line.Append(' ').Append(ms.ToString("0.0")).Append("ms/").Append(allocated.LastValue / 1024).Append("KB");
                    }
                }

                Debug.Log($"[GateHitch] big addition {round + 1}: army 10 -> {flow.Crowd.Army}, worst of 40 frames {worst:0.0} ms, first frames:{line}");
            }

            history.Sort((a, b) => a.ms.CompareTo(b.ms));
            Debug.Log($"[GateHitch] {history.Count} frames: median {history[history.Count / 2].ms:0.0} ms, p95 {history[history.Count * 95 / 100].ms:0.0} ms, "
                + $"max {history[history.Count - 1].ms:0.0} ms; {gates} army changes");
        }

        /// <summary>Times each call a gate makes, the first time and the second: names what a first gate pays for.</summary>
        [UnityEngine.TestTools.UnityTest]
        public IEnumerator TimeEachCallOfAGate()
        {
            if (ShapeSkinCaptureTests.Argument(Argument) == null)
            {
                Assert.Ignore($"measures only with {Argument} 1");
            }

#if UNITY_EDITOR
            ClaybreakFlow.EditorUsesFreshSave = true;
            ClaybreakFlow.EditorStartsWithoutTap = true;
#endif
            yield return ClaybreakSceneTests.LoadScene(false);
            var flow = Object.FindFirstObjectByType<ClaybreakFlow>();
            for (int i = 0; i < 30; i++)
            {
                yield return null;
            }

            var face = Object.FindFirstObjectByType<CrowdFace>();
            var calls = new (string name, System.Action call)[]
            {
                ("sound good", () => JungleDegree.StudioKit.Core.GameAudio.Play(JungleDegree.StudioKit.Core.GameSound.GateGood)),
                ("sound bad", () => JungleDegree.StudioKit.Core.GameAudio.Play(JungleDegree.StudioKit.Core.GameSound.GateBad)),
                ("number pop", () => ClaybreakSfx.Play(ClaybreakSfx.Cue.NumberPop)),
                ("float", () => flow.Hud.FloatGate(new GateSpec(GateOperation.Add, 10))),
                ("army up", () => flow.Crowd.SetArmy(flow.Crowd.Army + 10, JungleDegree.StudioKit.Swarm.SwarmRemoval.Die)),
                ("army down", () => flow.Crowd.SetArmy(flow.Crowd.Army - 8, JungleDegree.StudioKit.Swarm.SwarmRemoval.Die)),
                ("shake", () => flow.Crowd.Shake()),
                ("face bad", () => face.Trigger(FaceEvent.BadGate)),
                ("face good", () => face.Trigger(FaceEvent.GoodGate)),
            };
            var watch = new System.Diagnostics.Stopwatch();
            for (int round = 0; round < 2; round++)
            {
                var line = new System.Text.StringBuilder();
                foreach ((string name, System.Action call) in calls)
                {
                    watch.Restart();
                    call();
                    watch.Stop();
                    line.Append(' ').Append(name).Append('=').Append(watch.Elapsed.TotalMilliseconds.ToString("0.00"));
                    yield return null;
                    yield return null;
                }

                Debug.Log($"[GateHitch] calls, round {round + 1} (ms):{line}");
            }

            // What the eye sees of a big gate: how fast the ground still passes under the camera while it pulls back.
            Transform view = Camera.main.transform;
            float start = Time.realtimeSinceStartup + 10f;
            while ((flow.State != FlowState.Run || flow.Crowd.Speed <= 0f) && Time.realtimeSinceStartup < start)
            {
                yield return null;
            }

            Debug.Log($"[GateHitch] camera check starts in {flow.State} at {flow.Crowd.Speed:0.0} m/s");
            foreach (int target in new[] { 40, 120, 300 })
            {
                if (flow.State != FlowState.Run)
                {
                    break;
                }

                flow.Crowd.SetArmy(10);
                float until = Time.time + 1.5f;
                while (Time.time < until)
                {
                    yield return null;
                }

                flow.Crowd.SetArmy(target);
                // Read in windows of 50 ms (three frames on the phone): one Editor frame is too short to be a speed.
                float slowest = float.MaxValue, slowFor = 0f, z = view.position.z, windowStart = Time.time;
                until = Time.time + 1.5f;
                while (Time.time < until)
                {
                    yield return null;
                    float window = Time.time - windowStart;
                    if (window >= 0.05f)
                    {
                        float speed = (view.position.z - z) / window;
                        z = view.position.z;
                        windowStart = Time.time;
                        slowest = Mathf.Min(slowest, speed);
                        slowFor += speed < 0.6f * flow.Crowd.Speed ? window : 0f;
                    }
                }

                Debug.Log($"[GateHitch] camera after 10 -> {target} at {flow.Crowd.Speed:0.0} m/s: slowest {slowest:0.0} m/s, "
                    + $"under 60% of the run speed for {slowFor:0.00} s");
            }
        }
    }
}
