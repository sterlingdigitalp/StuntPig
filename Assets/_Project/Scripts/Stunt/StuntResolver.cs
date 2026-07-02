using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Core.Scoring;

namespace StuntPig.Core.Stunt
{
    /// <summary>
    /// Determines the final stunt outcome from session gesture data.
    /// </summary>
    public sealed class StuntResolver
    {
        private readonly GameConfig _config;
        private readonly LuckyEngine _luckyEngine;
        private readonly ScoreCalculator _scoreCalculator;
        private int _failStreak;

        public StuntResolver(GameConfig config, LuckyEngine luckyEngine, ScoreCalculator scoreCalculator)
        {
            _config = config;
            _luckyEngine = luckyEngine;
            _scoreCalculator = scoreCalculator;
        }

        public StuntResolution Resolve(StuntSession session)
        {
            if (session == null)
            {
                return new StuntResolution(
                    StuntOutcome.Fail,
                    0,
                    0,
                    1f,
                    1f,
                    default,
                    0f,
                    false,
                    false,
                    false,
                    false,
                    _failStreak);
            }

            var successThreshold = _config?.StuntConfig?.SuccessAccuracyThreshold ?? 0.7f;
            var nearMissBand = _config?.StuntConfig?.NearMissAccuracyBand ?? 0.08f;
            var accuracy = session.GestureAccuracy;
            var isNearMiss = accuracy > 0f && accuracy < successThreshold && accuracy >= successThreshold - nearMissBand;
            var luckyContext = new LuckyRollContext(
                accuracy,
                session.GestureConfidence,
                session.GestureQuality,
                isNearMiss,
                _failStreak);
            if (session.GestureFailed)
            {
                var luckyRoll = _luckyEngine?.Evaluate(luckyContext) ?? default;
                if (luckyRoll.Triggered)
                {
                    return BuildResolution(session, StuntOutcome.LuckySave, luckyRoll, isNearMiss);
                }

                return BuildResolution(session, StuntOutcome.Fail, luckyRoll, isNearMiss);
            }

            if (session.GestureCompleted)
            {
                if (accuracy >= successThreshold)
                {
                    return BuildResolution(session, StuntOutcome.Success, default, false);
                }

                var luckyRoll = _luckyEngine?.Evaluate(luckyContext) ?? default;
                if (luckyRoll.Triggered)
                {
                    return BuildResolution(session, StuntOutcome.LuckySave, luckyRoll, isNearMiss);
                }

                return BuildResolution(session, StuntOutcome.Fail, luckyRoll, isNearMiss);
            }

            if (session.HasTimedOut())
            {
                var luckyRoll = _luckyEngine?.Evaluate(luckyContext) ?? default;
                return luckyRoll.Triggered
                    ? BuildResolution(session, StuntOutcome.LuckySave, luckyRoll, isNearMiss)
                    : BuildResolution(session, StuntOutcome.Fail, luckyRoll, isNearMiss);
            }

            return BuildResolution(session, StuntOutcome.Fail, default, isNearMiss);
        }

        private StuntResolution BuildResolution(
            StuntSession session,
            StuntOutcome outcome,
            LuckyRollResult luckyRoll,
            bool isNearMiss)
        {
            var previousFailStreak = _failStreak;
            var miracleRoll = outcome == StuntOutcome.Fail || outcome == StuntOutcome.LuckySave
                ? _luckyEngine?.EvaluateMiracleRecovery(new LuckyRollContext(
                    session.GestureAccuracy,
                    session.GestureConfidence,
                    session.GestureQuality,
                    isNearMiss,
                    previousFailStreak)) ?? default
                : default;
            var luckyTriggered = outcome == StuntOutcome.LuckySave;
            var chaosScore = _scoreCalculator.CalculateChaos(new ChaosCalculationContext(
                outcome,
                session.GestureQuality,
                session.GestureIntensity,
                isNearMiss,
                luckyTriggered,
                miracleRoll.Triggered));
            var breakdown = _scoreCalculator.CalculateDetailed(new ScoreCalculationContext(
                outcome,
                session.GestureAccuracy,
                session.GestureQuality,
                luckyTriggered,
                miracleRoll.Triggered,
                isNearMiss,
                chaosScore));

            if (outcome == StuntOutcome.Fail)
            {
                _failStreak++;
            }
            else
            {
                _failStreak = 0;
            }

            return new StuntResolution(
                outcome,
                breakdown.TotalScore,
                chaosScore,
                breakdown.ComboMultiplierUsed,
                breakdown.ComboMultiplierAfter,
                breakdown,
                luckyRoll.Chance,
                isNearMiss,
                luckyTriggered,
                miracleRoll.Triggered,
                luckyRoll.StreakProtectionTriggered,
                previousFailStreak);
        }
    }

    public readonly struct StuntResolution
    {
        public StuntOutcome Outcome { get; }
        public int ScoreAwarded { get; }
        public int ChaosAwarded { get; }
        public float ComboMultiplier { get; }
        public float ComboMultiplierAfter { get; }
        public ScoreBreakdown ScoreBreakdown { get; }
        public float LuckyChance { get; }
        public bool NearMiss { get; }
        public bool LuckyTriggered { get; }
        public bool MiracleRecoveryTriggered { get; }
        public bool StreakProtectionTriggered { get; }
        public int FailStreak { get; }

        public StuntResolution(
            StuntOutcome outcome,
            int scoreAwarded,
            int chaosAwarded,
            float comboMultiplier,
            float comboMultiplierAfter,
            ScoreBreakdown scoreBreakdown,
            float luckyChance,
            bool nearMiss,
            bool luckyTriggered,
            bool miracleRecoveryTriggered,
            bool streakProtectionTriggered,
            int failStreak)
        {
            Outcome = outcome;
            ScoreAwarded = scoreAwarded;
            ChaosAwarded = chaosAwarded;
            ComboMultiplier = comboMultiplier;
            ComboMultiplierAfter = comboMultiplierAfter;
            ScoreBreakdown = scoreBreakdown;
            LuckyChance = luckyChance;
            NearMiss = nearMiss;
            LuckyTriggered = luckyTriggered;
            MiracleRecoveryTriggered = miracleRecoveryTriggered;
            StreakProtectionTriggered = streakProtectionTriggered;
            FailStreak = failStreak;
        }

        public static StuntResolution Success(int score, float comboMultiplier) =>
            new(StuntOutcome.Success, score, 0, comboMultiplier, comboMultiplier, default, 0f, false, false, false, false, 0);

        public static StuntResolution Fail(int score, float comboMultiplier) =>
            new(StuntOutcome.Fail, score, 0, comboMultiplier, comboMultiplier, default, 0f, false, false, false, false, 0);

        public static StuntResolution LuckySave(int score, float comboMultiplier) =>
            new(StuntOutcome.LuckySave, score, 0, comboMultiplier, comboMultiplier, default, 1f, false, true, false, false, 0);
    }
}
