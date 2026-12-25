using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using UnityEngine;
using UVegasCard = uVegas.Core.Cards;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Kendi tahtanın görsel çizimi. Basit "refresh/redraw" yaklaşımı: her Rebuild çağrısında
    /// önceki kart görselleri yok edilip PlayerBoard'un o anki durumuna göre yeniden kurulur.
    /// Durumu asla değiştirmez, sadece okur ve çizer (mimari kural 3).
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private UVegasCard.CardTheme cardTheme;
        [SerializeField] private BoardLayoutSettings layout = new BoardLayoutSettings();
        [SerializeField] private AbilityArt abilityArt;

        private static readonly Suit[] OrderedSuits = { Suit.Hearts, Suit.Diamonds, Suit.Clubs, Suit.Spades };

        [SerializeField] private Color emptyStockTint = new Color(1f, 1f, 1f, 0.45f);

        private float? _cardFitScale;

        public BoardLayoutSettings Layout => layout;

        /// <summary>
        /// uVegas kart görselleri kendi piksel boyutunda gelir; CardView bunu layout.cardSize'a
        /// sığdırmak için bu oranla ölçeklenir. Collider boyutu da aynı oranla telafi edilmeli,
        /// yoksa (ölçeklenmiş transform üstünde) dünya uzayında çok küçük/büyük çıkar.
        /// </summary>
        private float CardFitScale => _cardFitScale ??= CardView.ComputeFitScale(cardTheme, layout.cardSize);

        /// <summary>Bir dünya pozisyonunun hangi hedef pile'a karşılık geldiğini bulmak için kullanılır.</summary>
        public Vector2 FoundationPosition(int suitIndex) =>
            layout.foundationStartPosition + Vector2.right * (suitIndex * layout.foundationSpacingX);

        public Vector2 TableauColumnPosition(int column) =>
            layout.tableauStartPosition + Vector2.right * (column * layout.tableauColumnSpacingX);

        public Vector2 StockPosition => layout.stockPosition;
        public Vector2 WastePosition => layout.wastePosition;

        public void Rebuild(PlayerBoard board)
        {
            Clear();

            if (!board.Stock.IsEmpty)
                SpawnCard(board.Stock.TopCard, StockPosition, sortingOrder: 0, new PileLocation(PileKind.Stock));
            else
                SpawnEmptyStockPlaceholder();

            if (!board.Waste.IsEmpty)
                SpawnCard(board.Waste.TopCard, WastePosition, sortingOrder: 0, new PileLocation(PileKind.Waste));

            for (int i = 0; i < OrderedSuits.Length; i++)
            {
                var pile = board.FoundationFor(OrderedSuits[i]);
                if (!pile.IsEmpty)
                    SpawnCard(pile.TopCard, FoundationPosition(i), sortingOrder: 0, new PileLocation(PileKind.Foundation, i));

                if (pile.HasAbility)
                    SpawnAbilityBadge(pile.AttachedAbility, FoundationPosition(i));
            }

            for (int column = 0; column < board.Tableaus.Count; column++)
            {
                var pile = board.Tableaus[column];
                float y = 0f;
                Vector2 columnBase = TableauColumnPosition(column);
                var location = new PileLocation(PileKind.Tableau, column);

                for (int i = 0; i < pile.Count; i++)
                {
                    Card card = pile.Cards[i];
                    SpawnCard(card, columnBase + new Vector2(0f, -y), sortingOrder: i, location);
                    y += card.IsFaceUp ? layout.tableauFaceUpOffsetY : layout.tableauFaceDownOffsetY;
                }
            }
        }

        private CardView SpawnCard(Card card, Vector2 position, int sortingOrder, PileLocation location)
        {
            var go = new GameObject($"Card_{card}");
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.localPosition = position;

            var collider = go.AddComponent<BoxCollider2D>();
            collider.size = layout.cardSize / CardFitScale;

            var view = go.AddComponent<CardView>();
            view.Bind(card, cardTheme, location, sortingOrder, layout.cardSize, abilityArt);

            return view;
        }

        /// <summary>
        /// Stock boşken orada hâlâ dokunulabilir, görünür bir şey olsun diye (kart sırtını soluk
        /// gösterir). Tıklanınca CardView bulunamadığı için GameController proximity fallback'iyle
        /// stock'a tıklandığını anlar (çek/geri dönüşüm).
        /// </summary>
        private void SpawnEmptyStockPlaceholder()
        {
            var go = new GameObject("Card_EmptyStockSlot");
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.localPosition = StockPosition;
            go.transform.localScale = Vector3.one * CardFitScale;

            var spriteRenderer = go.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = cardTheme.backImage;
            spriteRenderer.color = emptyStockTint;
            spriteRenderer.sortingOrder = 0;

            var collider = go.AddComponent<BoxCollider2D>();
            collider.size = layout.cardSize / CardFitScale;
        }

        /// <summary>Bir foundation'a takılı bomba/kalkanı küçük bir rozet olarak köşede gösterir.</summary>
        private void SpawnAbilityBadge(AbilityType ability, Vector2 foundationPosition)
        {
            Sprite sprite = ability == AbilityType.Bomb ? abilityArt?.bombSprite : abilityArt?.shieldSprite;
            if (sprite == null)
                return;

            var go = new GameObject($"AbilityBadge_{ability}");
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.localPosition = foundationPosition + new Vector2(layout.cardSize.x * 0.32f, layout.cardSize.y * 0.38f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 5000; // foundation kartının önünde, sürüklenen karttan geride

            Vector2 badgeSize = layout.cardSize * 0.4f;
            Vector2 spriteSize = sprite.bounds.size;
            if (spriteSize.x > 0f && spriteSize.y > 0f)
                go.transform.localScale = new Vector3(badgeSize.x / spriteSize.x, badgeSize.y / spriteSize.y, 1f);
        }

        /// <summary>
        /// Önceki tüm kart görsellerini yok eder. Bir liste tutup tek tek Destroy çağırmak yerine
        /// doğrudan tüm child'ları temizliyoruz — böylece herhangi bir bookkeeping hatası (ör. bir
        /// önceki Rebuild'den kalan, listeye eklenmemiş bir nesne) asla "hayalet" kart olarak
        /// sahnede kalamaz.
        /// </summary>
        private void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }
    }
}
