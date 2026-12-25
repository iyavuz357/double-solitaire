using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Waste'in üstündeki kartı bir masa sütununa koyar.</summary>
    public sealed class MoveWasteToTableauCommand : ICommand
    {
        private readonly int _cardId;
        private readonly int _targetColumn;

        public MoveWasteToTableauCommand(int cardId, int targetColumn)
        {
            _cardId = cardId;
            _targetColumn = targetColumn;
        }

        public bool Validate(PlayerBoard board)
        {
            if (_targetColumn < 0 || _targetColumn >= board.Tableaus.Count)
                return false;

            Card top = board.Waste.TopCard;
            if (top == null || top.Id != _cardId)
                return false;

            return board.Tableaus[_targetColumn].CanAccept(top);
        }

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Waste'in üstündeki kart bu sütuna konamaz.");

            Card card = board.Waste.RemoveTop();
            board.Tableaus[_targetColumn].AddSequence(new[] { card });
            board.Events.Publish(new CardMovedToTableauEvent(board, new[] { card }, _targetColumn));
        }
    }
}
