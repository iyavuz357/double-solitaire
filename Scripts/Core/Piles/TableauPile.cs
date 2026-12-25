using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Piles
{
    /// <summary>
    /// Masadaki 7 sütundan biri. Kartlar alttan üste dizilidir (Count-1 = en üstteki kart).
    /// Kural: boş sütuna sadece K girer; dolu sütunda üstteki karta renk farklı, rank bir eksik kart konur.
    /// </summary>
    public sealed class TableauPile
    {
        private readonly List<Card> _cards = new List<Card>();

        public bool IsEmpty => _cards.Count == 0;
        public int Count => _cards.Count;
        public Card TopCard => IsEmpty ? null : _cards[_cards.Count - 1];
        public IReadOnlyList<Card> Cards => _cards;

        public void SetInitialCards(IReadOnlyList<Card> cardsBottomToTop)
        {
            _cards.Clear();
            _cards.AddRange(cardsBottomToTop);
            for (int i = 0; i < _cards.Count; i++)
                _cards[i].IsFaceUp = i == _cards.Count - 1;
        }

        /// <summary>Bu kart (ve üzerine onunla kurallı inen sırayla devam eden kartlar) buraya başlanabilir mi?</summary>
        public bool CanAccept(Card card)
        {
            if (IsEmpty)
                return card.Rank == Rank.King;

            Card top = TopCard;
            return top.IsFaceUp
                && card.Color != top.Color
                && (int)card.Rank == (int)top.Rank - 1;
        }

        public void AddSequence(IReadOnlyList<Card> sequenceBottomToTop)
        {
            foreach (var card in sequenceBottomToTop)
            {
                card.IsFaceUp = true;
                _cards.Add(card);
            }
        }

        /// <summary>
        /// Açık, kurallı (renk değişimli azalan) bir alt-dizi midir? Taşıma öncesi doğrulama için.
        /// </summary>
        public bool IsMovableSequenceStartingAt(int index)
        {
            if (index < 0 || index >= _cards.Count || !_cards[index].IsFaceUp)
                return false;

            for (int i = index; i < _cards.Count - 1; i++)
            {
                Card lower = _cards[i];
                Card upper = _cards[i + 1];
                if (!upper.IsFaceUp || upper.Color == lower.Color || (int)upper.Rank != (int)lower.Rank - 1)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Index'ten (dahil) itibaren üstteki tüm kartları söker; sütunda yeni üst kart varsa açar.
        /// <paramref name="revealedHiddenCard"/>, yeni üst kart daha önce kapalıysa true olur (puan için).
        /// </summary>
        public List<Card> RemoveSequenceFrom(int index, out bool revealedHiddenCard)
        {
            if (index < 0 || index >= _cards.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            var removed = _cards.GetRange(index, _cards.Count - index);
            _cards.RemoveRange(index, _cards.Count - index);

            revealedHiddenCard = false;
            if (!IsEmpty)
            {
                revealedHiddenCard = !TopCard.IsFaceUp;
                TopCard.IsFaceUp = true;
            }

            return removed;
        }

        public int IndexOf(Card card) => _cards.IndexOf(card);
    }
}
