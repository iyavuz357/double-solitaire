using DoubleSolitaire.Core.Scoring;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode
{
    public class ScoreBoardTests
    {
        private static ScoreBoard NewBoard() => new ScoreBoard(ScoreSettings.Default);

        [Test]
        public void OnCardMovedToFoundation_AddsPoints()
        {
            var score = NewBoard();
            score.OnCardMovedToFoundation();
            Assert.AreEqual(10, score.Total);
        }

        [Test]
        public void OnFoundationCardsRemoved_SubtractsPerCard()
        {
            var score = NewBoard();
            score.OnCardMovedToFoundation();
            score.OnCardMovedToFoundation();
            score.OnFoundationCardsRemoved(2);

            Assert.AreEqual(0, score.Total, "İki kart kazandırdığı puanı, iki kart düşmesi geri almalı.");
        }

        [Test]
        public void OnHiddenCardRevealed_AddsPoints()
        {
            var score = NewBoard();
            score.OnHiddenCardRevealed();
            Assert.AreEqual(5, score.Total);
        }

        [Test]
        public void OnAttackCardsWon_AddsPerCard()
        {
            var score = NewBoard();
            score.OnAttackCardsWon(3);
            Assert.AreEqual(45, score.Total);
        }

        [Test]
        public void OnBombDetonated_AddsFlatPoints()
        {
            var score = NewBoard();
            score.OnBombDetonated();
            Assert.AreEqual(20, score.Total);
        }

        [Test]
        public void Total_CanGoNegative()
        {
            var score = NewBoard();
            score.OnFoundationCardsRemoved(1);
            Assert.AreEqual(-10, score.Total);
        }
    }
}
