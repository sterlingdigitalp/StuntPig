using StuntPig.Core.Core;
using StuntPig.Core.Events;

namespace StuntPig.Core.Stunt
{
    /// <summary>
    /// Manages stunt session lifecycle and gesture evaluation during StuntActive state.
    /// </summary>
    public sealed class StuntController
    {
        private GameContext _context;
        private readonly StuntSession _session;
        private readonly IGestureEvaluator _gestureEvaluator;

        public StuntSession Session => _session;

        public StuntController(StuntSession session, IGestureEvaluator gestureEvaluator)
        {
            _session = session;
            _gestureEvaluator = gestureEvaluator;
        }

        public void Initialize(GameContext context)
        {
            _context = context;
            _context.EventBus.Subscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            _context.EventBus.Subscribe<GestureStartedEvent>(OnGestureStarted);
            _context.EventBus.Subscribe<GestureUpdatedEvent>(OnGestureUpdated);
            _context.EventBus.Subscribe<GestureCompletedEvent>(OnGestureCompleted);
            _context.EventBus.Subscribe<GestureFailedEvent>(OnGestureFailed);
            _context.EventBus.Subscribe<ForceResetEvent>(OnForceReset);
        }

        public void Shutdown()
        {
            if (_context == null)
            {
                return;
            }

            _context.EventBus.Unsubscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            _context.EventBus.Unsubscribe<GestureStartedEvent>(OnGestureStarted);
            _context.EventBus.Unsubscribe<GestureUpdatedEvent>(OnGestureUpdated);
            _context.EventBus.Unsubscribe<GestureCompletedEvent>(OnGestureCompleted);
            _context.EventBus.Unsubscribe<GestureFailedEvent>(OnGestureFailed);
            _context.EventBus.Unsubscribe<ForceResetEvent>(OnForceReset);
            _session.Reset();
            _context = null;
        }

        public void Tick(float deltaTime)
        {
            if (_context == null || !_session.IsActive)
            {
                return;
            }

            _session.Tick(deltaTime);

            if (_session.HasTimedOut() && !_session.GestureCompleted && !_session.GestureFailed)
            {
                _session.MarkGestureFailed("Stunt timed out");
                _context.EventBus.Publish(new GestureFailedEvent(_session.ActiveGestureId, "Stunt timed out"));
            }
        }

        private void OnStuntStartRequested(StuntStartRequestedEvent evt)
        {
            var timeout = _context.Config?.StuntTimeout ?? 5f;
            _session.Begin(evt.StuntId, timeout);
        }

        private void OnGestureStarted(GestureStartedEvent evt)
        {
            if (!_session.IsActive)
            {
                return;
            }

            _session.SetActiveGesture(evt.GestureId);
            _session.RecordGestureMetrics(evt.Confidence, evt.Quality, evt.DurationSeconds, evt.Intensity);
            _gestureEvaluator?.BeginEvaluation(evt.GestureId);
        }

        private void OnGestureUpdated(GestureUpdatedEvent evt)
        {
            if (!_session.IsActive || evt.GestureId != _session.ActiveGestureId)
            {
                return;
            }

            _session.RecordGestureMetrics(evt.Confidence, evt.Quality, evt.DurationSeconds, evt.Intensity);
            _gestureEvaluator?.UpdateEvaluation(evt.Progress);
        }

        private void OnGestureCompleted(GestureCompletedEvent evt)
        {
            if (!_session.IsActive || evt.GestureId != _session.ActiveGestureId)
            {
                return;
            }

            _session.MarkGestureCompleted(
                evt.Accuracy,
                evt.Confidence,
                evt.Quality,
                evt.DurationSeconds,
                evt.Intensity);
            _gestureEvaluator?.CompleteEvaluation();
        }

        private void OnGestureFailed(GestureFailedEvent evt)
        {
            if (!_session.IsActive || evt.GestureId != _session.ActiveGestureId)
            {
                return;
            }

            _session.MarkGestureFailed(evt.Reason);
            _gestureEvaluator?.CancelEvaluation();
        }

        private void OnForceReset(ForceResetEvent evt)
        {
            _session.Reset();
            _gestureEvaluator?.CancelEvaluation();
        }
    }
}
