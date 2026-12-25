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
    public class AttachAbilityCommandTests
    {
        [Test]
        public void Execute_AttachesAbility_AndRemovesFromHand()
        {
            var board = new PlayerBoard();
            var shield = CardFactory.Ability(AbilityType.Shield);
            board.AbilityHand.TryAdd(shield);
            var events = new EventRecorder(board);

            new AttachAbilityCommand(shield.Id, Suit.Hearts).Execute(board);

            Assert.AreEqual(AbilityType.Shield, board.FoundationFor(Suit.Hearts).AttachedAbility);
            CollectionAssert.DoesNotContain(board.AbilityHand.Cards, shield);
            var attached = events.OfType<AbilityAttachedEvent>().Single();
            Assert.AreEqual(Suit.Hearts, attached.TargetSuit);
            Assert.AreEqual(AbilityType.Shield, attached.Ability);
        }

        [Test]
        public void Validate_TargetAlreadyHasAbility_ReturnsFalse()
        {
            var board = new PlayerBoard();
            board.FoundationFor(Suit.Hearts).AttachedAbility = AbilityType.Shield;
            var bomb = CardFactory.Ability(AbilityType.Bomb);
            board.AbilityHand.TryAdd(bomb);

            Assert.IsFalse(new AttachAbilityCommand(bomb.Id, Suit.Hearts).Validate(board));
        }

        [Test]
        public void Validate_SecondBomb_ReturnsFalse()
        {
            var board = new PlayerBoard();
            board.FoundationFor(Suit.Spades).AttachedAbility = AbilityType.Bomb;
            var secondBomb = CardFactory.Ability(AbilityType.Bomb);
            board.AbilityHand.TryAdd(secondBomb);

            Assert.IsFalse(new AttachAbilityCommand(secondBomb.Id, Suit.Hearts).Validate(board));
        }

        [Test]
        public void Validate_CardNotInHand_ReturnsFalse()
        {
            var board = new PlayerBoard();
            Assert.IsFalse(new AttachAbilityCommand(999, Suit.Hearts).Validate(board));
        }

        [Test]
        public void Execute_WhenInvalid_Throws()
        {
            var board = new PlayerBoard();
            Assert.Throws<InvalidOperationException>(
                () => new AttachAbilityCommand(999, Suit.Hearts).Execute(board));
        }
    }
}
