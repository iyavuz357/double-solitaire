using System;
using System.Collections.Generic;

namespace DoubleSolitaire.Core.Cards
{
    public static class DeckFactory
    {
        public static List<Card> CreateStandardDeck(CardIdGenerator ids)
        {
            var deck = new List<Card>(52);
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                for (int r = (int)Rank.Ace; r <= (int)Rank.King; r++)
                    deck.Add(Card.CreateStandard(ids.Next(), suit, (Rank)r));
            }
            return deck;
        }

        // Yetenek kartları ayrı üretilir: masaya dağıtımdan SONRA sadece çekme destesine karıştırılacaklar.
        public static List<Card> CreateAbilityCards(CardIdGenerator ids, int bombCount, int shieldCount)
        {
            if (bombCount < 0 || shieldCount < 0)
                throw new ArgumentOutOfRangeException(nameof(bombCount), "Yetenek sayısı negatif olamaz.");

            var cards = new List<Card>(bombCount + shieldCount);
            for (int i = 0; i < bombCount; i++) cards.Add(Card.CreateAbility(ids.Next(), AbilityType.Bomb));
            for (int i = 0; i < shieldCount; i++) cards.Add(Card.CreateAbility(ids.Next(), AbilityType.Shield));
            return cards;
        }
    }
}
