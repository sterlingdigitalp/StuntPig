using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Scoring;
using System.IO;
using UnityEngine;

namespace StuntPig.Core
{
    /// <summary>
    /// Runtime tuning overlay for score, lucky, and recovery systems.
    /// </summary>
    public sealed class SystemsBuilder : MonoBehaviour
    {
        [SerializeField] private GameBootstrap gameBootstrap;
        [SerializeField] private TuningProfile tuningProfile;
        [SerializeField] private bool forceLuckyForDebug;
        [SerializeField] private bool showDebugTuningPanel;
        [SerializeField] private int simulationAttempts = 1000;

        private float defaultLuckyChance;
        private float defaultComboStep;
        private float defaultRecoveryDuration;
        private float defaultGestureQualityMultiplier;
        private float defaultChaosMultiplier;
        private bool defaultsCaptured;
        private string lastSimulationReport;

        public TuningProfile TuningProfile => tuningProfile;

        public bool ShowDebugTuningPanel
        {
            get => showDebugTuningPanel;
            set => showDebugTuningPanel = value;
        }

        private void Awake()
        {
            if (gameBootstrap == null)
            {
                gameBootstrap = GetComponent<GameBootstrap>();
            }
        }

        private void Start()
        {
            ApplyRuntimeTuning();
        }

        [ContextMenu("Apply Runtime Tuning")]
        public void ApplyRuntimeTuning()
        {
            if (gameBootstrap == null || gameBootstrap.Context == null)
            {
                Debug.LogWarning($"{nameof(SystemsBuilder)}: GameBootstrap context is not ready.", this);
                return;
            }

            if (tuningProfile == null)
            {
                CaptureDefaults();
                SetForceLucky(forceLuckyForDebug);
                return;
            }

            ApplyScoreOverrides();
            ApplyLuckyOverrides();
            ApplyRecoveryOverrides();
            ApplyChaosOverrides();
            SetForceLucky(forceLuckyForDebug);
            CaptureDefaults();
        }

        public void ApplyRuntimeTuning(TuningProfile profile)
        {
            tuningProfile = profile;
            ApplyRuntimeTuning();
        }

        public void SetForceLucky(bool enabled)
        {
            forceLuckyForDebug = enabled;

            var context = gameBootstrap != null ? gameBootstrap.Context : null;
            if (context?.LuckyEngine != null)
            {
                context.LuckyEngine.ForceLucky = enabled;
            }
        }

        public void OverrideRecoveryDuration(float duration)
        {
            var recoveryConfig = gameBootstrap?.Context?.Config?.RecoveryConfig;
            if (recoveryConfig != null)
            {
                recoveryConfig.DefaultRecoveryDuration = duration;
            }
        }

        public void OverrideLuckyChance(float chance)
        {
            var luckyEngine = gameBootstrap?.Context?.LuckyEngine;
            if (luckyEngine != null)
            {
                luckyEngine.BaseChance = chance;
            }
        }

        public void OverrideComboStep(float comboStep)
        {
            var scoreConfig = gameBootstrap?.Context?.ScoreCalculator?.Config;
            if (scoreConfig != null)
            {
                scoreConfig.ComboStep = comboStep;
            }
        }

        public void OverrideGestureQualityMultiplier(float multiplier)
        {
            var scoreConfig = gameBootstrap?.Context?.ScoreCalculator?.Config;
            if (scoreConfig != null)
            {
                scoreConfig.GestureQualityMultiplier = multiplier;
            }
        }

        public void OverrideChaosMultiplier(float multiplier)
        {
            var chaosConfig = gameBootstrap?.Context?.ScoreCalculator?.ChaosCalculator?.Config;
            if (chaosConfig != null)
            {
                chaosConfig.ChaosMultiplier = multiplier;
            }
        }

        [ContextMenu("Reset Runtime Tuning Defaults")]
        public void ResetRuntimeTuningDefaults()
        {
            var context = gameBootstrap?.Context;
            if (context == null)
            {
                return;
            }

            context.LuckyEngine.BaseChance = defaultLuckyChance;

            var scoreConfig = context.ScoreCalculator.Config;
            if (scoreConfig != null)
            {
                scoreConfig.ComboStep = defaultComboStep;
                scoreConfig.GestureQualityMultiplier = defaultGestureQualityMultiplier;
            }

            var recoveryConfig = context.Config?.RecoveryConfig;
            if (recoveryConfig != null)
            {
                recoveryConfig.DefaultRecoveryDuration = defaultRecoveryDuration;
            }

            var chaosConfig = context.ScoreCalculator.ChaosCalculator.Config;
            if (chaosConfig != null)
            {
                chaosConfig.ChaosMultiplier = defaultChaosMultiplier;
            }

            SetForceLucky(false);
        }

