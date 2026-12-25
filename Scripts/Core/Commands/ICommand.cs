using DoubleSolitaire.Core.Board;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>
    /// Durum sadece komutlarla değişir. Her komut önce Validate ile kontrol edilir;
    /// Execute, Validate true dönmeden çağrılmamalıdır (komutlar bunu kendi içinde de denetler).
    /// </summary>
    public interface ICommand
    {
        bool Validate(PlayerBoard board);
        void Execute(PlayerBoard board);
    }
}
