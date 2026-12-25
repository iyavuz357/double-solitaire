using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Randomness;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>
    /// Stock'tan tek kart çeker. Normal kart waste'e açılır; yetenek kartı yetenek eline gider,
    /// yuva doluysa (yeniden karıştırılarak) desteye geri döner.
    /// </summary>
    public sealed class DrawFromStockCommand : ICommand
    {
        private readonly IRandom _random;

        public DrawFromStockCommand(IRandom random)
        {
            _random = random;
        }

        public bool Validate(PlayerBoard board) => !board.Stock.IsEmpty;

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Çekme destesi boşken çekilemez.");

            var card = board.Stock.Draw();

            if (card.IsAbility)
            {
                if (board.AbilityHand.TryAdd(card))
                {
                    board.Events.Publish(new AbilityCardDrawnEvent(board, card));
                }
                else
                {
                    board.Stock.InsertAndShuffle(card, _random);
                    board.Events.Publish(new AbilityCardReshuffledEvent(board, card));
                }
            }
            else
            {
                board.Waste.Push(card);
                board.Events.Publish(new CardDrawnToWasteEvent(board, card));
            }
        }
    }
}
