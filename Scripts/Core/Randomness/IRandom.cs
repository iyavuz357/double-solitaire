namespace DoubleSolitaire.Core.Randomness
{
    /// <summary>
    /// Oyun mantığı UnityEngine.Random'a bağlı olmasın diye. Testlerde sabit tohum,
    /// online'da sunucunun kendi üreteci verilecek.
    /// </summary>
    public interface IRandom
    {
        /// <returns>[0, maxExclusive) aralığında bir tam sayı.</returns>
        int Next(int maxExclusive);
    }
}
