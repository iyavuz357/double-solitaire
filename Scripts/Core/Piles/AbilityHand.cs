using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Piles
{
    /// <summary>
    /// Çekilen yetenek kartının bir foundation'a takılana kadar beklediği, 1-2 yuvalık alan.
    /// Yuva doluyken çekilen yetenek kartı desteye geri karışır (bkz. Stock.InsertAndShuffle).
    /// </summary>
    public sealed class AbilityHand
    {
        private readonly List<Card> _cards = new List<Card>();

        public int Capacity { get; }

        public AbilityHand(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            Capacity = capacity;
        }

        public IReadOnlyList<Card> Cards => _cards;
        public bool IsFull => _cards.Count >= Capacity;

        /// <summary>Yuva doluysa false döner, kart eklenmez.</summary>
        public bool TryAdd(Card card)
        {
            if (!card.IsAbility)
                throw new ArgumentException("Yetenek eline sadece yetenek kartı girebilir.", nameof(card));

            if (IsFull)
                return false;

            card.IsFaceUp = true;
            _cards.Add(card);
            return true;
        }

        public void Remove(Card card)
        {
            if (!_cards.Remove(card))
                throw new InvalidOperationException("Bu kart yetenek elinde değil.");
        }
    }
}
