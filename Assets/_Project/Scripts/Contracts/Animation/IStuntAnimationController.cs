namespace StuntPig.Contracts.Animation
{
    public interface IStuntAnimationController
    {
        void PlayIdle();
        void PlayReady();
        void PlayStuntStart();
        void PlayStuntLoop();
        void PlaySuccess();
        void PlayFail();
        void PlayLuckySave();
        void PlayRecovery();
    }
}