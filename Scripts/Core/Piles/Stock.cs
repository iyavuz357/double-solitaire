using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Randomness;

namespace DoubleSolitaire.Core.Piles
{
    /// <summary>Çekme destesi. Kartlar kapalıdır; tek tek üstten çekilir.</summary>
    public sealed class Stock
    {
        private readonly List<Card> _cards = new List<Card>();

        public bool IsEmpty => _cards.Count == 0;
        public int Count => _cards.Count;

        /// <summary>Çekmeden sadece bakmak için (görsel katman kapalı kartı çizebilsin diye). Kart her zaman kapalıdır.</summary>
        public Card TopCard => IsEmpty ? null : _cards[_cards.Count - 1];

        public void SetCards(IReadOnlyList<Card> cards)
        {
            _cards.Clear();
            _cards.AddRange(cards);
            foreach (var card in _cards)
                card.IsFaceUp = false;
        }

        public Card Draw()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Çekme destesi boş.");

            int topIndex = _cards.Count - 1;
            Card card = _cards[topIndex];
            _cards.RemoveAt(topIndex);
            return card;
        }

        /// <summary>
        /// Waste boşalan stock'u doldurur: kartlar karıştırılmaz, waste'in tersine çevrilmiş hali
        /// yeniden kapalı deste olur (standart Klondike geri dönüşü — çekme sırası tekrar eder).
        /// </summary>
        public void RefillFrom(IReadOnlyList<Card> wasteCardsBottomToTop)
        {
            if (!IsEmpty)
                throw new InvalidOperationException("Çekme destesi boş değilken doldurulamaz.");
            if (wasteCardsBottomToTop.Count == 0)
                throw new InvalidOperationException("Açık kart yığını boşken çekme destesi doldurulamaz.");

            // Waste'in en altındaki (ilk çekilen) kart yeni destenin üstüne (sonraki çekilecek kart) gelir.
            for (int i = wasteCardsBottomToTop.Count - 1; i >= 0; i--)
            {
                Card card = wasteCardsBottomToTop[i];
                card.IsFaceUp = false;
                _cards.Add(card);
            }
        }

        /// <summary>Saldırıda kaybedilen (çağıran tarafından zaten karıştırılmış) kartları üste, kapalı olarak ekler.</summary>
        public void AddCardsFaceDown(IReadOnlyList<Card> cards)
        {
            foreach (var card in cards)
            {
                card.IsFaceUp = false;
                _cards.Add(card);
            }
        }

        /// <summary>
        /// Tek bir kartı (örn. yetenek eli doluyken geri dönen yetenek kartını) mevcut kartlarla
        /// birlikte yeniden karıştırır.
        /// </summary>
        public void InsertAndShuffle(Card card, IRandom random)
        {
            _cards.Add(card);
            _cards.Shuffle(random);
            foreach (var c in _cards)
                c.IsFaceUp = false;
        }
    }
}
