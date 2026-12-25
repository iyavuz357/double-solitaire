using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class MoveTableauToFoundationCommandTests
    {
        [Test]
        public void Execute_MovesTopCard_AndExposesCardBelow()
        {
            var board = new PlayerBoard();
            var hiddenSix = CardFactory.Standard(Suit.Clubs, Rank.Six);
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            board.Tableaus[0].SetInitialCards(new[] { hiddenSix, ace });
            var events = new EventRecorder(board);

            new MoveTableauToFoundationCommand(sourceColumn: 0, cardId: ace.Id).Execute(board);

            Assert.AreEqual(ace, board.FoundationFor(Suit.Hearts).TopCard);
            Assert.AreEqual(hiddenSix, board.Tableaus[0].TopCard);
            Assert.IsTrue(hiddenSix.IsFaceUp);
            Assert.AreEqual(15, board.Score.Total, "10 (foundation) + 5 (kapalı kart açıldı).");
            Assert.AreEqual(ace, events.OfType<CardMovedToFoundationEvent>().Single().Card);
            Assert.AreEqual(hiddenSix, events.OfType<HiddenCardRevealedEvent>().Single().Card);
        }

        [Test]
        public void Validate_CardNotOnTop_ReturnsFalse()
        {
            var board = new PlayerBoard();
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            var two = CardFactory.Standard(Suit.Clubs, Rank.Five);
            board.Tableaus[0].SetInitialCards(new[] { ace, two });

            Assert.IsFalse(new MoveTableauToFoundationCommand(0, ace.Id).Validate(board));
        }
    }
}
