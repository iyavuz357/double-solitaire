using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Waste'in üstündeki kartı, kendi takımının toplama alanına koyar.</summary>
    public sealed class MoveWasteToFoundationCommand : ICommand
    {
        private readonly int _cardId;

        public MoveWasteToFoundationCommand(int cardId)
        {
            _cardId = cardId;
        }

        public bool Validate(PlayerBoard board)
        {
            Card top = board.Waste.TopCard;
            if (top == null || top.Id != _cardId || top.IsAbility)
                return false;

            return board.FoundationFor(top.Suit).CanAccept(top);
        }

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Waste'in üstündeki kart bu toplama alanına konamaz.");

            Card card = board.Waste.RemoveTop();
            board.FoundationFor(card.Suit).AddCard(card);
            board.Score.OnCardMovedToFoundation();
            board.Events.Publish(new CardMovedToFoundationEvent(board, card));
        }
    }
}
