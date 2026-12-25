using DoubleSolitaire.Core.Board;

namespace DoubleSolitaire.Core.Events
{
    /// <summary>
    /// Görsel katmanın dinleyeceği olaylar için ortak arayüz. Görsel katman durumu asla doğrudan
    /// değiştirmez; sadece bu olayları dinler ve çizer (bkz. README, "Architecture").
    /// </summary>
    public interface IGameEvent
    {
        /// <summary>Bu olayın ait olduğu board (çoğu olayda tek taraf; saldırıda her iki tarafa da yayınlanır).</summary>
        PlayerBoard Owner { get; }
    }
}
