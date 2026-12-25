using DoubleSolitaire.Core.Randomness;

namespace DoubleSolitaire.Core.Tests.EditMode.TestSupport
{
    /// <summary>Fisher-Yates'i her adımda no-op yapar (her zaman en büyük indexi döner); sıra testlerde öngörülebilir kalır.</summary>
    internal sealed class NoShuffleRandom : IRandom
    {
        public int Next(int maxExclusive) => maxExclusive - 1;
    }
}
