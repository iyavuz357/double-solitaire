using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Events
{
    /// <summary>
    /// Bir saldırının sonucu. Hem saldıranın hem savunanın EventBus'ına aynı nesne yayınlanır
    /// (her taraf zaten sadece kendi bus'ını dinler). <see cref="Owner"/> savunanı gösterir
    /// (saldırının "konusu" olan yığının sahibi).
    /// </summary>
    public sealed class AttackResolvedEvent : IGameEvent
    {
        public PlayerBoard Attacker { get; }
        public PlayerBoard Defender { get; }
        public Suit Suit { get; }
        public AttackOutcomeKind Outcome { get; }
        public int CardsTransferred { get; }

        public PlayerBoard Owner => Defender;

        public AttackResolvedEvent(PlayerBoard attacker, PlayerBoard defender, Suit suit, AttackOutcomeKind outcome, int cardsTransferred)
        {
            Attacker = attacker;
            Defender = defender;
            Suit = suit;
            Outcome = outcome;
            CardsTransferred = cardsTransferred;
        }
    }

    /// <summary>Bir foundation'daki bomba, kendisine saldırıldığında patladı ve tükendi.</summary>
    public sealed class BombDetonatedEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Suit Suit { get; }

        public BombDetonatedEvent(PlayerBoard owner, Suit suit)
        {
            Owner = owner;
            Suit = suit;
        }
    }

    /// <summary>Bir foundation'daki kalkan, bir saldırıyı engelleyip kırıldı.</summary>
    public sealed class ShieldBrokenEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Suit Suit { get; }

        public ShieldBrokenEvent(PlayerBoard owner, Suit suit)
        {
            Owner = owner;
            Suit = suit;
        }
    }
}
