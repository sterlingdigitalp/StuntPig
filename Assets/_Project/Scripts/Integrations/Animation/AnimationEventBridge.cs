using StuntPig.Contracts.Animation;
using StuntPig.Core.Events;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    public sealed class AnimationEventBridge : MonoBehaviour
    {
        [SerializeField] GameRoot gameRoot;

        private IStuntAnimationController animationController;
        private IStuntGestureAnimation gestureAnimation;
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

            animationController = gameRoot != null ? gameRoot.AnimationController : null;
            gestureAnimation = animationController as IStuntGestureAnimation;
            eventBus = gameRoot != null ? gameRoot.EventBus : null;

            if (animationController == null || eventBus == null)
            {
                return;
            }

            eventBus.Subscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Subscribe<ResultShownEvent>(HandleResultShown);

            if (gestureAnimation != null)
            {
                eventBus.Subscribe<GestureStartedEvent>(HandleGestureStarted);
                eventBus.Subscribe<GestureUpdatedEvent>(HandleGestureUpdated);
                eventBus.Subscribe<GestureCompletedEvent>(HandleGestureCompleted);
                eventBus.Subscribe<GestureFailedEvent>(HandleGestureFailed);
            }

            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null)
            {
                return;
            }

            eventBus.Unsubscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Unsubscribe<ResultShownEvent>(HandleResultShown);

            if (gestureAnimation != null)
            {
                eventBus.Unsubscribe<GestureStartedEvent>(HandleGestureStarted);
                eventBus.Unsubscribe<GestureUpdatedEvent>(HandleGestureUpdated);
                eventBus.Unsubscribe<GestureCompletedEvent>(HandleGestureCompleted);
                eventBus.Unsubscribe<GestureFailedEvent>(HandleGestureFailed);
            }

            isSubscribed = false;
        }

        private void HandleGameStateChanged(GameStateChangedEvent evt)
        {
            if (animationController == null)
            {
                return;
            }

            switch (evt.NewState)
            {
                case GameStateType.Idle:
                    animationController.PlayIdle();
                    break;
                case GameStateType.Ready:
                    animationController.PlayReady();
                    break;
                case GameStateType.StuntActive:
                    animationController.PlayStuntStart();
                    animationController.PlayStuntLoop();
                    break;
                case GameStateType.Recovering:
                    animationController.PlayRecovery();
                    break;
            }
        }

        private void HandleResultShown(ResultShownEvent evt)
        {
            if (animationController == null)
            {
                return;
            }

            switch (evt.Outcome)
            {
                case StuntOutcome.Success:
                    animationController.PlaySuccess();
                    break;
                case StuntOutcome.Fail:
                    animationController.PlayFail();
                    break;
                case StuntOutcome.LuckySave:
                    animationController.PlayLuckySave();
                    break;
            }
        }

        private void HandleGestureStarted(GestureStartedEvent evt)
        {
            if (SequencerOwnsGestureAnimation())
            {
                return;
            }

            gestureAnimation?.OnGestureStarted(evt.GestureId);
        }

        private void HandleGestureUpdated(GestureUpdatedEvent evt)
        {
            if (SequencerOwnsGestureAnimation())
            {
                return;
            }

            gestureAnimation?.OnGestureUpdated(evt.GestureId, evt.Progress);
        }

        private void HandleGestureCompleted(GestureCompletedEvent evt)
        {
            if (SequencerOwnsGestureAnimation())
            {
                return;
            }

            gestureAnimation?.OnGestureCompleted(evt.GestureId, evt.Accuracy);
        }

        private void HandleGestureFailed(GestureFailedEvent evt)
        {
            if (SequencerOwnsGestureAnimation())
            {
                return;
            }

            gestureAnimation?.OnGestureFailed(evt.GestureId, evt.Reason);
        }

        private bool SequencerOwnsGestureAnimation()
        {
            return gameRoot != null && gameRoot.GameBootstrap != null &&
                gameRoot.GameBootstrap.Context?.StuntSequencerService?.IsActive == true;
        }
    }
}