        [ContextMenu("Run Balance Simulation")]
        public void RunBalanceSimulation()
        {
            var context = gameBootstrap?.Context;
            if (context == null)
            {
                Debug.LogWarning($"{nameof(SystemsBuilder)}: Cannot simulate before bootstrap context exists.", this);
                return;
            }

            lastSimulationReport = BalanceSimulationRunner.RunToReport(
                context.Config,
                context.ScoreCalculator.Config,
                context.ScoreCalculator.ChaosCalculator.Config,
                context.LuckyEngine.BaseChance,
                simulationAttempts,
                1337);
            var reportPath = Path.Combine(Application.persistentDataPath, "stuntpig-systems-simulation.txt");
            File.WriteAllText(reportPath, lastSimulationReport);
            Debug.Log(lastSimulationReport, this);
            Debug.Log($"{nameof(SystemsBuilder)} wrote simulation report to {reportPath}.", this);
        }

        private void OnGUI()
        {
            if (!showDebugTuningPanel)
            {
                return;
            }

            var context = gameBootstrap?.Context;
            if (context == null)
            {
                return;
            }

            var scoreConfig = context.ScoreCalculator.Config;
            var recoveryConfig = context.Config?.RecoveryConfig;
            var chaosConfig = context.ScoreCalculator.ChaosCalculator.Config;

            GUILayout.BeginArea(new Rect(Screen.width - 360f, 16f, 344f, 440f), GUI.skin.box);
            GUILayout.Label("Systems Tuning");
            GUILayout.Label($"State: {context.StateMachine.CurrentStateType}");
            GUILayout.Label($"Score: {context.ScoreService.Score}  Chaos: {context.ChaosService.Chaos}");

            var forceLucky = GUILayout.Toggle(forceLuckyForDebug, "Force Lucky");
            if (forceLucky != forceLuckyForDebug)
            {
                SetForceLucky(forceLucky);
            }

            var lucky = Slider("Lucky %", context.LuckyEngine.BaseChance, 0f, 1f);
            if (!Mathf.Approximately(lucky, context.LuckyEngine.BaseChance))
            {
                OverrideLuckyChance(lucky);
            }

            if (scoreConfig != null)
            {
                var combo = Slider("Combo Step", scoreConfig.ComboStep, 0f, 0.35f);
                if (!Mathf.Approximately(combo, scoreConfig.ComboStep))
                {
                    OverrideComboStep(combo);
                }

                var quality = Slider("Gesture Quality", scoreConfig.GestureQualityMultiplier, 0f, 3f);
                if (!Mathf.Approximately(quality, scoreConfig.GestureQualityMultiplier))
                {
                    OverrideGestureQualityMultiplier(quality);
                }
            }

            if (recoveryConfig != null)
            {
                var recovery = Slider("Recovery", recoveryConfig.DefaultRecoveryDuration, 0f, 10f);
                if (!Mathf.Approximately(recovery, recoveryConfig.DefaultRecoveryDuration))
                {
                    OverrideRecoveryDuration(recovery);
                }
            }

            if (chaosConfig != null)
            {
                var chaos = Slider("Chaos Mult", chaosConfig.ChaosMultiplier, 0f, 3f);
                if (!Mathf.Approximately(chaos, chaosConfig.ChaosMultiplier))
                {
                    OverrideChaosMultiplier(chaos);
                }
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Reset Defaults"))
            {
                ResetRuntimeTuningDefaults();
            }

            if (GUILayout.Button("Sim 1k"))
            {
                RunBalanceSimulation();
            }

            GUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(lastSimulationReport))
            {
                GUILayout.Label(lastSimulationReport);
            }

            GUILayout.EndArea();
        }

        private static float Slider(string label, float value, float min, float max)
        {
            GUILayout.Label($"{label}: {value:0.00}");
            return GUILayout.HorizontalSlider(value, min, max);
        }

        private void ApplyScoreOverrides()
        {
            CopyScoreConfig(tuningProfile.ScoreConfig, gameBootstrap.Context.ScoreCalculator.Config);
        }

        private void ApplyLuckyOverrides()
        {
            CopyLuckyConfig(tuningProfile.LuckyConfig, gameBootstrap.Context.LuckyEngine);
        }

        private void ApplyRecoveryOverrides()
        {
            var recoveryConfig = gameBootstrap.Context.Config?.RecoveryConfig;
            var cooldown = tuningProfile.CooldownConfig;

            CopyRecoveryConfig(tuningProfile.RecoveryConfig, recoveryConfig);

            if (recoveryConfig != null && cooldown != null)
            {
                cooldown.ApplyTo(recoveryConfig);
            }
        }

