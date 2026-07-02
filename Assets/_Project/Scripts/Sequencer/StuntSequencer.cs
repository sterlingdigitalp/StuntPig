using System;
using StuntPig.Core.Events;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Sequencer
{
    public enum StuntSequencerPhase
    {
        Idle,
        Running,
        Transitioning,
        Completed,
        Failed
    }

    /// <summary>
    /// Data-driven act sequencer. Executes a stunt as a choreographed performance.
    /// </summary>
    public sealed class StuntSequencer
    {
        private readonly EventBus _eventBus;
        private readonly StuntSession _session;
        private readonly Func<LuckyRollContext, bool> _luckyEvaluator;

        private StuntDefinition _definition;
        private StuntSequencerPhase _phase = StuntSequencerPhase.Idle;
        private int _currentActIndex = -1;
        private float _actElapsed;
        private float _transitionElapsed;
        private float _totalElapsed;
        private int _actsCompleted;
        private int _totalStyleScore;
        private float _lastAccuracy = 1f;
        private bool _recoverUsedForAct;
        private bool _gestureSatisfiedForAct;

        public StuntSequencerPhase Phase => _phase;
        public bool IsRunning => _phase == StuntSequencerPhase.Running || _phase == StuntSequencerPhase.Transitioning;
        public bool IsEnabled => _definition != null && _definition.ActCount > 0;
        public bool ShouldDeferStateTransition => _phase == StuntSequencerPhase.Running || _phase == StuntSequencerPhase.Transitioning;
        public int CurrentActIndex => _currentActIndex;
        public StuntActDefinition CurrentAct => _definition?.GetAct(_currentActIndex);
        public string StuntId => _definition?.StuntId ?? string.Empty;

        public StuntSequencer(
            EventBus eventBus,
            StuntSession session,
            Func<LuckyRollContext, bool> luckyEvaluator = null)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _luckyEvaluator = luckyEvaluator;
        }

        public void SetDefinition(StuntDefinition definition)
        {
            _definition = definition;
        }

        public bool TryStart(string stuntId)
        {
            if (_definition == null || !string.Equals(_definition.StuntId, stuntId, StringComparison.Ordinal))
            {
                return false;
            }

            RestartInternal("start");
            EnterAct(0);
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning && _phase != StuntSequencerPhase.Transitioning)
            {
                return;
            }

            var dt = Math.Max(0f, deltaTime);
            _totalElapsed += dt;

            if (_phase == StuntSequencerPhase.Transitioning)
            {
                _transitionElapsed += dt;
                var act = CurrentAct;
                var delay = act?.TransitionDelaySeconds ?? 0.25f;
                if (_transitionElapsed >= delay)
                {
                    AdvanceToNextAct();
                }

                return;
            }

            _actElapsed += dt;
            EvaluateActProgress();
        }

        public void OnGestureCompleted(float accuracy, float quality, float confidence)
        {
            if (_phase != StuntSequencerPhase.Running)
            {
                return;
            }

            var act = CurrentAct;
            if (act == null)
            {
                return;
            }

            if (act.AdvanceMode == ActAdvanceMode.Timer && !act.EndsStuntOnSuccess)
            {
                return;
            }

            _lastAccuracy = Math.Clamp(accuracy, 0f, 1f);
            _gestureSatisfiedForAct = true;

            if (_lastAccuracy >= act.SuccessAccuracyThreshold)
            {
                CompleteCurrentAct(_lastAccuracy);
            }
        }

        public void OnGestureFailed(string reason, float quality, float confidence)
        {
            if (_phase != StuntSequencerPhase.Running)
            {
                return;
            }

            HandleActFailure(reason ?? "Gesture failed", quality, confidence);
        }

        public void Restart(string reason = "restart")
        {
            if (_definition == null)
            {
                return;
            }

            RestartInternal(reason);
            EnterAct(0);
        }

        public void Stop()
        {
            _phase = StuntSequencerPhase.Idle;
            _currentActIndex = -1;
            _gestureSatisfiedForAct = false;
            _recoverUsedForAct = false;
        }

        private void RestartInternal(string reason)
        {
            _phase = StuntSequencerPhase.Idle;
            _currentActIndex = -1;
            _actElapsed = 0f;
            _transitionElapsed = 0f;
            _totalElapsed = 0f;
            _actsCompleted = 0;
            _totalStyleScore = 0;
            _lastAccuracy = 1f;
            _recoverUsedForAct = false;
            _gestureSatisfiedForAct = false;

            if (_definition != null)
            {
                _eventBus.Publish(new StuntRestartedEvent(_definition.StuntId, reason));
            }
        }

        private void EnterAct(int actIndex)
        {
            if (_definition == null || actIndex < 0 || actIndex >= _definition.ActCount)
            {
                CompleteStunt(success: true);
                return;
            }

            _phase = StuntSequencerPhase.Running;
            _currentActIndex = actIndex;
            _actElapsed = 0f;
            _transitionElapsed = 0f;
            _recoverUsedForAct = false;
            _gestureSatisfiedForAct = false;

            var act = CurrentAct;
            _session.ResetGestureState(act.ActIndex + 1);

            _eventBus.Publish(new ActStartedEvent(
                _definition.StuntId,
                act.ActIndex,
                act.ActId,
                act.ExpectedMotion,
                act.AnimationCue,
                act.CameraCue,
                act.AudioCue,
                act.DurationSeconds));
        }

        private void EvaluateActProgress()
        {
            var act = CurrentAct;
            if (act == null)
            {
                return;
            }

            var duration = Math.Max(0.001f, act.DurationSeconds);
            var progress = Math.Clamp(_actElapsed / duration, 0f, 1f);
            var remaining = Math.Max(0f, act.DurationSeconds - _actElapsed);
            _eventBus.Publish(new ActProgressEvent(
                act.ActIndex,
                progress,
                remaining,
                act.ExpectedMotion.ToString()));

            switch (act.AdvanceMode)
            {
                case ActAdvanceMode.PlaceholderSkip:
                    if (_actElapsed >= Math.Min(0.35f, act.DurationSeconds))
                    {
                        CompleteCurrentAct(1f);
                    }

                    break;

                case ActAdvanceMode.Timer:
                    if (_actElapsed >= act.DurationSeconds)
                    {
                        CompleteCurrentAct(1f);
                    }

                    break;

                case ActAdvanceMode.GestureSuccess:
                    if (_actElapsed >= act.DurationSeconds && !_gestureSatisfiedForAct)
                    {
                        HandleActFailure("Act timed out", _session.GestureQuality, _session.GestureConfidence);
                    }

                    break;

                case ActAdvanceMode.TimerOrGestureSuccess:
                    if (_gestureSatisfiedForAct)
                    {
                        break;
                    }

                    if (_actElapsed >= act.DurationSeconds)
                    {
                        CompleteCurrentAct(1f);
                    }

                    break;
            }
        }

        private void CompleteCurrentAct(float accuracy)
        {
            var act = CurrentAct;
            if (act == null || _phase != StuntSequencerPhase.Running)
            {
                return;
            }

            _actsCompleted++;
            var scoreDelta = act.ScoreBase + (accuracy >= act.SuccessAccuracyThreshold ? act.ScoreBonus : 0);
            _totalStyleScore += scoreDelta;
            _lastAccuracy = accuracy;

            _eventBus.Publish(new ActCompletedEvent(
                _definition.StuntId,
                act.ActIndex,
                act.ActId,
                accuracy,
                scoreDelta,
                _actElapsed));

            if (act.EndsStuntOnSuccess)
            {
                CompleteStunt(success: true);
                return;
            }

            BeginTransition();
        }

        private void HandleActFailure(string reason, float quality, float confidence)
        {
            var act = CurrentAct;
            if (act == null || _phase != StuntSequencerPhase.Running)
            {
                return;
            }

            _eventBus.Publish(new ActFailedEvent(
                _definition.StuntId,
                act.ActIndex,
                act.ActId,
                reason));

            switch (act.FailPolicy)
            {
                case ActFailPolicy.RecoverOnce:
                    if (!_recoverUsedForAct)
                    {
                        _recoverUsedForAct = true;
                        _actElapsed = 0f;
                        _gestureSatisfiedForAct = false;
                        _eventBus.Publish(new ActRecoveredEvent(
                            _definition.StuntId,
                            act.ActIndex,
                            act.ActId,
                            reason));
                        return;
                    }

                    FailStunt(reason);
                    break;

                case ActFailPolicy.RecoverAndAdvance:
                    _eventBus.Publish(new ActRecoveredEvent(
                        _definition.StuntId,
                        act.ActIndex,
                        act.ActId,
                        reason));
                    BeginTransition();
                    break;

                case ActFailPolicy.LuckyOrEndStunt:
                    if (TryTriggerLucky(act, quality, confidence, reason))
                    {
                        CompleteCurrentAct(Math.Max(quality, confidence));
                        return;
                    }

                    FailStunt(reason);
                    break;

                default:
                    FailStunt(reason);
                    break;
            }
        }

        private bool TryTriggerLucky(StuntActDefinition act, float quality, float confidence, string reason)
        {
            var nearMiss = quality >= act.LuckyQualityThreshold || confidence >= act.LuckyQualityThreshold;
            var lucky = _luckyEvaluator?.Invoke(new LuckyRollContext(
                gestureQuality: quality,
                gestureConfidence: confidence,
                isNearMiss: nearMiss)) ?? nearMiss;

            if (!lucky)
            {
                return false;
            }

            _eventBus.Publish(new SequencerLuckyTriggeredEvent(
                _definition.StuntId,
                act.ActIndex,
                act.ActId,
                reason));

            return true;
        }

        private void BeginTransition()
        {
            _phase = StuntSequencerPhase.Transitioning;
            _transitionElapsed = 0f;
        }

        private void AdvanceToNextAct()
        {
            var act = CurrentAct;
            var nextIndex = act != null
                ? act.ResolveNextActIndex(_currentActIndex + 1)
                : _currentActIndex + 1;

            if (nextIndex < 0 || nextIndex >= _definition.ActCount)
            {
                CompleteStunt(success: true);
                return;
            }

            EnterAct(nextIndex);
        }

        private void CompleteStunt(bool success)
        {
            _phase = success ? StuntSequencerPhase.Completed : StuntSequencerPhase.Failed;

            if (success)
            {
                _session.MarkGestureCompleted(_lastAccuracy, _session.GestureConfidence, _session.GestureQuality);
                _eventBus.Publish(new StuntCompletedEvent(
                    _definition.StuntId,
                    _totalElapsed,
                    _actsCompleted,
                    _totalStyleScore,
                    _lastAccuracy));
            }
            else
            {
                _session.MarkGestureFailed(_session.FailureReason ?? "Stunt failed");
            }
        }

        private void FailStunt(string reason)
        {
            var act = CurrentAct;
            _phase = StuntSequencerPhase.Failed;
            _session.MarkGestureFailed(reason);

            _eventBus.Publish(new StuntFailedEvent(
                _definition.StuntId,
                act?.ActIndex ?? _currentActIndex,
                act?.ActId ?? string.Empty,
                reason,
                _totalElapsed));
        }
    }
}
