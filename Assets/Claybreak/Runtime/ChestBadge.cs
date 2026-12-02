using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>
    /// D41.5a: the chest strip of the result card, drawn by code (no art asset): a little chest of three rounded blocks (body,
    /// band, lid), <see cref="ChestRules.WinsPerChest"/> dots and one line. When a chest opens the lid flips up and the chest
    /// hops once (half a second, unscaled time: the result screen may sit under a paused game); otherwise it rests.
    /// Nothing is created while playing; texts are set on show, never per frame.
    /// </summary>
    public sealed class ChestBadge : MonoBehaviour
    {
        /// <summary>Seconds of the opening (lid up and one hop).</summary>
        public const float OpenSeconds = 0.5f;

        /// <summary>Size of the chest at rest against the built strip.</summary>
        public const float BaseScale = 1.25f;

        /// <summary>How far the lid flips back when open (degrees).</summary>
        public const float LidOpenAngle = 38f;

        [SerializeField] private RectTransform chest;
        [SerializeField] private RectTransform lid;
        [SerializeField] private Image[] dots = new Image[0];
        [SerializeField] private TMP_Text label;
        [SerializeField] private Color dotOn = new Color(1f, 0.78f, 0.2f);
        [SerializeField] private Color dotOff = new Color(0.86f, 0.82f, 0.78f);

        private float openedAt = -1f;

        /// <summary>True while the last chest shown is open (the lid up).</summary>
        public bool Open { get; private set; }

        public string Validate()
        {
            return chest == null || lid == null || label == null || dots == null || dots.Length != ChestRules.WinsPerChest
                ? $"ChestBadge needs the chest, its lid, the label and {ChestRules.WinsPerChest} dots."
                : null;
        }

        /// <summary>Shows the strip after a win: the dots full, and the chest opening when <paramref name="outcome"/> opened it.</summary>
        public void Show(ChestOutcome outcome, string line)
        {
            gameObject.SetActive(true);
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].color = i < outcome.Filled ? dotOn : dotOff;
            }

            label.text = line;
            Open = outcome.Opened;
            openedAt = Open ? Time.unscaledTime : -1f;
            Pose(Open ? 0f : 1f);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            Open = false;
            openedAt = -1f;
        }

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
            if (openedAt < 0f)
            {
                return;
            }

            float t = Mathf.Clamp01((Time.unscaledTime - openedAt) / OpenSeconds);
            Pose(t);
            if (t >= 1f)
            {
                openedAt = -1f;
            }
        }

        // t from 0 to 1 through the opening; a closed chest rests at t = 1 with the lid down.
        private void Pose(float t)
        {
            float flip = Open ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 1.6f)) : 0f;
            lid.localRotation = Quaternion.Euler(0f, 0f, flip * LidOpenAngle);
            float hop = Open ? Mathf.Sin(Mathf.PI * t) * 14f : 0f;
            chest.anchoredPosition = new Vector2(chest.anchoredPosition.x, hop);
            float pop = BaseScale * (Open ? 1f + 0.12f * Mathf.Sin(Mathf.PI * t) : 1f);
            chest.localScale = new Vector3(pop, pop, 1f);
        }
    }
}
