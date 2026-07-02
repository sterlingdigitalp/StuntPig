namespace StuntPig.Core.Events
{
    public readonly struct ActProgressEvent : IGameEvent
    {
        public int ActIndex { get; }
        public float Progress01 { get; }
        public float RemainingSeconds { get; }
        public string MotionFamily { get; }

        public ActProgressEvent(int actIndex, float progress01, float remainingSeconds, string motionFamily)
        {
            ActIndex = actIndex;
            Progress01 = progress01;
            RemainingSeconds = remainingSeconds;
            MotionFamily = motionFamily;
        }
    }

    public readonly struct PhaseGateRejectedEvent : IGameEvent
    {
        public int ActIndex { get; }
        public string RejectedMotion { get; }
        public string ExpectedMotion { get; }

        public PhaseGateRejectedEvent(int actIndex, string rejectedMotion, string expectedMotion)
        {
            ActIndex = actIndex;
            RejectedMotion = rejectedMotion;
            ExpectedMotion = expectedMotion;
        }
    }

    public readonly struct MotionFamilyChangedEvent : IGameEvent
    {
        public string Family { get; }
        public string GrammarId { get; }

        public MotionFamilyChangedEvent(string family, string grammarId)
        {
            Family = family;
            GrammarId = grammarId;
        }
    }

    public readonly struct MotionFeedbackEvent : IGameEvent
    {
        public int ActIndex { get; }
        public string ExpectedMotion { get; }
        public string DetectedMotion { get; }
        public string FeedbackId { get; }
        public string PlayerMessage { get; }

        public MotionFeedbackEvent(
            int actIndex,
            string expectedMotion,
            string detectedMotion,
            string feedbackId,
            string playerMessage)
        {
            ActIndex = actIndex;
            ExpectedMotion = expectedMotion;
            DetectedMotion = detectedMotion;
            FeedbackId = feedbackId;
            PlayerMessage = playerMessage;
        }
    }

    public readonly struct AgainButtonReadyEvent : IGameEvent
    {
        public float DelaySeconds { get; }

        public AgainButtonReadyEvent(float delaySeconds)
        {
            DelaySeconds = delaySeconds;
        }
    }

    public readonly struct LuckySignatureTriggeredEvent : IGameEvent
    {
        public int ActIndex { get; }

        public LuckySignatureTriggeredEvent(int actIndex)
        {
            ActIndex = actIndex;
        }
    }
}
