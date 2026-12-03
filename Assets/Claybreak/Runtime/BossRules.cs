namespace Claybreak
{
    /// <summary>What the player is told about each boss rule (GDD 4.4): when the boss appears and when a stage of its health gives way.</summary>
    public static class BossRules
    {
        public const string Title = "THE BOSS";

        /// <summary>
        /// A stage of the machine's health gave way and a piece fell off (2026-12-03, user: "FLOOR DOWN" was a leftover of
        /// the towers and means nothing on a robot).
        /// </summary>
        public const string Cracked = "CRACKED!";

        /// <summary>The boss's rule, the small line of its notice at the firing line.</summary>
        public static string Rule(BossRule rule)
        {
            switch (rule)
            {
                case BossRule.ShiftGates: return "EACH CRACK SHIFTS THE GATES";
                case BossRule.ShieldReturns: return "EACH CRACK RAISES THE SHIELD";
                case BossRule.Overheat: return "EACH CRACK HEATS THE GUNS";
                case BossRule.TurnGate: return "EACH CRACK TURNS A GATE";
                default: return string.Empty;
            }
        }

        public static string FloorBanner(BossRule rule)
        {
            switch (rule)
            {
                case BossRule.ShiftGates: return "CRACKED! GATES SHIFTED";
                case BossRule.ShieldReturns: return "CRACKED! THE SHIELD IS BACK";
                case BossRule.Overheat: return "CRACKED! THE GUNS RUN HOT";
                case BossRule.TurnGate: return "CRACKED! A GATE TURNED";
                default: return Cracked;
            }
        }
    }
}
