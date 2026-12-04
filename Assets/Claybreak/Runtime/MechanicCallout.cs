using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>
    /// The notice of a new challenge (2026-12-03, user: "eu nem sabia que tinha escudo os chefes"): the game holds still for
    /// a moment, a card pops in with the mechanic's icon, its name and what to do, and an arrow bobs over the thing itself.
    /// It stays until the player taps (2026-12-04, a player: "o tempo dos hints, some muito rápido... não consegui entender
    /// nenhum"; the user: the notice stays until the player closes it): after <see cref="SkipAfter"/> the card says
    /// <see cref="TapLine"/> and a tap lets the game go on; several notices play one after the other. The flow decides what is new (<see cref="MechanicNews"/>, once per save) and when; everything here is
    /// preallocated and runs on unscaled time, since the game's own clock stands still while a card is up.
    /// </summary>
    public sealed class MechanicCallout : MonoBehaviour
    {
        public const float SkipAfter = 0.5f;
        public const string TapLine = "TAP TO CONTINUE";
        public const float PopSeconds = 0.22f;
        public const int Capacity = 6;
        private const string NewTag = "NEW!";
        private const string BossTag = "BOSS!";
        private const float BobHeight = 22f, BobRate = 2.2f;

        [SerializeField] private RectTransform card;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text kicker;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text tip;
        [Tooltip("\"TAP TO CONTINUE\", under the card; on once the card can be closed.")]
        [SerializeField] private TMP_Text prompt;
        [Tooltip("The arrow that points at the thing in the world; a child of the same full-screen rect as the card.")]
        [SerializeField] private RectTransform pointer;
        [Tooltip("One icon per Mechanic, in the enum's order (Tools/art/avisos_icones.py).")]
        [SerializeField] private Sprite[] icons = new Sprite[MechanicNews.Count];
        [SerializeField] private Sprite bossIcon;
        [SerializeField] private Camera view;

        private struct Notice
        {
            public Sprite Icon;
            public string Tag, Title, Tip;
            public Vector3 Point;
            public bool Pointed;
        }

        private readonly Notice[] queue = new Notice[Capacity];
        private int head, count;
        private float wait, shownFor;
        private bool showing;
        private RectTransform area;
        private Canvas canvas;

        /// <summary>True while a notice is up or waiting: the game stands still or is about to.</summary>
        public bool Busy => count > 0;

        /// <summary>True while a card is on screen.</summary>
        public bool Showing => showing;

        public string Validate()
        {
            if (card == null || icon == null || kicker == null || title == null || tip == null || prompt == null || pointer == null
                || bossIcon == null || view == null)
            {
                return "MechanicCallout needs its card, icon, three texts, the tap prompt, pointer, boss icon and camera.";
            }

            if (icons == null || icons.Length != MechanicNews.Count)
            {
                return $"MechanicCallout needs {MechanicNews.Count} icons, one per mechanic.";
            }

            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i] == null)
                {
                    return $"MechanicCallout has no icon for {(Mechanic)i}.";
                }
            }

            return null;
        }

        private void Awake()
        {
            area = (RectTransform)card.parent;
            canvas = GetComponentInParent<Canvas>();
            Hide();
        }

        private void OnDisable()
        {
            Clear();
        }

        /// <summary>
        /// Queues the notice of <paramref name="mechanic"/>; the first one of a quiet queue waits <paramref name="delay"/>
        /// seconds of play first (a camera cut settles). With <paramref name="pointed"/> the arrow marks <paramref name="point"/>.
        /// </summary>
        public void Announce(Mechanic mechanic, Vector3 point, bool pointed, float delay = 0f)
        {
            Add(new Notice
            {
                Icon = icons[(int)mechanic], Tag = NewTag, Title = MechanicNews.Title(mechanic), Tip = MechanicNews.Tip(mechanic),
                Point = point, Pointed = pointed,
            }, delay);
        }

        /// <summary>Queues the boss's notice: its rule in <paramref name="rule"/>, the arrow on <paramref name="point"/>.</summary>
        public void AnnounceBoss(string title, string rule, Vector3 point, float delay = 0f)
        {
            Add(new Notice { Icon = bossIcon, Tag = BossTag, Title = title, Tip = rule, Point = point, Pointed = true }, delay);
        }

        /// <summary>Drops every notice and lets the game run (a level started, ended or was left).</summary>
        public void Clear()
        {
            head = count = 0;
            wait = 0f;
            Hide();
        }

        private void Add(Notice notice, float delay)
        {
            if (count >= Capacity)
            {
                return;
            }

            if (count == 0)
            {
                wait = delay;
            }

            queue[(head + count) % Capacity] = notice;
            count++;
        }

        private void Update()
        {
            if (count == 0)
            {
                return;
            }

            if (!showing)
            {
                wait -= Time.deltaTime;
                if (wait > 0f)
                {
                    return;
                }

                Begin(queue[head]);
            }

            shownFor += Time.unscaledDeltaTime;
            Pose(queue[head]);
            if (CanClose && PointerInput.WasPressedThisFrame)
            {
                Close();
            }
        }

        /// <summary>True once the card on screen has been up long enough to be read as a card, not closed by a stray tap.</summary>
        public bool CanClose => showing && shownFor >= SkipAfter;

        /// <summary>Closes the card on screen (the player's tap); the next notice, if any, follows.</summary>
        public void Close()
        {
            if (!showing)
            {
                return;
            }

            head = (head + 1) % Capacity;
            count--;
            Hide();
        }

        private void Begin(Notice notice)
        {
            showing = true;
            shownFor = 0f;
            Time.timeScale = 0f;
            icon.sprite = notice.Icon;
            kicker.text = notice.Tag;
            title.text = notice.Title;
            tip.text = notice.Tip;
            prompt.gameObject.SetActive(false);
            card.gameObject.SetActive(true);
            pointer.gameObject.SetActive(notice.Pointed);
            ClaybreakSfx.Play(ClaybreakSfx.Cue.NumberPop);
        }

        private void Pose(Notice notice)
        {
            float u = Mathf.Clamp01(shownFor / PopSeconds);
            float pop = PopScale(u);
            card.localScale = new Vector3(pop, pop, 1f);
            if (prompt.gameObject.activeSelf != CanClose)
            {
                prompt.gameObject.SetActive(CanClose);
            }

            float beat = 1f + 0.05f * Mathf.Sin((shownFor - SkipAfter) * 2f * Mathf.PI * 1.4f);
            prompt.rectTransform.localScale = new Vector3(beat, beat, 1f);
            if (!notice.Pointed)
            {
                return;
            }

            Vector3 screen = view.WorldToScreenPoint(notice.Point);
            Camera canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (screen.z <= 0f || !RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screen, canvasCamera, out Vector2 local))
            {
                pointer.gameObject.SetActive(false);
                return;
            }

            float bob = BobHeight * (0.5f + 0.5f * Mathf.Sin(shownFor * BobRate * 2f * Mathf.PI));
            pointer.anchoredPosition = local + new Vector2(0f, bob);
        }

        /// <summary>The card's scale <paramref name="u"/> (0..1) through its pop: grows past its size and settles.</summary>
        public static float PopScale(float u)
        {
            u = Mathf.Clamp01(u);
            return u < 0.7f ? Mathf.Lerp(0.6f, 1.12f, u / 0.7f) : Mathf.Lerp(1.12f, 1f, (u - 0.7f) / 0.3f);
        }

        private void Hide()
        {
            if (showing)
            {
                Time.timeScale = 1f;
            }

            showing = false;
            card.gameObject.SetActive(false);
            pointer.gameObject.SetActive(false);
        }
    }
}
