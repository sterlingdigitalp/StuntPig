using StuntPig.Contracts.Motion;
using StuntPig.Core.Events;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    public sealed class MotionInputBridge : MonoBehaviour
    {
        [SerializeField] GameRoot gameRoot;

        private IMotionInputProvider motionInputProvider;
        private EventBus eventBus;
        private int activeGestureId;
        private bool isSubscribed;

        private void Awake()
        {
            if (gameRoot == null)
            {
                gameRoot = GetComponentInParent<GameRoot>();
            }
        }

        private void Start()
        {
            TrySubscribe();
        }

        private void OnEnable()
        {
            if (!isSubscribed)
            {
                TrySubscribe();
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void TrySubscribe()
        {
            if (isSubscribed)
            {
                return;
            }

            motionInputProvider = gameRoot != null ? gameRoot.MotionInputProvider : null;
            eventBus = gameRoot != null ? gameRoot.EventBus : null;

            if (motionInputProvider == null || eventBus == null)
            {
                return;
            }

            motionInputProvider.GestureStarted += HandleGestureStarted;
            motionInputProvider.GestureUpdated += HandleGestureUpdated;
            motionInputProvider.GestureCompleted += HandleGestureCompleted;
            motionInputProvider.GestureFailed += HandleGestureFailed;
            motionInputProvider.Enable();
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || motionInputProvider == null)
            {
                return;
            }

            motionInputProvider.GestureStarted -= HandleGestureStarted;
            motionInputProvider.GestureUpdated -= HandleGestureUpdated;
            motionInputProvider.GestureCompleted -= HandleGestureCompleted;
            motionInputProvider.GestureFailed -= HandleGestureFailed;
            motionInputProvider.Disable();
            isSubscribed = false;
        }

        private void HandleGestureStarted(GestureSampleData sample)
        {
            if (eventBus == null)
            {
                return;
            }

            activeGestureId++;
            eventBus.Publish(new GestureStartedEvent(
                activeGestureId,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureUpdated(GestureSampleData sample)
        {
            if (eventBus == null || activeGestureId <= 0)
            {
                return;
            }

            eventBus.Publish(new GestureUpdatedEvent(
                activeGestureId,
                sample.NormalizedIntensity,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureCompleted(GestureSampleData sample)
        {
            if (eventBus == null || activeGestureId <= 0)
            {
                return;
            }

            eventBus.Publish(new GestureCompletedEvent(
                activeGestureId,
                sample.NormalizedIntensity,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureFailed(GestureSampleData sample)
        {
            if (eventBus == null || activeGestureId <= 0)
            {
                return;
            }

            var reason = sample.IsValid ? "Gesture failed" : "Invalid gesture sample";
            eventBus.Publish(new GestureFailedEvent(activeGestureId, reason));
        }
    }
}
