using System;

namespace DoubleSolitaire.Core.Events
{
    /// <summary>Basit, senkron yayın/dinle. Her PlayerBoard kendi EventBus'ına sahiptir.</summary>
    public sealed class EventBus
    {
        public event Action<IGameEvent> Published;

        public void Publish(IGameEvent gameEvent) => Published?.Invoke(gameEvent);
    }
}
