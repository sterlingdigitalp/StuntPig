using StuntPig.Core.Stunt;
using StuntPig.Core.Core;
using System;

namespace StuntPig.Core.Scoring
{
    /// <summary>
    /// Independent chaos metric hook for risky, absurd, and lucky outcomes.
    /// </summary>
    public sealed class ChaosScoreCalculator
    {
        private readonly ChaosConfig _config;
        private readonly Random _random;

        public ChaosScoreCalculator(ChaosConfig config = null, Random random = null)
        {
            _config = config;
            _random = random ?? new Random();
        }

        public ChaosConfig Config => _config;

        public int Calculate(StuntOutcome outcome)
        {
            return Calculate(new ChaosCalculationContext(outcome));
        }

        public int Calculate(ChaosCalculationContext context)
        {
            if (_config != null && !_config.Enabled)
            {
                return 0;
            }

            var config = _config;
            if (config != null && context.Outcome == StuntOutcome.Fail && !config.CanTriggerOnFail)
            {
                return 0;
            }

            var chance = config?.ChaosChance ?? 0.2f;
            if (_random.NextDouble() > chance && !context.LuckyTriggered && !context.MiracleRecoveryTriggered)
            {
                return 0;
            }

            var baseChaos = config?.BaseChaos ?? 5;
            var risky = context.GestureIntensity * (config?.RiskyMovementWeight ?? 20f);
            var lucky = context.LuckyTriggered ? (config?.LuckyRecoveryWeight ?? 25f) : 0f;
            var miracle = context.MiracleRecoveryTriggered ? (config?.RidiculousSaveWeight ?? 30f) : 0f;
            var absurd = context.NearMiss || context.Outcome == StuntOutcome.Fail
                ? (config?.AbsurdOutcomeWeight ?? 15f) * context.GestureQuality
                : 0f;
            var multiplier = config?.ChaosMultiplier ?? 1f;

            return Math.Max(0, (int)Math.Round((baseChaos + risky + lucky + miracle + absurd) * multiplier));
        }
    }

    public readonly struct ChaosCalculationContext
    {
        public StuntOutcome Outcome { get; }
        public float GestureQuality { get; }
        public float GestureIntensity { get; }
        public bool NearMiss { get; }
        public bool LuckyTriggered { get; }
        public bool MiracleRecoveryTriggered { get; }

        public ChaosCalculationContext(
            StuntOutcome outcome,
            float gestureQuality = 0f,
            float gestureIntensity = 0f,
            bool nearMiss = false,
            bool luckyTriggered = false,
            bool miracleRecoveryTriggered = false)
        {
            Outcome = outcome;
            GestureQuality = Math.Clamp(gestureQuality, 0f, 1f);
            GestureIntensity = Math.Clamp(gestureIntensity, 0f, 1f);
            NearMiss = nearMiss;
            LuckyTriggered = luckyTriggered;
            MiracleRecoveryTriggered = miracleRecoveryTriggered;
        }
    }
}
