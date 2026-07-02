using StuntPig.Core.Sequencer;

namespace StuntPig.Contracts.Motion
{
    public readonly struct ActMotionContext
    {
        public int ActIndex { get; }
        public string ActId { get; }
        public StuntMotionType ExpectedMotion { get; }
        public bool SequencerEnabled { get; }
        public bool IsPlaceholder { get; }
        public bool SuppressPlayerFeedback { get; }
        public float ActDurationSeconds { get; }

        public ActMotionContext(
            int actIndex,
            string actId,
            StuntMotionType expectedMotion,
            bool sequencerEnabled,
            bool isPlaceholder,
            bool suppressPlayerFeedback,
            float actDurationSeconds)
        {
            ActIndex = actIndex;
            ActId = actId ?? string.Empty;
            ExpectedMotion = expectedMotion;
            SequencerEnabled = sequencerEnabled;
            IsPlaceholder = isPlaceholder;
            SuppressPlayerFeedback = suppressPlayerFeedback;
            ActDurationSeconds = actDurationSeconds;
        }

        public static ActMotionContext Legacy => new(
            actIndex: -1,
            actId: string.Empty,
            expectedMotion: StuntMotionType.None,
            sequencerEnabled: false,
            isPlaceholder: false,
            suppressPlayerFeedback: false,
            actDurationSeconds: 0f);

        public static ActMotionContext FromActStarted(
            bool sequencerEnabled,
            int actIndex,
            string actId,
            StuntMotionType expectedMotion,
            float durationSeconds)
        {
            var isPlaceholder = expectedMotion == StuntMotionType.Placeholder;
            var suppressFeedback = isPlaceholder || expectedMotion == StuntMotionType.Celebrate;
            return new ActMotionContext(
                actIndex,
                actId,
                expectedMotion,
                sequencerEnabled,
                isPlaceholder,
                suppressFeedback,
                durationSeconds);
        }
    }
}