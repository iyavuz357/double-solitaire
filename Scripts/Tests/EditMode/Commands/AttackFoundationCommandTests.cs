using System;
using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Commands
{
    public class AttackFoundationCommandTests
    {
        private const double CooldownSeconds = 15;

        private static AttackContext Context(PlayerBoard attacker, PlayerBoard defender, double now = 0) =>
            new AttackContext(attacker, defender, now, new NoShuffleRandom());

        /// <summary>Foundation kuralları gereği A'dan hedef rank'e kadar sırayla ekler.</summary>
        private static void StackUpTo(FoundationPile pile, Suit suit, Rank topRank)
        {
            for (int r = (int)Rank.Ace; r <= (int)topRank; r++)
                pile.AddCard(CardFactory.Standard(suit, (Rank)r));
        }

        [Test]
        public void Validate_EitherFoundationEmpty_ReturnsFalse()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Five);
            // defender'ın Hearts foundation'ı boş

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);

            Assert.IsFalse(command.Validate(Context(attacker, defender)));
        }

        [Test]
        public void Validate_AttackerOnCooldown_ReturnsFalse()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Five);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Three);
            attacker.FoundationFor(Suit.Hearts).LastAttackTime = 100;

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);

            Assert.IsFalse(command.Validate(Context(attacker, defender, now: 105)));
        }

        [Test]
        public void Execute_Tie_MovesNoCards_ButStartsCooldown()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Seven);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Seven);

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);
            var attackerEvents = new EventRecorder(attacker);
            var defenderEvents = new EventRecorder(defender);
            command.Execute(Context(attacker, defender, now: 50));

            Assert.AreEqual(7, attacker.FoundationFor(Suit.Hearts).Count);
            Assert.AreEqual(7, defender.FoundationFor(Suit.Hearts).Count);
            Assert.AreEqual(50, attacker.FoundationFor(Suit.Hearts).LastAttackTime);
            Assert.AreEqual(0, attacker.Score.Total);
            Assert.AreEqual(0, defender.Score.Total);
            Assert.AreEqual(AttackOutcomeKind.Tie, attackerEvents.OfType<AttackResolvedEvent>().Single().Outcome);
            Assert.AreEqual(AttackOutcomeKind.Tie, defenderEvents.OfType<AttackResolvedEvent>().Single().Outcome);
        }

        [Test]
        public void Execute_AttackerWins_DefenderLosesDifferenceToOwnStock()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Seven);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Two);
            // fark = 7 - 2 = 5, ama defender pile'ında sadece 2 kart var -> olanı kaybeder

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);
            var events = new EventRecorder(attacker);
            command.Execute(Context(attacker, defender, now: 10));

            Assert.IsTrue(defender.FoundationFor(Suit.Hearts).IsEmpty);
            Assert.AreEqual(2, defender.Stock.Count);
            Assert.AreEqual(7, attacker.FoundationFor(Suit.Hearts).Count, "Saldıranın pile'ı değişmemeli.");
            Assert.AreEqual(0, attacker.Stock.Count);
            Assert.AreEqual(30, attacker.Score.Total, "Kazanan 15 x 2 kayıp kart.");
            Assert.AreEqual(-20, defender.Score.Total, "Kaybeden -10 x 2 kayıp kart.");
            var resolved = events.OfType<AttackResolvedEvent>().Single();
            Assert.AreEqual(AttackOutcomeKind.AttackerWon, resolved.Outcome);
            Assert.AreEqual(2, resolved.CardsTransferred);
        }

        [Test]
        public void Execute_DefenderWins_AttackerLosesDifferenceToOwnStock_AndCooldownStillStarts()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Three);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.King);

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);
            var events = new EventRecorder(defender);
            command.Execute(Context(attacker, defender, now: 20));

            Assert.IsTrue(attacker.FoundationFor(Suit.Hearts).IsEmpty);
            Assert.AreEqual(3, attacker.Stock.Count);
            Assert.AreEqual(13, defender.FoundationFor(Suit.Hearts).Count, "Savunanın pile'ı değişmemeli.");
            Assert.AreEqual(20, attacker.FoundationFor(Suit.Hearts).LastAttackTime, "Kaybeden de olsa saldıranın cooldown'u başlar.");
            Assert.AreEqual(-30, attacker.Score.Total, "Kaybeden -10 x 3 kayıp kart.");
            Assert.AreEqual(45, defender.Score.Total, "Kazanan 15 x 3 kayıp kart.");
            var resolved = events.OfType<AttackResolvedEvent>().Single();
            Assert.AreEqual(AttackOutcomeKind.DefenderWon, resolved.Outcome);
            Assert.AreEqual(3, resolved.CardsTransferred);
        }

        [Test]
        public void Execute_WhenInvalid_Throws()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);

            Assert.Throws<InvalidOperationException>(() => command.Execute(Context(attacker, defender)));
        }

        [Test]
        public void Execute_DefenderHasShield_BlocksAttack_BreaksShield_ButCooldownStarts()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.King);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Five);
            defender.FoundationFor(Suit.Hearts).AttachedAbility = AbilityType.Shield;

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);
            var events = new EventRecorder(defender);
            command.Execute(Context(attacker, defender, now: 30));

            Assert.AreEqual(5, defender.FoundationFor(Suit.Hearts).Count, "Kalkan saldırıyı tamamen engellemeli.");
            Assert.IsFalse(defender.FoundationFor(Suit.Hearts).HasAbility, "Kalkan kırılmalı.");
            Assert.AreEqual(13, attacker.FoundationFor(Suit.Hearts).Count, "Saldıran etkilenmemeli.");
            Assert.AreEqual(30, attacker.FoundationFor(Suit.Hearts).LastAttackTime, "Engellense de cooldown başlar.");
            Assert.AreEqual(0, attacker.Score.Total, "Kalkanla engellenen saldırıda puan değişmez.");
            Assert.AreEqual(0, defender.Score.Total);
            Assert.AreEqual(AttackOutcomeKind.BlockedByShield, events.OfType<AttackResolvedEvent>().Single().Outcome);
            Assert.AreEqual(Suit.Hearts, events.OfType<ShieldBrokenEvent>().Single().Suit);
        }

        [Test]
        public void Execute_DefenderHasBomb_DetonatesAttackersWholePile_DefenderUnaffected()
        {
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Three);
            StackUpTo(defender.FoundationFor(Suit.Hearts), Suit.Hearts, Rank.Five);
            defender.FoundationFor(Suit.Hearts).AttachedAbility = AbilityType.Bomb;

            var command = new AttackFoundationCommand(Suit.Hearts, CooldownSeconds);
            var events = new EventRecorder(defender);
            command.Execute(Context(attacker, defender, now: 7));

            Assert.IsTrue(attacker.FoundationFor(Suit.Hearts).IsEmpty, "Saldıranın tüm yığını gitmeli.");
            Assert.AreEqual(3, attacker.Stock.Count);
            Assert.AreEqual(5, defender.FoundationFor(Suit.Hearts).Count, "Savunan hiçbir şey kaybetmemeli.");
            Assert.IsFalse(defender.FoundationFor(Suit.Hearts).HasAbility, "Bomba tükenmeli.");
            Assert.AreEqual(7, attacker.FoundationFor(Suit.Hearts).LastAttackTime);
            Assert.AreEqual(-30, attacker.Score.Total, "Saldıranın kaybettiği 3 kart için -10 x 3.");
            Assert.AreEqual(20, defender.Score.Total, "Bomba patlatma +20.");
            var resolved = events.OfType<AttackResolvedEvent>().Single();
            Assert.AreEqual(AttackOutcomeKind.Bombed, resolved.Outcome);
            Assert.AreEqual(3, resolved.CardsTransferred);
            Assert.AreEqual(Suit.Hearts, events.OfType<BombDetonatedEvent>().Single().Suit);
        }
    }
}
