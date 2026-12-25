using System;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Events;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Stock boşken waste'i (karıştırmadan, tersine çevirerek) yeniden stock yapar.</summary>
    public sealed class RecycleWasteCommand : ICommand
    {
        public bool Validate(PlayerBoard board) => board.Stock.IsEmpty && !board.Waste.IsEmpty;

        public void Execute(PlayerBoard board)
        {
            if (!Validate(board))
                throw new InvalidOperationException("Stock doluyken veya waste boşken geri dönüşüm yapılamaz.");

            var wasteCards = board.Waste.TakeAll();
            board.Stock.RefillFrom(wasteCards);
            board.Events.Publish(new StockRecycledEvent(board));
        }
    }
}
