using System;
using System.Collections.Generic;
using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Randomness;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class PlayerBoardTests
    {
        private static List<Card> CreateStandardDeck()
        {
            var ids = new CardIdGenerator();
            return DeckFactory.CreateStandardDeck(ids);
        }

        [Test]
        public void Deal_RequiresExactly52Cards()
        {
            var board = new PlayerBoard();
            var shortDeck = CreateStandardDeck().Take(10).ToList();

            Assert.Throws<ArgumentException>(() => board.Deal(shortDeck, new NoShuffleRandom()));
        }

        [Test]
        public void Deal_DistributesTableausWithCorrectSizes_AndOnlyTopCardFaceUp()
        {
            var board = new PlayerBoard();
            board.Deal(CreateStandardDeck(), new NoShuffleRandom());

            for (int column = 0; column < PlayerBoard.TableauCount; column++)
            {
                var pile = board.Tableaus[column];
                Assert.AreEqual(column + 1, pile.Count, $"Sütun {column} kart sayısı yanlış.");
                Assert.IsTrue(pile.TopCard.IsFaceUp);

                for (int i = 0; i < pile.Count - 1; i++)
                    Assert.IsFalse(pile.Cards[i].IsFaceUp, $"Sütun {column}, index {i} kapalı olmalı.");
            }
        }

        [Test]
        public void Deal_RemainingCardsGoToStockFaceDown()
        {
            var board = new PlayerBoard();
            board.Deal(CreateStandardDeck(), new NoShuffleRandom());

            // 1+2+...+7 = 28 masada, kalan 24 stock'ta.
            Assert.AreEqual(24, board.Stock.Count);
        }

        [Test]
        public void Deal_NoDuplicateOrMissingCards()
        {
            var board = new PlayerBoard();
            var deck = CreateStandardDeck();
            board.Deal(deck, new NoShuffleRandom());

            var seenIds = new HashSet<int>();
            foreach (var pile in board.Tableaus)
                foreach (var card in pile.Cards)
                    Assert.IsTrue(seenIds.Add(card.Id), "Masada tekrar eden kart var.");

            while (!board.Stock.IsEmpty)
                Assert.IsTrue(seenIds.Add(board.Stock.Draw().Id), "Stock'ta tekrar eden kart var.");

            Assert.AreEqual(52, seenIds.Count);
        }

        [Test]
        public void ShuffleAbilityCardsIntoStock_AddsAbilityCardsOnlyToStock()
        {
            var board = new PlayerBoard();
            board.Deal(CreateStandardDeck(), new NoShuffleRandom());

            var ids = new CardIdGenerator();
            for (int i = 0; i < 52; i++) ids.Next(); // standart desteyle çakışmasın
            var abilityCards = DeckFactory.CreateAbilityCards(ids, bombCount: 1, shieldCount: 2);

            board.ShuffleAbilityCardsIntoStock(abilityCards, new NoShuffleRandom());

            Assert.AreEqual(24 + 3, board.Stock.Count);
            foreach (var pile in board.Tableaus)
                foreach (var card in pile.Cards)
                    Assert.IsFalse(card.IsAbility, "Yetenek kartı masaya dağıtılmamalı.");
        }

        [Test]
        public void HasCompletedAllFoundations_FalseUntilAll52CardsPlaced()
        {
            var board = new PlayerBoard();
            Assert.IsFalse(board.HasCompletedAllFoundations);

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
                for (int r = (int)Rank.Ace; r <= (int)Rank.King; r++)
                    board.FoundationFor(suit).AddCard(CardFactory.Standard(suit, (Rank)r));

            Assert.IsTrue(board.HasCompletedAllFoundations);
        }
    }
}
