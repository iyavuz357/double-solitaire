using DoubleSolitaire.Core.Cards;
using UnityEngine;
using UVegasCard = uVegas.Core.Cards;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Bir Card'ın görsel temsili. Sadece okur ve çizer (mimari kural 3) — Core durumunu
    /// asla değiştirmez. uVegas'ın CardTheme sistemini kullanır: çerçeve + gövde + rank + takım
    /// simgesi ayrı katmanlar halinde, temaya göre renklendirilir.
    /// </summary>
    public sealed class CardView : MonoBehaviour
    {
        private const int DragSortingOrder = 10000;
        private const float OutlineScale = 1.08f; // çerçevenin gövdeden ne kadar taştığı

        private static readonly Color BombTint = new Color(0.85f, 0.15f, 0.15f);
        private static readonly Color ShieldTint = new Color(0.15f, 0.75f, 0.85f);
        private static readonly Color OutlineColor = new Color(0.88f, 0.88f, 0.88f);

        private SpriteRenderer _outlineRenderer;
        private SpriteRenderer _baseRenderer;
        private SpriteRenderer _rankRenderer;
        private SpriteRenderer _suitRenderer;

        private UVegasCard.CardTheme _theme;
        private AbilityArt _abilityArt;
        private int _baseSortingOrder;
        private float _fitScale = 1f;
        private Vector2 _targetSize;

        public Card Card { get; private set; }
        public PileLocation Location { get; private set; }

        /// <summary>Hangi kartın "en önde" (tıklamada öncelikli) olduğunu bulmak için kullanılır.</summary>
        public int StackOrder => _baseSortingOrder;

        private void Awake()
        {
            _outlineRenderer = CreateChildRenderer("Outline");
            _baseRenderer = CreateChildRenderer("Base");
            _rankRenderer = CreateChildRenderer("Rank");
            _suitRenderer = CreateChildRenderer("Suit");

            // Çerçeve, gövdeden biraz büyük aynı şekilde çizilir; etrafta ince bir kenar bırakır.
            // Bu asset'in kartlarında hiç çerçeve/kenar çizgisi yok — üst üste bindiklerinde (ör.
            // tableau'da kapalı kart yığını) birbirinden ayırt edilemiyorlardı.
            _outlineRenderer.transform.localScale = Vector3.one * OutlineScale;
        }

        private SpriteRenderer CreateChildRenderer(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, worldPositionStays: false);
            child.transform.localPosition = Vector3.zero;
            return child.AddComponent<SpriteRenderer>();
        }

        public void Bind(Card card, UVegasCard.CardTheme theme, PileLocation location, int sortingOrder, Vector2 targetSize, AbilityArt abilityArt = null)
        {
            Card = card;
            _theme = theme;
            _abilityArt = abilityArt;
            Location = location;
            _targetSize = targetSize;
            _fitScale = ComputeFitScale(theme, targetSize);
            transform.localScale = Vector3.one * _fitScale;
            SetSortingOrder(sortingOrder);
            Refresh();
        }

        /// <summary>
        /// uVegas'ın kart görselleri bizim yığın yerleşimimizden bağımsız, kendi piksel
        /// boyutlarında gelir (çoğu zaman çok daha büyük); bu yüzden her zaman hedef boyuta
        /// (ör. BoardLayoutSettings.cardSize) sığdırılmaları gerekir, aksi halde kartlar
        /// üst üste biner.
        /// </summary>
        public static float ComputeFitScale(UVegasCard.CardTheme theme, Vector2 targetSize) =>
            ComputeFitScale(theme != null ? theme.baseImage : null, targetSize);

        /// <summary>Herhangi bir sprite'ı (kendi piksel boyutu ne olursa olsun) hedef boyuta sığdıracak ölçek.</summary>
        public static float ComputeFitScale(Sprite sprite, Vector2 targetSize)
        {
            if (sprite == null)
                return 1f;

            Vector2 spriteSize = sprite.bounds.size;
            if (spriteSize.x <= 0f || spriteSize.y <= 0f)
                return 1f;

            return Mathf.Min(targetSize.x / spriteSize.x, targetSize.y / spriteSize.y);
        }

        public void SetSortingOrder(int order)
        {
            _baseSortingOrder = order;
            _outlineRenderer.sortingOrder = order * 4;
            _baseRenderer.sortingOrder = order * 4 + 1;
            _rankRenderer.sortingOrder = order * 4 + 2;
            _suitRenderer.sortingOrder = order * 4 + 3;
        }

        /// <summary>
        /// Sürükleme başlarken çağrılır: kart geçici olarak en öne geçer ve hafifçe büyür.
        /// Bir dizi (ör. 10-9-8) birlikte sürüklenirken her kart FARKLI bir groupIndex almalı
        /// (0 = dizinin altı, artan = üstü) — aksi halde hepsi aynı sorting order'a sahip olur ve
        /// örtüştükleri yerde hangisinin önde olduğu kararsız kalır (titreşen/karışık görünür).
        /// </summary>
        public void BringToFront(int groupIndex = 0)
        {
            int order = DragSortingOrder + groupIndex * 4;
            _outlineRenderer.sortingOrder = order;
            _baseRenderer.sortingOrder = order + 1;
            _rankRenderer.sortingOrder = order + 2;
            _suitRenderer.sortingOrder = order + 3;
            transform.localScale = Vector3.one * (_fitScale * 1.08f);
        }

        /// <summary>Sürükleme bırakılınca (hamle geçersizse, yeniden çizim olmayacaksa) orijinal hale döner.</summary>
        public void RestoreSortingOrder()
        {
            SetSortingOrder(_baseSortingOrder);
            transform.localScale = Vector3.one * _fitScale;
        }

        /// <summary>Card.IsFaceUp değişmiş olabilir (ör. bir hamle sonrası); görseli yeniden hesaplar.</summary>
        public void Refresh()
        {
            if (Card == null || _theme == null)
                return;

            if (!Card.IsFaceUp)
            {
                _outlineRenderer.enabled = true;
                _baseRenderer.transform.localScale = Vector3.one;
                SetBaseAndOutline(_theme.backImage, _theme.backColor);
                _rankRenderer.enabled = false;
                _suitRenderer.enabled = false;
                return;
            }

            if (Card.IsAbility)
            {
                Sprite art = Card.Ability == AbilityType.Bomb ? _abilityArt?.bombSprite : _abilityArt?.shieldSprite;
                if (art != null)
                {
                    // Bu görsel kendi piksel boyutunda gelir (temanın kart şeklinden tamamen farklı
                    // olabilir, örn. 768x1024 vs 350x500) — kök nesnenin ölçeği (collider'ın da
                    // dayandığı _fitScale) değişmeden, sadece bu katmanın local ölçeği düzeltilir.
                    _baseRenderer.transform.localScale = Vector3.one * (ComputeFitScale(art, _targetSize) / _fitScale);
                    _baseRenderer.sprite = art;
                    _baseRenderer.color = Color.white;
                    _outlineRenderer.enabled = false;
                }
                else
                {
                    // Asset atanmamışsa geçici renkli gövdeyle göster.
                    _outlineRenderer.enabled = true;
                    _baseRenderer.transform.localScale = Vector3.one;
                    SetBaseAndOutline(_theme.baseImage, Card.Ability == AbilityType.Bomb ? BombTint : ShieldTint);
                }

                _rankRenderer.enabled = false;
                _suitRenderer.enabled = false;
                return;
            }

            _outlineRenderer.enabled = true;
            _baseRenderer.transform.localScale = Vector3.one;

            SetBaseAndOutline(_theme.baseImage, _theme.frontColor);

            var rankEntry = _theme.GetRank(ToUVegasRank(Card.Rank));
            _rankRenderer.enabled = rankEntry.HasValue;
            if (rankEntry.HasValue)
            {
                _rankRenderer.sprite = rankEntry.Value.image;
                _rankRenderer.color = _theme.rankColor;
            }

            var suitEntry = _theme.GetSuit(ToUVegasSuit(Card.Suit));
            _suitRenderer.enabled = suitEntry.HasValue;
            if (suitEntry.HasValue)
            {
                _suitRenderer.sprite = suitEntry.Value.image;
                _suitRenderer.color = suitEntry.Value.color;
            }
        }

        private void SetBaseAndOutline(Sprite shape, Color bodyColor)
        {
            _baseRenderer.sprite = shape;
            _baseRenderer.color = bodyColor;
            _outlineRenderer.sprite = shape;
            _outlineRenderer.color = OutlineColor;
        }

        private static UVegasCard.Suit ToUVegasSuit(Suit suit) => suit switch
        {
            Suit.Hearts => UVegasCard.Suit.Hearts,
            Suit.Diamonds => UVegasCard.Suit.Diamonds,
            Suit.Clubs => UVegasCard.Suit.Clubs,
            Suit.Spades => UVegasCard.Suit.Spades,
            _ => UVegasCard.Suit.Hidden
        };

        private static UVegasCard.Rank ToUVegasRank(Rank rank) => rank switch
        {
            Rank.Ace => UVegasCard.Rank.Ace,
            Rank.Two => UVegasCard.Rank.Two,
            Rank.Three => UVegasCard.Rank.Three,
            Rank.Four => UVegasCard.Rank.Four,
            Rank.Five => UVegasCard.Rank.Five,
            Rank.Six => UVegasCard.Rank.Six,
            Rank.Seven => UVegasCard.Rank.Seven,
            Rank.Eight => UVegasCard.Rank.Eight,
            Rank.Nine => UVegasCard.Rank.Nine,
            Rank.Ten => UVegasCard.Rank.Ten,
            Rank.Jack => UVegasCard.Rank.Jack,
            Rank.Queen => UVegasCard.Rank.Queen,
            Rank.King => UVegasCard.Rank.King,
            _ => UVegasCard.Rank.None
        };
    }
}
