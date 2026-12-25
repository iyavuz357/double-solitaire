using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class TableauPileTests
    {
        [Test]
        public void CanAccept_EmptyPile_OnlyAcceptsKing()
        {
            var pile = new TableauPile();

            Assert.IsTrue(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.King)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.Queen)));
        }

        [Test]
        public void CanAccept_RequiresOppositeColorAndOneRankLower()
        {
            var pile = new TableauPile();
            pile.SetInitialCards(new[] { CardFactory.Standard(Suit.Hearts, Rank.Seven) });

            Assert.IsTrue(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.Six)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Diamonds, Rank.Six))); // aynı renk (kırmızı)
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.Five))); // rank farkı yanlış
        }

        [Test]
        public void CanAccept_WhenTopCardFaceDown_ReturnsFalse()
        {
            var pile = new TableauPile();
            var top = CardFactory.Standard(Suit.Hearts, Rank.Seven);
            pile.SetInitialCards(new[] { top });
            top.IsFaceUp = false;

            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.Six)));
        }

        [Test]
        public void SetInitialCards_OnlyTopCardIsFaceUp()
        {
            var pile = new TableauPile();
            var bottom = CardFactory.Standard(Suit.Clubs, Rank.Two);
            var top = CardFactory.Standard(Suit.Hearts, Rank.Three);

            pile.SetInitialCards(new[] { bottom, top });

            Assert.IsFalse(bottom.IsFaceUp);
            Assert.IsTrue(top.IsFaceUp);
        }

        [Test]
        public void IsMovableSequenceStartingAt_ValidDescendingAlternatingRun_ReturnsTrue()
        {
            var pile = new TableauPile();
            var black7 = CardFactory.Standard(Suit.Spades, Rank.Seven);
            var red6 = CardFactory.Standard(Suit.Hearts, Rank.Six);
            var black5 = CardFactory.Standard(Suit.Clubs, Rank.Five);
            pile.SetInitialCards(new[] { CardFactory.Standard(Suit.Diamonds, Rank.King), black7, red6, black5 });
            black7.IsFaceUp = true; // gerçek oyunda bu kartlar daha önceki hamlelerle açılmış olurdu
            red6.IsFaceUp = true;

            Assert.IsTrue(pile.IsMovableSequenceStartingAt(1));
        }

        [Test]
        public void IsMovableSequenceStartingAt_BrokenRun_ReturnsFalse()
        {
            var pile = new TableauPile();
            var black7 = CardFactory.Standard(Suit.Spades, Rank.Seven);
            var black6 = CardFactory.Standard(Suit.Clubs, Rank.Six); // aynı renk, kural bozuk
            pile.SetInitialCards(new[] { black7, black6 });
            black7.IsFaceUp = true;

            Assert.IsFalse(pile.IsMovableSequenceStartingAt(0));
        }

        [Test]
        public void IsMovableSequenceStartingAt_FaceDownCard_ReturnsFalse()
        {
            var pile = new TableauPile();
            var bottom = CardFactory.Standard(Suit.Clubs, Rank.Two);
            var top = CardFactory.Standard(Suit.Hearts, Rank.Three);
            pile.SetInitialCards(new[] { bottom, top });

            Assert.IsFalse(pile.IsMovableSequenceStartingAt(0)); // bottom kapalı
        }

        [Test]
        public void RemoveSequenceFrom_FlipsNewTopCard()
        {
            var pile = new TableauPile();
            var bottom = CardFactory.Standard(Suit.Clubs, Rank.Two);
            var top = CardFactory.Standard(Suit.Hearts, Rank.Three);
            pile.SetInitialCards(new[] { bottom, top });

            var removed = pile.RemoveSequenceFrom(1, out bool revealedHiddenCard);

            Assert.IsTrue(revealedHiddenCard);
            Assert.AreEqual(1, removed.Count);
            Assert.AreEqual(top, removed[0]);
            Assert.IsTrue(bottom.IsFaceUp);
            Assert.AreEqual(bottom, pile.TopCard);
        }

        [Test]
        public void AddSequence_TurnsAllCardsFaceUp()
        {
            var pile = new TableauPile();
            pile.SetInitialCards(new[] { CardFactory.Standard(Suit.Diamonds, Rank.King) });
            var red6 = CardFactory.Standard(Suit.Hearts, Rank.Six);
            var black5 = CardFactory.Standard(Suit.Clubs, Rank.Five);
            red6.IsFaceUp = false;

            pile.AddSequence(new[] { red6, black5 });

            Assert.IsTrue(red6.IsFaceUp);
            Assert.IsTrue(black5.IsFaceUp);
            Assert.AreEqual(3, pile.Count);
        }
    }
}
