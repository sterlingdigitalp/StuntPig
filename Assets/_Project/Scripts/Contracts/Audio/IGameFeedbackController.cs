namespace StuntPig.Contracts.Audio
{
    public interface IGameFeedbackController
    {
        void OnInputDetected();
        void OnSuccess();
        void OnFail();
        void OnLuckySave();
        void OnTimerComplete();
    }
}