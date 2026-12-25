using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Cards;
using DoubleSolitaire.Core.Commands;
using DoubleSolitaire.Core.Randomness;
using UnityEngine;

namespace DoubleSolitaire.DebugTools
{
    /// <summary>
    /// GEÇİCİ demo/inceleme scripti. Core'u (UnityEngine'den bağımsız saf C#) Console'da
    /// görünür kılmak için yazıldı; gerçek görsel katman (Faz 1, Adım 2) gelince kaldırılacak.
    /// </summary>
    public sealed class CoreDemo : MonoBehaviour
    {
        [SerializeField] private int seed = 42;

        private void Start()
        {
            Log("=== Double Solitaire Core Demo ===");
            RunSinglePlayerDealAndDraw();
            Log("");
            RunAttackDemo();
            Log("");
            RunAbilityDemo();
        }

        private void RunSinglePlayerDealAndDraw()
        {
            Log("--- Dağıtım ve çekme (tek oyuncu) ---");

            var random = new SeededRandom(seed);
            var ids = new CardIdGenerator();
            var board = new PlayerBoard();
            board.Deal(DeckFactory.CreateStandardDeck(ids), random);

            for (int i = 0; i < board.Tableaus.Count; i++)
                Log($"Sütun {i + 1}: {board.Tableaus[i].Count} kart, üst kart = {board.Tableaus[i].TopCard}");
            Log($"Stock: {board.Stock.Count} kart");

            int movedToFoundation = 0;
            for (int draw = 0; draw < 24 && !board.Stock.IsEmpty; draw++)
            {
                new DrawFromStockCommand(random).Execute(board);
                Card drawn = board.Waste.TopCard;
                Log($"Çekildi: {drawn}");

                var command = new MoveWasteToFoundationCommand(drawn.Id);
                if (command.Validate(board))
                {
                    command.Execute(board);
                    movedToFoundation++;
                    Log("  -> Toplama alanına kondu.");
                }
            }

            Log($"Sonuç: {movedToFoundation} kart toplama alanına kondu, stock'ta {board.Stock.Count}, waste'te {board.Waste.Count} kart kaldı.");
        }

        private void RunAttackDemo()
        {
            Log("--- Saldırı mekaniği (iki oyuncu) ---");
            const double cooldown = 15;
            var random = new SeededRandom(seed);

            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker, Suit.Hearts, Rank.Seven);
            StackUpTo(defender, Suit.Hearts, Rank.Five);

            var attack = new AttackFoundationCommand(Suit.Hearts, cooldown);

            Log("Saldırı 1 (t=0): saldıran ♥7, savunan ♥5 -> saldıran kazanır, fark=2 (savunan tamamen boşalmaz).");
            attack.Execute(new AttackContext(attacker, defender, now: 0, random));
            Log($"  Savunanın ♥ foundation'ı: {defender.FoundationFor(Suit.Hearts).Count} kart kaldı, stock: {defender.Stock.Count}");

            bool canAttackAgainImmediately = attack.Validate(new AttackContext(attacker, defender, now: 5, random));
            Log($"Saldırı 2 (t=5, cooldown={cooldown}sn): tekrar saldırılabilir mi? {canAttackAgainImmediately} (beklenen: false)");

            bool canAttackAfterCooldown = attack.Validate(new AttackContext(attacker, defender, now: 16, random));
            Log($"Saldırı 3 (t=16): cooldown bitti mi? {canAttackAfterCooldown} (beklenen: true)");
        }

        private void RunAbilityDemo()
        {
            Log("--- Yetenek sistemi (bomba/kalkan) ---");
            const double cooldown = 15;
            var random = new SeededRandom(seed);

            // Kalkan: saldırıyı tamamen engeller.
            var attacker = new PlayerBoard();
            var defender = new PlayerBoard();
            StackUpTo(attacker, Suit.Hearts, Rank.Seven);
            StackUpTo(defender, Suit.Hearts, Rank.Five);

            var shieldCard = Card.CreateAbility(1000, AbilityType.Shield);
            defender.AbilityHand.TryAdd(shieldCard);
            new AttachAbilityCommand(shieldCard.Id, Suit.Hearts).Execute(defender);
            Log("Savunanın ♥ yığınına kalkan takıldı.");

            var attack = new AttackFoundationCommand(Suit.Hearts, cooldown);
            attack.Execute(new AttackContext(attacker, defender, now: 0, random));
            Log($"Saldırı sonrası: savunanın ♥ yığını hâlâ {defender.FoundationFor(Suit.Hearts).Count} kart (beklenen: 5, kalkan kırıldı: {!defender.FoundationFor(Suit.Hearts).HasAbility}).");

            // Bomba: saldıranın tüm yığınını kendi destesine gönderir.
            var attacker2 = new PlayerBoard();
            var defender2 = new PlayerBoard();
            StackUpTo(attacker2, Suit.Hearts, Rank.Three);
            StackUpTo(defender2, Suit.Hearts, Rank.King);

            var bombCard = Card.CreateAbility(1001, AbilityType.Bomb);
            defender2.AbilityHand.TryAdd(bombCard);
            new AttachAbilityCommand(bombCard.Id, Suit.Hearts).Execute(defender2);
            Log("Savunanın ♥ yığınına bomba takıldı (saldırana gizli).");

            attack.Execute(new AttackContext(attacker2, defender2, now: 0, random));
            Log($"Saldırı sonrası: saldıranın ♥ yığını boşaldı mı? {attacker2.FoundationFor(Suit.Hearts).IsEmpty} (beklenen: true), kendi stock'u: {attacker2.Stock.Count} kart.");
            Log($"Savunanın ♥ yığını etkilenmedi: {defender2.FoundationFor(Suit.Hearts).Count} kart (beklenen: 13).");
        }

        private static void StackUpTo(PlayerBoard board, Suit suit, Rank topRank)
        {
            var ids = new CardIdGenerator();
            for (int r = (int)Rank.Ace; r <= (int)topRank; r++)
                board.FoundationFor(suit).AddCard(Card.CreateStandard(ids.Next(), suit, (Rank)r));
        }

        private static void Log(string message) => UnityEngine.Debug.Log(message);
    }
}
