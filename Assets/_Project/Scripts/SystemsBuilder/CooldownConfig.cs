using StuntPig.Core.Core;
using UnityEngine;

namespace StuntPig.Core
{
    [CreateAssetMenu(
        fileName = "CooldownConfig",
        menuName = "StuntPig/Systems Builder/Cooldown Config",
        order = 0)]
    public sealed class CooldownConfig : ScriptableObject
    {
        [SerializeField] private bool overrideRecoveryDuration;
        [SerializeField] private float recoveryDurationOverride = 3f;
        [SerializeField] private bool overrideRecoveryMinDuration;
        [SerializeField] private float recoveryMinDurationOverride = 0.5f;
        [SerializeField] private bool overrideRecoveryMaxDuration;
        [SerializeField] private float recoveryMaxDurationOverride = 10f;
        [SerializeField] private bool overrideExerciseReduction;
        [SerializeField] private float exerciseReductionOverride = 1f;

        public bool OverrideRecoveryDuration => overrideRecoveryDuration;

        public float RecoveryDurationOverride
        {
            get => recoveryDurationOverride;
            set => recoveryDurationOverride = value;
        }

        public bool OverrideRecoveryMinDuration => overrideRecoveryMinDuration;

        public float RecoveryMinDurationOverride
        {
            get => recoveryMinDurationOverride;
            set => recoveryMinDurationOverride = value;
        }

        public bool OverrideRecoveryMaxDuration => overrideRecoveryMaxDuration;

        public float RecoveryMaxDurationOverride
        {
            get => recoveryMaxDurationOverride;
            set => recoveryMaxDurationOverride = value;
        }

        public bool OverrideExerciseReduction => overrideExerciseReduction;

        public float ExerciseReductionOverride
        {
            get => exerciseReductionOverride;
            set => exerciseReductionOverride = value;
        }

        public void ApplyTo(RecoveryConfig target)
        {
            if (target == null)
            {
                return;
            }

            if (overrideRecoveryDuration)
            {
                target.DefaultRecoveryDuration = recoveryDurationOverride;
            }

            if (overrideRecoveryMinDuration)
            {
                target.MinRecoveryDuration = recoveryMinDurationOverride;
            }

            if (overrideRecoveryMaxDuration)
            {
                target.MaxRecoveryDuration = recoveryMaxDurationOverride;
            }

            if (overrideExerciseReduction)
            {
                target.ExerciseReductionAmount = exerciseReductionOverride;
            }
        }
    }
}
