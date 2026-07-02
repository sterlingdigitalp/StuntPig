using UnityEngine;

namespace StuntPig.Core
{
    [CreateAssetMenu(
        fileName = "LuckyEngineConfig",
        menuName = "StuntPig/Lucky/Lucky Engine Config",
        order = 0)]
    public sealed class LuckyEngineConfig : ScriptableObject
    {
        [Header("Core Rarity")]
        [SerializeField, Range(0f, 1f)] private float baseChance = 0.25f;
        [SerializeField, Range(0f, 1f)] private float epicChance = 0.05f;
        [SerializeField, Range(0f, 1f)] private float disasterChance = 0.08f;
        [SerializeField, Range(0f, 1f)] private float recoveryChance = 0.1f;
        [SerializeField, Range(0f, 1f)] private float chaosChance = 0.2f;

        [Header("Context Modifiers")]
        [SerializeField, Range(0f, 1f)] private float nearMissChanceBonus = 0.15f;
        [SerializeField, Range(0f, 1f)] private float excellentGestureChanceBonus = 0.05f;
        [SerializeField, Range(0f, 1f)] private float failStreakBonusPerFail = 0.04f;
        [SerializeField, Range(0f, 1f)] private float maxLuckyChance = 0.55f;

        [Header("Protection")]
        [SerializeField] private int streakProtectionThreshold = 3;
        [SerializeField, Range(0f, 1f)] private float streakProtectionChance = 0.35f;
        [SerializeField, Range(0f, 1f)] private float minimumAccuracyForLuckySave = 0.15f;

        public float BaseChance
        {
            get => baseChance;
            set => baseChance = Mathf.Clamp01(value);
        }

        public float EpicChance
        {
            get => epicChance;
            set => epicChance = Mathf.Clamp01(value);
        }

        public float DisasterChance
        {
            get => disasterChance;
            set => disasterChance = Mathf.Clamp01(value);
        }

        public float RecoveryChance
        {
            get => recoveryChance;
            set => recoveryChance = Mathf.Clamp01(value);
        }

        public float ChaosChance
        {
            get => chaosChance;
            set => chaosChance = Mathf.Clamp01(value);
        }

        public float NearMissChanceBonus
        {
            get => nearMissChanceBonus;
            set => nearMissChanceBonus = Mathf.Clamp01(value);
        }

        public float ExcellentGestureChanceBonus
        {
            get => excellentGestureChanceBonus;
            set => excellentGestureChanceBonus = Mathf.Clamp01(value);
        }

        public float FailStreakBonusPerFail
        {
            get => failStreakBonusPerFail;
            set => failStreakBonusPerFail = Mathf.Clamp01(value);
        }

        public float MaxLuckyChance
        {
            get => maxLuckyChance;
            set => maxLuckyChance = Mathf.Clamp01(value);
        }

        public int StreakProtectionThreshold
        {
            get => streakProtectionThreshold;
            set => streakProtectionThreshold = Mathf.Max(0, value);
        }

        public float StreakProtectionChance
        {
            get => streakProtectionChance;
            set => streakProtectionChance = Mathf.Clamp01(value);
        }

        public float MinimumAccuracyForLuckySave
        {
            get => minimumAccuracyForLuckySave;
            set => minimumAccuracyForLuckySave = Mathf.Clamp01(value);
        }
    }
}
