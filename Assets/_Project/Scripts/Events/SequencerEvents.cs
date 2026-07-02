using StuntPig.Core.Sequencer;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Events
{
    public readonly struct ActStartedEvent : IGameEvent
    {
        public string StuntId { get; }
        public int ActIndex { get; }
        public string ActId { get; }
        public StuntMotionType ExpectedMotion { get; }
        public string AnimationCue { get; }
        public string CameraCue { get; }
        public string AudioCue { get; }
        public float DurationSeconds { get; }

        public ActStartedEvent(
            string stuntId,
            int actIndex,
            string actId,
            StuntMotionType expectedMotion,
            string animationCue,
            string cameraCue,
            string audioCue,
            float durationSeconds)
        {
            StuntId = stuntId;
            ActIndex = actIndex;
            ActId = actId;
            ExpectedMotion = expectedMotion;
            AnimationCue = animationCue;
            CameraCue = cameraCue;
            AudioCue = audioCue;
            DurationSeconds = durationSeconds;
        }
    }

    public readonly struct ActCompletedEvent : IGameEvent
    {
        public string StuntId { get; }
        public int ActIndex { get; }
        public string ActId { get; }
        public float Accuracy { get; }
        public int ScoreDelta { get; }
        public float ElapsedSeconds { get; }

        public ActCompletedEvent(
            string stuntId,
            int actIndex,
            string actId,
            float accuracy,
            int scoreDelta,
            float elapsedSeconds)
        {
            StuntId = stuntId;
            ActIndex = actIndex;
            ActId = actId;
            Accuracy = accuracy;
            ScoreDelta = scoreDelta;
            ElapsedSeconds = elapsedSeconds;
        }
    }

    public readonly struct ActFailedEvent : IGameEvent
    {
        public string StuntId { get; }
        public int ActIndex { get; }
        public string ActId { get; }
        public string Reason { get; }

        public ActFailedEvent(string stuntId, int actIndex, string actId, string reason)
        {
            StuntId = stuntId;
            ActIndex = actIndex;
            ActId = actId;
            Reason = reason;
        }
    }

    public readonly struct ActRecoveredEvent : IGameEvent
    {
        public string StuntId { get; }
        public int ActIndex { get; }
        public string ActId { get; }
        public string Reason { get; }

        public ActRecoveredEvent(string stuntId, int actIndex, string actId, string reason)
        {
            StuntId = stuntId;
            ActIndex = actIndex;
            ActId = actId;
            Reason = reason;
        }
    }

    public readonly struct SequencerLuckyTriggeredEvent : IGameEvent
    {
        public string StuntId { get; }
        public int ActIndex { get; }
        public string ActId { get; }
        public string Reason { get; }

        public SequencerLuckyTriggeredEvent(string stuntId, int actIndex, string actId, string reason)
        {
            StuntId = stuntId;
            ActIndex = actIndex;
            ActId = actId;
            Reason = reason;
        }
    }

    public readonly struct StuntCompletedEvent : IGameEvent
    {
        public string StuntId { get; }
        public float TotalElapsedSeconds { get; }
        public int ActsCompleted { get; }
        public int TotalStyleScore { get; }
        public float FinalAccuracy { get; }

        public StuntCompletedEvent(
            string stuntId,
            float totalElapsedSeconds,
            int actsCompleted,
            int totalStyleScore,
            float finalAccuracy)
        {
            StuntId = stuntId;
            TotalElapsedSeconds = totalElapsedSeconds;
            ActsCompleted = actsCompleted;
            TotalStyleScore = totalStyleScore;
            FinalAccuracy = finalAccuracy;
        }
    }

    public readonly struct StuntFailedEvent : IGameEvent
    {
        public string StuntId { get; }
        public int FailedActIndex { get; }
        public string FailedActId { get; }
        public string Reason { get; }
        public float TotalElapsedSeconds { get; }

        public StuntFailedEvent(
            string stuntId,
            int failedActIndex,
            string failedActId,
            string reason,
            float totalElapsedSeconds)
        {
            StuntId = stuntId;
            FailedActIndex = failedActIndex;
            FailedActId = failedActId;
            Reason = reason;
            TotalElapsedSeconds = totalElapsedSeconds;
        }
    }

    public readonly struct StuntRestartedEvent : IGameEvent
    {
        public string StuntId { get; }
        public string Reason { get; }

        public StuntRestartedEvent(string stuntId, string reason)
        {
            StuntId = stuntId;
            Reason = reason;
        }
    }

    public readonly struct AgainRequestedEvent : IGameEvent
    {
        public string StuntId { get; }

        public AgainRequestedEvent(string stuntId = null)
        {
            StuntId = stuntId;
        }
    }
}