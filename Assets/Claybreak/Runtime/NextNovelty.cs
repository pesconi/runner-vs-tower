using System.Collections.Generic;

namespace Claybreak
{
    /// <summary>
    /// D41.5a "o que vem aí": after a win, the next REAL novelty of the world (never a promise the levels do not keep): the
    /// first level from the next one on that brings something never seen before in the game (<see cref="LevelDebuts"/>: a
    /// twist, a trap, a defense, a tower) or the boss. On a replay loop everything was seen, so only the boss is announced.
    /// Null when nothing is ahead (the world was cleared: the result says so).
    /// </summary>
    public static class NextNovelty
    {
        public static string Describe(IReadOnlyList<WorldEntry> worlds, int world, int next, int loop)
        {
            if (worlds == null || world < 0 || world >= worlds.Count || worlds[world]?.world == null)
            {
                return null;
            }

            ClaybreakWorld each = worlds[world].world;
            if (next <= 0 || next >= each.LevelCount)
            {
                return null;
            }

            for (int j = next; j < each.LevelCount; j++)
            {
                string what = each.Levels[j] != null && each.Levels[j].IsBoss ? "THE BOSS"
                    : loop > 0 ? null
                    : LevelDebuts.RunDebut(worlds, world, j) ?? LevelDebuts.AssaultDebut(worlds, world, j);
                if (what == null)
                {
                    continue;
                }

                int ahead = j - next;
                return ahead == 0 ? $"NEXT: {what}!" : $"IN {ahead + 1} LEVELS: {what}!";
            }

            return null;
        }
    }
}
