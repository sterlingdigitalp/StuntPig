using System;
using System.Collections.Generic;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Sequencer
{
    /// <summary>
    /// EventBus integration layer for the stunt act sequencer.
    /// </summary>
    public sealed class StuntSequencerService
    {
        private readonly Dictionary<string, StuntDefinition> _definitions = new(StringComparer.Ordinal);
        private readonly StuntSequencer _sequencer;
        private GameContext _context;
        private bool _isSubscribed;

        public StuntSequencer Sequencer => _sequencer;
        public bool IsActive => _sequencer.IsEnabled && _sequencer.IsRunning;
        public bool ShouldDeferStateTransition => _sequencer.ShouldDeferStateTransition;

        public StuntSequencerService(EventBus eventBus, StuntSession session, LuckyEngine luckyEngine = null)
        {
            _sequencer = new StuntSequencer(
                eventBus,
                session,
                luckyEngine != null ? ctx => luckyEngine.Evaluate(ctx).Triggered : null);
        }

        public void RegisterDefinition(StuntDefinition definition)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.StuntId))
            {
                return;
            }

            _definitions[definition.StuntId] = definition;
        }

        public void RegisterDefinition(StuntDefinitionAsset asset)
        {
            if (asset?.Definition != null)
            {
                RegisterDefinition(asset.Definition);
            }
        }

        public bool TryGetDefinition(string stuntId, out StuntDefinition definition)
        {
            return _definitions.TryGetValue(stuntId, out definition);
        }

        public void SetActiveDefinition(StuntDefinition definition)
        {
            _sequencer.SetDefinition(definition);
        }

        public void Initialize(GameContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Subscribe();
        }

        public void Shutdown()
        {
            Unsubscribe();
            _sequencer.Stop();
            _context = null;
        }

        public void Tick(float deltaTime)
        {
            _sequencer.Tick(deltaTime);
        }

        private void Subscribe()
        {
            if (_isSubscribed || _context == null)
            {
                return;
            }

            var bus = _context.EventBus;
            bus.Subscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            bus.Subscribe<GestureCompletedEvent>(OnGestureCompleted);
            bus.Subscribe<GestureFailedEvent>(OnGestureFailed);
            bus.Subscribe<ForceResetEvent>(OnForceReset);
            bus.Subscribe<AgainRequestedEvent>(OnAgainRequested);
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _context == null)
            {
                return;
            }

            var bus = _context.EventBus;
            bus.Unsubscribe<StuntStartRequestedEvent>(OnStuntStartRequested);
            bus.Unsubscribe<GestureCompletedEvent>(OnGestureCompleted);
            bus.Unsubscribe<GestureFailedEvent>(OnGestureFailed);
            bus.Unsubscribe<ForceResetEvent>(OnForceReset);
            bus.Unsubscribe<AgainRequestedEvent>(OnAgainRequested);
            _isSubscribed = false;
        }

        private void OnStuntStartRequested(StuntStartRequestedEvent evt)
        {
            if (_context == null)
            {
                return;
            }

            var stuntId = evt.StuntId ?? string.Empty;
            if (!_definitions.TryGetValue(stuntId, out var definition))
            {
                _sequencer.Stop();
                return;
            }

            _sequencer.SetDefinition(definition);
            if (!_sequencer.TryStart(stuntId))
            {
                return;
            }

            _context.StuntSession.SetTimeoutSeconds(definition.TotalTimeoutSeconds);
        }

        private void OnGestureCompleted(GestureCompletedEvent evt)
        {
            if (!_sequencer.IsRunning)
            {
                return;
            }

            _sequencer.OnGestureCompleted(evt.Accuracy, evt.Quality, evt.Confidence);
        }

        private void OnGestureFailed(GestureFailedEvent evt)
        {
            if (!_sequencer.IsRunning)
            {
                return;
            }

            _sequencer.OnGestureFailed(evt.Reason, _context.StuntSession.GestureQuality, _context.StuntSession.GestureConfidence);
        }

        private void OnForceReset(ForceResetEvent evt)
        {
            if (_sequencer.IsEnabled)
            {
                _sequencer.Stop();
            }
        }

        private void OnAgainRequested(AgainRequestedEvent evt)
        {
            if (_context == null)
            {
                return;
            }

            _context.StateMachine.PrepareForAgainRestart();
            _context.EventBus.Publish(new StuntStartRequestedEvent(evt.StuntId));
        }
    }
}