        private void ApplyChaosOverrides()
        {
            CopyChaosConfig(tuningProfile.ChaosConfig, gameBootstrap.Context.ScoreCalculator.ChaosCalculator.Config);
        }

        private void CaptureDefaults()
        {
            if (defaultsCaptured)
            {
                return;
            }

            var context = gameBootstrap?.Context;
            if (context == null)
            {
                return;
            }

            defaultLuckyChance = context.LuckyEngine.BaseChance;
            defaultComboStep = context.ScoreCalculator.Config?.ComboStep ?? 0.1f;
            defaultRecoveryDuration = context.Config?.RecoveryConfig?.DefaultRecoveryDuration ?? 3f;
            defaultGestureQualityMultiplier = context.ScoreCalculator.Config?.GestureQualityMultiplier ?? 1f;
            defaultChaosMultiplier = context.ScoreCalculator.ChaosCalculator.Config?.ChaosMultiplier ?? 1f;
            defaultsCaptured = true;
        }

        private static void CopyScoreConfig(ScoreConfig source, ScoreConfig target)
        {
            if (source == null || target == null)
            {
                return;
            }

            target.SuccessBaseScore = source.SuccessBaseScore;
            target.AccuracyBonusMultiplier = source.AccuracyBonusMultiplier;
            target.PartialSuccessMultiplier = source.PartialSuccessMultiplier;
            target.LuckySaveScore = source.LuckySaveScore;
            target.NearMissBaseScore = source.NearMissBaseScore;
            target.MiracleRecoveryScore = source.MiracleRecoveryScore;
            target.GestureQualityMultiplier = source.GestureQualityMultiplier;
            target.LuckyModifierMultiplier = source.LuckyModifierMultiplier;
            target.ChaosScoreMultiplier = source.ChaosScoreMultiplier;
            target.RecoveryBonusMultiplier = source.RecoveryBonusMultiplier;
            target.ComboStep = source.ComboStep;
            target.MaxComboMultiplier = source.MaxComboMultiplier;
        }

        private static void CopyLuckyConfig(LuckyEngineConfig source, LuckyEngine target)
        {
            if (source == null || target == null)
            {
                return;
            }

            var targetConfig = target.Config;
            targetConfig.BaseChance = source.BaseChance;
            targetConfig.EpicChance = source.EpicChance;
            targetConfig.DisasterChance = source.DisasterChance;
            targetConfig.RecoveryChance = source.RecoveryChance;
            targetConfig.ChaosChance = source.ChaosChance;
            targetConfig.NearMissChanceBonus = source.NearMissChanceBonus;
            targetConfig.ExcellentGestureChanceBonus = source.ExcellentGestureChanceBonus;
            targetConfig.FailStreakBonusPerFail = source.FailStreakBonusPerFail;
            targetConfig.MaxLuckyChance = source.MaxLuckyChance;
            targetConfig.StreakProtectionThreshold = source.StreakProtectionThreshold;
            targetConfig.StreakProtectionChance = source.StreakProtectionChance;
            targetConfig.MinimumAccuracyForLuckySave = source.MinimumAccuracyForLuckySave;
        }

        private static void CopyRecoveryConfig(RecoveryConfig source, RecoveryConfig target)
        {
            if (source == null || target == null)
            {
                return;
            }

            target.DefaultRecoveryDuration = source.DefaultRecoveryDuration;
            target.MinRecoveryDuration = source.MinRecoveryDuration;
            target.MaxRecoveryDuration = source.MaxRecoveryDuration;
            target.ExerciseReductionAmount = source.ExerciseReductionAmount;
            target.SuccessStreakReductionPerCombo = source.SuccessStreakReductionPerCombo;
            target.FailStreakPenaltyPerFail = source.FailStreakPenaltyPerFail;
            target.MiracleRecoveryReduction = source.MiracleRecoveryReduction;
            target.TickInterval = source.TickInterval;
        }

        private static void CopyChaosConfig(ChaosConfig source, ChaosConfig target)
        {
            if (source == null || target == null)
            {
                return;
            }

            target.Enabled = source.Enabled;
            target.BaseChaos = source.BaseChaos;
            target.RiskyMovementWeight = source.RiskyMovementWeight;
            target.LuckyRecoveryWeight = source.LuckyRecoveryWeight;
            target.RidiculousSaveWeight = source.RidiculousSaveWeight;
            target.AbsurdOutcomeWeight = source.AbsurdOutcomeWeight;
            target.ChaosMultiplier = source.ChaosMultiplier;
            target.ChaosChance = source.ChaosChance;
            target.CanTriggerOnFail = source.CanTriggerOnFail;
        }
    }
}
