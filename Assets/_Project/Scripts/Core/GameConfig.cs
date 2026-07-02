using UnityEngine;

namespace StuntPig.Core.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "StuntPig/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Sub-Configs")]
        [SerializeField] private StuntConfig _stuntConfig;
        [SerializeField] private ScoreConfig _scoreConfig;
        [SerializeField] private RecoveryConfig _recoveryConfig;
        [SerializeField] private ChaosConfig _chaosConfig;

        [Header("Timing")]
        [SerializeField] private float _stuntTimeout = 5f;
        [SerializeField] private float _resultDisplayDuration = 1.5f;

        [Header("Sequencer")]
        [SerializeField] private bool _enableStuntSequencer;
        [SerializeField] private string _defaultSequencerStuntId = "STUNT_KICKFLIP_01";

        public StuntConfig StuntConfig => _stuntConfig;
        public ScoreConfig ScoreConfig => _scoreConfig;
        public RecoveryConfig RecoveryConfig => _recoveryConfig;
        public ChaosConfig ChaosConfig => _chaosConfig;
        public float StuntTimeout => _stuntTimeout;
        public float ResultDisplayDuration => _resultDisplayDuration;
        public bool EnableStuntSequencer => _enableStuntSequencer;
        public string DefaultSequencerStuntId => _defaultSequencerStuntId;

        public void EnsureRuntimeDefaults()
        {
            if (_stuntConfig == null)
            {
                _stuntConfig = CreateInstance<StuntConfig>();
            }

            if (_scoreConfig == null)
            {
                _scoreConfig = CreateInstance<ScoreConfig>();
            }

            if (_recoveryConfig == null)
            {
                _recoveryConfig = CreateInstance<RecoveryConfig>();
            }

            if (_chaosConfig == null)
            {
                _chaosConfig = CreateInstance<ChaosConfig>();
            }
        }
    }

    [CreateAssetMenu(fileName = "StuntConfig", menuName = "StuntPig/Stunt Config")]
    public sealed class StuntConfig : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)] private float _successAccuracyThreshold = 0.7f;
        [SerializeField, Range(0f, 1f)] private float _luckySaveChance = 0.15f;
        [SerializeField, Range(0f, 0.5f)] private float _nearMissAccuracyBand = 0.08f;

        public float SuccessAccuracyThreshold => _successAccuracyThreshold;
        public float LuckySaveChance => _luckySaveChance;
        public float NearMissAccuracyBand => _nearMissAccuracyBand;
    }

    [CreateAssetMenu(fileName = "ScoreConfig", menuName = "StuntPig/Score Config")]
    public sealed class ScoreConfig : ScriptableObject
    {
        [SerializeField] private int _successBaseScore = 100;
        [SerializeField] private float _accuracyBonusMultiplier = 50f;
        [SerializeField] private float _partialSuccessMultiplier = 25f;
        [SerializeField] private int _luckySaveScore = 50;
        [SerializeField] private int _nearMissBaseScore = 10;
        [SerializeField] private int _miracleRecoveryScore = 25;
        [SerializeField] private float _gestureQualityMultiplier = 1f;
        [SerializeField] private float _luckyModifierMultiplier;
        [SerializeField] private float _chaosScoreMultiplier = 1f;
        [SerializeField] private float _recoveryBonusMultiplier = 1f;
        [SerializeField] private float _comboStep = 0.1f;
        [SerializeField] private float _maxComboMultiplier = 2f;

        public int SuccessBaseScore
        {
            get => _successBaseScore;
            set => _successBaseScore = value;
        }

        public float AccuracyBonusMultiplier
        {
            get => _accuracyBonusMultiplier;
            set => _accuracyBonusMultiplier = value;
        }

        public float PartialSuccessMultiplier
        {
            get => _partialSuccessMultiplier;
            set => _partialSuccessMultiplier = value;
        }

        public int LuckySaveScore
        {
            get => _luckySaveScore;
            set => _luckySaveScore = value;
        }

        public int NearMissBaseScore
        {
            get => _nearMissBaseScore;
            set => _nearMissBaseScore = value;
        }

        public int MiracleRecoveryScore
        {
            get => _miracleRecoveryScore;
            set => _miracleRecoveryScore = value;
        }

        public float GestureQualityMultiplier
        {
            get => _gestureQualityMultiplier;
            set => _gestureQualityMultiplier = Mathf.Max(0f, value);
        }

        public float LuckyModifierMultiplier
        {
            get => _luckyModifierMultiplier;
            set => _luckyModifierMultiplier = Mathf.Max(0f, value);
        }

        public float ChaosScoreMultiplier
        {
            get => _chaosScoreMultiplier;
            set => _chaosScoreMultiplier = Mathf.Max(0f, value);
        }

        public float RecoveryBonusMultiplier
        {
            get => _recoveryBonusMultiplier;
            set => _recoveryBonusMultiplier = Mathf.Max(0f, value);
        }

        public float ComboStep
        {
            get => _comboStep;
            set => _comboStep = Mathf.Max(0f, value);
        }

        public float MaxComboMultiplier
        {
            get => _maxComboMultiplier;
            set => _maxComboMultiplier = Mathf.Max(1f, value);
        }
    }

    [CreateAssetMenu(fileName = "RecoveryConfig", menuName = "StuntPig/Recovery Config")]
    public sealed class RecoveryConfig : ScriptableObject
    {
        [SerializeField] private float _defaultRecoveryDuration = 3f;
        [SerializeField] private float _minRecoveryDuration = 0.5f;
        [SerializeField] private float _maxRecoveryDuration = 10f;
        [SerializeField] private float _exerciseReductionAmount = 1f;
        [SerializeField] private float _successStreakReductionPerCombo = 0.05f;
        [SerializeField] private float _failStreakPenaltyPerFail = 0.15f;
        [SerializeField] private float _miracleRecoveryReduction = 1.5f;
        [SerializeField] private float _tickInterval = 0.25f;

        public float DefaultRecoveryDuration
        {
            get => _defaultRecoveryDuration;
            set => _defaultRecoveryDuration = value;
        }

        public float MinRecoveryDuration
        {
            get => _minRecoveryDuration;
            set => _minRecoveryDuration = value;
        }

        public float MaxRecoveryDuration
        {
            get => _maxRecoveryDuration;
            set => _maxRecoveryDuration = Mathf.Max(_minRecoveryDuration, value);
        }

        public float ExerciseReductionAmount
        {
            get => _exerciseReductionAmount;
            set => _exerciseReductionAmount = Mathf.Max(0f, value);
        }

        public float SuccessStreakReductionPerCombo
        {
            get => _successStreakReductionPerCombo;
            set => _successStreakReductionPerCombo = Mathf.Max(0f, value);
        }

        public float FailStreakPenaltyPerFail
        {
            get => _failStreakPenaltyPerFail;
            set => _failStreakPenaltyPerFail = Mathf.Max(0f, value);
        }

        public float MiracleRecoveryReduction
        {
            get => _miracleRecoveryReduction;
            set => _miracleRecoveryReduction = Mathf.Max(0f, value);
        }

        public float TickInterval
        {
            get => _tickInterval;
            set => _tickInterval = value;
        }

        public float ClampDuration(float duration)
        {
            return Mathf.Clamp(duration, _minRecoveryDuration, _maxRecoveryDuration);
        }
    }

    [CreateAssetMenu(fileName = "ChaosConfig", menuName = "StuntPig/Chaos Config")]
    public sealed class ChaosConfig : ScriptableObject
    {
        [SerializeField] private bool _enabled = true;
        [SerializeField] private int _baseChaos = 5;
        [SerializeField] private float _riskyMovementWeight = 20f;
        [SerializeField] private float _luckyRecoveryWeight = 25f;
        [SerializeField] private float _ridiculousSaveWeight = 30f;
        [SerializeField] private float _absurdOutcomeWeight = 15f;
        [SerializeField] private float _chaosMultiplier = 1f;
        [SerializeField, Range(0f, 1f)] private float _chaosChance = 0.2f;
        [SerializeField] private bool _canTriggerOnFail = true;

        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        public int BaseChaos
        {
            get => _baseChaos;
            set => _baseChaos = Mathf.Max(0, value);
        }

        public float RiskyMovementWeight
        {
            get => _riskyMovementWeight;
            set => _riskyMovementWeight = Mathf.Max(0f, value);
        }

        public float LuckyRecoveryWeight
        {
            get => _luckyRecoveryWeight;
            set => _luckyRecoveryWeight = Mathf.Max(0f, value);
        }

        public float RidiculousSaveWeight
        {
            get => _ridiculousSaveWeight;
            set => _ridiculousSaveWeight = Mathf.Max(0f, value);
        }

        public float AbsurdOutcomeWeight
        {
            get => _absurdOutcomeWeight;
            set => _absurdOutcomeWeight = Mathf.Max(0f, value);
        }

        public float ChaosMultiplier
        {
            get => _chaosMultiplier;
            set => _chaosMultiplier = Mathf.Max(0f, value);
        }

        public float ChaosChance
        {
            get => _chaosChance;
            set => _chaosChance = Mathf.Clamp01(value);
        }

        public bool CanTriggerOnFail
        {
            get => _canTriggerOnFail;
            set => _canTriggerOnFail = value;
        }
    }
}
