using StuntPig.Contracts.Audio;
using StuntPig.Core.Events;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Integrations.Audio
{
    public sealed class FeedbackEventBridge : MonoBehaviour
    {
        [SerializeField] GameRoot gameRoot;

        private IGameFeedbackController feedbackController;
        private EventBus eventBus;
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

            feedbackController = gameRoot != null ? gameRoot.FeedbackController : null;
            eventBus = gameRoot != null ? gameRoot.EventBus : null;

            if (feedbackController == null || eventBus == null)
            {
                return;
            }

            eventBus.Subscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Subscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Subscribe<ResultShownEvent>(HandleResultShown);
            eventBus.Subscribe<RecoveryTimerExpiredEvent>(HandleRecoveryTimerExpired);
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null)
            {
                return;
            }

            eventBus.Unsubscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Unsubscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Unsubscribe<ResultShownEvent>(HandleResultShown);
            eventBus.Unsubscribe<RecoveryTimerExpiredEvent>(HandleRecoveryTimerExpired);
            isSubscribed = false;
        }

        private void HandleGestureStarted(GestureStartedEvent evt)
        {
            feedbackController?.OnInputDetected();
        }

        private void HandleGestureCompleted(GestureCompletedEvent evt)
        {
            feedbackController?.OnInputDetected();
        }

        private void HandleResultShown(ResultShownEvent evt)
        {
            if (feedbackController == null)
            {
                return;
            }

            switch (evt.Outcome)
            {
                case StuntOutcome.Success:
                    feedbackController.OnSuccess();
                    break;
                case StuntOutcome.Fail:
                    feedbackController.OnFail();
                    break;
                case StuntOutcome.LuckySave:
                    feedbackController.OnLuckySave();
                    break;
            }
        }

        private void HandleRecoveryTimerExpired(RecoveryTimerExpiredEvent evt)
        {
            feedbackController?.OnTimerComplete();
        }
    }
}