using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Events;
using UnityEngine;
using UVegasCard = uVegas.Core.Cards;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Rakibin üstteki ince şeridi: sadece 4 takımın "başladı mı" durumunu gösterir.
    /// Kaç kart olduğu veya üst kart asla gösterilmez — rakip hakkında bilgi sızdırmamak için
    /// (bkz. README: rakibin toplama alanı kaç kart içerdiği gizli kalır).
    /// </summary>
    public sealed class OpponentStripView : MonoBehaviour
    {
        [SerializeField] private UVegasCard.CardTheme cardTheme;
        [SerializeField] private Vector2 startPosition = new Vector2(-1.7f, 4.6f);
        [SerializeField] private float spacingX = 1.15f;
        [SerializeField] private Vector2 slotSize = new Vector2(0.9f, 1.26f);
        [SerializeField] private Vector2 iconSize = new Vector2(0.55f, 0.77f);
        [SerializeField] private float notStartedAlpha = 0.35f;
        [SerializeField] private Color slotBackgroundColor = new Color(1f, 1f, 1f, 0.5f);

        private static readonly Suit[] OrderedSuits = { Suit.Hearts, Suit.Diamonds, Suit.Clubs, Suit.Spades };

        private PlayerBoard _opponentBoard;
        private SpriteRenderer[] _indicators;
        private Color[] _fullColors;

        public void Bind(PlayerBoard opponentBoard)
        {
            if (_opponentBoard != null)
                _opponentBoard.Events.Published -= OnOpponentEvent;

            _opponentBoard = opponentBoard;
            _opponentBoard.Events.Published += OnOpponentEvent;

            BuildIndicatorsIfNeeded();
            Refresh();
        }

        private void OnDestroy()
        {
            if (_opponentBoard != null)
                _opponentBoard.Events.Published -= OnOpponentEvent;
        }

        private void OnOpponentEvent(IGameEvent gameEvent) => Refresh();

        private void BuildIndicatorsIfNeeded()
        {
            if (_indicators != null)
                return;

            _indicators = new SpriteRenderer[OrderedSuits.Length];
            _fullColors = new Color[OrderedSuits.Length];

            for (int i = 0; i < OrderedSuits.Length; i++)
            {
                Vector2 slotPosition = startPosition + Vector2.right * (i * spacingX);

                // Takımın kendi rengi (özellikle koyu temalarda) soluk haldeyken arka planla neredeyse
                // ayırt edilemeyebiliyor; her zaman görünen açık renkli bir "yuva" arkada duruyor.
                if (cardTheme != null && cardTheme.baseImage != null)
                {
                    var slotGo = new GameObject($"OpponentSlot_{OrderedSuits[i]}");
                    slotGo.transform.SetParent(transform, worldPositionStays: false);
                    slotGo.transform.localPosition = slotPosition;
                    var slotRenderer = slotGo.AddComponent<SpriteRenderer>();
                    slotRenderer.sprite = cardTheme.baseImage;
                    slotRenderer.color = slotBackgroundColor;
                    slotRenderer.sortingOrder = 0;
                    slotGo.transform.localScale = CardView.ComputeFitScale(cardTheme.baseImage, slotSize) * Vector3.one;
                }

                var go = new GameObject($"OpponentSuit_{OrderedSuits[i]}");
                go.transform.SetParent(transform, worldPositionStays: false);
                go.transform.localPosition = slotPosition;

                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 1;
                var suitEntry = cardTheme.GetSuit(ToUVegasSuit(OrderedSuits[i]));
                if (suitEntry.HasValue)
                {
                    renderer.sprite = suitEntry.Value.image;
                    _fullColors[i] = suitEntry.Value.color;
                    go.transform.localScale = CardView.ComputeFitScale(renderer.sprite, iconSize) * Vector3.one;
                }

                _indicators[i] = renderer;
            }
        }

        private void Refresh()
        {
            if (_indicators == null)
                return;

            for (int i = 0; i < OrderedSuits.Length; i++)
            {
                bool started = !_opponentBoard.FoundationFor(OrderedSuits[i]).IsEmpty;
                Color color = _fullColors[i];
                color.a = started ? 1f : notStartedAlpha;
                _indicators[i].color = color;
            }
        }

        private static UVegasCard.Suit ToUVegasSuit(Suit suit) => suit switch
        {
            Suit.Hearts => UVegasCard.Suit.Hearts,
            Suit.Diamonds => UVegasCard.Suit.Diamonds,
            Suit.Clubs => UVegasCard.Suit.Clubs,
            Suit.Spades => UVegasCard.Suit.Spades,
            _ => UVegasCard.Suit.Hidden
        };
    }
}
