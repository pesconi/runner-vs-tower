using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D42.3 (user decision D44 = A, the rescue): the opening in three comic panels, no speech - the happy factory, the Scrap
    /// King taking the crew, the one that fell on the track. The panels pop in one after the other over a dark page; a
    /// tap jumps to the next one, and past the last it ends. Built by the scene builder (three images and two captions);
    /// the flow plays it before the first run and waits for it. Nothing is created while playing.
    /// </summary>
    public sealed class OpeningStory : MonoBehaviour
    {
        /// <summary>Seconds each panel has before the next one comes in.</summary>
        public const float PanelSeconds = 1.6f;

        /// <summary>Seconds a panel takes to pop in.</summary>
        public const float PopSeconds = 0.3f;

        /// <summary>Seconds the full page stays after the last panel's turn.</summary>
        public const float HoldSeconds = 0.6f;

        /// <summary>Seconds before a tap counts (the tap on PLAY is not a skip).</summary>
        public const float TapAfter = 0.35f;

        /// <summary>The key of the device setting that remembers the opening was seen.</summary>
        public const string SeenKey = "claybreak.opening.seen";

        [SerializeField] private GameObject page;
        [SerializeField] private RectTransform[] panels = new RectTransform[0];

        private bool playing;
        private float time;
        private int announced;

        public bool Playing => playing;

        /// <summary>Seconds the whole opening takes untouched.</summary>
        public float Length => panels.Length * PanelSeconds + HoldSeconds;

        /// <summary>True until the opening was played to its end once on this device.</summary>
        public static bool Unseen => PlayerPrefs.GetInt(SeenKey, 0) == 0;

        public string Validate()
        {
            if (page == null || panels == null || panels.Length == 0)
            {
                return "OpeningStory needs its page and panels.";
            }

            foreach (RectTransform panel in panels)
            {
                if (panel == null)
                {
                    return "OpeningStory has an empty panel slot.";
                }
            }

            return null;
        }

        private void Awake()
        {
            if (Validate() != null)
            {
                enabled = false;
                return;
            }

            page.SetActive(false);
        }

        public void Play()
        {
            if (!enabled)
            {
                return;
            }

            time = 0f;
            announced = 0;
            playing = true;
            page.SetActive(true);
            Pose();
        }

        /// <summary>Ends it now (the page hidden); the device remembers it was seen.</summary>
        public void Stop()
        {
            if (!playing)
            {
                return;
            }

            playing = false;
            page.SetActive(false);
            PlayerPrefs.SetInt(SeenKey, 1);
        }

        private void Update()
        {
            if (!playing)
            {
                return;
            }

            time += Time.unscaledDeltaTime;
            if (time >= TapAfter && PointerInput.WasPressedThisFrame)
            {
                // To the next panel's turn; past the last one, the end.
                int next = Mathf.FloorToInt(time / PanelSeconds) + 1;
                time = next >= panels.Length ? Length : next * PanelSeconds;
            }

            if (time >= Length)
            {
                Stop();
                return;
            }

            Pose();
        }

        private void Pose()
        {
            for (int i = 0; i < panels.Length; i++)
            {
                float k = Mathf.Clamp01((time - i * PanelSeconds) / PopSeconds);
                // A pop: past its size and back.
                float size = k <= 0f ? 0f : k + Mathf.Sin(Mathf.PI * k) * 0.18f;
                panels[i].localScale = new Vector3(size, size, 1f);
                if (k > 0f && announced <= i)
                {
                    announced = i + 1;
                    ClaybreakSfx.Play(i == 1 ? ClaybreakSfx.Cue.Boss : ClaybreakSfx.Cue.KeyWind);
                }
            }
        }
    }
}
