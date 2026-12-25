namespace DoubleSolitaire.Visual
{
    public enum PileKind
    {
        Stock,
        Waste,
        Foundation,
        Tableau,
        AbilityHand
    }

    /// <summary>
    /// Bir CardView'ın en son çizildiği yer. Sadece görsel katmanın input'u yorumlaması için;
    /// Core bu kavramı bilmez (Core'da kurallar yığında, konum bilgisi burada sadece referans).
    /// </summary>
    public readonly struct PileLocation
    {
        public PileKind Kind { get; }

        /// <summary>Foundation için takım sırası (OrderedSuits index'i), Tableau için sütun; diğerlerinde kullanılmaz.</summary>
        public int Index { get; }

        public PileLocation(PileKind kind, int index = -1)
        {
            Kind = kind;
            Index = index;
        }
    }
}
