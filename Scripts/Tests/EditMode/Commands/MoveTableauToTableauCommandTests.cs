using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class MoveTableauToTableauCommandTests
    {
        [Test]
        public void Execute_MovesSequenceOfCards_AsOneBlock()
        {
            var board = new PlayerBoard();
            var hidden = CardFactory.Standard(Suit.Diamonds, Rank.Nine);
            var black7 = CardFactory.Standard(Suit.Spades, Rank.Seven);
            var red6 = CardFactory.Standard(Suit.Hearts, Rank.Six);
            board.Tableaus[0].SetInitialCards(new[] { hidden, black7, red6 });
            black7.IsFaceUp = true; // SetInitialCards sadece en üstü açar, sırayı testte elle kuruyoruz

            board.Tableaus[1].SetInitialCards(new[] { CardFactory.Standard(Suit.Diamonds, Rank.Eight) });
            var events = new EventRecorder(board);

            new MoveTableauToTableauCommand(sourceColumn: 0, cardId: black7.Id, targetColumn: 1).Execute(board);

            Assert.AreEqual(1, board.Tableaus[0].Count);
            Assert.AreEqual(3, board.Tableaus[1].Count);
            Assert.AreEqual(red6, board.Tableaus[1].TopCard);
            Assert.IsTrue(hidden.IsFaceUp, "Altında kalan kart açılmalı.");
            Assert.AreEqual(5, board.Score.Total, "Kapalı kart açıldığı için +5.");
            var moved = events.OfType<CardMovedToTableauEvent>().Single();
            Assert.AreEqual(1, moved.TargetColumn);
            CollectionAssert.AreEqual(new[] { black7, red6 }, moved.Cards);
            Assert.AreEqual(hidden, events.OfType<HiddenCardRevealedEvent>().Single().Card);
        }

        [Test]
        public void Validate_SequenceNotContiguous_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var black7 = CardFactory.Standard(Suit.Spades, Rank.Seven);
            var black5 = CardFactory.Standard(Suit.Clubs, Rank.Five); // aynı renk, kural bozuk
            board.Tableaus[0].SetInitialCards(new[] { black7, black5 });
            black7.IsFaceUp = true;

            board.Tableaus[1].SetInitialCards(new[] { CardFactory.Standard(Suit.Diamonds, Rank.Eight) });

            Assert.IsFalse(
                new MoveTableauToTableauCommand(sourceColumn: 0, cardId: black7.Id, targetColumn: 1).Validate(board));
        }

        [Test]
        public void Validate_SameSourceAndTarget_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var king = CardFactory.Standard(Suit.Spades, Rank.King);
            board.Tableaus[0].SetInitialCards(new[] { king });

            Assert.IsFalse(
                new MoveTableauToTableauCommand(sourceColumn: 0, cardId: king.Id, targetColumn: 0).Validate(board));
        }
    }
}
