using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class MoveWasteToTableauCommandTests
    {
        [Test]
        public void Execute_MovesCardOntoValidTableauTarget()
        {
            var board = new PlayerBoard();
            board.Tableaus[0].SetInitialCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Seven) });
            var six = CardFactory.Standard(Suit.Spades, Rank.Six);
            board.Waste.Push(six);
            var events = new EventRecorder(board);

            new MoveWasteToTableauCommand(six.Id, targetColumn: 0).Execute(board);

            Assert.IsTrue(board.Waste.IsEmpty);
            Assert.AreEqual(six, board.Tableaus[0].TopCard);
            var moved = events.OfType<CardMovedToTableauEvent>().Single();
            Assert.AreEqual(0, moved.TargetColumn);
            CollectionAssert.AreEqual(new[] { six }, moved.Cards);
        }

        [Test]
        public void Validate_InvalidTargetColumn_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var king = CardFactory.Standard(Suit.Spades, Rank.King);
            board.Waste.Push(king);

            Assert.IsFalse(new MoveWasteToTableauCommand(king.Id, targetColumn: 99).Validate(board));
        }

        [Test]
        public void Validate_RuleViolation_ReturnsFalse()
        {
            var board = new PlayerBoard();
            board.Tableaus[0].SetInitialCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Seven) });
            var six = CardFactory.Standard(Suit.Diamonds, Rank.Six); // aynı renk, geçersiz

            board.Waste.Push(six);

            Assert.IsFalse(new MoveWasteToTableauCommand(six.Id, targetColumn: 0).Validate(board));
        }
    }
}
