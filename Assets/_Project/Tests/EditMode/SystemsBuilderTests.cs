#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Core.Scoring;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Tests.EditMode
{
    public sealed class SystemsBuilderTests
    {
        [Test]
        public void ScoreBreakdownReportsMultiplierUsedAndAfter()
        {
            var scoreConfig = ScriptableObject.CreateInstance<ScoreConfig>();
            scoreConfig.ComboStep = 0.1f;
            var calculator = new ScoreCalculator(scoreConfig);

            var first = calculator.CalculateDetailed(new ScoreCalculationContext(StuntOutcome.Success, 1f));
            var second = calculator.CalculateDetailed(new ScoreCalculationContext(StuntOutcome.Success, 1f));

            Assert.AreEqual(1f, first.ComboMultiplierUsed);
            Assert.AreEqual(1.1f, first.ComboMultiplierAfter, 0.001f);
            Assert.AreEqual(1.1f, second.ComboMultiplierUsed, 0.001f);
        }

        [Test]
        public void LuckyChanceIncreasesForNearMissAndFailStreak()
        {
            var config = ScriptableObject.CreateInstance<LuckyEngineConfig>();
            config.BaseChance = 0.1f;
            config.NearMissChanceBonus = 0.2f;
            config.FailStreakBonusPerFail = 0.05f;
            config.MaxLuckyChance = 1f;
            var engine = new LuckyEngine(config, new System.Random(1));

            var baseChance = engine.CalculateChance(new LuckyRollContext());
            var boostedChance = engine.CalculateChance(new LuckyRollContext(isNearMiss: true, failStreak: 2));

            Assert.Greater(boostedChance, baseChance);
        }

        [Test]
        public void BalanceSimulationProducesReadableReport()
        {
            var gameConfig = ScriptableObject.CreateInstance<GameConfig>();
            gameConfig.EnsureRuntimeDefaults();

            var report = BalanceSimulationRunner.RunToReport(
                gameConfig,
                gameConfig.ScoreConfig,
                gameConfig.ChaosConfig,
                0.15f,
                25,
                42);

            StringAssert.Contains("Average score", report);
            StringAssert.Contains("Average chaos", report);
            StringAssert.Contains("Lucky frequency", report);
        }
    }
}
#endif
