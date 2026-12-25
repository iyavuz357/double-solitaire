using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class RecycleWasteCommandTests
    {
        [Test]
        public void Validate_StockNotEmpty_ReturnsFalse()
        {
            var board = new PlayerBoard();
            board.Stock.SetCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Ace) });
            board.Waste.Push(CardFactory.Standard(Suit.Clubs, Rank.Two));

            Assert.IsFalse(new RecycleWasteCommand().Validate(board));
        }

        [Test]
        public void Validate_WasteEmpty_ReturnsFalse()
        {
            var board = new PlayerBoard();
            Assert.IsFalse(new RecycleWasteCommand().Validate(board));
        }

        [Test]
        public void Execute_MovesWasteCardsBackToStockFaceDown()
        {
            var board = new PlayerBoard();
            board.Waste.Push(CardFactory.Standard(Suit.Hearts, Rank.Ace));
            board.Waste.Push(CardFactory.Standard(Suit.Clubs, Rank.Two));
            var events = new EventRecorder(board);

            new RecycleWasteCommand().Execute(board);

            Assert.IsTrue(board.Waste.IsEmpty);
            Assert.AreEqual(2, board.Stock.Count);
            Assert.AreEqual(1, events.OfType<StockRecycledEvent>().Count());
        }
    }
}
