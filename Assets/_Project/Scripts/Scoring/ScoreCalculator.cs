using System;
using StuntPig.Core.Core;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Scoring
{
    /// <summary>
    /// Computes stunt awards from outcome, combo, and chaos placeholders.
    /// </summary>
    public sealed class ScoreCalculator : IScoreProvider
    {
        private readonly ScoreConfig _config;
        private readonly ComboTracker _comboTracker;
        private readonly ChaosScoreCalculator _chaosCalculator;

        public ScoreCalculator(
            ScoreConfig config,
            ComboTracker comboTracker = null,
            ChaosScoreCalculator chaosCalculator = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _comboTracker = comboTracker ?? new ComboTracker(config);
            _chaosCalculator = chaosCalculator ?? new ChaosScoreCalculator();
        }

        public ComboTracker ComboTracker => _comboTracker;

        public ScoreConfig Config => _config;

        public ChaosScoreCalculator ChaosCalculator => _chaosCalculator;

        public float ComboMultiplier => _comboTracker.Multiplier;

        public int CalculateChaos(ChaosCalculationContext context)
        {
            return _chaosCalculator.Calculate(context);
        }

        public int Calculate(StuntOutcome outcome, float accuracy = 0f)
        {
            return CalculateDetailed(new ScoreCalculationContext(outcome, accuracy)).TotalScore;
        }

        public ScoreBreakdown CalculateDetailed(ScoreCalculationContext context)
        {
            var comboBefore = _comboTracker.Multiplier;
            var baseScore = GetBaseScore(context.Outcome, context.Accuracy);
            var gestureQualityScore = (int)Math.Round(
                baseScore * context.GestureQuality * _config.GestureQualityMultiplier);
            var luckyModifierScore = context.LuckyTriggered
                ? (int)Math.Round(_config.LuckySaveScore * _config.LuckyModifierMultiplier)
                : 0;
            var recoveryBonusScore = context.MiracleRecoveryTriggered
                ? (int)Math.Round(_config.MiracleRecoveryScore * _config.RecoveryBonusMultiplier)
                : 0;
            var nearMissScore = context.NearMiss ? _config.NearMissBaseScore : 0;
            var chaosScore = (int)Math.Round(context.ChaosScore * _config.ChaosScoreMultiplier);
            var subtotal = baseScore + gestureQualityScore + luckyModifierScore + recoveryBonusScore + nearMissScore + chaosScore;
            var total = (int)Math.Round(subtotal * comboBefore);

            _comboTracker.RegisterOutcome(context.Outcome);

            return new ScoreBreakdown(
                baseScore,
                gestureQualityScore,
                luckyModifierScore,
                recoveryBonusScore,
                chaosScore,
                nearMissScore,
                comboBefore,
                _comboTracker.Multiplier,
                total);
        }

        private int GetBaseScore(StuntOutcome outcome, float accuracy)
        {
            if (outcome == StuntOutcome.Success)
            {
                var baseScore = _config.SuccessBaseScore;
                var bonus = (int)(accuracy * _config.AccuracyBonusMultiplier);
                return baseScore + bonus;
            }

            if (outcome == StuntOutcome.LuckySave)
            {
                return _config.LuckySaveScore;
            }

            if (accuracy > 0f)
            {
                return (int)(accuracy * _config.PartialSuccessMultiplier);
            }

            return 0;
        }
    }

    public readonly struct ScoreCalculationContext
    {
        public StuntOutcome Outcome { get; }
        public float Accuracy { get; }
        public float GestureQuality { get; }
        public bool LuckyTriggered { get; }
        public bool MiracleRecoveryTriggered { get; }
        public bool NearMiss { get; }
        public int ChaosScore { get; }

        public ScoreCalculationContext(
            StuntOutcome outcome,
            float accuracy = 0f,
            float gestureQuality = 0f,
            bool luckyTriggered = false,
            bool miracleRecoveryTriggered = false,
            bool nearMiss = false,
            int chaosScore = 0)
        {
            Outcome = outcome;
            Accuracy = Math.Clamp(accuracy, 0f, 1f);
            GestureQuality = Math.Clamp(gestureQuality, 0f, 1f);
            LuckyTriggered = luckyTriggered;
            MiracleRecoveryTriggered = miracleRecoveryTriggered;
            NearMiss = nearMiss;
            ChaosScore = Math.Max(0, chaosScore);
        }
    }

    public readonly struct ScoreBreakdown
    {
        public int BaseScore { get; }
        public int GestureQualityScore { get; }
        public int LuckyModifierScore { get; }
        public int RecoveryBonusScore { get; }
        public int ChaosScore { get; }
        public int NearMissScore { get; }
        public float ComboMultiplierUsed { get; }
        public float ComboMultiplierAfter { get; }
        public int TotalScore { get; }

        public ScoreBreakdown(
            int baseScore,
            int gestureQualityScore,
            int luckyModifierScore,
            int recoveryBonusScore,
            int chaosScore,
            int nearMissScore,
            float comboMultiplierUsed,
            float comboMultiplierAfter,
            int totalScore)
        {
            BaseScore = baseScore;
            GestureQualityScore = gestureQualityScore;
            LuckyModifierScore = luckyModifierScore;
            RecoveryBonusScore = recoveryBonusScore;
            ChaosScore = chaosScore;
            NearMissScore = nearMissScore;
            ComboMultiplierUsed = comboMultiplierUsed;
            ComboMultiplierAfter = comboMultiplierAfter;
            TotalScore = totalScore;
        }

        public override string ToString()
        {
            return $"base={BaseScore}, quality={GestureQualityScore}, lucky={LuckyModifierScore}, " +
                $"recovery={RecoveryBonusScore}, chaos={ChaosScore}, nearMiss={NearMissScore}, " +
                $"combo=x{ComboMultiplierUsed:0.00}, total={TotalScore}";
        }
    }
}
