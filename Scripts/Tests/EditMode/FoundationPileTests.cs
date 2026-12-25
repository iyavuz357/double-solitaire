using System;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class FoundationPileTests
    {
        [Test]
        public void CanAccept_EmptyPile_OnlyAcceptsAceOfOwnSuit()
        {
            var pile = new FoundationPile(Suit.Hearts);

            Assert.IsTrue(pile.CanAccept(CardFactory.Standard(Suit.Hearts, Rank.Ace)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Hearts, Rank.Two)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Spades, Rank.Ace)));
        }

        [Test]
        public void CanAccept_RequiresNextRankOfSameSuit()
        {
            var pile = new FoundationPile(Suit.Hearts);
            pile.AddCard(CardFactory.Standard(Suit.Hearts, Rank.Ace));

            Assert.IsTrue(pile.CanAccept(CardFactory.Standard(Suit.Hearts, Rank.Two)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Hearts, Rank.Three)));
            Assert.IsFalse(pile.CanAccept(CardFactory.Standard(Suit.Diamonds, Rank.Two)));
        }

        [Test]
        public void CanAccept_AbilityCard_ReturnsFalse()
        {
            var pile = new FoundationPile(Suit.Hearts);
            Assert.IsFalse(pile.CanAccept(CardFactory.Ability(AbilityType.Shield)));
        }

        [Test]
        public void AddCard_WhenInvalid_Throws()
        {
            var pile = new FoundationPile(Suit.Hearts);
            Assert.Throws<InvalidOperationException>(
                () => pile.AddCard(CardFactory.Standard(Suit.Hearts, Rank.Two)));
        }

        [Test]
        public void AddCard_TurnsCardFaceUp()
        {
            var pile = new FoundationPile(Suit.Hearts);
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);

            pile.AddCard(ace);

            Assert.IsTrue(ace.IsFaceUp);
            Assert.AreEqual(ace, pile.TopCard);
        }

        [Test]
        public void IsOnCooldown_BeforeAnyAttack_ReturnsFalse()
        {
            var pile = new FoundationPile(Suit.Hearts);
            Assert.IsFalse(pile.IsOnCooldown(now: 1000, cooldownSeconds: 15));
        }

        [Test]
        public void IsOnCooldown_WithinWindow_ReturnsTrue_AfterWindow_ReturnsFalse()
        {
            var pile = new FoundationPile(Suit.Hearts);
            pile.LastAttackTime = 100;

            Assert.IsTrue(pile.IsOnCooldown(now: 110, cooldownSeconds: 15));
            Assert.IsFalse(pile.IsOnCooldown(now: 116, cooldownSeconds: 15));
        }

        [Test]
        public void RemoveTopCards_FewerCardsThanRequested_RemovesWhatIsThere()
        {
            var pile = new FoundationPile(Suit.Hearts);
            pile.AddCard(CardFactory.Standard(Suit.Hearts, Rank.Ace));
            pile.AddCard(CardFactory.Standard(Suit.Hearts, Rank.Two));

            var removed = pile.RemoveTopCards(5);

            Assert.AreEqual(2, removed.Count);
            Assert.IsTrue(pile.IsEmpty);
        }

        [Test]
        public void RemoveTopCards_RemovesFromTopDown()
        {
            var pile = new FoundationPile(Suit.Hearts);
            var ace = CardFactory.Standard(Suit.Hearts, Rank.Ace);
            var two = CardFactory.Standard(Suit.Hearts, Rank.Two);
            var three = CardFactory.Standard(Suit.Hearts, Rank.Three);
            pile.AddCard(ace);
            pile.AddCard(two);
            pile.AddCard(three);

            var removed = pile.RemoveTopCards(2);

            CollectionAssert.AreEqual(new[] { two, three }, removed);
            Assert.AreEqual(ace, pile.TopCard);
        }

        [Test]
        public void HasAbility_DefaultsToFalse()
        {
            var pile = new FoundationPile(Suit.Hearts);
            Assert.IsFalse(pile.HasAbility);
            Assert.AreEqual(AbilityType.None, pile.AttachedAbility);
        }

        [Test]
        public void HasAbility_TrueAfterAttaching()
        {
            var pile = new FoundationPile(Suit.Hearts);
            pile.AttachedAbility = AbilityType.Shield;

            Assert.IsTrue(pile.HasAbility);
        }
    }
}
