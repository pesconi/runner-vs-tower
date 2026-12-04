using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// The number that floats up when the crowd crosses a run gate (RT-6t.9, after the prototype's <c>floatText</c>):
    /// a pool of preallocated TextMeshPro labels on the HUD, reused in turn. Each one pops in (scale 0.4 to 1.25 in
    /// the first fifth), then rises and fades out in <see cref="Seconds"/>. Green for a good gate, red for a bad one,
    /// white outline from the material. Nothing is created or destroyed in play and the text is written without allocating.
    /// The pool and the animation are the kit's (<see cref="FloatingLabelPool"/>, K.v4d); this component keeps the gate's
    /// label and its two colors.
    /// </summary>
    public sealed class FloatingNumbers : MonoBehaviour
    {
        public const float Seconds = 1f;

        [SerializeField] private TMP_Text[] slots = new TMP_Text[0];
        [SerializeField] private Color goodColor = new Color(0.184f, 0.749f, 0.525f);
        [SerializeField] private Color badColor = new Color(1f, 0.302f, 0.427f);
        [Tooltip("Canvas units per prototype pixel (the canvas is 1920 tall, a phone page about 800).")]
        [SerializeField, Min(0.1f)] private float pixelScale = 2.4f;

        private readonly char[] buffer = new char[GateSpec.MaximumLabelLength];
        private FloatingLabelPool pool;

        public int Capacity => slots == null ? 0 : slots.Length;

        /// <summary>Labels on screen now (tests).</summary>
        public int Showing => FloatingLabelPool.Showing(slots);

        public bool HasParts => FloatingLabelPool.Complete(slots);

        private void Awake()
        {
            if (!HasParts)
            {
                Debug.LogError("FloatingNumbers needs its preallocated labels (rebuild the scene).", this);
                enabled = false;
                return;
            }

            pool = new FloatingLabelPool(slots, Seconds, pixelScale);
        }

        /// <summary>Floats the label of <paramref name="gate"/>; the oldest label is reused when all are showing.</summary>
        public void Show(GateSpec gate)
        {
            if (pool == null)
            {
                return;
            }

            pool.Show(buffer, gate.WriteLabel(buffer), gate.IsGood ? goodColor : badColor);
        }

        /// <summary>Hides every label (level start, leaving the level).</summary>
        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
            {
                slots[i].gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            pool.Tick(Time.deltaTime);
        }

        /// <summary>The animation at normalized time <paramref name="t"/> (0..1): rise in prototype pixels, scale and opacity.</summary>
        public static void Pose(float t, out float rise, out float scale, out float alpha)
        {
            FloatingLabelPool.Pose(t, out rise, out scale, out alpha);
        }
    }
}
