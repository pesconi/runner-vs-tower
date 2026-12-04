using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>The two gestures the game is played with; the bits of <see cref="SaveData.gesturesLearned"/> (never reordered).</summary>
    public enum Gesture
    {
        /// <summary>The run: drag sideways to pick a gate.</summary>
        Drag,
        /// <summary>The assault: keep the finger down to launch.</summary>
        Hold
    }

    /// <summary>
    /// The tutorial of the first level (2026-12-04, players: "Level 1 colocar tutorial", "eu nem sabia que tinha que ficar
    /// segurando no final"): a hand over the bottom of the screen shows the gesture, with one word, until the player does
    /// it. Drag: the hand slides from side to side. Hold: the finger presses and stays down while a ring grows under it.
    /// The flow decides when (<see cref="GestureRules"/>, once per save); everything here is preallocated and runs on
    /// unscaled time.
    /// </summary>
    public sealed class GestureTutor : MonoBehaviour
    {
        public const string DragWord = "DRAG";
        public const string HoldWord = "HOLD";

        /// <summary>How far the hand slides to each side (px of the reference screen) and how many times per second.</summary>
        public const float DragReach = 250f, DragRate = 0.55f;

        /// <summary>One press of the hold: seconds going down, staying down and coming back.</summary>
        public const float PressDown = 0.25f, PressStay = 1.1f, PressUp = 0.35f;

        /// <summary>The hold is shown beside the middle (px), clear of the leader who stands there in the assault.</summary>
        public const float HoldSide = 250f;

        /// <summary>How much the hand shrinks while it presses, and how far the ring grows.</summary>
        public const float PressScale = 0.86f, RingGrowth = 1.9f;

        [SerializeField] private RectTransform root;
        [SerializeField] private RectTransform hand;
        [SerializeField] private Image ring;
        [SerializeField] private TMP_Text word;

        private float shownAt;
        private Vector2 rest;

        /// <summary>The gesture on screen; meaningful while <see cref="Showing"/>.</summary>
        public Gesture Shown { get; private set; }

        public bool Showing => root.gameObject.activeSelf;

        public string Validate()
        {
            return root == null || hand == null || ring == null || word == null
                ? "GestureTutor needs its root, the hand, the ring and the word."
                : null;
        }

        private void Awake()
        {
            rest = hand.anchoredPosition;
            Hide();
        }

        public void Show(Gesture gesture)
        {
            Shown = gesture;
            shownAt = Time.unscaledTime;
            word.text = gesture == Gesture.Drag ? DragWord : HoldWord;
            ring.gameObject.SetActive(gesture == Gesture.Hold);
            root.anchoredPosition = new Vector2(gesture == Gesture.Hold ? HoldSide : 0f, root.anchoredPosition.y);
            root.gameObject.SetActive(true);
            Pose();
        }

        public void Hide()
        {
            root.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (Showing)
            {
                Pose();
            }
        }

        private void Pose()
        {
            float t = Time.unscaledTime - shownAt;
            if (Shown == Gesture.Drag)
            {
                float side = Mathf.Sin(t * DragRate * 2f * Mathf.PI);
                hand.anchoredPosition = rest + new Vector2(side * DragReach, 0f);
                hand.localRotation = Quaternion.Euler(0f, 0f, -side * 10f);
                hand.localScale = Vector3.one;
                return;
            }

            float press = PressAmount(t);
            float scale = Mathf.Lerp(1f, PressScale, press);
            hand.anchoredPosition = rest;
            hand.localRotation = Quaternion.identity;
            hand.localScale = new Vector3(scale, scale, 1f);
            float held = Mathf.Repeat(t, PressDown + PressStay + PressUp) - PressDown;
            float grow = Mathf.Clamp01(held / PressStay);
            float size = Mathf.Lerp(1f, RingGrowth, grow);
            ring.rectTransform.localScale = new Vector3(size, size, 1f);
            Color color = ring.color;
            color.a = press * (1f - 0.75f * grow);
            ring.color = color;
        }

        /// <summary>How far down the finger is (0..1) <paramref name="seconds"/> into the hold's loop: down, stays, back up.</summary>
        public static float PressAmount(float seconds)
        {
            float t = Mathf.Repeat(seconds, PressDown + PressStay + PressUp);
            if (t < PressDown)
            {
                return Mathf.SmoothStep(0f, 1f, t / PressDown);
            }

            return t < PressDown + PressStay ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (t - PressDown - PressStay) / PressUp);
        }
    }

    /// <summary>
    /// When a gesture counts as learned, pure so the tests read it: the drag once the finger has moved
    /// <see cref="DragShare"/> of the screen's width while held, the hold once it stayed down <see cref="HoldSeconds"/>.
    /// </summary>
    public static class GestureRules
    {
        public const float DragShare = 0.12f;
        public const float HoldSeconds = 0.8f;
        public const int All = (1 << ((int)Gesture.Hold + 1)) - 1;

        public static int Bit(Gesture gesture) => 1 << (int)gesture;

        public static bool Learned(int learned, Gesture gesture) => (learned & Bit(gesture)) != 0;

        public static bool DragDone(float movedPixels, float screenWidth) => screenWidth > 0f && movedPixels >= DragShare * screenWidth;

        public static bool HoldDone(float heldSeconds) => heldSeconds >= HoldSeconds;
    }
}
