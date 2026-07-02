using StuntPig.Core.Events;

namespace StuntPig.Core.Core
{
    /// <summary>
    /// Counts down recovery time between stunt rounds.
    /// </summary>
    public sealed class RecoveryTimerService : IRecoveryTimer
    {
        private readonly EventBus _eventBus;
        private readonly GameConfig _config;

        private bool _isRunning;
        private float _remainingSeconds;
        private float _tickAccumulator;
        private StuntResolutionDetailsEvent _lastResolutionDetails;
        private bool _hasLastResolutionDetails;

        public bool IsRunning => _isRunning;
        public bool IsActive => _isRunning;
        public float RemainingSeconds => _remainingSeconds;
        public float Remaining => _remainingSeconds;

        public RecoveryTimerService(EventBus eventBus, GameConfig config)
        {
            _eventBus = eventBus;
            _config = config;
        }

        public void Initialize()
        {
            _eventBus.Subscribe<ReduceTimerRequestedEvent>(OnReduceTimerRequested);
            _eventBus.Subscribe<ForceResetEvent>(OnForceReset);
            _eventBus.Subscribe<StuntResolutionDetailsEvent>(OnStuntResolutionDetails);
        }

        public void Shutdown()
        {
            Stop();
            _eventBus.Unsubscribe<ReduceTimerRequestedEvent>(OnReduceTimerRequested);
            _eventBus.Unsubscribe<ForceResetEvent>(OnForceReset);
            _eventBus.Unsubscribe<StuntResolutionDetailsEvent>(OnStuntResolutionDetails);
        }

        public void Start(float? durationSeconds = null)
        {
            var recoveryConfig = _config?.RecoveryConfig;
            var duration = durationSeconds ?? recoveryConfig?.DefaultRecoveryDuration ?? 3f;
            if (!durationSeconds.HasValue && recoveryConfig != null && _hasLastResolutionDetails)
            {
                duration -= (_lastResolutionDetails.ComboMultiplierAfter - 1f) * recoveryConfig.SuccessStreakReductionPerCombo;
                duration += _lastResolutionDetails.FailStreak * recoveryConfig.FailStreakPenaltyPerFail;
                if (_lastResolutionDetails.MiracleRecoveryTriggered)
                {
                    duration -= recoveryConfig.MiracleRecoveryReduction;
                }
            }

            if (recoveryConfig != null)
            {
                duration = recoveryConfig.ClampDuration(duration);
            }

            _remainingSeconds = duration;
            _tickAccumulator = 0f;
            _isRunning = duration > 0f;

            _eventBus.Publish(new RecoveryTimerStartedEvent(_remainingSeconds));

            if (!_isRunning)
            {
                _eventBus.Publish(new RecoveryTimerExpiredEvent());
            }
        }

        public void Stop()
        {
            _isRunning = false;
            _remainingSeconds = 0f;
            _tickAccumulator = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (!_isRunning)
            {
                return;
            }

            _remainingSeconds -= deltaTime;
            _tickAccumulator += deltaTime;

            var tickInterval = _config?.RecoveryConfig?.TickInterval ?? 0.25f;
            if (_tickAccumulator >= tickInterval)
            {
                _tickAccumulator = 0f;
                _eventBus.Publish(new RecoveryTimerTickEvent(MathfMaxZero(_remainingSeconds)));
            }

            if (_remainingSeconds <= 0f)
            {
                Complete();
            }
        }

        public void Reduce(float amount)
        {
            if (!_isRunning || amount <= 0f)
            {
                return;
            }

            _remainingSeconds = MathfMaxZero(_remainingSeconds - amount);
            var minDuration = _config?.RecoveryConfig?.MinRecoveryDuration ?? 0f;
            if (_remainingSeconds < minDuration && _remainingSeconds > 0f)
            {
                _remainingSeconds = minDuration;
            }

            _eventBus.Publish(new RecoveryTimerReducedEvent(amount, _remainingSeconds));

            if (_remainingSeconds <= 0f)
            {
                Complete();
            }
        }

        private void Complete()
        {
            _remainingSeconds = 0f;
            _isRunning = false;
            _eventBus.Publish(new RecoveryTimerExpiredEvent());
        }

        private void OnReduceTimerRequested(ReduceTimerRequestedEvent evt)
        {
            Reduce(evt.Amount);
        }

        private void OnForceReset(ForceResetEvent evt)
        {
            _hasLastResolutionDetails = false;
            Stop();
        }

        private void OnStuntResolutionDetails(StuntResolutionDetailsEvent evt)
        {
            _lastResolutionDetails = evt;
            _hasLastResolutionDetails = true;
        }

        private static float MathfMaxZero(float value)
        {
            return value < 0f ? 0f : value;
        }
    }
}
