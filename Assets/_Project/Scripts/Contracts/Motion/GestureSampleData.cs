using StuntPig.Core.Sequencer;

namespace StuntPig.Contracts.Motion
{
    public struct GestureSampleData
    {
        public float Timestamp;
        public float NormalizedIntensity;
        public bool IsValid;
        public float Confidence;
        public float Quality;
        public float DurationSeconds;
        public StuntMotionType DetectedMotion;
        public string FeedbackId;

        public GestureSampleData(float timestamp, float normalizedIntensity, bool isValid)
        {
            Timestamp = timestamp;
            NormalizedIntensity = normalizedIntensity;
            IsValid = isValid;
            Confidence = isValid ? normalizedIntensity : 0f;
            Quality = isValid ? normalizedIntensity : 0f;
            DurationSeconds = 0f;
            DetectedMotion = StuntMotionType.None;
            FeedbackId = string.Empty;
        }

        public GestureSampleData(
            float timestamp,
            float normalizedIntensity,
            bool isValid,
            float confidence,
            float quality,
            float durationSeconds,
            StuntMotionType detectedMotion = StuntMotionType.None,
            string feedbackId = null)
        {
            Timestamp = timestamp;
            NormalizedIntensity = normalizedIntensity;
            IsValid = isValid;
            Confidence = confidence;
            Quality = quality;
            DurationSeconds = durationSeconds;
            DetectedMotion = detectedMotion;
            FeedbackId = feedbackId ?? string.Empty;
        }
    }
}
