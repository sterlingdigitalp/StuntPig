using StuntPig.Core.Core;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Scoring
{
    /// <summary>
    /// Placeholder combo multiplier tracker for v0.1.
    /// </summary>
    public sealed class ComboTracker
    {
        private readonly ScoreConfig _config;
        private int _comboCount;

        public ComboTracker(ScoreConfig config)
        {
            _config = config;
        }

        public float Multiplier
        {
            get
            {
                var step = _config != null ? _config.ComboStep : 0.1f;
                var max = _config != null ? _config.MaxComboMultiplier : 2f;
                var multiplier = 1f + (_comboCount * step);
                return multiplier > max ? max : multiplier;
            }
        }

        public int ComboCount => _comboCount;

        public void RegisterOutcome(StuntOutcome outcome)
        {
            if (outcome == StuntOutcome.Fail)
            {
                Reset();
                return;
            }

            _comboCount++;
        }

        public void Reset()
        {
            _comboCount = 0;
        }
    }
}
