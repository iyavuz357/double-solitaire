using System;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class WasteTests
    {
        [Test]
        public void Push_TurnsCardFaceUp_AndBecomesTop()
        {
            var waste = new Waste();
            var card = CardFactory.Standard(Suit.Hearts, Rank.Ace);

            waste.Push(card);

            Assert.IsTrue(card.IsFaceUp);
            Assert.AreEqual(card, waste.TopCard);
        }

        [Test]
        public void RemoveTop_WhenEmpty_Throws()
        {
            var waste = new Waste();
            Assert.Throws<InvalidOperationException>(() => waste.RemoveTop());
        }

        [Test]
        public void TakeAll_EmptiesPile_AndPreservesOrder()
        {
            var waste = new Waste();
            var first = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            var second = CardFactory.Standard(Suit.Hearts, Rank.Two);
            waste.Push(first);
            waste.Push(second);

            var taken = waste.TakeAll();

            CollectionAssert.AreEqual(new[] { first, second }, taken);
            Assert.IsTrue(waste.IsEmpty);
        }
    }
}
