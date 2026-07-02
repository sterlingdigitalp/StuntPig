using System;
using UnityEngine;

namespace StuntPig.Core
{
    public sealed class LuckyEngine : ILuckyEvaluator
    {
        private readonly LuckyEngineConfig _config;
        private readonly System.Random _random;
        private bool _forceLucky;

        public LuckyEngine(LuckyEngineConfig config, System.Random random = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _random = random ?? new System.Random();
        }

        public bool ForceLucky
        {
            get => _forceLucky;
            set => _forceLucky = value;
        }

        public float BaseChance
        {
            get => _config.BaseChance;
            set => _config.BaseChance = value;
        }

        public LuckyEngineConfig Config => _config;

        public bool TryLuckySave()
        {
            return Evaluate(new LuckyRollContext()).Triggered;
        }

        public LuckyRollResult Evaluate(LuckyRollContext context)
        {
            if (_forceLucky)
            {
                return new LuckyRollResult(true, 1f, 0f, false, true);
            }

            var chance = CalculateChance(context);
            var roll = _random.NextDouble();
            var triggered = roll < chance;
            var streakProtected = !triggered &&
                context.FailStreak >= _config.StreakProtectionThreshold &&
                _random.NextDouble() < _config.StreakProtectionChance;

            return new LuckyRollResult(triggered || streakProtected, chance, (float)roll, streakProtected, false);
        }

        public float CalculateChance(LuckyRollContext context)
        {
            var chance = _config.BaseChance;

            if (context.IsNearMiss)
            {
                chance += _config.NearMissChanceBonus;
            }

            if (context.GestureQuality >= 0.9f || context.GestureConfidence >= 0.9f)
            {
                chance += _config.ExcellentGestureChanceBonus;
            }

            chance += context.FailStreak * _config.FailStreakBonusPerFail;

            if (context.GestureAccuracy > 0f && context.GestureAccuracy < _config.MinimumAccuracyForLuckySave)
            {
                chance *= 0.5f;
            }

            return Mathf.Clamp(chance, 0f, _config.MaxLuckyChance);
        }

        public LuckyRollResult EvaluateMiracleRecovery(LuckyRollContext context)
        {
            var chance = _config.RecoveryChance;
            if (context.IsNearMiss)
            {
                chance += _config.NearMissChanceBonus * 0.5f;
            }

            chance += context.FailStreak * _config.FailStreakBonusPerFail * 0.5f;
            chance = Mathf.Clamp(chance, 0f, _config.MaxLuckyChance);
            var roll = _random.NextDouble();
            return new LuckyRollResult(roll < chance, chance, (float)roll, false, false);
        }
    }

    public readonly struct LuckyRollContext
    {
        public float GestureAccuracy { get; }
        public float GestureConfidence { get; }
        public float GestureQuality { get; }
        public bool IsNearMiss { get; }
        public int FailStreak { get; }

        public LuckyRollContext(
            float gestureAccuracy = 0f,
            float gestureConfidence = 0f,
            float gestureQuality = 0f,
            bool isNearMiss = false,
            int failStreak = 0)
        {
            GestureAccuracy = Mathf.Clamp01(gestureAccuracy);
            GestureConfidence = Mathf.Clamp01(gestureConfidence);
            GestureQuality = Mathf.Clamp01(gestureQuality);
            IsNearMiss = isNearMiss;
            FailStreak = Mathf.Max(0, failStreak);
        }
    }

    public readonly struct LuckyRollResult
    {
        public bool Triggered { get; }
        public float Chance { get; }
        public float Roll { get; }
        public bool StreakProtectionTriggered { get; }
        public bool Forced { get; }

        public LuckyRollResult(
            bool triggered,
            float chance,
            float roll,
            bool streakProtectionTriggered,
            bool forced)
        {
            Triggered = triggered;
            Chance = chance;
            Roll = roll;
            StreakProtectionTriggered = streakProtectionTriggered;
            Forced = forced;
        }
    }
}
