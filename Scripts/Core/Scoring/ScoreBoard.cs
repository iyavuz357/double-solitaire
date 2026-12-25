namespace DoubleSolitaire.Core.Scoring
{
    /// <summary>Bir oyuncunun puanı. Komutlar, ilgili oyunu olayı gerçekleştiğinde bu metotları çağırır.</summary>
    public sealed class ScoreBoard
    {
        private readonly ScoreSettings _settings;

        public ScoreBoard(ScoreSettings settings)
        {
            _settings = settings;
        }

        public int Total { get; private set; }

        public void OnCardMovedToFoundation() => Total += _settings.FoundationCardPoints;

        /// <summary>Toplama alanından kart düştüğünde (saldırı kaybı veya bomba patlaması) çağrılır.</summary>
        public void OnFoundationCardsRemoved(int count) => Total += _settings.FoundationCardLostPoints * count;

        public void OnHiddenCardRevealed() => Total += _settings.HiddenCardRevealedPoints;

        public void OnAttackCardsWon(int count) => Total += _settings.AttackWinPerCardPoints * count;

        public void OnBombDetonated() => Total += _settings.BombDetonatedPoints;
    }
}
