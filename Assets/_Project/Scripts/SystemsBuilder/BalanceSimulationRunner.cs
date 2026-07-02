using System;
using System.Text;
using StuntPig.Core.Core;
using StuntPig.Core.Scoring;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Core
{
    public static class BalanceSimulationRunner
    {
        public static string RunToReport(
            GameConfig gameConfig,
            ScoreConfig scoreConfig,
            ChaosConfig chaosConfig,
            float luckyChance,
            int attempts,
            int seed)
        {
            attempts = Math.Max(1, attempts);
            var random = new System.Random(seed);
            var scoreCalculator = new ScoreCalculator(
                scoreConfig ?? ScriptableObject.CreateInstance<ScoreConfig>(),
                chaosCalculator: new ChaosScoreCalculator(chaosConfig, random));
            var luckyConfig = ScriptableObject.CreateInstance<LuckyEngineConfig>();
            luckyConfig.BaseChance = luckyChance;
            var luckyEngine = new LuckyEngine(luckyConfig, random);
            var recoveryConfig = gameConfig?.RecoveryConfig;
            var successThreshold = gameConfig?.StuntConfig?.SuccessAccuracyThreshold ?? 0.7f;
            var nearMissBand = gameConfig?.StuntConfig?.NearMissAccuracyBand ?? 0.08f;

            var totalScore = 0;
            var totalChaos = 0;
            var luckyCount = 0;
            var successCount = 0;
            var failCount = 0;
            var nearMissCount = 0;
            var maxCombo = 0;
            var failStreak = 0;
            var totalRecovery = 0f;
            var minRecovery = float.MaxValue;
            var maxRecovery = 0f;

            for (var i = 0; i < attempts; i++)
            {
                var completed = random.NextDouble() > 0.18;
                var accuracy = completed ? SampleTriangular(random, 0.2f, 1f, 0.72f) : 0f;
                var quality = completed ? Mathf.Clamp01(accuracy + SampleRange(random, -0.08f, 0.12f)) : SampleRange(random, 0.05f, 0.35f);
                var intensity = Mathf.Clamp01(SampleTriangular(random, 0.1f, 1f, 0.55f));
                var nearMiss = accuracy > 0f && accuracy < successThreshold && accuracy >= successThreshold - nearMissBand;
                if (nearMiss)
                {
                    nearMissCount++;
                }

                var outcome = completed && accuracy >= successThreshold ? StuntOutcome.Success : StuntOutcome.Fail;
                var luckyRoll = default(LuckyRollResult);
                if (outcome == StuntOutcome.Fail)
                {
                    luckyRoll = luckyEngine.Evaluate(new LuckyRollContext(accuracy, quality, quality, nearMiss, failStreak));
                    if (luckyRoll.Triggered)
                    {
                        outcome = StuntOutcome.LuckySave;
                        luckyCount++;
                    }
                }

                var miracleRoll = outcome != StuntOutcome.Success
                    ? luckyEngine.EvaluateMiracleRecovery(new LuckyRollContext(accuracy, quality, quality, nearMiss, failStreak))
                    : default;
                var chaos = scoreCalculator.CalculateChaos(new ChaosCalculationContext(
                    outcome,
                    quality,
                    intensity,
                    nearMiss,
                    outcome == StuntOutcome.LuckySave,
                    miracleRoll.Triggered));
                var score = scoreCalculator.CalculateDetailed(new ScoreCalculationContext(
                    outcome,
                    accuracy,
                    quality,
                    outcome == StuntOutcome.LuckySave,
                    miracleRoll.Triggered,
                    nearMiss,
                    chaos));

                totalScore += score.TotalScore;
                totalChaos += chaos;
                maxCombo = Math.Max(maxCombo, scoreCalculator.ComboTracker.ComboCount);

                if (outcome == StuntOutcome.Success)
                {
                    successCount++;
                    failStreak = 0;
                }
                else if (outcome == StuntOutcome.LuckySave)
                {
                    failStreak = 0;
                }
                else
                {
                    failCount++;
                    failStreak++;
                }

                var recovery = recoveryConfig?.DefaultRecoveryDuration ?? 3f;
                recovery -= (score.ComboMultiplierAfter - 1f) * (recoveryConfig?.SuccessStreakReductionPerCombo ?? 0.05f);
                recovery += failStreak * (recoveryConfig?.FailStreakPenaltyPerFail ?? 0.15f);
                if (miracleRoll.Triggered)
                {
                    recovery -= recoveryConfig?.MiracleRecoveryReduction ?? 1.5f;
                }

                recovery = recoveryConfig != null
                    ? recoveryConfig.ClampDuration(recovery)
                    : Mathf.Max(0.5f, recovery);
                totalRecovery += recovery;
                minRecovery = Mathf.Min(minRecovery, recovery);
                maxRecovery = Mathf.Max(maxRecovery, recovery);
            }

            var builder = new StringBuilder();
            builder.AppendLine($"Simulation attempts: {attempts}");
            builder.AppendLine($"Average score: {totalScore / (float)attempts:0.0}");
            builder.AppendLine($"Average chaos: {totalChaos / (float)attempts:0.0}");
            builder.AppendLine($"Lucky frequency: {luckyCount / (float)attempts:P1}");
            builder.AppendLine($"Success frequency: {successCount / (float)attempts:P1}");
            builder.AppendLine($"Fail frequency: {failCount / (float)attempts:P1}");
            builder.AppendLine($"Near-miss frequency: {nearMissCount / (float)attempts:P1}");
            builder.AppendLine($"Max combo count: {maxCombo}");
            builder.AppendLine($"Average recovery: {totalRecovery / attempts:0.00}s");
            builder.AppendLine($"Recovery range: {minRecovery:0.00}s - {maxRecovery:0.00}s");
            return builder.ToString();
        }

        private static float SampleTriangular(System.Random random, float min, float max, float mode)
        {
            var u = random.NextDouble();
            var c = (mode - min) / (max - min);
            if (u < c)
            {
                return min + Mathf.Sqrt((float)(u * (max - min) * (mode - min)));
            }

            return max - Mathf.Sqrt((float)((1d - u) * (max - min) * (max - mode)));
        }

        private static float SampleRange(System.Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}
