namespace DoubleSolitaire.Core.Scoring
{
    /// <summary>Puan tablosu. Şimdilik sabit varsayılanlar; ileride ayar dosyasından okunacak.</summary>
    public readonly struct ScoreSettings
    {
        public int FoundationCardPoints { get; }
        public int HiddenCardRevealedPoints { get; }
        public int AttackWinPerCardPoints { get; }
        public int FoundationCardLostPoints { get; }
        public int BombDetonatedPoints { get; }

        public ScoreSettings(
            int foundationCardPoints,
            int hiddenCardRevealedPoints,
            int attackWinPerCardPoints,
            int foundationCardLostPoints,
            int bombDetonatedPoints)
        {
            FoundationCardPoints = foundationCardPoints;
            HiddenCardRevealedPoints = hiddenCardRevealedPoints;
            AttackWinPerCardPoints = attackWinPerCardPoints;
            FoundationCardLostPoints = foundationCardLostPoints;
            BombDetonatedPoints = bombDetonatedPoints;
        }

        public static ScoreSettings Default => new ScoreSettings(
            foundationCardPoints: 10,
            hiddenCardRevealedPoints: 5,
            attackWinPerCardPoints: 15,
            foundationCardLostPoints: -10,
            bombDetonatedPoints: 20);
    }
}
