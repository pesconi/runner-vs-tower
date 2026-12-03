using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>
    /// The chest meter: the chest sticker (a scrap strongbox, closed and open), a progress bar toward the next chest with
    /// its value ("2/3") and, on the result, one line. 2026-12-03 (user: "o baú parece um café... a sensação de progresso
    /// para abrir o baú deve ser revista, uma progress bar, destaque pra isso, não precisa estar junto no modal"): it
    /// stands above the result card, where the bar fills with the win and the chest bursts open when it is full, and on
    /// the home screen, where it shows how far the next chest is and stirs when one win is left.
    /// Unscaled time (the result may sit under a paused game). Nothing is created while playing; texts are set on show.
    /// </summary>
    public sealed class ChestBadge : MonoBehaviour
    {
        /// <summary>Seconds the bar takes to fill with a win.</summary>
        public const float FillSeconds = 0.6f;

        /// <summary>Seconds of the opening (the open chest pops in and hops once), after the bar is full.</summary>
        public const float OpenSeconds = 0.5f;

        /// <summary>How much the chest grows at the top of its opening hop, and how far it hops (px).</summary>
        public const float OpenPop = 0.22f, OpenHop = 26f;

        /// <summary>One win left: the chest swells this much, this many times per second.</summary>
        public const float StirSwell = 0.07f, StirRate = 1.6f;

        [SerializeField] private RectTransform chest;
        [SerializeField] private GameObject closedFace;
        [SerializeField] private GameObject openFace;
        [SerializeField] private RectTransform fill;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text value;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color fillColor = new Color(1f, 0.77f, 0.16f);
        [SerializeField] private Color fullColor = new Color(0.31f, 0.86f, 0.55f);

        private float shownAt = -1f;
        private float from, to;
        private int wins;
        private bool opens, stirs, counted;
        private Vector2 rest;

        /// <summary>True while the last chest shown is open.</summary>
        public bool Open { get; private set; }

        /// <summary>Share of the bar that is full right now (0..1).</summary>
        public float Fill => fill.anchorMax.x;

        public string Validate()
        {
            return chest == null || closedFace == null || openFace == null || fill == null || fillImage == null || value == null
                ? "ChestBadge needs the chest with its closed and open faces, the bar's fill and the value."
                : null;
        }

        private void Awake()
        {
            rest = chest.anchoredPosition;
        }

        /// <summary>
        /// After a win: the bar fills from where it was to <paramref name="outcome"/>'s count, then the chest opens when
        /// the win opened it. <paramref name="line"/> says what it gave or how far the next one is.
        /// </summary>
        public void Show(ChestOutcome outcome, string line)
        {
            gameObject.SetActive(true);
            wins = Mathf.Clamp(outcome.Filled, 0, ChestRules.WinsPerChest);
            from = Mathf.Max(wins - 1, 0) / (float)ChestRules.WinsPerChest;
            to = wins / (float)ChestRules.WinsPerChest;
            opens = outcome.Opened;
            stirs = false;
            Open = false;
            SetLine(line);
            // What the chest gave is read when it opens, not while the bar still fills.
            if (label != null && opens)
            {
                label.gameObject.SetActive(false);
            }

            value.text = ValueLine(Mathf.Max(wins - 1, 0));
            counted = false;
            shownAt = Time.unscaledTime;
            Pose(0f);
        }

        /// <summary>At rest (the home screen): <paramref name="progress"/> wins of the chest's count, closed.</summary>
        public void ShowProgress(int progress)
        {
            gameObject.SetActive(true);
            wins = Mathf.Clamp(progress, 0, ChestRules.WinsPerChest - 1);
            from = to = wins / (float)ChestRules.WinsPerChest;
            opens = false;
            stirs = wins == ChestRules.WinsPerChest - 1;
            Open = false;
            SetLine(null);
            value.text = ValueLine(wins);
            counted = true;
            shownAt = -1f;
            Pose(1f);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            Open = false;
            shownAt = -1f;
        }

        /// <summary>The bar's value: wins of the chest's count.</summary>
        public static string ValueLine(int wins) => $"{wins}/{ChestRules.WinsPerChest}";

        /// <summary>The line under the dots for this chest outcome.</summary>
        public static string Line(ChestOutcome outcome, ClaybreakCatalog catalog)
        {
            if (!outcome.Opened)
            {
                int left = ChestRules.WinsPerChest - outcome.Filled;
                return left == 1 ? "CHEST: 1 more win!" : $"CHEST: {left} more wins";
            }

            if (outcome.SkinGift >= 0 && catalog != null)
            {
                return $"CHEST! New paint: {catalog.Skins[outcome.SkinGift].title}";
            }

            if (outcome.ShapeGift >= 0 && catalog != null)
            {
                return $"CHEST! New hat: {catalog.Shapes[outcome.ShapeGift].title}";
            }

            return $"CHEST! +{UiIcons.Coins(outcome.Coins)}";
        }

        private void Update()
        {
            if (shownAt >= 0f)
            {
                float t = (Time.unscaledTime - shownAt) / (FillSeconds + (opens ? OpenSeconds : 0f));
                Pose(Mathf.Clamp01(t));
                if (t >= 1f)
                {
                    shownAt = -1f;
                }
            }
            else if (stirs)
            {
                float swell = 1f + StirSwell * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * StirRate * 2f * Mathf.PI));
                chest.localScale = new Vector3(swell, swell, 1f);
            }
        }

        private void SetLine(string line)
        {
            if (label != null)
            {
                label.gameObject.SetActive(!string.IsNullOrEmpty(line));
                label.text = line ?? string.Empty;
            }
        }

        // t from 0 to 1 through the whole show: the bar fills, then (when the win opened the chest) it opens.
        private void Pose(float t)
        {
            float span = FillSeconds + (opens ? OpenSeconds : 0f);
            float filling = Mathf.Clamp01(t * span / FillSeconds);
            float opening = opens ? Mathf.Clamp01((t * span - FillSeconds) / OpenSeconds) : 0f;
            float share = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, filling));
            fill.anchorMax = new Vector2(share, 1f);
            bool full = filling >= 1f;
            if (full && !counted)
            {
                counted = true;
                value.text = ValueLine(wins);
            }

            fillImage.color = full && wins >= ChestRules.WinsPerChest ? fullColor : fillColor;
            bool open = opens && opening > 0f;
            if (open != Open || closedFace.activeSelf == open)
            {
                Open = open;
                closedFace.SetActive(!open);
                openFace.SetActive(open);
                if (label != null && opens)
                {
                    label.gameObject.SetActive(open);
                }
            }

            float hop = Mathf.Sin(Mathf.PI * opening);
            chest.anchoredPosition = rest + new Vector2(0f, hop * OpenHop);
            float pop = 1f + OpenPop * hop;
            chest.localScale = new Vector3(pop, pop, 1f);
        }
    }
}
