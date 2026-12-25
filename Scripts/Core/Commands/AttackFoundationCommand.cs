using System;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;
using DoubleSolitaire.Core.Randomness;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>
    /// Saldıranın bir takımdaki toplama alanı, savunanın aynı takımdaki toplama alanına saldırır.
    /// Üst kartı yüksek olan kazanır; kaybeden fark kadar kartı üstten kaybeder, bu kartlar
    /// karıştırılıp kaybedenin kendi çekme destesine gider. Berabere dahil her saldırıda
    /// saldıranın pile'ında cooldown başlar.
    /// </summary>
    public sealed class AttackFoundationCommand : IAttackCommand
    {
        private readonly Suit _suit;
        private readonly double _cooldownSeconds;

        public AttackFoundationCommand(Suit suit, double cooldownSeconds)
        {
            _suit = suit;
            _cooldownSeconds = cooldownSeconds;
        }

        public bool Validate(AttackContext context)
        {
            FoundationPile attackerPile = context.Attacker.FoundationFor(_suit);
            FoundationPile defenderPile = context.Defender.FoundationFor(_suit);

            if (attackerPile.IsEmpty || defenderPile.IsEmpty)
                return false;

            return !attackerPile.IsOnCooldown(context.Now, _cooldownSeconds);
        }

        public void Execute(AttackContext context)
        {
            if (!Validate(context))
                throw new InvalidOperationException("Bu saldırı şu an yapılamaz.");

            FoundationPile attackerPile = context.Attacker.FoundationFor(_suit);
            FoundationPile defenderPile = context.Defender.FoundationFor(_suit);

            attackerPile.LastAttackTime = context.Now;

            if (defenderPile.AttachedAbility == AbilityType.Bomb)
            {
                defenderPile.AttachedAbility = AbilityType.None;
                var wholeAttackerPile = attackerPile.RemoveTopCards(attackerPile.Count);
                wholeAttackerPile.Shuffle(context.Random);
                context.Attacker.Stock.AddCardsFaceDown(wholeAttackerPile);
                context.Attacker.Score.OnFoundationCardsRemoved(wholeAttackerPile.Count);
                context.Defender.Score.OnBombDetonated();
                PublishOutcome(context, AttackOutcomeKind.Bombed, wholeAttackerPile.Count);
                context.Defender.Events.Publish(new BombDetonatedEvent(context.Defender, _suit));
                return;
            }

            if (defenderPile.AttachedAbility == AbilityType.Shield)
            {
                defenderPile.AttachedAbility = AbilityType.None;
                PublishOutcome(context, AttackOutcomeKind.BlockedByShield, 0);
                context.Defender.Events.Publish(new ShieldBrokenEvent(context.Defender, _suit));
                return;
            }

            int diff = (int)attackerPile.TopCard.Rank - (int)defenderPile.TopCard.Rank;
            if (diff == 0)
            {
                PublishOutcome(context, AttackOutcomeKind.Tie, 0);
                return;
            }

            FoundationPile loserPile = diff > 0 ? defenderPile : attackerPile;
            var loserBoard = diff > 0 ? context.Defender : context.Attacker;
            var winnerBoard = diff > 0 ? context.Attacker : context.Defender;

            var lostCards = loserPile.RemoveTopCards(Math.Abs(diff));
            lostCards.Shuffle(context.Random);
            loserBoard.Stock.AddCardsFaceDown(lostCards);
            loserBoard.Score.OnFoundationCardsRemoved(lostCards.Count);
            winnerBoard.Score.OnAttackCardsWon(lostCards.Count);
            PublishOutcome(context, diff > 0 ? AttackOutcomeKind.AttackerWon : AttackOutcomeKind.DefenderWon, lostCards.Count);
        }

        private void PublishOutcome(AttackContext context, AttackOutcomeKind outcome, int cardsTransferred)
        {
            var evt = new AttackResolvedEvent(context.Attacker, context.Defender, _suit, outcome, cardsTransferred);
            context.Attacker.Events.Publish(evt);
            context.Defender.Events.Publish(evt);
        }
    }
}
