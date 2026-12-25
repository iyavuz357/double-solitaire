using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Piles
{
    /// <summary>Sabit takım yuvası. A'dan K'ye, sadece kendi takımından kartlar artan sırayla girer.</summary>
    public sealed class FoundationPile
    {
        private readonly List<Card> _cards = new List<Card>();

        public Suit Suit { get; }

        public FoundationPile(Suit suit)
        {
            Suit = suit;
        }

        public bool IsEmpty => _cards.Count == 0;
        public int Count => _cards.Count;
        public Card TopCard => IsEmpty ? null : _cards[_cards.Count - 1];

        /// <summary>Bu yığının en son saldırı zamanı. Henüz saldırmadıysa -sonsuz (hep cooldown dışı).</summary>
        public double LastAttackTime { get; internal set; } = double.NegativeInfinity;

        public bool IsOnCooldown(double now, double cooldownSeconds) => now - LastAttackTime < cooldownSeconds;

        /// <summary>Bu yığına takılı yetenek (bomba/kalkan). Bir yığında aynı anda en fazla bir tane olabilir.</summary>
        public AbilityType AttachedAbility { get; internal set; } = AbilityType.None;

        public bool HasAbility => AttachedAbility != AbilityType.None;

        public bool CanAccept(Card card)
        {
            if (card.IsAbility || card.Suit != Suit)
                return false;

            return IsEmpty
                ? card.Rank == Rank.Ace
                : (int)card.Rank == (int)TopCard.Rank + 1;
        }

        public void AddCard(Card card)
        {
            if (!CanAccept(card))
                throw new InvalidOperationException($"{card} bu toplama alanına ({Suit}) konamaz.");

            card.IsFaceUp = true;
            _cards.Add(card);
        }

        /// <summary>Üstten en fazla <paramref name="count"/> kadar kartı söker; pilede daha azı varsa olanı söker.</summary>
        public List<Card> RemoveTopCards(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            int actualCount = Math.Min(count, _cards.Count);
            int startIndex = _cards.Count - actualCount;
            var removed = _cards.GetRange(startIndex, actualCount);
            _cards.RemoveRange(startIndex, actualCount);
            return removed;
        }
    }
}
