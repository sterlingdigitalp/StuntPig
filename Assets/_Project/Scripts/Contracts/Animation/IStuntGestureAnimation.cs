namespace StuntPig.Contracts.Animation
{
    /// <summary>
    /// Optional capability for motion-reactive animation during StuntActive.
    /// </summary>
    public interface IStuntGestureAnimation
    {
        void OnGestureStarted(int gestureId);
        void OnGestureUpdated(int gestureId, float progress);
        void OnGestureCompleted(int gestureId, float accuracy);
        void OnGestureFailed(int gestureId, string reason);
    }
}