using StuntPig.Core.Events;

namespace StuntPig.Core.Core
{
    /// <summary>
    /// Tracks chaos separately from score so future leaderboards can rank different kinds of play.
    /// </summary>
    public sealed class ChaosService
    {
        private readonly EventBus _eventBus;
        private int _chaos;

        public int Chaos => _chaos;

        public ChaosService(EventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public int ApplyAward(int amount)
        {
            if (amount == 0)
            {
                _eventBus.Publish(new ChaosChangedEvent(_chaos, _chaos, 0));
                return _chaos;
            }

            var previous = _chaos;
            _chaos += amount;
            _eventBus.Publish(new ChaosChangedEvent(previous, _chaos, amount));
            return _chaos;
        }

        public void Reset()
        {
            if (_chaos == 0)
            {
                return;
            }

            var previous = _chaos;
            _chaos = 0;
            _eventBus.Publish(new ChaosChangedEvent(previous, _chaos, -previous));
        }
    }
}
