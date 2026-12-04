using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Claybreak
{
    /// <summary>
    /// In-level HUD (RT-4): level name, army and special-unit count, coins, a hint line and a short
    /// banner (floor down, boss rule). The tower shows its own health above itself (AssaultTower). Texts change only when their value changes;
    /// the counters use cached strings (<see cref="NumberLabels"/>), so a frame never allocates. RT-6t.9: the army
    /// counter is TextMeshPro (Baloo 2 with outline) and pops (scale 1.18 in 0.15 s and back) when it changes; the
    /// gate numbers float up from <see cref="FloatingNumbers"/>. 2026-12-03 (user's store frames): in the victory show the
    /// counters step aside (the army is the giant now, so they read zero) and the show's title takes the top of the screen.
    /// </summary>
    public sealed class ClaybreakHud : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text armyText;
        [SerializeField] private TMP_Text specialText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private GameObject hintPlate;
        [SerializeField] private TMP_Text bannerText;
        [SerializeField] private FloatingNumbers floatingNumbers;
        [Tooltip("The big word of the victory show (the giant's pose).")]
        [SerializeField] private TMP_Text titleText;
        [Tooltip("What steps aside in the victory show: level, army, specials, coin icon and coins.")]
        [SerializeField] private Graphic[] counters;
        [SerializeField, Min(0.5f)] private float bannerSeconds = 1.8f;

        /// <summary>The counter's pop, after the prototype's <c>.count.pop</c> (scale 1.18, CSS transition 0.15 s).</summary>
        public const float PopScale = 1.18f;
        public const float PopHalfSeconds = 0.15f;

        /// <summary>The victory title's pop: it grows past its size and settles (<see cref="MechanicCallout.PopScale"/>).</summary>
        public const float TitlePopSeconds = 0.3f;

        private int shownArmy = -1;
        private int shownSpecials = -1;
        private float bannerTime;
        private float popAge = float.MaxValue;
        private float titleAge;

        public bool HasParts => root != null && levelText != null && armyText != null && specialText != null
            && coinsText != null && hintText != null && hintPlate != null
            && bannerText != null && floatingNumbers != null && floatingNumbers.HasParts
            && titleText != null && counters != null && counters.Length > 0 && System.Array.TrueForAll(counters, c => c != null);

        private void Awake()
        {
            if (!HasParts)
            {
                Debug.LogError("ClaybreakHud is missing a part (rebuild the scene).", this);
                enabled = false;
            }
        }

        public void Show(bool visible)
        {
            root.SetActive(visible);
            floatingNumbers.Clear();
            SetCounters(true);
            titleText.gameObject.SetActive(false);
            // Update stops while hidden: a pop in flight (or one started by the level setup) would stay frozen.
            popAge = float.MaxValue;
            armyText.rectTransform.localScale = Vector3.one;
        }

        /// <summary>The army counter's current scale (tests and captures).</summary>
        public float ArmyScale => armyText.rectTransform.localScale.x;

        public FloatingNumbers Floating => floatingNumbers;

        /// <summary>Floats the gate the crowd just crossed above the crowd.</summary>
        public void FloatGate(GateSpec gate)
        {
            floatingNumbers.Show(gate);
        }

        public void SetLevel(string title)
        {
            levelText.text = title;
        }

        public void SetCoins(int coins)
        {
            coinsText.text = NumberLabels.Plain(coins);
        }

        public void SetArmy(int army)
        {
            if (army != shownArmy)
            {
                bool first = shownArmy < 0;
                shownArmy = army;
                armyText.text = NumberLabels.Army(army);
                // A pop already running is not restarted: in the assault the count changes every few frames.
                if (!first && popAge >= 2f * PopHalfSeconds)
                {
                    popAge = 0f;
                }
            }
        }

        /// <summary>Special units left in the army (all loadout types together).</summary>
        public void SetSpecials(int count, bool visible)
        {
            specialText.gameObject.SetActive(visible);
            if (visible && count != shownSpecials)
            {
                shownSpecials = count;
                specialText.text = NumberLabels.Specials(count);
            }
        }

        public void SetHint(string hint)
        {
            hintPlate.SetActive(!string.IsNullOrEmpty(hint));
            hintText.text = hint;
        }

        public void Banner(string message)
        {
            bannerText.text = message;
            bannerText.gameObject.SetActive(true);
            bannerTime = bannerSeconds;
        }

        /// <summary>The victory show begins: the counters step aside until the HUD is shown again.</summary>
        public void StepAside()
        {
            SetCounters(false);
            ClearBanner();
        }

        /// <summary>The victory show's big word, on screen until the HUD is hidden or shown again.</summary>
        public void Title(string message)
        {
            titleText.text = message;
            titleText.rectTransform.localScale = Vector3.one * MechanicCallout.PopScale(0f);
            titleText.gameObject.SetActive(true);
            titleAge = 0f;
        }

        /// <summary>True while the level, army and coin counters are drawn.</summary>
        public bool CountersShown => counters[0].enabled;

        /// <summary>The victory title on screen, or null.</summary>
        public string TitleShown => titleText.gameObject.activeSelf ? titleText.text : null;

        private void SetCounters(bool shown)
        {
            for (int i = 0; i < counters.Length; i++)
            {
                counters[i].enabled = shown;
            }
        }

        public void ClearBanner()
        {
            bannerTime = 0f;
            bannerText.gameObject.SetActive(false);
        }

        /// <summary>Counter scale <paramref name="age"/> seconds after a pop: up to <see cref="PopScale"/> and back, eased out.</summary>
        public static float CounterPop(float age)
        {
            if (age < 0f || age >= 2f * PopHalfSeconds)
            {
                return 1f;
            }

            float u = age < PopHalfSeconds ? age / PopHalfSeconds : 2f - age / PopHalfSeconds;
            float eased = 1f - (1f - u) * (1f - u);
            return 1f + (PopScale - 1f) * eased;
        }

        private void Update()
        {
            if (popAge < 2f * PopHalfSeconds)
            {
                popAge += Time.deltaTime;
                float counter = CounterPop(popAge);
                armyText.rectTransform.localScale = new Vector3(counter, counter, 1f);
            }

            if (titleAge < TitlePopSeconds && titleText.gameObject.activeSelf)
            {
                titleAge += Time.deltaTime;
                float title = MechanicCallout.PopScale(titleAge / TitlePopSeconds);
                titleText.rectTransform.localScale = new Vector3(title, title, 1f);
            }

            if (bannerTime <= 0f)
            {
                return;
            }

            bannerTime -= Time.deltaTime;
            float pop = 1f + 0.25f * Mathf.Clamp01((bannerTime - bannerSeconds + 0.2f) / 0.2f);
            bannerText.rectTransform.localScale = new Vector3(pop, pop, 1f);
            if (bannerTime <= 0f)
            {
                bannerText.gameObject.SetActive(false);
            }
        }
    }
}
