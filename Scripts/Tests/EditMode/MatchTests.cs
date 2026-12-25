using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Match;
using DoubleSolitaire.Core.Tests.EditMode.TestSupport;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class MatchTests
    {
        private const double Duration = 360; // 6 dk

        private static void CompleteAllFoundations(PlayerBoard board)
        {
            foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
                for (int r = (int)Rank.Ace; r <= (int)Rank.King; r++)
                    board.FoundationFor(suit).AddCard(CardFactory.Standard(suit, (Rank)r));
        }

        [Test]
        public void Evaluate_BeforeDuration_NoCompletion_ReturnsInProgress()
        {
            var match = new GameMatch(new PlayerBoard(), new PlayerBoard(), Duration);
            Assert.AreEqual(MatchOutcome.InProgress, match.Evaluate(elapsedSeconds: 100));
        }

        [Test]
        public void Evaluate_PlayerOneCompletesAllFoundations_WinsInstantly_EvenBeforeDuration()
        {
            var playerOne = new PlayerBoard();
            CompleteAllFoundations(playerOne);
            var match = new GameMatch(playerOne, new PlayerBoard(), Duration);

            Assert.AreEqual(MatchOutcome.PlayerOneWinsByCompletion, match.Evaluate(elapsedSeconds: 10));
        }

        [Test]
        public void Evaluate_PlayerTwoCompletesAllFoundations_WinsInstantly()
        {
            var playerTwo = new PlayerBoard();
            CompleteAllFoundations(playerTwo);
            var match = new GameMatch(new PlayerBoard(), playerTwo, Duration);

            Assert.AreEqual(MatchOutcome.PlayerTwoWinsByCompletion, match.Evaluate(elapsedSeconds: 10));
        }

        [Test]
        public void Evaluate_DurationOver_HigherScoreWins()
        {
            var playerOne = new PlayerBoard();
            var playerTwo = new PlayerBoard();
            playerOne.Score.OnCardMovedToFoundation();
            playerOne.Score.OnCardMovedToFoundation();
            playerTwo.Score.OnCardMovedToFoundation();

            var match = new GameMatch(playerOne, playerTwo, Duration);

            Assert.AreEqual(MatchOutcome.PlayerOneWinsByScore, match.Evaluate(elapsedSeconds: Duration));
        }

        [Test]
        public void Evaluate_DurationOver_EqualScore_ReturnsDraw()
        {
            var match = new GameMatch(new PlayerBoard(), new PlayerBoard(), Duration);
            Assert.AreEqual(MatchOutcome.Draw, match.Evaluate(elapsedSeconds: Duration));
        }
    }
}
