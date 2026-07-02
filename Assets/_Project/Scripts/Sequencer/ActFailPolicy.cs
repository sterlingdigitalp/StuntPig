namespace StuntPig.Core.Sequencer
{
    public enum ActFailPolicy
    {
        /// <summary>Retry the current act once, then fail the stunt.</summary>
        RecoverOnce = 0,

        /// <summary>Immediately end the stunt as failed.</summary>
        EndStunt = 1,

        /// <summary>Attempt lucky routing; advance if lucky triggers.</summary>
        LuckyOrEndStunt = 2,

        /// <summary>Advance with penalty (chaos/style) after recovery event.</summary>
        RecoverAndAdvance = 3
    }
}