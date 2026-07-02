using System;
using System.Collections.Generic;
using StuntPig.Core.Core;
using StuntPig.Core.Events;

namespace StuntPig.Core.StateMachine
{
    /// <summary>
    /// Validates and executes game state transitions, publishing state change events.
    /// </summary>
    public sealed class GameStateMachine
    {
        private readonly EventBus _eventBus;
        private readonly Dictionary<GameStateType, IGameState> _states = new();
        private readonly HashSet<(GameStateType From, GameStateType To)> _allowedTransitions = new();

        private GameContext _context;
        private IGameState _currentState;
        private bool _isForceResetting;

        public GameStateType CurrentStateType => _currentState?.StateType ?? GameStateType.Idle;
        public GameStateType PreviousStateType { get; private set; } = GameStateType.Idle;

        public GameStateMachine(EventBus eventBus)
        {
            _eventBus = eventBus;
            ConfigureTransitions();
        }

        public void RegisterState(IGameState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            _states[state.StateType] = state;
        }

        public void Initialize(GameContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            SubscribeToEvents();
        }

        public void Shutdown()
        {
            UnsubscribeFromEvents();

            if (_currentState != null && _context != null)
            {
                _currentState.Exit(_context);
                _currentState = null;
            }

            _context = null;
        }

        public void Start()
        {
            TransitionTo(GameStateType.Idle, force: true);
        }

        public void Tick(float deltaTime)
        {
            _currentState?.Tick(_context, deltaTime);
        }

        public bool RequestTransition(GameStateType targetState)
        {
            return TransitionTo(targetState, force: false);
        }

        /// <summary>
        /// Fast-paths Result/Recovering back to Ready so an Again request can restart the stunt.
        /// </summary>
        public void PrepareForAgainRestart()
        {
            if (_context == null)
            {
                return;
            }

            var currentType = CurrentStateType;
            if (currentType == GameStateType.Result || currentType == GameStateType.Recovering)
            {
                TransitionTo(GameStateType.Ready, force: true);
            }
        }

        private void ConfigureTransitions()
        {
            AddTransition(GameStateType.Idle, GameStateType.Ready);
            AddTransition(GameStateType.Ready, GameStateType.StuntActive);
            AddTransition(GameStateType.StuntActive, GameStateType.Resolving);
            AddTransition(GameStateType.Resolving, GameStateType.Result);
            AddTransition(GameStateType.Result, GameStateType.Recovering);
            AddTransition(GameStateType.Recovering, GameStateType.Ready);

            foreach (GameStateType state in Enum.GetValues(typeof(GameStateType)))
            {
                if (state != GameStateType.Idle)
                {
                    AddTransition(state, GameStateType.Idle);
                }
            }
        }

        private void AddTransition(GameStateType from, GameStateType to)
        {
            _allowedTransitions.Add((from, to));
        }

        private bool CanTransition(GameStateType from, GameStateType to)
        {
            return _allowedTransitions.Contains((from, to));
        }

        private void SubscribeToEvents()
        {
            _eventBus.Subscribe<GameInitializedEvent>(OnGameInitialized);
            _eventBus.Subscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            _eventBus.Subscribe<GestureCompletedEvent>(OnGestureCompleted);
            _eventBus.Subscribe<GestureFailedEvent>(OnGestureFailed);
            _eventBus.Subscribe<StuntCompletedEvent>(OnStuntCompleted);
            _eventBus.Subscribe<StuntFailedEvent>(OnStuntFailed);
            _eventBus.Subscribe<RecoveryTimerExpiredEvent>(OnRecoveryTimerExpired);
            _eventBus.Subscribe<ForceResetEvent>(OnForceReset);
        }

        private void UnsubscribeFromEvents()
        {
            _eventBus.Unsubscribe<GameInitializedEvent>(OnGameInitialized);
            _eventBus.Unsubscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            _eventBus.Unsubscribe<GestureCompletedEvent>(OnGestureCompleted);
            _eventBus.Unsubscribe<GestureFailedEvent>(OnGestureFailed);
            _eventBus.Unsubscribe<StuntCompletedEvent>(OnStuntCompleted);
            _eventBus.Unsubscribe<StuntFailedEvent>(OnStuntFailed);
            _eventBus.Unsubscribe<RecoveryTimerExpiredEvent>(OnRecoveryTimerExpired);
            _eventBus.Unsubscribe<ForceResetEvent>(OnForceReset);
        }

        private void OnGameInitialized(GameInitializedEvent evt)
        {
            if (CurrentStateType == GameStateType.Idle)
            {
                RequestTransition(GameStateType.Ready);
            }
        }

        private void OnStuntStartRequested(StuntStartRequestedEvent evt)
        {
            if (CurrentStateType == GameStateType.Ready)
            {
                RequestTransition(GameStateType.StuntActive);
            }
        }

        private void OnGestureCompleted(GestureCompletedEvent evt)
        {
            if (CurrentStateType == GameStateType.StuntActive && !ShouldDeferGestureResolution())
            {
                RequestTransition(GameStateType.Resolving);
            }
        }

        private void OnGestureFailed(GestureFailedEvent evt)
        {
            if (CurrentStateType == GameStateType.StuntActive && !ShouldDeferGestureResolution())
            {
                RequestTransition(GameStateType.Resolving);
            }
        }

        private void OnStuntCompleted(StuntCompletedEvent evt)
        {
            if (CurrentStateType == GameStateType.StuntActive)
            {
                RequestTransition(GameStateType.Resolving);
            }
        }

        private void OnStuntFailed(StuntFailedEvent evt)
        {
            if (CurrentStateType == GameStateType.StuntActive)
            {
                RequestTransition(GameStateType.Resolving);
            }
        }

        private bool ShouldDeferGestureResolution()
        {
            return _context?.StuntSequencerService != null &&
                _context.StuntSequencerService.ShouldDeferStateTransition;
        }

        private void OnRecoveryTimerExpired(RecoveryTimerExpiredEvent evt)
        {
            if (CurrentStateType == GameStateType.Recovering)
            {
                RequestTransition(GameStateType.Ready);
            }
        }

        private void OnForceReset(ForceResetEvent evt)
        {
            if (_isForceResetting)
            {
                return;
            }

            _isForceResetting = true;
            try
            {
                TransitionTo(GameStateType.Idle, force: true);
                TransitionTo(GameStateType.Ready, force: true);
            }
            finally
            {
                _isForceResetting = false;
            }
        }

        private bool TransitionTo(GameStateType targetState, bool force)
        {
            if (_context == null)
            {
                return false;
            }

            var currentType = CurrentStateType;
            if (currentType == targetState)
            {
                return true;
            }

            if (!force && !CanTransition(currentType, targetState))
            {
                return false;
            }

            if (!_states.TryGetValue(targetState, out var nextState))
            {
                throw new InvalidOperationException($"State '{targetState}' is not registered.");
            }

            _currentState?.Exit(_context);

            PreviousStateType = currentType;
            _currentState = nextState;
            _currentState.Enter(_context);

            _eventBus.Publish(new GameStateChangedEvent(currentType, targetState));
            return true;
        }
    }
}