using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D40 (user decision 2026-11-29, option A): the leader grows with the army in steps, so a big army has a bigger leader to
    /// show the worn paint and hat, without touching the count, the gates or the camera. Pure: the table and the clearance
    /// the formation keeps behind a bigger leader.
    /// </summary>
    public static class LeaderTiers
    {
        /// <summary>Army sizes from which the leader steps up (ascending).</summary>
        public static readonly int[] Thresholds = { 0, 25, 100 };

        /// <summary>The leader's size against a crowd unit at each step (the first is <see cref="CrowdLeader.Scale"/>).</summary>
        public static readonly float[] Scales = { CrowdLeader.Scale, 2.25f, 2.6f };

        /// <summary>The largest step: what the run's framing and the gates must still read around.</summary>
        public static float Largest => Scales[Scales.Length - 1];

        /// <summary>The step of an army of <paramref name="army"/> units.</summary>
        public static int TierFor(int army)
        {
            int tier = 0;
            for (int i = 1; i < Thresholds.Length; i++)
            {
                if (army >= Thresholds[i])
                {
                    tier = i;
                }
            }

            return tier;
        }

        /// <summary>The leader's size for an army of <paramref name="army"/> units.</summary>
        public static float ScaleFor(int army)
        {
            return Scales[TierFor(army)];
        }

        /// <summary>
        /// Extra room the formation keeps behind a leader of <paramref name="scale"/> (meters) for a unit whose half depth is
        /// <paramref name="unitHalfDepth"/>: the leader's body grows backward by that much.
        /// </summary>
        public static float ExtraClearance(float scale, float unitHalfDepth)
        {
            return Mathf.Max(0f, scale - CrowdLeader.Scale) * unitHalfDepth;
        }
    }
}
