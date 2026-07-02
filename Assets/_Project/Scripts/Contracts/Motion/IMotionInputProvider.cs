using System;

namespace StuntPig.Contracts.Motion
{
    public interface IMotionInputProvider
    {
        event Action<GestureSampleData> GestureStarted;
        event Action<GestureSampleData> GestureUpdated;
        event Action<GestureSampleData> GestureCompleted;
        event Action<GestureSampleData> GestureFailed;

        void Enable();
        void Disable();
    }
}