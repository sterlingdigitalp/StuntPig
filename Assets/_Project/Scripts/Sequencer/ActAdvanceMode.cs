namespace StuntPig.Core.Sequencer
{
    public enum ActAdvanceMode
    {
        /// <summary>Auto-advance after act duration elapses.</summary>
        Timer = 0,

        /// <summary>Advance when a gesture completes successfully.</summary>
        GestureSuccess = 1,

        /// <summary>Short auto-skip for acts not yet implemented in the performance slice.</summary>
        PlaceholderSkip = 2,

        /// <summary>Timer first, but gesture success can advance early.</summary>
        TimerOrGestureSuccess = 3
    }
}