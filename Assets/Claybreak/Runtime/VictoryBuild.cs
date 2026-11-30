using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D40 (user decision 2026-11-29): at a victory the survivors build a giant Bibopzi as building pieces, each little robot
    /// flying to its own place, bottom layer first, so the giant is visibly the sum of them; then a flash turns it into the
    /// smooth giant leader wearing the skin. Pure: the giant's size, where each piece goes and the timeline. The pieces fill
    /// an egg of the unit's proportions, laid in staggered layers (as bricks), so the count of pieces is exactly the count of
    /// survivors (up to the army cap).
    /// </summary>
    public static class VictoryBuild
    {
        /// <summary>Pieces per giant volume at piece size 1: an egg (π/6 of its box) over layers that overlap by <see cref="LayerStep"/>.</summary>
        public const float Density = math.PI / 6f / LayerStep;

        /// <summary>Height of a layer of pieces against a piece's height (they nest a little).</summary>
        public const float LayerStep = 0.8f;

        /// <summary>The smallest giant (against a crowd unit): bigger than the largest run leader.</summary>
        public const float MinimumGiant = 3f;

        /// <summary>The largest giant: it must fit the result screen above the card.</summary>
        public const float MaximumGiant = 6f;

        /// <summary>When the first piece leaves the crowd (s after the victory).</summary>
        public const float LaunchStart = 0.15f;

        /// <summary>Time over which the pieces leave, the bottom layer first (s).</summary>
        public const float LaunchSpread = 1.1f;

        /// <summary>Flight of each piece to its place (s).</summary>
        public const float Flight = 0.45f;

        /// <summary>Pop of a piece as it lands (s).</summary>
        public const float Land = 0.15f;

        /// <summary>The built giant shows its pieces until this moment, then flashes (s).</summary>
        public const float FlashStart = 2.0f;

        /// <summary>The pieces glow white for this long before the smooth giant replaces them (s).</summary>
        public const float FlashLength = 0.2f;

        /// <summary>The smooth giant fades from white to its skin over this long (s).</summary>
        public const float GiantFade = 0.3f;

        /// <summary>When the result card shows (s): the smooth giant has appeared.</summary>
        public const float ResultDelay = 2.5f;

        /// <summary>The smooth giant appears here (s).</summary>
        public static float GiantAppears => FlashStart + FlashLength;

        /// <summary>The giant's size against a crowd unit for <paramref name="pieces"/> survivors.</summary>
        public static float GiantScale(int pieces)
        {
            return math.clamp(math.pow(math.max(pieces, 1) / Density, 1f / 3f), MinimumGiant, MaximumGiant);
        }

        /// <summary>When piece <paramref name="index"/> of <paramref name="pieces"/> leaves (s after the victory).</summary>
        public static float LaunchTime(int index, int pieces)
        {
            return LaunchStart + (pieces <= 1 ? 0f : LaunchSpread * index / (pieces - 1));
        }

        /// <summary>When the last piece lands (s after the victory).</summary>
        public static float LastLanding(int pieces)
        {
            return LaunchTime(math.max(pieces - 1, 0), pieces) + Flight;
        }

        /// <summary>
        /// Writes the places of <paramref name="pieces"/> pieces (clamped to the array) into <paramref name="slots"/>: ground
        /// points of each piece relative to the giant's ground point, bottom layer first, inside the egg of a giant
        /// <see cref="GiantScale"/> times a unit of size <paramref name="unitSize"/> (width, height, depth). Returns how many
        /// were written; <paramref name="pieceScale"/> is the size of each piece (they grow when few survivors fill the egg).
        /// </summary>
        public static int Fill(int pieces, float3 unitSize, NativeArray<float3> slots, out float pieceScale)
        {
            int wanted = math.clamp(pieces, 0, slots.Length);
            float giant = GiantScale(wanted);
            pieceScale = 1f;
            if (wanted == 0)
            {
                return 0;
            }

            // The largest piece size that still leaves room for every piece (the count shrinks as the pieces grow).
            float low = 0.05f, high = giant;
            for (int step = 0; step < 24; step++)
            {
                float mid = (low + high) * 0.5f;
                if (Count(mid, giant, unitSize, default, 0) >= wanted)
                {
                    low = mid;
                }
                else
                {
                    high = mid;
                }
            }

            pieceScale = low;
            return Count(low, giant, unitSize, slots, wanted);
        }

        /// <summary>The giant's ground-to-top height for <paramref name="pieces"/> survivors and a unit <paramref name="unitHeight"/> tall.</summary>
        public static float GiantHeight(int pieces, float unitHeight)
        {
            return GiantScale(pieces) * unitHeight;
        }

        /// <summary>
        /// How far below a ground point a fixed shot (<see cref="JungleDegree.StudioKit.Swarm.SwarmCameraShot"/> with focus 1) must
        /// look so that the point sits <paramref name="groundFromTop"/> of the screen height from the top: the camera stands at
        /// <paramref name="offset"/> from the point with a vertical field of view of <paramref name="verticalFov"/> degrees.
        /// </summary>
        public static float LookDrop(Vector3 offset, float verticalFov, float groundFromTop)
        {
            float height = offset.y;
            float distance = math.length(new float2(offset.x, offset.z));
            float toGround = math.atan2(height, distance);
            float aboveAxis = math.atan(2f * (0.5f - groundFromTop) * math.tan(math.radians(verticalFov) * 0.5f));
            return distance * math.tan(toGround + aboveAxis) - height;
        }

        // Counts the places of pieces of size `piece` inside the giant's egg, writing the first `limit` into `slots` (when
        // created). Layers go up from the ground; odd layers are offset by half a piece, as bricks.
        private static int Count(float piece, float giant, float3 unitSize, NativeArray<float3> slots, int limit)
        {
            float3 radius = unitSize * giant * 0.5f;
            float stepX = unitSize.x * piece;
            float stepY = unitSize.y * piece * LayerStep;
            float stepZ = unitSize.z * piece;
            float half = unitSize.y * piece * 0.5f;
            int layers = (int)math.floor((radius.y * 2f - half * 2f) / stepY) + 1;
            int columns = (int)math.ceil(radius.x / stepX) + 1;
            int rows = (int)math.ceil(radius.z / stepZ) + 1;
            int count = 0;
            for (int layer = 0; layer < layers; layer++)
            {
                float y = layer * stepY;
                float shift = (layer & 1) == 1 ? 0.5f : 0f;
                float dy = (y + half - radius.y) / radius.y;
                for (int row = -rows; row <= rows; row++)
                {
                    float z = row * stepZ;
                    for (int column = -columns; column <= columns; column++)
                    {
                        float x = (column + shift) * stepX;
                        float dx = x / radius.x;
                        float dz = z / radius.z;
                        if (dx * dx + dy * dy + dz * dz > 1f)
                        {
                            continue;
                        }

                        if (count < limit && slots.IsCreated)
                        {
                            slots[count] = new float3(x, y, z);
                        }

                        count++;
                    }
                }
            }

            return math.min(count, limit > 0 ? limit : count);
        }
    }
}
