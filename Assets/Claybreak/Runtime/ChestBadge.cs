using JungleDegree.StudioKit.Core;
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
    /// 2026-12-04 (a player: "os baús ficaram 3/3 mas eu não consegui abrir"): a full chest no longer opens by itself in
    /// half a second. It shakes and says <see cref="TapLine"/>; the player's tap opens it (so does <see cref="AutoOpenSeconds"/>
    /// of waiting, and what it gives is already in the save either way).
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

        /// <summary>A full chest nobody tapped opens by itself after this long.</summary>
        public const float AutoOpenSeconds = 4f;

        /// <summary>What the line says while a full chest waits for the tap.</summary>
        public const string TapLine = "TAP TO OPEN!";

        /// <summary>A full chest waiting: it tilts this many degrees, this many times per second.</summary>
        public const float ShakeDegrees = 7f, ShakeRate = 3.2f;

        /// <summary>One win left: the chest swells this much, this many times per second.</summary>
        public const float StirSwell = 0.07f, StirRate = 1.6f;

        [SerializeField] private RectTransform chest;
        [SerializeField] private GameObject closedFace;
        [SerializeField] private GameObject openFace;
        [SerializeField] private RectTransform fill;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text value;
        [SerializeField] private TMP_Text label;
        [Tooltip("The whole meter as a button: a tap opens a full chest.")]
        [SerializeField] private Button tapArea;
        [SerializeField] private Color fillColor = new Color(1f, 0.77f, 0.16f);
        [SerializeField] private Color fullColor = new Color(0.31f, 0.86f, 0.55f);

        private float shownAt = -1f, fullAt = -1f, openedAt = -1f;
        private float from, to;
        private int wins;
        private bool opens, stirs, counted;
        private string gift;
        private Vector2 rest;

        /// <summary>True while the last chest shown is open.</summary>
        public bool Open { get; private set; }

        /// <summary>True while a full chest waits for the player's tap.</summary>
        public bool Waiting => opens && fullAt >= 0f && openedAt < 0f;

        /// <summary>Share of the bar that is full right now (0..1).</summary>
        public float Fill => fill.anchorMax.x;

        public string Validate()
        {
            return chest == null || closedFace == null || openFace == null || fill == null || fillImage == null || value == null
                || tapArea == null
                ? "ChestBadge needs the chest with its closed and open faces, the bar's fill, the value and the tap area."
                : null;
        }

        private void Awake()
        {
            rest = chest.anchoredPosition;
            tapArea.onClick.AddListener(OpenNow);
        }

        /// <summary>Opens a full chest that waits (the player's tap; the wait's end).</summary>
        public void OpenNow()
        {
            if (!Waiting)
            {
                return;
            }

            openedAt = Time.unscaledTime;
            SetLine(gift);
            GameAudio.Play(GameSound.AdReward);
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
            gift = line;
            // What the chest gave is read when it opens, not while the bar still fills.
            SetLine(opens ? null : line);
            value.text = ValueLine(Mathf.Max(wins - 1, 0));
            counted = false;
            fullAt = openedAt = -1f;
            shownAt = Time.unscaledTime;
            Pose();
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
            shownAt = fullAt = openedAt = -1f;
            Rest();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            Open = false;
            shownAt = fullAt = openedAt = -1f;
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
                if (Waiting && Time.unscaledTime - fullAt >= AutoOpenSeconds)
                {
                    OpenNow();
                }

                Pose();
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

        // The home screen's meter: the bar where it is, the chest closed and still.
        private void Rest()
        {
            fill.anchorMax = new Vector2(to, 1f);
            fillImage.color = fillColor;
            Face(false);
            chest.anchoredPosition = rest;
            chest.localRotation = Quaternion.identity;
            chest.localScale = Vector3.one;
        }

        // After a win: the bar fills; a chest that is full then waits for the tap (shaking) and opens with a hop.
        private void Pose()
        {
            float now = Time.unscaledTime;
            float filling = Mathf.Clamp01((now - shownAt) / FillSeconds);
            fill.anchorMax = new Vector2(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, filling)), 1f);
            bool full = filling >= 1f;
            if (full && !counted)
            {
                counted = true;
                value.text = ValueLine(wins);
                if (opens)
                {
                    fullAt = now;
                    SetLine(TapLine);
                }
            }

            fillImage.color = full && wins >= ChestRules.WinsPerChest ? fullColor : fillColor;
            float opening = openedAt >= 0f ? Mathf.Clamp01((now - openedAt) / OpenSeconds) : 0f;
            Face(openedAt >= 0f);
            float hop = Mathf.Sin(Mathf.PI * opening);
            chest.anchoredPosition = rest + new Vector2(0f, hop * OpenHop);
            float pop = 1f + OpenPop * hop;
            chest.localScale = new Vector3(pop, pop, 1f);
            float tilt = Waiting ? ShakeDegrees * Mathf.Sin((now - fullAt) * ShakeRate * 2f * Mathf.PI) : 0f;
            chest.localRotation = Quaternion.Euler(0f, 0f, tilt);
            if (full && (!opens || opening >= 1f))
            {
                shownAt = -1f;
            }
        }

        private void Face(bool open)
        {
            if (open != Open || closedFace.activeSelf == open)
            {
                Open = open;
                closedFace.SetActive(!open);
                openFace.SetActive(open);
            }
        }
    }
}
