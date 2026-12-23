using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // The one source of chance, so a playthrough can be repeated exactly by starting from the same seed.
    public static class GameRandom
    {
        public const int DefaultSeed = 1;
        private static System.Random random = new System.Random(DefaultSeed);

        public static void Seed(int seed) => random = new System.Random(seed);

        // A whole number from 0 up to, but not including, count.
        public static int Below(int count) => random.Next(count);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Seed(DefaultSeed);
    }
}
