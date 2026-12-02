namespace Claybreak
{
    /// <summary>
    /// D42.4: every text of the rescue story (D44 = A) that reaches the screen, in one place. All of them are
    /// approved by the user (2026-12-02, docs/decisoes.md). To change one: here, rebuild the scene, nothing else.
    /// </summary>
    public static class StoryTexts
    {
        /// <summary>Under the game's name on the home screen.</summary>
        public const string Tagline = "RESCUE THE CREW!";

        /// <summary>The captions of the opening's panels, in order (null = a panel without words).</summary>
        public static readonly string[] OpeningCaptions = { null, "SCRAP KING!", "GET THEM BACK!" };

        /// <summary>D49 (user, 2026-12-02): the title as the giant strikes its pose.</summary>
        public const string GiantPose = "GIGA!";

        /// <summary>Result card, the title of a victory over a machine, and over the Scrap King (a world's boss).</summary>
        public const string MachineDown = "MACHINE DOWN!", KingDown = "KING DOWN!";

        /// <summary>Result card, a victory: the crew set free in this level ({0} = how many).</summary>
        public const string RescuedNow = "+{0} RESCUED";

        /// <summary>Home screen: the crew set free so far ({0} = how many).</summary>
        public const string RescuedTotal = "RESCUED {0}";
    }
}
