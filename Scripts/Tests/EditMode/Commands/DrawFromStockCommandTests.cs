using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class DrawFromStockCommandTests
    {
        private static DrawFromStockCommand Command() => new DrawFromStockCommand(new NoShuffleRandom());

        [Test]
        public void Validate_StockNotEmpty_ReturnsTrue()
        {
            var board = new PlayerBoard();
            board.Stock.SetCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Ace) });

            Assert.IsTrue(Command().Validate(board));
        }

        [Test]
        public void Validate_StockEmpty_ReturnsFalse()
        {
            var board = new PlayerBoard();
            Assert.IsFalse(Command().Validate(board));
        }

        [Test]
        public void Execute_StandardCard_MovesToWasteFaceUp()
        {
            var board = new PlayerBoard();
            var card = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            board.Stock.SetCards(new[] { card });
            var events = new EventRecorder(board);

            Command().Execute(board);

            Assert.IsTrue(board.Stock.IsEmpty);
            Assert.AreEqual(card, board.Waste.TopCard);
            Assert.IsTrue(card.IsFaceUp);
            var drawn = events.OfType<CardDrawnToWasteEvent>().Single();
            Assert.AreEqual(card, drawn.Card);
        }

        [Test]
        public void Execute_AbilityCard_GoesToAbilityHand_NotWaste()
        {
            var board = new PlayerBoard();
            var ability = CardFactory.Ability(AbilityType.Shield);
            board.Stock.SetCards(new[] { ability });
            var events = new EventRecorder(board);

            Command().Execute(board);

            Assert.IsTrue(board.Waste.IsEmpty);
            CollectionAssert.Contains(board.AbilityHand.Cards, ability);
            Assert.AreEqual(ability, events.OfType<AbilityCardDrawnEvent>().Single().Card);
        }

        [Test]
        public void Execute_AbilityCard_HandFull_GoesBackToStock()
        {
            var board = new PlayerBoard(abilityHandCapacity: 1);
            var alreadyInHand = CardFactory.Ability(AbilityType.Shield);
            board.AbilityHand.TryAdd(alreadyInHand);

            var incoming = CardFactory.Ability(AbilityType.Bomb);
            board.Stock.SetCards(new[] { incoming });
            var events = new EventRecorder(board);

            Command().Execute(board);

            Assert.AreEqual(1, board.AbilityHand.Cards.Count, "Yuva dolu, yeni kart ele girmemeli.");
            Assert.AreEqual(1, board.Stock.Count, "Kart desteye geri dönmeli.");
            Assert.IsFalse(incoming.IsFaceUp);
            Assert.AreEqual(incoming, events.OfType<AbilityCardReshuffledEvent>().Single().Card);
        }
    }
}
