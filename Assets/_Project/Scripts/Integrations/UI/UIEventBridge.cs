using StuntPig.Contracts.UI;
using StuntPig.Core.Events;
using UnityEngine;

namespace StuntPig.Integrations.UI
{
    public sealed class UIEventBridge : MonoBehaviour
    {
        [SerializeField] GameRoot gameRoot;

        private IGameUIController gameUiController;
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

            gameUiController = gameRoot != null ? gameRoot.GameUiController : null;
            eventBus = gameRoot != null ? gameRoot.EventBus : null;

            if (gameUiController == null || eventBus == null)
            {
                return;
            }

            eventBus.Subscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Subscribe<ScoreChangedEvent>(HandleScoreChanged);
            eventBus.Subscribe<RecoveryTimerTickEvent>(HandleRecoveryTimerTick);
            eventBus.Subscribe<RecoveryTimerStartedEvent>(HandleRecoveryTimerStarted);
            eventBus.Subscribe<ResultShownEvent>(HandleResultShown);
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null)
            {
                return;
            }

            eventBus.Unsubscribe<GameStateChangedEvent>(HandleGameStateChanged);
            eventBus.Unsubscribe<ScoreChangedEvent>(HandleScoreChanged);
            eventBus.Unsubscribe<RecoveryTimerTickEvent>(HandleRecoveryTimerTick);
            eventBus.Unsubscribe<RecoveryTimerStartedEvent>(HandleRecoveryTimerStarted);
            eventBus.Unsubscribe<ResultShownEvent>(HandleResultShown);
            isSubscribed = false;
        }

        private void HandleGameStateChanged(GameStateChangedEvent evt)
        {
            gameUiController?.OnStateChanged(evt.PreviousState, evt.NewState);
        }

        private void HandleScoreChanged(ScoreChangedEvent evt)
        {
            gameUiController?.OnScoreChanged(evt.NewScore, evt.ComboMultiplier);
        }

        private void HandleRecoveryTimerTick(RecoveryTimerTickEvent evt)
        {
            gameUiController?.OnTimerChanged(evt.RemainingSeconds);
        }

        private void HandleRecoveryTimerStarted(RecoveryTimerStartedEvent evt)
        {
            gameUiController?.OnTimerChanged(evt.DurationSeconds);
        }

        private void HandleResultShown(ResultShownEvent evt)
        {
            gameUiController?.OnResultShown(evt.Outcome);
        }
    }
}