using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Piles
{
    /// <summary>Stock'tan çekilip açılan kartların üst üste bindiği yığın.</summary>
    public sealed class Waste
    {
        private readonly List<Card> _cards = new List<Card>();

        public bool IsEmpty => _cards.Count == 0;
        public int Count => _cards.Count;
        public Card TopCard => IsEmpty ? null : _cards[_cards.Count - 1];

        public void Push(Card card)
        {
            card.IsFaceUp = true;
            _cards.Add(card);
        }

        public Card RemoveTop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Açık kart yığını boş.");

            int topIndex = _cards.Count - 1;
            Card card = _cards[topIndex];
            _cards.RemoveAt(topIndex);
            return card;
        }

        /// <summary>Stock boşalınca geri doldurmak için tüm kartları sırayı koruyarak alır ve yığını boşaltır.</summary>
        public List<Card> TakeAll()
        {
            var taken = new List<Card>(_cards);
            _cards.Clear();
            return taken;
        }
    }
}
