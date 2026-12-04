using JungleDegree.StudioKit.UI;

namespace Claybreak
{
    /// <summary>
    /// Cached decimal strings for the counters the HUD and world labels show many times per second
    /// (army and wall health), so a counter change never allocates. Filled once, on first use (the kit's <see cref="NumberCache"/>, K.v4d).
    /// </summary>
    public static class NumberLabels
    {
        public const int CachedMaximum = 4096;

        private static readonly NumberCache PlainCache = new NumberCache(string.Empty, CachedMaximum);
        private static readonly NumberCache ArmyCache = new NumberCache("ARMY ", CachedMaximum);
        private static readonly NumberCache SpecialsCache = new NumberCache("ELITES ", CachedMaximum);

        public static string Plain(int value) => PlainCache.Get(value);

        public static string Army(int value) => ArmyCache.Get(value);

        public static string Specials(int value) => SpecialsCache.Get(value);
    }
}
