using System;
using System.Collections.Generic;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Randomness;
using DoubleSolitaire.Core.Scoring;

namespace DoubleSolitaire.Core.Board
{
    /// <summary>Bir oyuncunun tüm yığınları: stock, waste, 7 tableau, takıma bağlı 4 foundation.</summary>
    public sealed class PlayerBoard
    {
        public const int TableauCount = 7;
        public const int DefaultAbilityHandCapacity = 2;

        public Stock Stock { get; } = new Stock();
        public Waste Waste { get; } = new Waste();
        public IReadOnlyList<TableauPile> Tableaus { get; }
        public IReadOnlyDictionary<Suit, FoundationPile> Foundations { get; }
        public AbilityHand AbilityHand { get; }
        public ScoreBoard Score { get; }
        public EventBus Events { get; } = new EventBus();

        public PlayerBoard(int abilityHandCapacity = DefaultAbilityHandCapacity, ScoreSettings? scoreSettings = null)
        {
            var tableaus = new TableauPile[TableauCount];
            for (int i = 0; i < TableauCount; i++)
                tableaus[i] = new TableauPile();
            Tableaus = tableaus;

            var foundations = new Dictionary<Suit, FoundationPile>();
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
                foundations[suit] = new FoundationPile(suit);
            Foundations = foundations;

            AbilityHand = new AbilityHand(abilityHandCapacity);
            Score = new ScoreBoard(scoreSettings ?? ScoreSettings.Default);
        }

        public FoundationPile FoundationFor(Suit suit) => Foundations[suit];

        /// <summary>52 kart da toplama alanlarına ulaştı mı (oyunu tamamlama şartı).</summary>
        public bool HasCompletedAllFoundations
        {
            get
            {
                int total = 0;
                foreach (var foundation in Foundations.Values)
                    total += foundation.Count;
                return total == 52;
            }
        }

        /// <summary>Sahada (bu board'da) aktif olan bomba sayısı. Kural: aynı anda en fazla 1.</summary>
        public int BombsInPlay
        {
            get
            {
                int count = 0;
                foreach (var foundation in Foundations.Values)
                    if (foundation.AttachedAbility == AbilityType.Bomb)
                        count++;
                return count;
            }
        }

        /// <summary>
        /// Standart desteyi karıştırıp Klondike düzeninde dağıtır (1. sütuna 1 kart, ... 7. sütuna 7 kart;
        /// her sütunun son kartı açık), kalanını stock'a koyar. Yetenek kartları burada yoktur.
        /// </summary>
        public void Deal(IReadOnlyList<Card> standardDeck, IRandom random)
        {
            if (standardDeck.Count != 52)
                throw new ArgumentException("Dağıtım için 52 kartlık standart deste gerekli.", nameof(standardDeck));

            var deck = new List<Card>(standardDeck);
            deck.Shuffle(random);

            int cursor = 0;
            for (int column = 0; column < TableauCount; column++)
            {
                int cardsInColumn = column + 1;
                var columnCards = deck.GetRange(cursor, cardsInColumn);
                cursor += cardsInColumn;
                Tableaus[column].SetInitialCards(columnCards);
            }

            var stockCards = deck.GetRange(cursor, deck.Count - cursor);
            Stock.SetCards(stockCards);
        }

        /// <summary>Dağıtımdan SONRA çağrılır: yetenek kartlarını stock'un mevcut kartlarıyla karıştırır.</summary>
        public void ShuffleAbilityCardsIntoStock(IReadOnlyList<Card> abilityCards, IRandom random)
        {
            var merged = new List<Card>(Stock.Count + abilityCards.Count);
            while (!Stock.IsEmpty)
                merged.Add(Stock.Draw());
            merged.AddRange(abilityCards);
            merged.Shuffle(random);
            Stock.SetCards(merged);
        }
    }
}
