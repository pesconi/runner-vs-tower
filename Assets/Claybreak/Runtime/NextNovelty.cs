using System.Collections.Generic;

namespace Claybreak
{
    /// <summary>
    /// D41.5a "o que vem aí": after a win, the next REAL novelty of the world, read from its levels (never a promise the levels
    /// do not keep): the first level from the next one on that brings something no earlier level of the world had (traps,
    /// a wall, a cannon, a new tower) or the boss. On a replay loop everything was seen, so only the boss is announced.
    /// Null when nothing is ahead (the world was cleared: the result says so).
    /// </summary>
    public static class NextNovelty
    {
        public static string Describe(IReadOnlyList<ClaybreakLevel> levels, int next, int loop)
        {
            if (levels == null || next <= 0 || next >= levels.Count)
            {
                return null;
            }

            for (int j = next; j < levels.Count; j++)
            {
                string what = NewAt(levels, j, loop);
                if (what == null)
                {
                    continue;
                }

                int ahead = j - next;
                return ahead == 0 ? $"NEXT: {what}!" : $"IN {ahead + 1} LEVELS: {what}!";
            }

            return null;
        }

        // What level j brings that no level before it in the world had (the boss always counts).
        private static string NewAt(IReadOnlyList<ClaybreakLevel> levels, int j, int loop)
        {
            ClaybreakLevel level = levels[j];
            if (level == null)
            {
                return null;
            }

            if (level.IsBoss)
            {
                return "THE BOSS";
            }

            if (loop > 0)
            {
                return null;
            }

            bool traps = false, wall = false, cannon = false, tower = false;
            for (int i = 0; i < j; i++)
            {
                ClaybreakLevel before = levels[i];
                if (before == null)
                {
                    continue;
                }

                traps |= before.Obstacles.Count > 0;
                wall |= before.WallEnabled;
                cannon |= before.CannonEnabled;
                tower |= before.Tower == level.Tower;
            }

            if (level.CannonEnabled && !cannon)
            {
                return "A CANNON THAT SHOOTS BACK";
            }

            if (level.WallEnabled && !wall)
            {
                return "A WALL TO BREAK";
            }

            if (level.Obstacles.Count > 0 && !traps)
            {
                return "THE FIRST TRAPS";
            }

            return !tower ? "A NEW TOWER" : null;
        }
    }
}
