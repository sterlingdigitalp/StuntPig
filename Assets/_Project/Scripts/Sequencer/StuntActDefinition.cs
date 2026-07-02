using System;

namespace StuntPig.Core.Sequencer
{
    [Serializable]
    public sealed class StuntActDefinition
    {
        public int ActIndex;
        public string ActId = string.Empty;
        public string DisplayName = string.Empty;
        public string Objective = string.Empty;
        public StuntMotionType ExpectedMotion = StuntMotionType.None;
        public ActAdvanceMode AdvanceMode = ActAdvanceMode.Timer;
        public ActFailPolicy FailPolicy = ActFailPolicy.EndStunt;
        public float DurationSeconds = 1f;
        public float TransitionDelaySeconds = 0.25f;
        public float SuccessAccuracyThreshold = 0.5f;
        public float LuckyQualityThreshold = 0.75f;
        public int ScoreBase;
        public int ScoreBonus;
        public string AnimationCue = string.Empty;
        public string CameraCue = string.Empty;
        public string AudioCue = string.Empty;
        public string ScoringHookId = string.Empty;
        public bool IsPlaceholder;
        public bool EndsStuntOnSuccess;
        public int NextActIndex = -1;

        public int ResolveNextActIndex(int defaultNext)
        {
            return NextActIndex >= 0 ? NextActIndex : defaultNext;
        }
    }
}