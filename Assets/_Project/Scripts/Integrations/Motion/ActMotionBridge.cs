using StuntPig.Contracts.Motion;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Sequencer;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    /// <summary>
    /// Connects motion input to the stunt sequencer with act-aware gating.
    /// Falls back to legacy pass-through when the sequencer is disabled.
    /// </summary>
    public sealed class ActMotionBridge : MonoBehaviour
    {
        [SerializeField] private GameRoot gameRoot;
        [SerializeField] private bool showDebugOverlay = true;

        private readonly ActMotionGate _gate = new ActMotionGate();

        private IMotionInputProvider _motionInputProvider;
        private IActAwareMotionInputProvider _actAwareProvider;
        private EventBus _eventBus;
        private GameConfig _gameConfig;
        private ActMotionContext _actContext = ActMotionContext.Legacy;
        private int _activeGestureId;
        private bool _isSubscribed;

        public ActMotionContext ActContext => _actContext;
        public ActMotionGate Gate => _gate;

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
            if (!_isSubscribed)
            {
                TrySubscribe();
            }
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        public void TrySubscribe()
        {
            if (_isSubscribed)
            {
                return;
            }

            _motionInputProvider = gameRoot != null ? gameRoot.MotionInputProvider : null;
            _actAwareProvider = _motionInputProvider as IActAwareMotionInputProvider;
            _eventBus = gameRoot != null ? gameRoot.EventBus : null;
            _gameConfig = gameRoot?.GameBootstrap?.Context?.Config;

            if (_motionInputProvider == null || _eventBus == null)
            {
                return;
            }

            _motionInputProvider.GestureStarted += HandleGestureStarted;
            _motionInputProvider.GestureUpdated += HandleGestureUpdated;
            _motionInputProvider.GestureCompleted += HandleGestureCompleted;
            _motionInputProvider.GestureFailed += HandleGestureFailed;

            if (_actAwareProvider != null)
            {
                _actAwareProvider.MotionRejected += HandleMotionRejected;
            }

            _eventBus.Subscribe<ActStartedEvent>(OnActStarted);
            _eventBus.Subscribe<StuntRestartedEvent>(OnStuntRestarted);
            _eventBus.Subscribe<StuntCompletedEvent>(OnStuntEnded);
            _eventBus.Subscribe<StuntFailedEvent>(OnStuntEnded);
            _eventBus.Subscribe<ForceResetEvent>(OnForceReset);
            _eventBus.Subscribe<AgainRequestedEvent>(OnAgainRequested);

            ApplyProviderContext();
            _motionInputProvider.Enable();
            _isSubscribed = true;
        }

        public void Unsubscribe()
        {
            if (!_isSubscribed)
            {
                return;
            }

            if (_motionInputProvider != null)
            {
                _motionInputProvider.GestureStarted -= HandleGestureStarted;
                _motionInputProvider.GestureUpdated -= HandleGestureUpdated;
                _motionInputProvider.GestureCompleted -= HandleGestureCompleted;
                _motionInputProvider.GestureFailed -= HandleGestureFailed;
                _motionInputProvider.Disable();
            }

            if (_actAwareProvider != null)
            {
                _actAwareProvider.MotionRejected -= HandleMotionRejected;
            }

            if (_eventBus != null)
            {
                _eventBus.Unsubscribe<ActStartedEvent>(OnActStarted);
                _eventBus.Unsubscribe<StuntRestartedEvent>(OnStuntRestarted);
                _eventBus.Unsubscribe<StuntCompletedEvent>(OnStuntEnded);
                _eventBus.Unsubscribe<StuntFailedEvent>(OnStuntEnded);
                _eventBus.Unsubscribe<ForceResetEvent>(OnForceReset);
                _eventBus.Unsubscribe<AgainRequestedEvent>(OnAgainRequested);
            }

            _isSubscribed = false;
        }

        private bool IsSequencerEnabled()
        {
            return _gameConfig != null && _gameConfig.EnableStuntSequencer;
        }

        private void OnActStarted(ActStartedEvent evt)
        {
            if (!IsSequencerEnabled())
            {
                return;
            }

            _actContext = ActMotionContext.FromActStarted(
                sequencerEnabled: true,
                evt.ActIndex,
                evt.ActId,
                evt.ExpectedMotion,
                evt.DurationSeconds);

            ApplyProviderContext();

            _eventBus.Publish(new MotionFamilyChangedEvent(
                evt.ExpectedMotion.ToString(),
                $"act_{evt.ActIndex}"));
        }

        private void OnStuntRestarted(StuntRestartedEvent evt)
        {
            ResetMotionBridgeState();
        }

        private void OnStuntEnded(StuntCompletedEvent evt)
        {
            ResetMotionBridgeState();
        }

        private void OnStuntEnded(StuntFailedEvent evt)
        {
            ResetMotionBridgeState();
        }

        private void OnForceReset(ForceResetEvent evt)
        {
            ResetMotionBridgeState();
        }

        private void OnAgainRequested(AgainRequestedEvent evt)
        {
            ResetMotionBridgeState();
        }

        private void ResetMotionBridgeState()
        {
            _activeGestureId = 0;
            _actContext = IsSequencerEnabled()
                ? new ActMotionContext(-1, string.Empty, StuntMotionType.None, true, false, false, 0f)
                : ActMotionContext.Legacy;
            ApplyProviderContext();
        }

        private void ApplyProviderContext()
        {
            if (_actAwareProvider == null)
            {
                return;
            }

            var context = IsSequencerEnabled() ? _actContext : ActMotionContext.Legacy;
            _actAwareProvider.SetActMotionContext(context);
        }

        private void HandleMotionRejected(MotionRejectionData rejection)
        {
            if (_eventBus == null || _gate.SuppressesPlayerFeedback(_actContext))
            {
                return;
            }

            PublishMotionFeedback(rejection);
        }

        private void HandleGestureStarted(GestureSampleData sample)
        {
            if (_eventBus == null)
            {
                return;
            }

            if (ShouldSuppressGesture(sample))
            {
                return;
            }

            if (TryRejectGesture(sample))
            {
                return;
            }

            _activeGestureId++;
            _eventBus.Publish(new GestureStartedEvent(
                _activeGestureId,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureUpdated(GestureSampleData sample)
        {
            if (_eventBus == null || _activeGestureId <= 0 || ShouldSuppressGesture(sample))
            {
                return;
            }

            _eventBus.Publish(new GestureUpdatedEvent(
                _activeGestureId,
                sample.NormalizedIntensity,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureCompleted(GestureSampleData sample)
        {
            if (_eventBus == null || _activeGestureId <= 0 || ShouldSuppressGesture(sample))
            {
                return;
            }

            if (TryRejectGesture(sample))
            {
                _activeGestureId = 0;
                return;
            }

            _eventBus.Publish(new GestureCompletedEvent(
                _activeGestureId,
                sample.NormalizedIntensity,
                sample.Confidence,
                sample.Quality,
                sample.DurationSeconds,
                sample.NormalizedIntensity));
        }

        private void HandleGestureFailed(GestureSampleData sample)
        {
            if (_eventBus == null || _activeGestureId <= 0)
            {
                return;
            }

            if (IsSequencerEnabled() && _gate.SuppressesPlayerFeedback(_actContext))
            {
                _activeGestureId = 0;
                return;
            }

            var reason = !string.IsNullOrEmpty(sample.FeedbackId)
                ? _gate.GetPlayerMessage(_actContext.ExpectedMotion, sample.DetectedMotion, sample.FeedbackId)
                : sample.IsValid ? "Gesture failed" : "Invalid gesture sample";

            _eventBus.Publish(new GestureFailedEvent(_activeGestureId, reason));
            _activeGestureId = 0;
        }

        private bool ShouldSuppressGesture(GestureSampleData sample)
        {
            if (!IsSequencerEnabled())
            {
                return false;
            }

            return _gate.SuppressesPlayerFeedback(_actContext)
                || !_gate.RequiresMotionInput(_actContext.ExpectedMotion);
        }

        private bool TryRejectGesture(GestureSampleData sample)
        {
            if (!IsSequencerEnabled() || _gate.SuppressesPlayerFeedback(_actContext))
            {
                return false;
            }

            var detected = sample.DetectedMotion != StuntMotionType.None
                ? sample.DetectedMotion
                : _actContext.ExpectedMotion;

            if (!_gate.TryCreateRejection(_actContext, detected, sample.FeedbackId, out var rejection))
            {
                return false;
            }

            PublishMotionFeedback(rejection);
            return true;
        }

        private void PublishMotionFeedback(MotionRejectionData rejection)
        {
            _eventBus.Publish(new PhaseGateRejectedEvent(
                rejection.ActIndex,
                rejection.DetectedMotion.ToString(),
                rejection.ExpectedMotion.ToString()));

            _eventBus.Publish(new MotionFeedbackEvent(
                rejection.ActIndex,
                rejection.ExpectedMotion.ToString(),
                rejection.DetectedMotion.ToString(),
                rejection.FeedbackId,
                rejection.PlayerMessage));
        }

        private void OnGUI()
        {
            if (!showDebugOverlay || !Application.isPlaying)
            {
                return;
            }

            var rect = new Rect(16f, 350f, 430f, 120f);
            GUI.Box(rect, GUIContent.none);

            var sequencer = IsSequencerEnabled() ? "On" : "Off";
            var actLine = _actContext.ActIndex >= 0
                ? $"Act {_actContext.ActIndex} ({_actContext.ActId})"
                : "Act —";
            var motionLine = $"Expected: {_actContext.ExpectedMotion}";
            var modeLine = _actAwareProvider != null
                ? (_actAwareProvider.UsesActAwareDetection ? "Act-aware" : "Legacy flip/whip")
                : "Provider: legacy";
            var placeholderLine = _gate.SuppressesPlayerFeedback(_actContext)
                ? "Hints: suppressed"
                : "Hints: active";

            GUI.Label(
                new Rect(rect.x + 10f, rect.y + 8f, rect.width - 20f, rect.height - 16f),
                $"Motion Bridge\nSequencer: {sequencer}  {modeLine}\n{actLine}\n{motionLine}\n{placeholderLine}");
        }
    }
}