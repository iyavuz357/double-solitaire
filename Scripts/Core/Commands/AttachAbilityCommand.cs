using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Yetenek elindeki bir kartı, aynı board'daki bir foundation'a yetenek olarak takar.</summary>
    public sealed class AttachAbilityCommand : ICommand
    {
        private readonly int _cardId;
        private readonly Suit _targetFoundationSuit;

        public AttachAbilityCommand(int cardId, Suit targetFoundationSuit)
        {
            _cardId = cardId;
            _targetFoundationSuit = targetFoundationSuit;
        }

        public bool Validate(PlayerBoard board)
        {
            Card card = FindInHand(board);
            if (card == null)
                return false;

            FoundationPile target = board.FoundationFor(_targetFoundationSuit);
            if (target.HasAbility)
                return false;

            if (card.Ability == AbilityType.Bomb && board.BombsInPlay >= 1)
                return false;

            return true;
        }

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Bu yetenek kartı hedef yığına takılamaz.");

            Card card = FindInHand(board);
            board.AbilityHand.Remove(card);
            board.FoundationFor(_targetFoundationSuit).AttachedAbility = card.Ability;
            board.Events.Publish(new AbilityAttachedEvent(board, _targetFoundationSuit, card.Ability));
        }

        private Card FindInHand(PlayerBoard board)
        {
            foreach (var card in board.AbilityHand.Cards)
            {
                if (card.Id == _cardId)
                    return card;
            }
            return null;
        }
    }
}
