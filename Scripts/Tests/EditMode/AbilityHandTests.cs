using System;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class AbilityHandTests
    {
        [Test]
        public void TryAdd_StandardCard_Throws()
        {
            var hand = new AbilityHand(2);
            Assert.Throws<ArgumentException>(() => hand.TryAdd(CardFactory.Standard(Suit.Hearts, Rank.Ace)));
        }

        [Test]
        public void TryAdd_UpToCapacity_ThenFails()
        {
            var hand = new AbilityHand(1);
            var first = CardFactory.Ability(AbilityType.Shield);
            var second = CardFactory.Ability(AbilityType.Bomb);

            Assert.IsTrue(hand.TryAdd(first));
            Assert.IsFalse(hand.TryAdd(second));
            Assert.AreEqual(1, hand.Cards.Count);
        }

        [Test]
        public void TryAdd_TurnsCardFaceUp()
        {
            var hand = new AbilityHand(2);
            var card = CardFactory.Ability(AbilityType.Shield);

            hand.TryAdd(card);

            Assert.IsTrue(card.IsFaceUp);
        }

        [Test]
        public void Remove_CardNotInHand_Throws()
        {
            var hand = new AbilityHand(2);
            Assert.Throws<InvalidOperationException>(() => hand.Remove(CardFactory.Ability(AbilityType.Shield)));
        }

        [Test]
        public void Remove_FreesUpSlot()
        {
            var hand = new AbilityHand(1);
            var card = CardFactory.Ability(AbilityType.Shield);
            hand.TryAdd(card);

            hand.Remove(card);

            Assert.IsFalse(hand.IsFull);
            Assert.IsTrue(hand.TryAdd(CardFactory.Ability(AbilityType.Bomb)));
        }
    }
}
