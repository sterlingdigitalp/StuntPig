namespace StuntPig.Core.Core
{
    public interface IRecoveryTimer
    {
        float Remaining { get; }
        bool IsActive { get; }

        void Start(float? duration = null);
        void Tick(float deltaTime);
        void Reduce(float amount);
        void Stop();
    }
}