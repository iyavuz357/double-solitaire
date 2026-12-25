using System;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class StockTests
    {
        [Test]
        public void TopCard_DoesNotRemove()
        {
            var stock = new Stock();
            var top = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            stock.SetCards(new[] { CardFactory.Standard(Suit.Clubs, Rank.Two), top });

            Assert.AreEqual(top, stock.TopCard);
            Assert.AreEqual(2, stock.Count, "TopCard kartı söküp çıkarmamalı.");
        }

        [Test]
        public void TopCard_WhenEmpty_ReturnsNull()
        {
            var stock = new Stock();
            Assert.IsNull(stock.TopCard);
        }

        [Test]
        public void SetCards_MarksAllCardsFaceDown()
        {
            var stock = new Stock();
            var card = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            card.IsFaceUp = true;

            stock.SetCards(new[] { card });

            Assert.IsFalse(card.IsFaceUp);
        }

        [Test]
        public void Draw_RemovesAndReturnsTopCard()
        {
            var stock = new Stock();
            var bottom = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            var top = CardFactory.Standard(Suit.Spades, Rank.King);
            stock.SetCards(new[] { bottom, top });

            Card drawn = stock.Draw();

            Assert.AreEqual(top, drawn);
            Assert.AreEqual(1, stock.Count);
        }

        [Test]
        public void Draw_WhenEmpty_Throws()
        {
            var stock = new Stock();
            Assert.Throws<InvalidOperationException>(() => stock.Draw());
        }

        [Test]
        public void RefillFrom_WhenNotEmpty_Throws()
        {
            var stock = new Stock();
            stock.SetCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Ace) });

            Assert.Throws<InvalidOperationException>(
                () => stock.RefillFrom(new[] { CardFactory.Standard(Suit.Clubs, Rank.Two) }));
        }

        [Test]
        public void RefillFrom_PreservesOriginalDrawOrder()
        {
            var stock = new Stock();
            var first = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            var second = CardFactory.Standard(Suit.Hearts, Rank.Two);
            stock.SetCards(new[] { second, first }); // first en üstte, önce çekilecek

            var waste = new Waste();
            waste.Push(stock.Draw()); // first
            waste.Push(stock.Draw()); // second

            var taken = waste.TakeAll(); // [first, second] alttan üste
            stock.RefillFrom(taken);

            Assert.AreEqual(first, stock.Draw());
            Assert.AreEqual(second, stock.Draw());
            Assert.IsFalse(first.IsFaceUp);
        }

        [Test]
        public void InsertAndShuffle_AddsCard_AndTurnsEverythingFaceDown()
        {
            var stock = new Stock();
            var existing = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            stock.SetCards(new[] { existing });

            var incoming = CardFactory.Ability(AbilityType.Shield);
            incoming.IsFaceUp = true;
            stock.InsertAndShuffle(incoming, new NoShuffleRandom());

            Assert.AreEqual(2, stock.Count);
            Assert.IsFalse(incoming.IsFaceUp);
        }

        [Test]
        public void AddCardsFaceDown_AppendsOnTop_AndTurnsFaceDown()
        {
            var stock = new Stock();
            var bottom = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            stock.SetCards(new[] { bottom });

            var lost = CardFactory.Standard(Suit.Clubs, Rank.King);
            lost.IsFaceUp = true;
            stock.AddCardsFaceDown(new[] { lost });

            Assert.AreEqual(2, stock.Count);
            Assert.AreEqual(lost, stock.Draw());
            Assert.IsFalse(lost.IsFaceUp);
        }
    }
}
