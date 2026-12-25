namespace DoubleSolitaire.Core.Commands
{
    /// <summary>
    /// ICommand'dan ayrı: bir saldırı tek bir PlayerBoard'u değil, saldıran ve savunanı birlikte etkiler.
    /// </summary>
    public interface IAttackCommand
    {
        bool Validate(AttackContext context);
        void Execute(AttackContext context);
    }
}
