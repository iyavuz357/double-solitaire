using System;
using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class MoveWasteToFoundationCommandTests
    {
        [Test]
        public void Validate_WrongCardId_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            board.Waste.Push(ace);

            Assert.IsFalse(new MoveWasteToFoundationCommand(ace.Id + 999).Validate(board));
        }

        [Test]
        public void Validate_FoundationCannotAccept_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var two = CardFactory.Standard(Suit.Hearts, Rank.Two);
            board.Waste.Push(two);

            Assert.IsFalse(new MoveWasteToFoundationCommand(two.Id).Validate(board));
        }

        [Test]
        public void Execute_MovesCardFromWasteToMatchingFoundation()
        {
            var board = new PlayerBoard();
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            board.Waste.Push(ace);
            var events = new EventRecorder(board);

            new MoveWasteToFoundationCommand(ace.Id).Execute(board);

            Assert.IsTrue(board.Waste.IsEmpty);
            Assert.AreEqual(ace, board.FoundationFor(Suit.Hearts).TopCard);
            Assert.AreEqual(10, board.Score.Total);
            Assert.AreEqual(ace, events.OfType<CardMovedToFoundationEvent>().Single().Card);
        }

        [Test]
        public void Execute_WhenInvalid_Throws()
        {
            var board = new PlayerBoard();
            var two = CardFactory.Standard(Suit.Hearts, Rank.Two);
            board.Waste.Push(two);

            Assert.Throws<InvalidOperationException>(
                () => new MoveWasteToFoundationCommand(two.Id).Execute(board));
        }
    }
}
