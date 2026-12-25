using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Randomness;

namespace DoubleSolitaire.Core.Commands
{
    /// <summary>Bir saldırı komutunun ihtiyaç duyduğu her şey: iki taraf, dışarıdan verilen zaman ve rastgelelik.</summary>
    public readonly struct AttackContext
    {
        public PlayerBoard Attacker { get; }
        public PlayerBoard Defender { get; }
        public double Now { get; }
        public IRandom Random { get; }

        public AttackContext(PlayerBoard attacker, PlayerBoard defender, double now, IRandom random)
        {
            Attacker = attacker;
            Defender = defender;
            Now = now;
            Random = random;
        }
    }
}
