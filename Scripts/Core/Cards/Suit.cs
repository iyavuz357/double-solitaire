namespace DoubleSolitaire.Core.Cards
{
    public enum Suit
    {
        Hearts,
        Diamonds,
        Clubs,
        Spades
    }

    public enum CardColor
    {
        Red,
        Black
    }

    public static class SuitExtensions
    {
        public static CardColor GetColor(this Suit suit) =>
            suit == Suit.Hearts || suit == Suit.Diamonds ? CardColor.Red : CardColor.Black;
    }
}
