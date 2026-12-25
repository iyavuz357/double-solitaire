using System.Collections.Generic;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Events
{
    /// <summary>Bir kart (waste veya tableau'dan) kendi takımının toplama alanına kondu.</summary>
    public sealed class CardMovedToFoundationEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Card Card { get; }

        public CardMovedToFoundationEvent(PlayerBoard owner, Card card)
        {
            Owner = owner;
            Card = card;
        }
    }

    /// <summary>Bir kart ya da sıra (waste veya başka bir sütundan) bir masa sütununa taşındı.</summary>
    public sealed class CardMovedToTableauEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public IReadOnlyList<Card> Cards { get; }
        public int TargetColumn { get; }

        public CardMovedToTableauEvent(PlayerBoard owner, IReadOnlyList<Card> cards, int targetColumn)
        {
            Owner = owner;
            Cards = cards;
            TargetColumn = targetColumn;
        }
    }

    /// <summary>Bir sütunda kapalı bir kart, üzerindekiler kalkınca açıldı.</summary>
    public sealed class HiddenCardRevealedEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Card Card { get; }

        public HiddenCardRevealedEvent(PlayerBoard owner, Card card)
        {
            Owner = owner;
            Card = card;
        }
    }

    /// <summary>Yetenek elinden bir foundation'a bomba/kalkan takıldı.</summary>
    public sealed class AbilityAttachedEvent : IGameEvent
    {
        public PlayerBoard Owner { get; }
        public Suit TargetSuit { get; }
        public AbilityType Ability { get; }

        public AbilityAttachedEvent(PlayerBoard owner, Suit targetSuit, AbilityType ability)
        {
            Owner = owner;
            TargetSuit = targetSuit;
            Ability = ability;
        }
    }
}
