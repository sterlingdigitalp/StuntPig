using StuntPig.Contracts.Animation;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Events
{
    public readonly struct GameStateChangedEvent : IGameEvent
    {
        public GameStateType PreviousState { get; }
        public GameStateType NewState { get; }

        public GameStateChangedEvent(GameStateType previousState, GameStateType newState)
        {
            PreviousState = previousState;
            NewState = newState;
        }
    }

    public readonly struct GameInitializedEvent : IGameEvent
    {
    }

    public readonly struct StuntStartRequestedEvent : IGameEvent
    {
        public string StuntId { get; }

        public StuntStartRequestedEvent(string stuntId = null)
        {
            StuntId = stuntId;
        }
    }

    public readonly struct GestureStartedEvent : IGameEvent
    {
        public int GestureId { get; }
        public float Confidence { get; }
        public float Quality { get; }
        public float DurationSeconds { get; }
        public float Intensity { get; }

        public GestureStartedEvent(
            int gestureId,
            float confidence = 1f,
            float quality = 0f,
            float durationSeconds = 0f,
            float intensity = 0f)
        {
            GestureId = gestureId;
            Confidence = confidence;
            Quality = quality;
            DurationSeconds = durationSeconds;
            Intensity = intensity;
        }
    }

    public readonly struct GestureUpdatedEvent : IGameEvent
    {
        public int GestureId { get; }
        public float Progress { get; }
        public float Confidence { get; }
        public float Quality { get; }
        public float DurationSeconds { get; }
        public float Intensity { get; }

        public GestureUpdatedEvent(
            int gestureId,
            float progress,
            float confidence = 1f,
            float quality = 0f,
            float durationSeconds = 0f,
            float intensity = 0f)
        {
            GestureId = gestureId;
            Progress = progress;
            Confidence = confidence;
            Quality = quality;
            DurationSeconds = durationSeconds;
            Intensity = intensity;
        }
    }

    public readonly struct GestureCompletedEvent : IGameEvent
    {
        public int GestureId { get; }
        public float Accuracy { get; }
        public float Confidence { get; }
        public float Quality { get; }
        public float DurationSeconds { get; }
        public float Intensity { get; }

        public GestureCompletedEvent(
            int gestureId,
            float accuracy,
            float confidence = 1f,
            float quality = 0f,
            float durationSeconds = 0f,
            float intensity = 0f)
        {
            GestureId = gestureId;
            Accuracy = accuracy;
            Confidence = confidence;
            Quality = quality;
            DurationSeconds = durationSeconds;
            Intensity = intensity;
        }
    }

    public readonly struct GestureFailedEvent : IGameEvent
    {
        public int GestureId { get; }
        public string Reason { get; }

        public GestureFailedEvent(int gestureId, string reason = null)
        {
            GestureId = gestureId;
            Reason = reason;
        }
    }

    public readonly struct StuntResolvedEvent : IGameEvent
    {
        public StuntOutcome Outcome { get; }
        public int ScoreAwarded { get; }
        public float ComboMultiplier { get; }

        public StuntResolvedEvent(StuntOutcome outcome, int scoreAwarded, float comboMultiplier = 1f)
        {
            Outcome = outcome;
            ScoreAwarded = scoreAwarded;
            ComboMultiplier = comboMultiplier;
        }
    }

    public readonly struct StuntResolutionDetailsEvent : IGameEvent
    {
        public StuntOutcome Outcome { get; }
        public int ScoreAwarded { get; }
        public int ChaosAwarded { get; }
        public float ComboMultiplierUsed { get; }
        public float ComboMultiplierAfter { get; }
        public float GestureConfidence { get; }
        public float GestureQuality { get; }
        public float GestureDuration { get; }
        public float GestureIntensity { get; }
        public float LuckyChance { get; }
        public bool NearMiss { get; }
        public bool LuckyTriggered { get; }
        public bool MiracleRecoveryTriggered { get; }
        public bool StreakProtectionTriggered { get; }
        public int FailStreak { get; }
        public string BreakdownSummary { get; }

        public StuntResolutionDetailsEvent(
            StuntOutcome outcome,
            int scoreAwarded,
            int chaosAwarded,
            float comboMultiplierUsed,
            float comboMultiplierAfter,
            float gestureConfidence,
            float gestureQuality,
            float gestureDuration,
            float gestureIntensity,
            float luckyChance,
            bool nearMiss,
            bool luckyTriggered,
            bool miracleRecoveryTriggered,
            bool streakProtectionTriggered,
            int failStreak,
            string breakdownSummary)
        {
            Outcome = outcome;
            ScoreAwarded = scoreAwarded;
            ChaosAwarded = chaosAwarded;
            ComboMultiplierUsed = comboMultiplierUsed;
            ComboMultiplierAfter = comboMultiplierAfter;
            GestureConfidence = gestureConfidence;
            GestureQuality = gestureQuality;
            GestureDuration = gestureDuration;
            GestureIntensity = gestureIntensity;
            LuckyChance = luckyChance;
            NearMiss = nearMiss;
            LuckyTriggered = luckyTriggered;
            MiracleRecoveryTriggered = miracleRecoveryTriggered;
            StreakProtectionTriggered = streakProtectionTriggered;
            FailStreak = failStreak;
            BreakdownSummary = breakdownSummary;
        }
    }

    public readonly struct ScoreChangedEvent : IGameEvent
    {
        public int PreviousScore { get; }
        public int NewScore { get; }
        public int Delta { get; }
        public float ComboMultiplier { get; }

        public ScoreChangedEvent(int previousScore, int newScore, int delta, float comboMultiplier = 1f)
        {
            PreviousScore = previousScore;
            NewScore = newScore;
            Delta = delta;
            ComboMultiplier = comboMultiplier;
        }
    }

    public readonly struct ChaosChangedEvent : IGameEvent
    {
        public int PreviousChaos { get; }
        public int NewChaos { get; }
        public int Delta { get; }

        public ChaosChangedEvent(int previousChaos, int newChaos, int delta)
        {
            PreviousChaos = previousChaos;
            NewChaos = newChaos;
            Delta = delta;
        }
    }

    public readonly struct ForceLuckySaveRequestedEvent : IGameEvent
    {
    }

    public readonly struct RecoveryTimerStartedEvent : IGameEvent
    {
        public float DurationSeconds { get; }

        public RecoveryTimerStartedEvent(float durationSeconds)
        {
            DurationSeconds = durationSeconds;
        }
    }

    public readonly struct RecoveryTimerTickEvent : IGameEvent
    {
        public float RemainingSeconds { get; }

        public RecoveryTimerTickEvent(float remainingSeconds)
        {
            RemainingSeconds = remainingSeconds;
        }
    }

    public readonly struct RecoveryTimerReducedEvent : IGameEvent
    {
        public float AmountReduced { get; }
        public float RemainingSeconds { get; }

        public RecoveryTimerReducedEvent(float amountReduced, float remainingSeconds)
        {
            AmountReduced = amountReduced;
            RemainingSeconds = remainingSeconds;
        }
    }

    public readonly struct RecoveryTimerExpiredEvent : IGameEvent
    {
    }

    public readonly struct ReduceTimerRequestedEvent : IGameEvent
    {
        public float Amount { get; }

        public ReduceTimerRequestedEvent(float amount)
        {
            Amount = amount;
        }
    }

    public readonly struct ResultShownEvent : IGameEvent
    {
        public StuntOutcome Outcome { get; }

        public ResultShownEvent(StuntOutcome outcome)
        {
            Outcome = outcome;
        }
    }

    public readonly struct ForceResetEvent : IGameEvent
    {
    }

    public readonly struct PigAnimationPhaseEnteredEvent : IGameEvent
    {
        public PigAnimationPhase Phase { get; }
        public PigAnimationPhase PreviousPhase { get; }

        public PigAnimationPhaseEnteredEvent(PigAnimationPhase phase, PigAnimationPhase previousPhase)
        {
            Phase = phase;
            PreviousPhase = previousPhase;
        }
    }

    public readonly struct PigAnimationCueEvent : IGameEvent
    {
        public PigAnimationCueType Cue { get; }
        public float Intensity { get; }

        public PigAnimationCueEvent(PigAnimationCueType cue, float intensity = 1f)
        {
            Cue = cue;
            Intensity = intensity;
        }
    }
}
