using StuntPig.Core.Core;
using UnityEngine;

namespace StuntPig.Core
{
    [CreateAssetMenu(
        fileName = "TuningProfile",
        menuName = "StuntPig/Systems Builder/Tuning Profile",
        order = 1)]
    public sealed class TuningProfile : ScriptableObject
    {
        [SerializeField] private ScoreConfig scoreConfig;
        [SerializeField] private LuckyEngineConfig luckyConfig;
        [SerializeField] private RecoveryConfig recoveryConfig;
        [SerializeField] private ChaosConfig chaosConfig;
        [SerializeField] private CooldownConfig cooldownConfig;

        public ScoreConfig ScoreConfig => scoreConfig;
        public LuckyEngineConfig LuckyConfig => luckyConfig;
        public RecoveryConfig RecoveryConfig => recoveryConfig;
        public ChaosConfig ChaosConfig => chaosConfig;
        public CooldownConfig CooldownConfig => cooldownConfig;
    }
}
