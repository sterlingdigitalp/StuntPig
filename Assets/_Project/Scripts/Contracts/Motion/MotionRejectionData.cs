using StuntPig.Core.Sequencer;

namespace StuntPig.Contracts.Motion
{
    public readonly struct MotionRejectionData
    {
        public int ActIndex { get; }
        public StuntMotionType ExpectedMotion { get; }
        public StuntMotionType DetectedMotion { get; }
        public string FeedbackId { get; }
        public string PlayerMessage { get; }

        public MotionRejectionData(
            int actIndex,
            StuntMotionType expectedMotion,
            StuntMotionType detectedMotion,
            string feedbackId,
            string playerMessage)
        {
            ActIndex = actIndex;
            ExpectedMotion = expectedMotion;
            DetectedMotion = detectedMotion;
            FeedbackId = feedbackId ?? string.Empty;
            PlayerMessage = playerMessage ?? string.Empty;
        }
    }
}