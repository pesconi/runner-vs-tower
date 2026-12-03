using System.Collections.Generic;

namespace Claybreak
{
    /// <summary>
    /// What a level can bring that the player has to be told about once. The order is the bit each one takes in
    /// <see cref="SaveData.seenMechanics"/>: part of the save format, so new ones go at the end and none is ever moved.
    /// </summary>
    public enum Mechanic
    {
        Cannon,
        Wall,
        Sweeper,
        Shield,
        SwingingLog,
        Saw,
        Hammer,
        Hole,
        Roller,
        GoldGates,
        Turbo,
        MysteryGates,
        Wind,
    }

    /// <summary>
    /// 2026-12-03 (user: "novos desafios devem ser corretamente mostrados... eu nem sabia que tinha escudo os chefes"): which
    /// mechanics of a level the player has never been shown (by the save, not by the level order, so a player who already
    /// passed a level still meets each notice once) and what each notice says: a name and what to do, a few words each.
    /// Pure; <see cref="MechanicCallout"/> shows them.
    /// </summary>
    public static class MechanicNews
    {
        public const int Count = (int)Mechanic.Wind + 1;

        /// <summary>Every bit a save may hold.</summary>
        public const int All = (1 << Count) - 1;

        public static int Bit(Mechanic mechanic) => 1 << (int)mechanic;

        public static bool Seen(int seen, Mechanic mechanic) => (seen & Bit(mechanic)) != 0;

        public static Mechanic Of(ObstacleKind kind)
        {
            switch (kind)
            {
                case ObstacleKind.SwingingLog: return Mechanic.SwingingLog;
                case ObstacleKind.Saw: return Mechanic.Saw;
                case ObstacleKind.Hammer: return Mechanic.Hammer;
                case ObstacleKind.Hole: return Mechanic.Hole;
                default: return Mechanic.Roller;
            }
        }

        /// <summary>The level's twist as a mechanic; false when it has none.</summary>
        public static bool TryOf(LevelTwist twist, out Mechanic mechanic)
        {
            switch (twist)
            {
                case LevelTwist.GoldGates: mechanic = Mechanic.GoldGates; return true;
                case LevelTwist.Turbo: mechanic = Mechanic.Turbo; return true;
                case LevelTwist.MysteryGates: mechanic = Mechanic.MysteryGates; return true;
                case LevelTwist.Wind: mechanic = Mechanic.Wind; return true;
                default: mechanic = default; return false;
            }
        }

        /// <summary>
        /// Adds to <paramref name="into"/> the index of the first obstacle of each kind of <paramref name="level"/> the save
        /// has not seen, nearest first.
        /// </summary>
        public static void UnseenObstacles(ClaybreakLevel level, int seen, List<int> into)
        {
            into.Clear();
            IReadOnlyList<ObstaclePlacement> obstacles = level.Obstacles;
            int found = 0;
            for (int i = 0; i < obstacles.Count; i++)
            {
                int bit = Bit(Of(obstacles[i].kind));
                if ((seen & bit) != 0 || (found & bit) != 0)
                {
                    continue;
                }

                found |= bit;
                int at = into.Count;
                while (at > 0 && obstacles[into[at - 1]].z > obstacles[i].z)
                {
                    at--;
                }

                into.Insert(at, i);
            }
        }

        /// <summary>Adds to <paramref name="into"/> the defenses of <paramref name="level"/> the save has not seen.</summary>
        public static void UnseenDefenses(ClaybreakLevel level, int seen, List<Mechanic> into)
        {
            into.Clear();
            Add(level.CannonEnabled, Mechanic.Cannon, seen, into);
            Add(level.WallEnabled, Mechanic.Wall, seen, into);
            Add(level.SweeperEnabled, Mechanic.Sweeper, seen, into);
            Add(level.ShieldEnabled, Mechanic.Shield, seen, into);
        }

        /// <summary>The notice's big line: what it is.</summary>
        public static string Title(Mechanic mechanic)
        {
            switch (mechanic)
            {
                case Mechanic.Cannon: return "THE CANNON";
                case Mechanic.Wall: return "THE WALL";
                case Mechanic.Sweeper: return "THE SWEEPER";
                case Mechanic.Shield: return "THE SHIELD";
                case Mechanic.SwingingLog: return LevelDebuts.ObstacleName(ObstacleKind.SwingingLog);
                case Mechanic.Saw: return LevelDebuts.ObstacleName(ObstacleKind.Saw);
                case Mechanic.Hammer: return LevelDebuts.ObstacleName(ObstacleKind.Hammer);
                case Mechanic.Hole: return LevelDebuts.ObstacleName(ObstacleKind.Hole);
                case Mechanic.Roller: return LevelDebuts.ObstacleName(ObstacleKind.Roller);
                case Mechanic.GoldGates: return LevelDebuts.TwistName(LevelTwist.GoldGates);
                case Mechanic.Turbo: return LevelDebuts.TwistName(LevelTwist.Turbo);
                case Mechanic.MysteryGates: return LevelDebuts.TwistName(LevelTwist.MysteryGates);
                default: return LevelDebuts.TwistName(LevelTwist.Wind);
            }
        }

        /// <summary>The notice's small line: what to do about it (or what it does, for a twist).</summary>
        public static string Tip(Mechanic mechanic)
        {
            switch (mechanic)
            {
                case Mechanic.Cannon: return "SWITCH LANES TO DODGE";
                case Mechanic.Wall: return "BREAK IT OR GO AROUND";
                case Mechanic.Sweeper: return "LAUNCH AFTER IT PASSES";
                case Mechanic.Shield: return "BREAK THE GENERATOR FIRST";
                case Mechanic.SwingingLog: return "PASS WHEN IT SWINGS AWAY";
                case Mechanic.Saw: return "SLIP PAST BEHIND IT";
                case Mechanic.Hammer: return "TAKE THE OTHER SIDE";
                case Mechanic.Hole: return "STEER AROUND IT";
                case Mechanic.Roller: return "GET OUT OF ITS LANE";
                case Mechanic.GoldGates: return "NO BAD GATES THIS RUN";
                case Mechanic.Turbo: return "THE ARMY FLIES FASTER";
                case Mechanic.MysteryGates: return "NUMBERS SHOW UP CLOSE";
                default: return "THE CROWD DRIFTS SIDEWAYS";
            }
        }

        private static void Add(bool present, Mechanic mechanic, int seen, List<Mechanic> into)
        {
            if (present && !Seen(seen, mechanic))
            {
                into.Add(mechanic);
            }
        }
    }
}
