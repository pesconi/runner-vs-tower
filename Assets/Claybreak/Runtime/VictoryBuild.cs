using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D40 (user decision 2026-11-29): at a victory the survivors build a giant Bibopzi; then a flash turns it into the smooth
    /// giant leader wearing the skin. D49 = A (user, 2026-12-02, "o se unir para construir o Gigabolt ainda ta bem simples e
    /// ruim"): the build is a choreography in stages. The crowd runs to six muster points and locks shoulder to shoulder into
    /// six solid parts (two legs, the torso, two arms, the head, in the giant's own proportions); the parts dock one after
    /// the other - legs, torso, arms, head - each with its clunk; the joints flash and the smooth giant strikes its pose.
    /// Pure: the giant's size, the parts, where each piece stands in its part, where each part is at a moment and the two
    /// timelines (the full show, and the same choreography in three beats for the victories after the first).
    /// </summary>
    public static class VictoryBuild
    {
        /// <summary>Pieces per giant volume at piece size 1 (the giant's size grows with the cube root of the survivors).</summary>
        public const float Density = math.PI / 6f / 0.8f;

        /// <summary>The smallest giant (against a crowd unit): bigger than the largest run leader.</summary>
        public const float MinimumGiant = 3f;

        /// <summary>The largest giant: it must fit the result screen above the card.</summary>
        public const float MaximumGiant = 6f;

        /// <summary>The smooth giant fades from white to its skin over this long (s).</summary>
        public const float GiantFade = 0.3f;

        /// <summary>The parts of the giant, in the order they dock.</summary>
        public const int LeftLeg = 0, RightLeg = 1, Torso = 2, LeftArm = 3, RightArm = 4, Head = 5, Parts = 6;

        /// <summary>Share of the unit's quad the drawn figure fills (height): a part is measured on the figure, not on the quad.</summary>
        public const float FigureInCell = 0.82f;

        /// <summary>Columns of pieces a figure's height apart, and rows: the pieces overlap as a wall of robots, shoulder to shoulder.</summary>
        public const float ColumnStep = 0.36f, RowStep = 0.6f;

        /// <summary>A part is two pieces deep: the back layer fills the gaps of the front one (meters between them, and a row's step forward).</summary>
        public const float LayerDepth = 0.3f, RowDepth = 0.03f;

        /// <summary>How high above its place the head waits before it comes down (giant figures).</summary>
        public const float HeadDrop = 0.5f;

        /// <summary>How high a part arcs on its way home (giant figures).</summary>
        public const float DockArc = 0.18f;

        /// <summary>How far out an arm rises beside the torso before it slides in (giant figures).</summary>
        public const float ArmBeside = 0.28f;

        // The parts in the giant's own proportions (shares of the figure's height): center x, bottom, top, width.
        private static readonly float4[] Boxes =
        {
            new float4(-0.075f, 0f, 0.33f, 0.115f),
            new float4(0.075f, 0f, 0.33f, 0.115f),
            new float4(0f, 0.33f, 0.61f, 0.27f),
            new float4(-0.215f, 0.3f, 0.62f, 0.115f),
            new float4(0.215f, 0.3f, 0.62f, 0.115f),
            new float4(0f, 0.62f, 0.92f, 0.42f),
        };

        // Where each part is put together on the ground before it docks (giant figures from its docked place: x, z),
        // clear of the others and of the view of the giant's place.
        private static readonly float2[] Muster =
        {
            new float2(-0.18f, -0.41f), new float2(0.18f, -0.41f), new float2(-0.59f, -0.65f),
            new float2(-0.71f, -0.16f), new float2(0.71f, -0.16f), new float2(0.59f, -0.65f),
        };

        // When each part leaves its muster point and when it docks (s): the full show, then its three beats.
        private static readonly float2[] FullDocks =
        {
            new float2(0.9f, 1.4f), new float2(1f, 1.5f), new float2(1.5f, 2f),
            new float2(2f, 2.45f), new float2(2.15f, 2.6f), new float2(2.6f, 3.3f),
        };

        private static readonly float2[] BriefDocks =
        {
            new float2(0.3f, 0.6f), new float2(0.3f, 0.6f), new float2(0.4f, 0.7f),
            new float2(0.7f, 1f), new float2(0.7f, 1f), new float2(1f, 1.3f),
        };

        /// <summary>The call ends here: every piece reached its muster point (s).</summary>
        public static float GatherEnd(bool brief) => brief ? 0.2f : 0.4f;

        /// <summary>The parts are locked (their plates are whole) here (s).</summary>
        public static float LockEnd(bool brief) => brief ? 0.3f : 0.9f;

        /// <summary>When <paramref name="part"/> leaves its muster point (s).</summary>
        public static float DockStart(int part, bool brief) => (brief ? BriefDocks : FullDocks)[part].x;

        /// <summary>When <paramref name="part"/> docks, with its clunk (s).</summary>
        public static float DockEnd(int part, bool brief) => (brief ? BriefDocks : FullDocks)[part].y;

        /// <summary>The built giant shows its parts until this moment, then its joints flash (s).</summary>
        public static float FlashStart(bool brief) => DockEnd(Head, brief);

        /// <summary>The smooth giant replaces the parts here (s).</summary>
        public static float GiantAppears(bool brief) => FlashStart(brief) + (brief ? 0.12f : 0.15f);

        /// <summary>The giant strikes its pose here: the stomp, the title (s).</summary>
        public static float PoseStart(bool brief) => brief ? 1.5f : 3.6f;

        /// <summary>When the result card shows (s): 4.4 s for the full show, 1.8 s for its three beats.</summary>
        public static float ResultDelay(bool brief) => brief ? 1.8f : 4.4f;

        /// <summary>The giant's size against a crowd unit for <paramref name="pieces"/> survivors.</summary>
        public static float GiantScale(int pieces)
        {
            return math.clamp(math.pow(math.max(pieces, 1) / Density, 1f / 3f), MinimumGiant, MaximumGiant);
        }

        /// <summary>The giant's ground-to-top height for <paramref name="pieces"/> survivors and a unit <paramref name="unitHeight"/> tall.</summary>
        public static float GiantHeight(int pieces, float unitHeight)
        {
            return GiantScale(pieces) * unitHeight;
        }

        /// <summary>A part's box for a giant whose figure is <paramref name="figure"/> meters tall: center x, bottom, top, width.</summary>
        public static float4 Box(int part, float figure) => Boxes[part] * figure;

        /// <summary>Where <paramref name="part"/> musters on the ground (meters from its docked place: x, z).</summary>
        public static float2 MusterPoint(int part, float figure) => Muster[part] * figure;

        /// <summary>How far <paramref name="part"/> is on its way home at <paramref name="time"/> (0 at its muster point, 1 docked).</summary>
        public static float DockProgress(int part, float time, bool brief)
        {
            float start = DockStart(part, brief);
            return math.saturate((time - start) / (DockEnd(part, brief) - start));
        }

        /// <summary>
        /// Where <paramref name="part"/> is, from its docked place, <paramref name="progress"/> of the way home: on the ground
        /// at its muster point, then an arc home; an arm rises beside the torso and slides in; the head comes down from above.
        /// </summary>
        public static float3 PartOffset(int part, float progress, float figure)
        {
            float t = math.smoothstep(0f, 1f, progress);
            var start = new float3(Muster[part].x, -Boxes[part].y, Muster[part].y) * figure;
            if (part == LeftArm || part == RightArm)
            {
                var beside = new float3((part == LeftArm ? -ArmBeside : ArmBeside) * figure, 0f, 0f);
                return t < 0.5f ? math.lerp(start, beside, t * 2f) : math.lerp(beside, float3.zero, t * 2f - 1f);
            }

            float3 offset = math.lerp(start, float3.zero, t);
            offset.y += math.sin(math.PI * t) * DockArc * figure;
            if (part == Head && t > 0f)
            {
                offset.y += (1f - t) * HeadDrop * figure;
            }

            return offset;
        }

        /// <summary>
        /// Writes the place of each of <paramref name="pieces"/> pieces (clamped to the array) into <paramref name="slots"/>
        /// (its feet, from the giant's ground point, docked) and its part into <paramref name="parts"/>: rows from the
        /// bottom of each part up, two layers deep, spread evenly over the six parts. <paramref name="figure"/> is the
        /// giant's drawn height and <paramref name="unitFigure"/> a unit's (meters). Returns how many were written;
        /// <paramref name="pieceScale"/> is the size of each piece (they grow when few survivors fill the parts).
        /// </summary>
        public static int Fill(int pieces, float figure, float unitFigure, NativeArray<float3> slots, NativeArray<byte> parts,
            out float pieceScale)
        {
            int wanted = math.clamp(pieces, 0, slots.Length);
            pieceScale = 1f;
            if (wanted == 0)
            {
                return 0;
            }

            // The largest piece that still leaves a place for every survivor (the places shrink in number as it grows).
            float low = 0.05f, high = figure / unitFigure;
            for (int step = 0; step < 24; step++)
            {
                float mid = (low + high) * 0.5f;
                if (Places(mid * unitFigure, figure, default, default, 0) >= wanted)
                {
                    low = mid;
                }
                else
                {
                    high = mid;
                }
            }

            pieceScale = low;
            return Places(low * unitFigure, figure, slots, parts, wanted);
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

        // Counts the places for pieces whose figure is `pieceFigure` tall in the six parts; with `wanted` > 0 writes that
        // many, skipping places evenly (no part is left with a hole while another is full).
        private static int Places(float pieceFigure, float figure, NativeArray<float3> slots, NativeArray<byte> parts, int wanted)
        {
            float stepX = pieceFigure * ColumnStep;
            float stepY = pieceFigure * RowStep;
            int total = 0;
            for (int part = 0; part < Parts; part++)
            {
                Grid(Boxes[part] * figure, stepX, stepY, out int columns, out int rows);
                total += rows * (columns + math.max(columns - 1, 0));
            }

            if (wanted <= 0)
            {
                return total;
            }

            int place = 0, written = 0;
            for (int part = 0; part < Parts; part++)
            {
                float4 box = Boxes[part] * figure;
                Grid(box, stepX, stepY, out int columns, out int rows);
                for (int layer = 0; layer < 2; layer++)
                {
                    for (int row = 0; row < rows; row++)
                    {
                        for (int column = 0; column < columns - layer; column++, place++)
                        {
                            // Place k is taken when the running share of survivors crosses a whole number.
                            if ((long)(place + 1) * wanted / total == (long)place * wanted / total)
                            {
                                continue;
                            }

                            float x = box.x + (column - (columns - 1 - layer) * 0.5f) * (box.w / columns);
                            float y = box.y + row * ((box.z - box.y) / rows);
                            // The lower rows a little nearer the camera: each row overlaps the feet of the one above.
                            slots[written] = new float3(x, y, row * RowDepth + layer * LayerDepth);
                            parts[written] = (byte)part;
                            written++;
                        }
                    }
                }
            }

            return written;
        }

        private static void Grid(float4 box, float stepX, float stepY, out int columns, out int rows)
        {
            columns = math.max(1, (int)math.round(box.w / stepX));
            rows = math.max(1, (int)math.round((box.z - box.y) / stepY));
        }
    }
}
