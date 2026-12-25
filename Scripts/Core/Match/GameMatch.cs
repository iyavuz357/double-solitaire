using DoubleSolitaire.Core.Board;

namespace DoubleSolitaire.Core.Match
{
    /// <summary>
    /// İki oyuncunun panosunu ve maç süresini bir arada tutar. Zaman dışarıdan verilir
    /// (Core'da Time.time yok); süre ve bitiş durumu çağıran tarafından periyodik sorgulanır.
    /// </summary>
    public sealed class GameMatch
    {
        public PlayerBoard PlayerOne { get; }
        public PlayerBoard PlayerTwo { get; }
        public double DurationSeconds { get; }

        public GameMatch(PlayerBoard playerOne, PlayerBoard playerTwo, double durationSeconds)
        {
            PlayerOne = playerOne;
            PlayerTwo = playerTwo;
            DurationSeconds = durationSeconds;
        }

        /// <summary>
        /// <paramref name="elapsedSeconds"/>, maçın başlangıcından bu yana geçen süre.
        /// Bir oyuncu 52 kartı tamamlarsa anında kazanır; süre dolunca en yüksek puan kazanır.
        /// </summary>
        public MatchOutcome Evaluate(double elapsedSeconds)
        {
            if (PlayerOne.HasCompletedAllFoundations)
                return MatchOutcome.PlayerOneWinsByCompletion;
            if (PlayerTwo.HasCompletedAllFoundations)
                return MatchOutcome.PlayerTwoWinsByCompletion;

            if (elapsedSeconds < DurationSeconds)
                return MatchOutcome.InProgress;

            if (PlayerOne.Score.Total > PlayerTwo.Score.Total)
                return MatchOutcome.PlayerOneWinsByScore;
            if (PlayerTwo.Score.Total > PlayerOne.Score.Total)
                return MatchOutcome.PlayerTwoWinsByScore;
            return MatchOutcome.Draw;
        }
    }
}
