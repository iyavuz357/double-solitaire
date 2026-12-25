namespace DoubleSolitaire.Core.Cards
{
    /// <summary>Maç başına bir tane oluşturulur; iki oyuncunun kartları da aynı sayaçtan Id alır.</summary>
    public sealed class CardIdGenerator
    {
        private int _next = 1;
        public int Next() => _next++;
    }
}
