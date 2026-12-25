using DoubleSolitaire.Core.Cards;

namespace DoubleSolitaire.Core.Tests.EditMode.TestSupport
{
    /// <summary>Testlerde elle kart üretmek için; Id'ler sadece testler içinde benzersiz olması yeterli.</summary>
    internal static class CardFactory
    {
        private static int _nextId = 1;

        public static Card Standard(Suit suit, Rank rank) => Card.CreateStandard(_nextId++, suit, rank);

        public static Card Ability(AbilityType ability) => Card.CreateAbility(_nextId++, ability);
    }
}
