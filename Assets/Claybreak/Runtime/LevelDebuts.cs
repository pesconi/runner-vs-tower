using System.Collections.Generic;

namespace Claybreak
{
    /// <summary>
    /// D41.5c (user decision 2026-12-02, C): a level's twist, a short rule of its own that fills the levels that only mixed
    /// what came before. Level data (<see cref="ClaybreakLevel.Twist"/>); the generator writes what each one changes.
    /// </summary>
    public enum LevelTwist
    {
        None,
        /// <summary>Gold gates: no bad gate in the run, every "-" and "/" is a small "+" (written into the gate values).</summary>
        GoldGates,
        /// <summary>Turbo launch: the assault launches the army faster (<see cref="LevelDebuts.TurboFactor"/>); the run keeps its pace (the reaction times hold).</summary>
        Turbo,
        /// <summary>Mystery gates: every label shows "?" until the crowd is close (<see cref="LevelDebuts.RevealDistance"/>); the colors still say good or bad.</summary>
        MysteryGates,
        /// <summary>Wind: gusts push the crowd sideways, turning every few seconds (<see cref="LevelDebuts.WindSpeed"/>).</summary>
        Wind,
    }

    /// <summary>
    /// D41.5c: what a level brings for the first time in the game (worlds in order, levels in order): a run obstacle kind,
    /// a defense, a tower or a twist. The flow shows it in a "NEW: …" banner (the run's at the start, the assault's at the
    /// firing line) and <see cref="NextNovelty"/> announces the next one. On a replay loop nothing is new. Pure; the first
    /// level of the game shows none (everything is new there and the hints teach it).
    /// </summary>
    public static class LevelDebuts
    {
        /// <summary>D41.5c2: how much faster a turbo level launches its army.</summary>
        public const float TurboFactor = 1.5f;

        /// <summary>D41.5c2: how close (meters) the crowd gets before a mystery gate shows its number.</summary>
        public const float RevealDistance = 14f;

        /// <summary>D41.5c2: the wind's strongest sideways push (meters per second).</summary>
        public const float WindSpeed = 1.6f;

        /// <summary>D41.5c2: how fast the wind turns (radians per second: a full left-right cycle in about 7 s).</summary>
        public const float WindTurn = 0.9f;

        /// <summary>D41.5c2: the wind's push at <paramref name="seconds"/> into the run (left negative, right positive).</summary>
        public static float WindAt(float seconds) => WindSpeed * System.MathF.Sin(seconds * WindTurn);

        /// <summary>The banner of a twist (with "NEW: " the first time).</summary>
        public static string TwistBanner(LevelTwist twist, bool debut)
        {
            string text;
            switch (twist)
            {
                case LevelTwist.GoldGates: text = "GOLD GATES! NO BAD GATES THIS RUN"; break;
                case LevelTwist.Turbo: text = "TURBO LAUNCH! THE ARMY FLIES FASTER"; break;
                case LevelTwist.MysteryGates: text = "MYSTERY GATES! NUMBERS SHOW UP CLOSE"; break;
                case LevelTwist.Wind: text = "WINDY! THE CROWD DRIFTS SIDEWAYS"; break;
                default: return null;
            }

            return debut ? "NEW: " + text : text;
        }

        /// <summary>Short name of a twist for "o que vem aí".</summary>
        public static string TwistName(LevelTwist twist)
        {
            switch (twist)
            {
                case LevelTwist.GoldGates: return "GOLD GATES";
                case LevelTwist.Turbo: return "TURBO LAUNCH";
                case LevelTwist.MysteryGates: return "MYSTERY GATES";
                case LevelTwist.Wind: return "THE WIND";
                default: return null;
            }
        }

        public static string ObstacleName(ObstacleKind kind)
        {
            switch (kind)
            {
                case ObstacleKind.SwingingLog: return "THE SWINGING LOG";
                case ObstacleKind.Saw: return "THE SAW";
                case ObstacleKind.Hammer: return "THE HAMMER";
                case ObstacleKind.Hole: return "THE PIT";
                case ObstacleKind.Roller: return "THE ROLLER";
                default: return "A NEW TRAP";
            }
        }

        /// <summary>
        /// The run's debut of world <paramref name="world"/>, level <paramref name="level"/>: its twist if new, else its first
        /// obstacle kind never seen before; null when nothing is new.
        /// </summary>
        public static string RunDebut(IReadOnlyList<WorldEntry> worlds, int world, int level)
        {
            ClaybreakLevel at = LevelAt(worlds, world, level);
            if (at == null || (world == 0 && level == 0))
            {
                return null;
            }

            if (at.Twist != LevelTwist.None && !SeenBefore(worlds, world, level, l => l.Twist == at.Twist))
            {
                return TwistName(at.Twist);
            }

            IReadOnlyList<ObstaclePlacement> obstacles = at.Obstacles;
            for (int i = 0; i < obstacles.Count; i++)
            {
                ObstacleKind kind = obstacles[i].kind;
                if (!SeenBefore(worlds, world, level, l => HasObstacle(l, kind)))
                {
                    return ObstacleName(kind);
                }
            }

            return null;
        }

        /// <summary>The assault's debut: a defense or a tower never seen before; null when nothing is new.</summary>
        public static string AssaultDebut(IReadOnlyList<WorldEntry> worlds, int world, int level)
        {
            ClaybreakLevel at = LevelAt(worlds, world, level);
            if (at == null || (world == 0 && level == 0))
            {
                return null;
            }

            if (at.CannonEnabled && !SeenBefore(worlds, world, level, l => l.CannonEnabled))
            {
                return "THE CANNON";
            }

            if (at.WallEnabled && !SeenBefore(worlds, world, level, l => l.WallEnabled))
            {
                return "A WALL";
            }

            if (at.SweeperEnabled && !SeenBefore(worlds, world, level, l => l.SweeperEnabled))
            {
                return "THE SWEEPER";
            }

            if (at.ShieldEnabled && !SeenBefore(worlds, world, level, l => l.ShieldEnabled))
            {
                return "THE SHIELD";
            }

            return !at.IsBoss && !SeenBefore(worlds, world, level, l => l.Tower == at.Tower) ? "A NEW TOWER" : null;
        }

        private static bool HasObstacle(ClaybreakLevel level, ObstacleKind kind)
        {
            IReadOnlyList<ObstaclePlacement> obstacles = level.Obstacles;
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (obstacles[i].kind == kind)
                {
                    return true;
                }
            }

            return false;
        }

        // True when any level before (world, level) in play order matches.
        private static bool SeenBefore(IReadOnlyList<WorldEntry> worlds, int world, int level, System.Func<ClaybreakLevel, bool> match)
        {
            for (int w = 0; w <= world && w < worlds.Count; w++)
            {
                ClaybreakWorld each = worlds[w]?.world;
                if (each == null)
                {
                    continue;
                }

                int end = w == world ? level : each.LevelCount;
                for (int i = 0; i < end; i++)
                {
                    ClaybreakLevel before = each.Levels[i];
                    if (before != null && match(before))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static ClaybreakLevel LevelAt(IReadOnlyList<WorldEntry> worlds, int world, int level)
        {
            if (worlds == null || world < 0 || world >= worlds.Count || worlds[world]?.world == null)
            {
                return null;
            }

            ClaybreakWorld each = worlds[world].world;
            return level >= 0 && level < each.LevelCount ? each.Levels[level] : null;
        }
    }
}
