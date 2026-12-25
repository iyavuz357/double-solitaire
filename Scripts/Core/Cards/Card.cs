using System;

namespace DoubleSolitaire.Core.Cards
{
    /// <summary>
    /// Bir kartın kimliği ve değeri. Oyun kurallarını bilmez; kurallar yığın sınıflarında.
    /// Id maç boyunca benzersizdir; komutlar ve ileride ağ mesajları kartları Id ile gösterecek.
    /// </summary>
    public sealed class Card
    {
        public int Id { get; }
        public AbilityType Ability { get; }
        public bool IsAbility => Ability != AbilityType.None;

        // Yüz durumu sadece Core içinden değişebilir; görsel katman yalnızca okur.
        public bool IsFaceUp { get; internal set; }

        private readonly Suit _suit;
        private readonly Rank _rank;

        public Suit Suit => IsAbility ? throw AbilityHasNoValue() : _suit;
        public Rank Rank => IsAbility ? throw AbilityHasNoValue() : _rank;
        public CardColor Color => Suit.GetColor();

        private Card(int id, Suit suit, Rank rank, AbilityType ability)
        {
            Id = id;
            _suit = suit;
            _rank = rank;
            Ability = ability;
        }

        public static Card CreateStandard(int id, Suit suit, Rank rank) =>
            new Card(id, suit, rank, AbilityType.None);

        public static Card CreateAbility(int id, AbilityType ability)
        {
            if (ability == AbilityType.None)
                throw new ArgumentException("Yetenek kartı için bir yetenek türü gerekli.", nameof(ability));
            return new Card(id, default, default, ability);
        }

        private InvalidOperationException AbilityHasNoValue() =>
            new InvalidOperationException($"Yetenek kartının ({Ability}) takımı veya değeri yoktur.");

        public override string ToString() =>
            IsAbility ? $"[{Ability}#{Id}]" : $"[{_rank} of {_suit}#{Id}]";
    }
}
