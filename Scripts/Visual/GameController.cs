using System.Collections.Generic;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Events;
using DoubleSolitaire.Core.Randomness;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DoubleSolitaire.Visual
{
    /// <summary>
    /// Kendi tahtanın oyun döngüsü: PlayerBoard'u kurar, olayları dinleyip BoardView'ı yeniden
    /// çizer, dokunma/sürükleme girdisini Core komutlarına çevirir. Input için Input System
    /// paketi kullanılır (proje "Active Input Handling: Input System Package" olarak ayarlı).
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private BoardView boardView;
        [SerializeField] private OpponentStripView opponentStripView;
        [SerializeField] private AbilityHandView abilityHandView;
        [SerializeField] private AudioFeedback audioFeedback;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private bool useFixedSeedForTesting = false;
        [SerializeField] private int fixedSeed = 12345;

        private const float TapDistanceThreshold = 0.25f;
        private const float StockTapThreshold = 0.6f; // stock boşken orada kart yok, dokunma alanı daha geniş olmalı
        private const float TopRowMinY = 2.4f; // stock/waste/foundation sırası tableau'nun üstünde

        private static readonly Suit[] OrderedSuits = { Suit.Hearts, Suit.Diamonds, Suit.Clubs, Suit.Spades };

        private PlayerBoard _board;
        private IRandom _random;
        private CardView _draggingView;
        private readonly List<CardView> _draggingGroup = new List<CardView>();
        private readonly List<Vector3> _draggingGroupOffsets = new List<Vector3>();
        private Vector2 _dragStartWorldPos;
        private bool _isDragging;
        private bool _hasBegun;

        /// <summary>
        /// Oyunu kurar: PlayerBoard'u dağıtır, görünümleri bağlar, input dinlemeye başlar.
        /// Otomatik çalışmaz — MainMenuController "Oyna" butonunda çağırır, böylece menü
        /// gösterilirken kartlar hiç oluşturulmamış olur (gizlemeye gerek kalmaz).
        /// </summary>
        public void BeginGame()
        {
            if (worldCamera == null)
                worldCamera = Camera.main;

            // Sabit seed sadece test için; normal oyunda her Play farklı bir dağılım versin diye
            // sadece saat (TickCount) yerine ek bir entropi kaynağıyla (Guid) karıştırılıyor —
            // art arda hızlı Play'lerde TickCount'un birbirine çok yakın çıkıp benzer dağılımlar
            // üretmesini önlemek için.
            _random = useFixedSeedForTesting ? new SeededRandom(fixedSeed) : new SeededRandom();

            const int bombCount = 1;
            const int shieldCount = 2;
            // El kapasitesi, karıştırılan yetenek kartı sayısına eşit: aksi halde yuva dolunca
            // kalan kart sürekli desteye geri döner ve stock hiç tam boşalamaz (elden foundation'a
            // takma arayüzü henüz yok, bu yüzden hiçbir kart elden ayrılmıyor).
            _board = new PlayerBoard(abilityHandCapacity: bombCount + shieldCount);

            var ids = new CardIdGenerator();
            _board.Deal(DeckFactory.CreateStandardDeck(ids), _random);
            var abilityCards = DeckFactory.CreateAbilityCards(ids, bombCount, shieldCount);
            _board.ShuffleAbilityCardsIntoStock(abilityCards, _random);

            _board.Events.Published += OnBoardEvent;
            boardView.Rebuild(_board);

            if (abilityHandView != null)
                abilityHandView.Bind(_board);

            if (opponentStripView != null)
            {
                var opponentBoard = new PlayerBoard();
                var opponentRandom = useFixedSeedForTesting ? new SeededRandom(fixedSeed + 1) : new SeededRandom();
                opponentBoard.Deal(DeckFactory.CreateStandardDeck(new CardIdGenerator()), opponentRandom);
                opponentStripView.Bind(opponentBoard);
            }

            _hasBegun = true;
        }

        private void OnDestroy()
        {
            if (_board != null)
                _board.Events.Published -= OnBoardEvent;
        }

        private void OnBoardEvent(IGameEvent gameEvent) => boardView.Rebuild(_board);

        private void Update()
        {
            if (!_hasBegun)
                return;

            if (!TryGetPointer(out bool pressedThisFrame, out bool releasedThisFrame, out Vector2 screenPos))
                return;

            // Orthographic kamerada ScreenToWorldPoint'in z'si "kameradan uzaklık" demek; dünya z=0
            // düzlemini bulmak için kameranın kendi z'sinin mutlak değerini vermek gerekiyor.
            float distanceToWorldPlane = -worldCamera.transform.position.z;
            Vector2 worldPos = worldCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distanceToWorldPlane));

            if (pressedThisFrame)
                HandlePress(worldPos);
            else if (releasedThisFrame && _isDragging)
                HandleRelease(worldPos);

            if (_isDragging)
            {
                for (int i = 0; i < _draggingGroup.Count; i++)
                    _draggingGroup[i].transform.position = (Vector3)worldPos + _draggingGroupOffsets[i];
            }
        }

        private void HandlePress(Vector2 worldPos)
        {
            CardView view = FindFrontmostCardView(worldPos);

            if (view != null && view.Location.Kind == PileKind.Stock)
            {
                DrawOrRecycle();
                return;
            }

            if (view != null)
            {
                _draggingView = view;
                _dragStartWorldPos = worldPos;
                _isDragging = true;

                BuildDraggingGroup(view);
                for (int i = 0; i < _draggingGroup.Count; i++)
                    _draggingGroup[i].BringToFront(i);
            }
            else if (Vector2.Distance(worldPos, boardView.StockPosition) < StockTapThreshold)
            {
                DrawOrRecycle();
            }
        }

        /// <summary>
        /// Tableau'da bir kartı sürüklemek, üzerindeki kurallı diziyi de (hepsini) birlikte
        /// taşımalı — tek kart görsel olarak ayrılıp diğerleri yerinde kalmamalı. Waste/AbilityHand
        /// kaynaklı sürüklemelerde grup her zaman tek karttan oluşur.
        /// </summary>
        private void BuildDraggingGroup(CardView primary)
        {
            _draggingGroup.Clear();
            _draggingGroupOffsets.Clear();

            if (primary.Location.Kind == PileKind.Tableau)
            {
                foreach (var candidate in boardView.GetComponentsInChildren<CardView>())
                {
                    if (candidate.Location.Kind == PileKind.Tableau
                        && candidate.Location.Index == primary.Location.Index
                        && candidate.StackOrder >= primary.StackOrder)
                    {
                        _draggingGroup.Add(candidate);
                    }
                }
            }
            else
            {
                _draggingGroup.Add(primary);
            }

            // Grup içinde dizideki sırayı (alt->üst) korumak için: BringToFront her karta farklı
            // bir groupIndex ile çağrılacak, bu yüzden liste StackOrder'a göre artan sıralı olmalı.
            _draggingGroup.Sort((a, b) => a.StackOrder.CompareTo(b.StackOrder));

            foreach (var view in _draggingGroup)
                _draggingGroupOffsets.Add(view.transform.position - (Vector3)_dragStartWorldPos);
        }

        private void HandleRelease(Vector2 worldPos)
        {
            _isDragging = false;
            CardView view = _draggingView;
            _draggingView = null;
            if (view == null)
                return;

            bool executed = Vector2.Distance(worldPos, _dragStartWorldPos) < TapDistanceThreshold
                ? TryAutoMove(view.Card, view.Location)
                : TryDropMove(view.Card, view.Location, worldPos);

            if (!executed)
            {
                foreach (var groupView in _draggingGroup)
                    groupView.RestoreSortingOrder();
                boardView.Rebuild(_board); // geçersiz hamle: kartlar görsel olarak eski yerine döner
                audioFeedback?.PlayInvalid();
            }

            _draggingGroup.Clear();
            _draggingGroupOffsets.Clear();
        }

        private void DrawOrRecycle()
        {
            if (!_board.Stock.IsEmpty)
            {
                var draw = new DrawFromStockCommand(_random);
                if (draw.Validate(_board))
                {
                    draw.Execute(_board);
                    audioFeedback?.PlayDraw();
                }
            }
            else
            {
                var recycle = new RecycleWasteCommand();
                if (recycle.Validate(_board))
                {
                    recycle.Execute(_board);
                    audioFeedback?.PlayDraw();
                }
            }
        }

        /// <summary>Tek dokunuş: önce toplama alanını, olmazsa sırayla her sütunu dener.</summary>
        private bool TryAutoMove(Card card, PileLocation source)
        {
            if (source.Kind == PileKind.AbilityHand)
            {
                foreach (var suit in OrderedSuits)
                {
                    if (TryExecute(new AttachAbilityCommand(card.Id, suit)))
                        return true;
                }
                return false;
            }

            ICommand foundationCommand = BuildFoundationCommand(card, source);
            if (TryExecute(foundationCommand))
                return true;

            for (int column = 0; column < PlayerBoard.TableauCount; column++)
            {
                ICommand tableauCommand = BuildTableauCommand(card, source, column);
                if (TryExecute(tableauCommand))
                    return true;
            }

            return false;
        }

        private bool TryDropMove(Card card, PileLocation source, Vector2 dropWorldPos)
        {
            if (source.Kind == PileKind.AbilityHand)
            {
                int suitIndex = FindNearestFoundationSuitIndex(dropWorldPos);
                return TryExecute(new AttachAbilityCommand(card.Id, OrderedSuits[suitIndex]));
            }

            if (dropWorldPos.y >= TopRowMinY)
                return TryExecute(BuildFoundationCommand(card, source));

            int column = FindNearestTableauColumn(dropWorldPos);
            return TryExecute(BuildTableauCommand(card, source, column));
        }

        private static ICommand BuildFoundationCommand(Card card, PileLocation source) => source.Kind switch
        {
            PileKind.Waste => new MoveWasteToFoundationCommand(card.Id),
            PileKind.Tableau => new MoveTableauToFoundationCommand(source.Index, card.Id),
            _ => null
        };

        private static ICommand BuildTableauCommand(Card card, PileLocation source, int targetColumn) => source.Kind switch
        {
            PileKind.Waste => new MoveWasteToTableauCommand(card.Id, targetColumn),
            PileKind.Tableau when source.Index != targetColumn =>
                new MoveTableauToTableauCommand(source.Index, card.Id, targetColumn),
            _ => null
        };

        private bool TryExecute(ICommand command)
        {
            if (command == null || !command.Validate(_board))
                return false;

            command.Execute(_board);
            audioFeedback?.PlayMove();
            return true;
        }

        /// <summary>
        /// Bir noktada birden fazla kart collider'ı üst üste binebilir (kartlar kısmen örtüşerek
        /// dizili); Physics2D.OverlapPoint bunlardan rastgele birini döndürür. Render sırası en
        /// yüksek (en önde, en üstteki) kartı seçmemiz gerekiyor ki alttaki kapalı kartlara
        /// tıklanamasın.
        /// </summary>
        private static CardView FindFrontmostCardView(Vector2 worldPos)
        {
            var hits = Physics2D.OverlapPointAll(worldPos);
            CardView best = null;
            int bestOrder = int.MinValue;

            foreach (var hit in hits)
            {
                var view = hit.GetComponent<CardView>();
                if (view != null && view.StackOrder > bestOrder)
                {
                    bestOrder = view.StackOrder;
                    best = view;
                }
            }

            return best;
        }

        private int FindNearestFoundationSuitIndex(Vector2 worldPos)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < OrderedSuits.Length; i++)
            {
                float distance = Mathf.Abs(worldPos.x - boardView.FoundationPosition(i).x);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                }
            }
            return best;
        }

        private int FindNearestTableauColumn(Vector2 worldPos)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int column = 0; column < PlayerBoard.TableauCount; column++)
            {
                float distance = Mathf.Abs(worldPos.x - boardView.TableauColumnPosition(column).x);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = column;
                }
            }
            return best;
        }

        private bool TryGetPointer(out bool pressedThisFrame, out bool releasedThisFrame, out Vector2 screenPos)
        {
            if (Touchscreen.current != null)
            {
                var touch = Touchscreen.current.primaryTouch;
                screenPos = touch.position.ReadValue();
                pressedThisFrame = touch.press.wasPressedThisFrame;
                releasedThisFrame = touch.press.wasReleasedThisFrame;
                return true;
            }

            if (Mouse.current != null)
            {
                screenPos = Mouse.current.position.ReadValue();
                pressedThisFrame = Mouse.current.leftButton.wasPressedThisFrame;
                releasedThisFrame = Mouse.current.leftButton.wasReleasedThisFrame;
                return true;
            }

            pressedThisFrame = false;
            releasedThisFrame = false;
            screenPos = default;
            return false;
        }
    }
}
