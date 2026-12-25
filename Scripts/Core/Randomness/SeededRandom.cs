using System;

namespace DoubleSolitaire.Core.Randomness
{
    public sealed class SeededRandom : IRandom
    {
        private readonly System.Random _random;

        public SeededRandom(int seed) => _random = new System.Random(seed);

        /// <summary>
        /// Testler dışında, deterministik olmayan gerçek bir maç için: sadece sistem saatine
        /// (Environment.TickCount) güvenmek yerine ek bir entropi kaynağıyla (Guid) karıştırır —
        /// art arda hızlı başlatmalarda TickCount'un birbirine çok yakın çıkıp benzer dağılımlar
        /// üretmesini önler.
        /// </summary>
        public SeededRandom() : this(GenerateEntropySeed())
        {
        }

        public int Next(int maxExclusive) => _random.Next(maxExclusive);

        private static int GenerateEntropySeed()
        {
            unchecked
            {
                return Environment.TickCount * 397 ^ Guid.NewGuid().GetHashCode();
            }
        }
    }
}
