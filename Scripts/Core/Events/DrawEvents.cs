using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Events
{
    /// <summary>Stock'tan normal bir kart çekilip waste'e açıldı.</summary>
    public sealed class CardDrawnToWasteEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Card Card { get; }

        public CardDrawnToWasteEvent(PlayerBoard owner, Card card)
        {
            Owner = owner;
            Card = card;
        }
    }

    /// <summary>Stock'tan çekilen yetenek kartı yetenek eline gitti.</summary>
    public sealed class AbilityCardDrawnEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Card Card { get; }

        public AbilityCardDrawnEvent(PlayerBoard owner, Card card)
        {
            Owner = owner;
            Card = card;
        }
    }

    /// <summary>Yetenek eli doluydu, çekilen yetenek kartı yeniden karışıp desteye döndü.</summary>
    public sealed class AbilityCardReshuffledEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Card Card { get; }

        public AbilityCardReshuffledEvent(PlayerBoard owner, Card card)
        {
            Owner = owner;
            Card = card;
        }
    }

    /// <summary>Stock boşaldı, waste tersine çevrilip yeni stock oldu.</summary>
    public sealed class StockRecycledEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }

        public StockRecycledEvent(PlayerBoard owner)
        {
            Owner = owner;
        }
    }
}
