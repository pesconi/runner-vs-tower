using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D41.5b (user decision 2026-12-01, "A depois B depois C"): the boss's comic face, built by the scene builder on the front
    /// of each boss body (eyes, pupils, brows, mouth: a few primitives in the tower's own materials). It starts cocky (brows
    /// down, a smirk), squints and gapes at every hit, grows worried as the floors fall (brows up, small pupils, a tremble)
    /// and faints when the tower falls (the pupils spin). R8: a grumpy cartoon villain, not a baby face: no blush, no big
    /// round eyes, no smile. Driven by <see cref="AssaultTower"/>; nothing is created while playing.
    /// </summary>
    public sealed class BossFace : MonoBehaviour
    {
        /// <summary>Seconds a hit squint lasts.</summary>
        public const float HurtSeconds = 0.22f;

        /// <summary>Brow tilt when cocky (degrees, the inner ends down); worried flips it.</summary>
        public const float CockyBrow = 22f;

        [SerializeField] private Transform leftEye;
        [SerializeField] private Transform rightEye;
        [SerializeField] private Transform leftPupil;
        [SerializeField] private Transform rightPupil;
        [SerializeField] private Transform leftBrow;
        [SerializeField] private Transform rightBrow;
        [SerializeField] private Transform mouth;

        private Vector3 eyeScale, pupilScale, mouthScale, leftPupilAt, rightPupilAt, leftBrowAt, rightBrowAt, rootAt;
        private bool ready;
        private float hurt;
        private float fear;
        private float faintTime = -1f;

        /// <summary>0 cocky .. 1 terrified.</summary>
        public float Fear => fear;
        public bool Fainted => faintTime >= 0f;

        public string Validate()
        {
            return leftEye == null || rightEye == null || leftPupil == null || rightPupil == null || leftBrow == null
                || rightBrow == null || mouth == null ? "BossFace needs its eyes, pupils, brows and mouth." : null;
        }

        private void Awake()
        {
            if (Validate() != null)
            {
                enabled = false;
                return;
            }

            eyeScale = leftEye.localScale;
            pupilScale = leftPupil.localScale;
            mouthScale = mouth.localScale;
            leftPupilAt = leftPupil.localPosition;
            rightPupilAt = rightPupil.localPosition;
            leftBrowAt = leftBrow.localPosition;
            rightBrowAt = rightBrow.localPosition;
            rootAt = transform.localPosition;
            ready = true;
            ResetFace();
        }

        /// <summary>Back to cocky (a new level).</summary>
        public void ResetFace()
        {
            hurt = 0f;
            fear = 0f;
            faintTime = -1f;
            if (ready)
            {
                Pose(0f);
            }
        }

        public void Hurt()
        {
            if (!Fainted)
            {
                hurt = HurtSeconds;
            }
        }

        /// <summary>How worried the boss looks, from the share of its health already gone.</summary>
        public void Scare(float amount)
        {
            fear = Mathf.Clamp01(amount);
        }

        public void Faint()
        {
            hurt = 0f;
            fear = 1f;
            faintTime = 0f;
        }

        private void Update()
        {
            if (!ready)
            {
                return;
            }

            hurt = Mathf.Max(0f, hurt - Time.deltaTime);
            if (faintTime >= 0f)
            {
                faintTime += Time.deltaTime;
            }

            Pose(Time.time);
        }

        private void Pose(float time)
        {
            float squint = hurt > 0f ? 1f : 0f;
            float eyeY = Mathf.Lerp(1f, 0.25f, squint);
            leftEye.localScale = new Vector3(eyeScale.x, eyeScale.y * eyeY, eyeScale.z);
            rightEye.localScale = leftEye.localScale;

            float pupil = Mathf.Lerp(1f, 0.6f, fear) * (squint > 0f ? 0f : 1f);
            leftPupil.localScale = pupilScale * pupil;
            rightPupil.localScale = pupilScale * pupil;
            Vector3 spin = Vector3.zero;
            if (Fainted)
            {
                float a = faintTime * 14f;
                spin = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (eyeScale.x * 0.22f);
            }

            leftPupil.localPosition = leftPupilAt + spin;
            rightPupil.localPosition = rightPupilAt - spin;

            // Cocky brows tilt the inner ends down; worried ones flip and rise.
            float tilt = Mathf.Lerp(CockyBrow, -CockyBrow * 0.8f, fear);
            float lift = Mathf.Lerp(0f, eyeScale.y * 0.35f, fear);
            leftBrow.localRotation = Quaternion.Euler(0f, 0f, -tilt);
            rightBrow.localRotation = Quaternion.Euler(0f, 0f, tilt);
            leftBrow.localPosition = leftBrowAt + new Vector3(0f, lift, 0f);
            rightBrow.localPosition = rightBrowAt + new Vector3(0f, lift, 0f);

            // The mouth: a flat smirk, a gape on a hit, a small wobbly "o" when scared.
            float open = Mathf.Max(squint * 3f, fear * 1.8f);
            mouth.localScale = new Vector3(mouthScale.x * Mathf.Lerp(1f, 0.55f, fear), mouthScale.y * (1f + open), mouthScale.z);
            mouth.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(8f, 0f, Mathf.Max(fear, squint)));

            float tremble = fear > 0.5f && !Fainted ? Mathf.Sin(time * 55f) * 0.04f * (fear - 0.5f) * 2f : 0f;
            transform.localPosition = rootAt + new Vector3(tremble, 0f, 0f);
        }
    }
}
