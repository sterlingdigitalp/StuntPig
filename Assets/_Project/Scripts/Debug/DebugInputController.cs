using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.StateMachine;
using UnityEngine;

namespace StuntPig.Debug
{
    public sealed class DebugInputController : MonoBehaviour
    {
        private const int DebugGestureId = 9001;
        private const float DebugReduceTimerAmount = 1f;
        private const float DebugSuccessAccuracy = 1f;

        [SerializeField] GameBootstrap gameBootstrap;

        private void Awake()
        {
            if (gameBootstrap == null)
            {
                gameBootstrap = GetComponentInParent<GameBootstrap>();
            }
        }

        private void Update()
        {
            var context = gameBootstrap != null ? gameBootstrap.Context : null;
            var eventBus = context?.EventBus;
            if (eventBus == null)
            {
                return;
            }

            if (Input.GetKeyDown(DebugKeyBindings.StartStunt))
            {
                eventBus.Publish(new StuntStartRequestedEvent("debug"));
            }

            if (Input.GetKeyDown(DebugKeyBindings.ForceSuccess))
            {
                PublishDebugGestureOutcome(eventBus, context, success: true, reason: null);
            }

            if (Input.GetKeyDown(DebugKeyBindings.ForceFail))
            {
                PublishDebugGestureOutcome(eventBus, context, success: false, reason: "Debug forced fail");
            }

            if (Input.GetKeyDown(DebugKeyBindings.ForceLuckySave))
            {
                eventBus.Publish(new ForceLuckySaveRequestedEvent());
                PublishDebugGestureOutcome(eventBus, context, success: false, reason: "Debug forced lucky save");
            }

            if (Input.GetKeyDown(DebugKeyBindings.ReduceTimer))
            {
                eventBus.Publish(new ReduceTimerRequestedEvent(DebugReduceTimerAmount));
            }

            if (Input.GetKeyDown(DebugKeyBindings.ResetGame))
            {
                eventBus.Publish(new ForceResetEvent());
            }
        }

        private void PublishDebugGestureOutcome(EventBus eventBus, GameContext context, bool success, string reason)
        {
            if (!TryEnsureStuntActive(eventBus, context))
            {
                return;
            }

            var gestureId = EnsureActiveGesture(eventBus, context);

            if (success)
            {
                eventBus.Publish(new GestureCompletedEvent(gestureId, DebugSuccessAccuracy));
                return;
            }

            eventBus.Publish(new GestureFailedEvent(gestureId, reason));
        }

        private static bool TryEnsureStuntActive(EventBus eventBus, GameContext context)
        {
            if (context.StateMachine.CurrentStateType == GameStateType.StuntActive)
            {
                return true;
            }

            if (context.StateMachine.CurrentStateType != GameStateType.Ready)
            {
                return false;
            }

            eventBus.Publish(new StuntStartRequestedEvent("debug"));
            return context.StateMachine.CurrentStateType == GameStateType.StuntActive;
        }

        private static int EnsureActiveGesture(EventBus eventBus, GameContext context)
        {
            var session = context.StuntSession;
            if (session.IsActive && session.ActiveGestureId != 0)
            {
                return session.ActiveGestureId;
            }

            eventBus.Publish(new GestureStartedEvent(DebugGestureId));
            return session.ActiveGestureId != 0 ? session.ActiveGestureId : DebugGestureId;
        }
    }
}