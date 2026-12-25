using System.Collections.Generic;
using DoubleSolitaire.Core.Board;
using DoubleSolitaire.Core.Events;
using NUnit.Framework;

namespace DoubleSolitaire.Core.Tests.EditMode.Events
{
    public class EventBusTests
    {
        private sealed class FakeEvent : IGameEvent
        {
            public PlayerBoard Owner { get; }
            public FakeEvent(PlayerBoard owner) => Owner = owner;
        }

        [Test]
        public void Publish_NoSubscribers_DoesNotThrow()
        {
            var bus = new EventBus();
            Assert.DoesNotThrow(() => bus.Publish(new FakeEvent(null)));
        }

        [Test]
        public void Publish_InvokesSubscriber_WithSameEvent()
        {
            var bus = new EventBus();
            var board = new PlayerBoard();
            var received = new List<IGameEvent>();
            bus.Published += e => received.Add(e);

            var evt = new FakeEvent(board);
            bus.Publish(evt);

            Assert.AreEqual(1, received.Count);
            Assert.AreSame(evt, received[0]);
        }

        [Test]
        public void Publish_MultipleSubscribers_AllInvoked()
        {
            var bus = new EventBus();
            int count = 0;
            bus.Published += _ => count++;
            bus.Published += _ => count++;

            bus.Publish(new FakeEvent(null));

            Assert.AreEqual(2, count);
        }
    }
}
