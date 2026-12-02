using UnityEngine;

namespace Claybreak
{
    /// <summary>The drawings of the Scrap King, in the order of its sheet (Tools/art/rei_atlas.py).</summary>
    public enum ScrapKingState
    {
        Idle,
        IdlePuff,
        Hit,
        Hurt,
        Wrecked,
        Down
    }

    /// <summary>
    /// D42.3 (user decisions D43 = A + X, D42 = A): the Scrap King, the villain the crowd assaults - a standing sticker
    /// with one quad per drawing, built by the scene builder (only one is shown at a time). It idles puffing smoke, flinches
    /// at every hit, looks more wrecked as its health goes (the crown tilts, then falls), stays dizzy at zero health until
    /// the giant robot lands the final blow, and then flies off. Driven by <see cref="AssaultTower"/>; nothing is created
    /// while playing.
    /// </summary>
    public sealed class ScrapKingBody : MonoBehaviour
    {
        /// <summary>Seconds a hit drawing lasts.</summary>
        public const float HitSeconds = 0.14f;

        /// <summary>Seconds between the two idle drawings.</summary>
        public const float PuffSeconds = 0.45f;

        /// <summary>Share of the health gone from which it looks hurt, and wrecked.</summary>
        public const float HurtAt = 0.34f, WreckedAt = 0.67f;

        [Tooltip("One renderer per ScrapKingState, in enum order.")]
        [SerializeField] private Renderer[] drawings = new Renderer[0];

        private float hit;
        private float damage;
        private bool dizzy;
        private bool down;
        private int shown = -1;
        private Vector3 scale;
        private bool ready;

        /// <summary>The drawing shown now.</summary>
        public ScrapKingState State => (ScrapKingState)Mathf.Max(0, shown);

        /// <summary>True from zero health until the final blow.</summary>
        public bool Dizzy => dizzy;

        public string Validate()
        {
            if (drawings == null || drawings.Length != System.Enum.GetValues(typeof(ScrapKingState)).Length)
            {
                return "ScrapKingBody needs one drawing per state.";
            }

            foreach (Renderer drawing in drawings)
            {
                if (drawing == null)
                {
                    return "ScrapKingBody has an empty drawing slot.";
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

            scale = transform.localScale;
            ready = true;
            ResetBody();
        }

        /// <summary>Back to whole and cocky (a new level).</summary>
        public void ResetBody()
        {
            hit = 0f;
            damage = 0f;
            dizzy = false;
            down = false;
            if (ready)
            {
                transform.localScale = scale;
                transform.localRotation = Quaternion.identity;
                Show(ScrapKingState.Idle);
            }
        }

        /// <summary>A hit landed; <paramref name="gone"/> is the share of its health already gone.</summary>
        public void Hurt(float gone)
        {
            damage = Mathf.Clamp01(gone);
            hit = HitSeconds;
        }

        /// <summary>Zero health: it sways, waiting for the final blow.</summary>
        public void Stagger()
        {
            dizzy = true;
            damage = 1f;
        }

        /// <summary>The final blow landed.</summary>
        public void Fall()
        {
            dizzy = false;
            down = true;
        }

        private void Update()
        {
            if (!ready)
            {
                return;
            }

            hit = Mathf.Max(0f, hit - Time.deltaTime);
            float time = Time.time;
            ScrapKingState state = down ? ScrapKingState.Down
                : hit > 0f && !dizzy ? ScrapKingState.Hit
                : damage >= WreckedAt ? ScrapKingState.Wrecked
                : damage >= HurtAt ? ScrapKingState.Hurt
                : Mathf.Repeat(time, PuffSeconds * 2f) < PuffSeconds ? ScrapKingState.Idle : ScrapKingState.IdlePuff;
            Show(state);

            // A machine that never stands still: it breathes; dizzy, it sways.
            float breathe = down ? 0f : Mathf.Sin(time * 5f) * 0.015f;
            transform.localScale = new Vector3(scale.x * (1f - breathe), scale.y * (1f + breathe), scale.z);
            transform.localRotation = dizzy ? Quaternion.Euler(0f, 0f, Mathf.Sin(time * 9f) * 5f) : Quaternion.identity;
        }

        private void Show(ScrapKingState state)
        {
            int index = (int)state;
            if (index == shown)
            {
                return;
            }

            shown = index;
            for (int i = 0; i < drawings.Length; i++)
            {
                drawings[i].enabled = i == index;
            }
        }
    }
}
