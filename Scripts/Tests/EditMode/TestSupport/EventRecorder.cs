using System.Collections.Generic;
using System.Linq;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Events;

namespace DoubleSolitaire.Core.Tests.EditMode.TestSupport
{
    /// <summary>Testlerde bir board'un EventBus'ını dinleyip yayınlanan olayları biriktirir.</summary>
    internal sealed class EventRecorder
    {
        private readonly List<IGameEvent> _events = new List<IGameEvent>();

        public EventRecorder(PlayerBoard board)
        {
            board.Events.Published += _events.Add;
        }

        public IReadOnlyList<IGameEvent> All => _events;

        public IEnumerable<T> OfType<T>() where T : IGameEvent => _events.OfType<T>();
    }
}
