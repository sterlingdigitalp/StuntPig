using System.Collections.Generic;

namespace StuntPig.Core.Sequencer
{
    /// <summary>
    /// Builds the Kickflip Challenge stunt definition (Magic Six + placeholders).
    /// </summary>
    public static class KickflipStuntDefinitionFactory
    {
        public const string StuntId = "STUNT_KICKFLIP_01";

        public static StuntDefinition CreateTestSlice()
        {
            var definition = CreatePerformanceSlice();
            foreach (var act in definition.Acts)
            {
                if (act.IsPlaceholder)
                {
                    act.DurationSeconds = 0.05f;
                    act.TransitionDelaySeconds = 0.01f;
                }
                else if (act.AdvanceMode == ActAdvanceMode.Timer || act.AdvanceMode == ActAdvanceMode.TimerOrGestureSuccess)
                {
                    act.DurationSeconds = 0.1f;
                    act.TransitionDelaySeconds = 0.01f;
                }
                else
                {
                    act.DurationSeconds = 2f;
                    act.TransitionDelaySeconds = 0.01f;
                }
            }

            definition.TotalTimeoutSeconds = 30f;
            return definition;
        }

        public static StuntDefinition CreatePerformanceSlice()
        {
            var acts = new List<StuntActDefinition>
            {
                CreateAct(
                    0, "commit", "Commit", StuntMotionType.Hold,
                    ActAdvanceMode.TimerOrGestureSuccess, ActFailPolicy.RecoverOnce,
                    5f, 10, 0, "ReadyPop", "S_HERO_M", "crowd_murmur", "commit",
                    endsStunt: false),

                CreateAct(
                    1, "approach", "Approach", StuntMotionType.Pump,
                    ActAdvanceMode.GestureSuccess, ActFailPolicy.RecoverOnce,
                    8f, 15, 10, "GestureKick", "S_TRACK_L", "pump_beat", "approach",
                    endsStunt: false),

                CreatePlaceholder(2, "balance", "Balance", 0.35f, "S_SIDE_M", "balance"),
                CreatePlaceholder(3, "speed", "Build Speed", 0.35f, "S_CHASE_R", "speed"),
                CreatePlaceholder(4, "crouch", "Crouch", 0.35f, "S_HERO_L", "crouch"),

                CreateAct(
                    5, "pop", "Launch", StuntMotionType.Pop,
                    ActAdvanceMode.GestureSuccess, ActFailPolicy.EndStunt,
                    4f, 50, 30, "StuntLaunch", "S_WIDE_S", "deck_crack", "pop",
                    endsStunt: false),

                CreateAct(
                    6, "flip", "Kickflip", StuntMotionType.WristRoll,
                    ActAdvanceMode.GestureSuccess, ActFailPolicy.RecoverOnce,
                    8f, 80, 40, "GestureKick", "S_ORBIT_Q", "spin_whoosh", "flip",
                    endsStunt: false),

                CreatePlaceholder(7, "catch", "Catch", 0.35f, "S_CLOSE_F", "catch"),
                CreatePlaceholder(8, "aim", "Prepare Landing", 0.35f, "S_POV_P", "aim"),

                CreateAct(
                    9, "land", "Absorb Landing", StuntMotionType.Absorb,
                    ActAdvanceMode.GestureSuccess, ActFailPolicy.LuckyOrEndStunt,
                    8f, 100, 50, "Impact", "S_IMPACT_L", "impact_thud", "land",
                    endsStunt: false),

                CreateAct(
                    10, "celebrate", "Celebrate", StuntMotionType.Celebrate,
                    ActAdvanceMode.Timer, ActFailPolicy.EndStunt,
                    8f, 25, 10, "SuccessPose", "S_CELEB_W", "crowd_cheer", "celebrate",
                    endsStunt: true)
            };

            return new StuntDefinition
            {
                StuntId = StuntId,
                DisplayName = "Pig Kickflip Challenge",
                Discipline = "Skateboard",
                TotalTimeoutSeconds = 90f,
                Acts = acts
            };
        }

        private static StuntActDefinition CreatePlaceholder(
            int index,
            string actId,
            string displayName,
            float duration,
            string cameraCue,
            string scoringHook)
        {
            return CreateAct(
                index,
                actId,
                displayName,
                StuntMotionType.Placeholder,
                ActAdvanceMode.PlaceholderSkip,
                ActFailPolicy.RecoverAndAdvance,
                duration,
                10,
                0,
                string.Empty,
                cameraCue,
                string.Empty,
                scoringHook,
                isPlaceholder: true,
                endsStunt: false);
        }

        private static StuntActDefinition CreateAct(
            int index,
            string actId,
            string displayName,
            StuntMotionType motion,
            ActAdvanceMode advanceMode,
            ActFailPolicy failPolicy,
            float duration,
            int scoreBase,
            int scoreBonus,
            string animationCue,
            string cameraCue,
            string audioCue,
            string scoringHook,
            bool isPlaceholder = false,
            bool endsStunt = false)
        {
            return new StuntActDefinition
            {
                ActIndex = index,
                ActId = actId,
                DisplayName = displayName,
                Objective = displayName,
                ExpectedMotion = motion,
                AdvanceMode = advanceMode,
                FailPolicy = failPolicy,
                DurationSeconds = duration,
                TransitionDelaySeconds = 0.25f,
                SuccessAccuracyThreshold = 0.5f,
                LuckyQualityThreshold = 0.75f,
                ScoreBase = scoreBase,
                ScoreBonus = scoreBonus,
                AnimationCue = animationCue,
                CameraCue = cameraCue,
                AudioCue = audioCue,
                ScoringHookId = scoringHook,
                IsPlaceholder = isPlaceholder,
                EndsStuntOnSuccess = endsStunt
            };
        }
    }
}