using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Events;
using UnityEngine;
using UVegasCard = uVegas.Core.Cards;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Yetenek elindeki kartları gösterir. AttachAbilityCommand ile bir foundation'a
    /// sürüklenip/dokunulup takılabilirler (bkz. GameController).
    /// </summary>
    public sealed class AbilityHandView : MonoBehaviour
    {
        [SerializeField] private UVegasCard.CardTheme cardTheme;
        [SerializeField] private AbilityArt abilityArt;
        [SerializeField] private Vector2 startPosition = new Vector2(-0.75f, -3.6f);
        [SerializeField] private float spacingX = 1.15f;
        [SerializeField] private Vector2 cardSize = new Vector2(1f, 1.4f);

        private PlayerBoard _board;
        private float? _cardFitScale;

        private float CardFitScale => _cardFitScale ??= CardView.ComputeFitScale(cardTheme, cardSize);

        public void Bind(PlayerBoard board)
        {
            if (_board != null)
                _board.Events.Published -= OnBoardEvent;

            _board = board;
            _board.Events.Published += OnBoardEvent;
            Rebuild();
        }

        private void OnDestroy()
        {
            if (_board != null)
                _board.Events.Published -= OnBoardEvent;
        }

        private void OnBoardEvent(IGameEvent gameEvent) => Rebuild();

        private void Rebuild()
        {
            Clear();

            var cards = _board.AbilityHand.Cards;
            for (int i = 0; i < cards.Count; i++)
            {
                var go = new GameObject($"AbilityHand_{cards[i]}");
                go.transform.SetParent(transform, worldPositionStays: false);
                go.transform.localPosition = startPosition + Vector2.right * (i * spacingX);

                var collider = go.AddComponent<BoxCollider2D>();
                collider.size = cardSize / CardFitScale;

                var view = go.AddComponent<CardView>();
                view.Bind(cards[i], cardTheme, new PileLocation(PileKind.AbilityHand, i), sortingOrder: 0, cardSize, abilityArt);
            }
        }

        /// <summary>
        /// Önceki tüm kart görsellerini yok eder. Bookkeeping listesi yerine doğrudan child'ları
        /// temizliyoruz (bkz. BoardView.Clear — aynı "hayalet nesne" riskine karşı).
        /// </summary>
        private void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }
    }
}
