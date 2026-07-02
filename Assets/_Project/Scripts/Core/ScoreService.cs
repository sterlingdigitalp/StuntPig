using StuntPig.Core.Events;

namespace StuntPig.Core.Core
{
    /// <summary>
    /// Tracks and mutates the player's score, publishing change events.
    /// </summary>
    public sealed class ScoreService
    {
        private readonly EventBus _eventBus;
        private int _score;

        public int Score => _score;

        public ScoreService(EventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public int ApplyAward(int amount, float comboMultiplier = 1f)
        {
            if (amount == 0)
            {
                _eventBus.Publish(new ScoreChangedEvent(_score, _score, 0, comboMultiplier));
                return _score;
            }

            var previous = _score;
            _score += amount;
            _eventBus.Publish(new ScoreChangedEvent(previous, _score, amount, comboMultiplier));
            return _score;
        }

        public void Reset()
        {
            if (_score == 0)
            {
                return;
            }

            var previous = _score;
            _score = 0;
            _eventBus.Publish(new ScoreChangedEvent(previous, _score, -previous, 1f));
        }
    }
}