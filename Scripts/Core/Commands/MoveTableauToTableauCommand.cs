using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Piles;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>
    /// Bir sütundaki belirli karttan başlayan kurallı diziyi (o kart dahil, üstündeki tüm açık
    /// kartlarla birlikte) başka bir sütuna taşır.
    /// </summary>
    public sealed class MoveTableauToTableauCommand : ICommand
    {
        private readonly int _sourceColumn;
        private readonly int _cardId;
        private readonly int _targetColumn;

        public MoveTableauToTableauCommand(int sourceColumn, int cardId, int targetColumn)
        {
            _sourceColumn = sourceColumn;
            _cardId = cardId;
            _targetColumn = targetColumn;
        }

        public bool Validate(PlayerBoard board)
        {
            if (_sourceColumn < 0 || _sourceColumn >= board.Tableaus.Count)
                return false;
            if (_targetColumn < 0 || _targetColumn >= board.Tableaus.Count)
                return false;
            if (_sourceColumn == _targetColumn)
                return false;

            TableauPile source = board.Tableaus[_sourceColumn];
            int index = source.IndexOf(FindCard(source, _cardId));
            if (index < 0 || !source.IsMovableSequenceStartingAt(index))
                return false;

            Card movingBottomCard = source.Cards[index];
            return board.Tableaus[_targetColumn].CanAccept(movingBottomCard);
        }

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Bu kart (ve üzerindeki dizi) hedef sütuna taşınamaz.");

            TableauPile source = board.Tableaus[_sourceColumn];
            int index = source.IndexOf(FindCard(source, _cardId));
            var sequence = source.RemoveSequenceFrom(index, out bool revealedHiddenCard);
            board.Tableaus[_targetColumn].AddSequence(sequence);
            board.Events.Publish(new CardMovedToTableauEvent(board, sequence, _targetColumn));
            if (revealedHiddenCard)
            {
                board.Score.OnHiddenCardRevealed();
                board.Events.Publish(new HiddenCardRevealedEvent(board, source.TopCard));
            }
        }

        private static Card FindCard(TableauPile pile, int cardId)
        {
            foreach (var card in pile.Cards)
            {
                if (card.Id == cardId)
                    return card;
            }
            return null;
        }
    }
}
