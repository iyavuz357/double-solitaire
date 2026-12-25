using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Bir masa sütununun üstündeki kartı kendi takımının toplama alanına koyar.</summary>
    public sealed class MoveTableauToFoundationCommand : ICommand
    {
        private readonly int _sourceColumn;
        private readonly int _cardId;

        public MoveTableauToFoundationCommand(int sourceColumn, int cardId)
        {
            _sourceColumn = sourceColumn;
            _cardId = cardId;
        }

        public bool Validate(PlayerBoard board)
        {
            if (_sourceColumn < 0 || _sourceColumn >= board.Tableaus.Count)
                return false;

            TableauPile source = board.Tableaus[_sourceColumn];
            Card top = source.TopCard;
            if (top == null || top.Id != _cardId || top.IsAbility)
                return false;

            return board.FoundationFor(top.Suit).CanAccept(top);
        }

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Bu sütunun üstündeki kart toplama alanına konamaz.");

            TableauPile source = board.Tableaus[_sourceColumn];
            Card card = source.RemoveSequenceFrom(source.Count - 1, out bool revealedHiddenCard)[0];
            board.FoundationFor(card.Suit).AddCard(card);
            board.Score.OnCardMovedToFoundation();
            board.Events.Publish(new CardMovedToFoundationEvent(board, card));
            if (revealedHiddenCard)
            {
                board.Score.OnHiddenCardRevealed();
                board.Events.Publish(new HiddenCardRevealedEvent(board, source.TopCard));
            }
        }
    }
}
