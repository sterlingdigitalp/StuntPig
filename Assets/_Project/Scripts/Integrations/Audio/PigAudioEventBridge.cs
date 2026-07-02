using StuntPig.Audio;
using StuntPig.Core.Events;
using StuntPig.Core.Stunt;
using StuntPig.Integrations.Performance;
using UnityEngine;

namespace StuntPig.Integrations.Audio
{
    /// <summary>
    /// Routes EventBus gameplay and animation events to PigFeedbackController.
    /// </summary>
    public sealed class PigAudioEventBridge : MonoBehaviour
    {
        [SerializeField] private GameRoot gameRoot;
        [SerializeField] private PigFeedbackController pigFeedbackController;

        private EventBus eventBus;
        private bool isSubscribed;

        private void Awake()
        {
            if (gameRoot == null)
            {
                gameRoot = GetComponentInParent<GameRoot>();
            }

            if (pigFeedbackController == null)
            {
                pigFeedbackController = GetComponentInChildren<PigFeedbackController>();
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
            if (isSubscribed || pigFeedbackController == null)
            {
                return;
            }

            eventBus = gameRoot != null ? gameRoot.EventBus : null;
            if (eventBus == null)
            {
                return;
            }

            eventBus.Subscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Subscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Subscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Subscribe<GestureFailedEvent>(HandleGestureFailed);
            eventBus.Subscribe<ResultShownEvent>(HandleResultShown);
            eventBus.Subscribe<RecoveryTimerStartedEvent>(HandleRecoveryTimerStarted);
            eventBus.Subscribe<RecoveryTimerReducedEvent>(HandleRecoveryTimerReduced);
            eventBus.Subscribe<RecoveryTimerExpiredEvent>(HandleRecoveryTimerExpired);
            eventBus.Subscribe<PigAnimationPhaseEnteredEvent>(HandleAnimationPhase);
            eventBus.Subscribe<PigAnimationCueEvent>(HandleAnimationCue);
            eventBus.Subscribe<ActStartedEvent>(HandleActStarted);
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null)
            {
                return;
            }

            eventBus.Unsubscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Unsubscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Unsubscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Unsubscribe<GestureFailedEvent>(HandleGestureFailed);
            eventBus.Unsubscribe<ResultShownEvent>(HandleResultShown);
            eventBus.Unsubscribe<RecoveryTimerStartedEvent>(HandleRecoveryTimerStarted);
            eventBus.Unsubscribe<RecoveryTimerReducedEvent>(HandleRecoveryTimerReduced);
            eventBus.Unsubscribe<RecoveryTimerExpiredEvent>(HandleRecoveryTimerExpired);
            eventBus.Unsubscribe<PigAnimationPhaseEnteredEvent>(HandleAnimationPhase);
            eventBus.Unsubscribe<PigAnimationCueEvent>(HandleAnimationCue);
            eventBus.Unsubscribe<ActStartedEvent>(HandleActStarted);
            isSubscribed = false;
        }

        private void HandleGameStateChanged(GameStateChangedEvent evt)
        {
            pigFeedbackController?.HandleGameStateChanged(evt.NewState);
        }

        private void HandleGestureStarted(GestureStartedEvent evt)
        {
            pigFeedbackController?.OnInputDetected();
        }

        private void HandleGestureCompleted(GestureCompletedEvent evt)
        {
            pigFeedbackController?.HandleGestureCompleted(evt.Accuracy);
        }

        private void HandleGestureFailed(GestureFailedEvent evt)
        {
            pigFeedbackController?.HandleGestureFailed();
        }

        private void HandleResultShown(ResultShownEvent evt)
        {
            if (pigFeedbackController == null)
            {
                return;
            }

            switch (evt.Outcome)
            {
                case StuntOutcome.Success:
                    pigFeedbackController.OnSuccess();
                    break;
                case StuntOutcome.Fail:
                    pigFeedbackController.OnFail();
                    break;
                case StuntOutcome.LuckySave:
                    pigFeedbackController.OnLuckySave();
                    break;
            }
        }

        private void HandleRecoveryTimerStarted(RecoveryTimerStartedEvent evt)
        {
            pigFeedbackController?.HandleRecoveryStarted();
        }

        private void HandleRecoveryTimerReduced(RecoveryTimerReducedEvent evt)
        {
            pigFeedbackController?.HandleTimerReduced();
        }

        private void HandleRecoveryTimerExpired(RecoveryTimerExpiredEvent evt)
        {
            pigFeedbackController?.OnTimerComplete();
        }

        private void HandleAnimationPhase(PigAnimationPhaseEnteredEvent evt)
        {
            pigFeedbackController?.HandleAnimationPhase(evt.Phase, evt.PreviousPhase);
        }

        private void HandleAnimationCue(PigAnimationCueEvent evt)
        {
            pigFeedbackController?.HandleAnimationCue(evt.Cue, evt.Intensity);
        }

        private void HandleActStarted(ActStartedEvent evt)
        {
            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            pigFeedbackController?.MusicDirector?.OnActEntered(evt.ActIndex);
        }
    }
}
