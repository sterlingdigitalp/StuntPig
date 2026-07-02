using System;
using StuntPig.Core.Events;
using StuntPig.Core.Sequencer;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using StuntPig.Integrations.Animation;
using StuntPig.Integrations.UI;
using UnityEngine;

namespace StuntPig.Integrations.Performance
{
    public sealed class PerformanceConductor : MonoBehaviour
    {
        private EventBus eventBus;
        private PigAnimationController pigAnimation;
        private PigGameHUDController hudController;
        private CameraDirector cameraDirector;

        private int currentActIndex = -1;
        private float actElapsed;
        private bool isSubscribed;
        private bool stuntActive;

        public int CurrentActIndex => currentActIndex;
        public bool IsStuntActive => stuntActive;
        public float ActElapsed => actElapsed;

        public void Initialize(
            EventBus bus,
            PigAnimationController animation,
            PigGameHUDController hud,
            CameraDirector camera)
        {
            eventBus = bus;
            pigAnimation = animation;
            hudController = hud;
            cameraDirector = camera;
            Subscribe();
        }

        public void Shutdown()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (isSubscribed || eventBus == null) return;
            eventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
            eventBus.Subscribe<ActStartedEvent>(OnActStarted);
            eventBus.Subscribe<ActCompletedEvent>(OnActCompleted);
            eventBus.Subscribe<ActFailedEvent>(OnActFailed);
            eventBus.Subscribe<GestureStartedEvent>(OnGestureStarted);
            eventBus.Subscribe<GestureUpdatedEvent>(OnGestureUpdated);
            eventBus.Subscribe<GestureCompletedEvent>(OnGestureCompleted);
            eventBus.Subscribe<ActProgressEvent>(OnActProgress);
            eventBus.Subscribe<StuntCompletedEvent>(OnStuntCompleted);
            eventBus.Subscribe<StuntFailedEvent>(OnStuntFailed);
            eventBus.Subscribe<AgainRequestedEvent>(OnAgainRequested);
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null) return;
            eventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
            eventBus.Unsubscribe<ActStartedEvent>(OnActStarted);
            eventBus.Unsubscribe<ActCompletedEvent>(OnActCompleted);
            eventBus.Unsubscribe<ActFailedEvent>(OnActFailed);
            eventBus.Unsubscribe<GestureStartedEvent>(OnGestureStarted);
            eventBus.Unsubscribe<GestureUpdatedEvent>(OnGestureUpdated);
            eventBus.Unsubscribe<GestureCompletedEvent>(OnGestureCompleted);
            eventBus.Unsubscribe<ActProgressEvent>(OnActProgress);
            eventBus.Unsubscribe<StuntCompletedEvent>(OnStuntCompleted);
            eventBus.Unsubscribe<StuntFailedEvent>(OnStuntFailed);
            eventBus.Unsubscribe<AgainRequestedEvent>(OnAgainRequested);
            isSubscribed = false;
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            if (evt.NewState == GameStateType.StuntActive)
            {
                stuntActive = true;
                currentActIndex = -1;
                actElapsed = 0f;
            }
            else if (evt.NewState == GameStateType.Ready || evt.NewState == GameStateType.Idle)
            {
                stuntActive = false;
                currentActIndex = -1;
                actElapsed = 0f;
            }
        }

        private void OnActStarted(ActStartedEvent evt)
        {
            currentActIndex = evt.ActIndex;
            actElapsed = 0f;

            if (cameraDirector != null && !string.IsNullOrEmpty(evt.CameraCue))
            {
                cameraDirector.OnActStarted(evt.ActIndex, evt.CameraCue);
            }

            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            if (pigAnimation != null)
            {
                OnActAnimation(evt.ActIndex);
            }

            if (hudController != null)
            {
                hudController.OnActPrompt(evt.ActIndex, evt.ActId);
            }
        }

        private void OnActCompleted(ActCompletedEvent evt)
        {
            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            if (hudController != null)
            {
                hudController.OnActScored(evt.ActIndex, evt.ScoreDelta);
            }
        }

        private void OnActFailed(ActFailedEvent evt)
        {
            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            if (hudController != null)
            {
                hudController.OnActFailed(evt.ActIndex, evt.Reason);
            }
        }

        private void OnGestureStarted(GestureStartedEvent evt)
        {
            if (!stuntActive || currentActIndex < 0) return;

            if (ActPhaseGate.IsPlaceholderAct(currentActIndex)) return;

            var family = ResolveMotionFamilyFromGesture(evt);
            if (!IsMotionAllowed(currentActIndex, family))
            {
                eventBus?.Publish(new PhaseGateRejectedEvent(
                    currentActIndex,
                    family,
                    ActPhaseGate.GetMotionFamily(currentActIndex)));

                if (hudController != null)
                {
                    hudController.OnWrongMotion(currentActIndex, family);
                }
                return;
            }

            eventBus?.Publish(new MotionFamilyChangedEvent(family, $"G{currentActIndex}"));

            if (pigAnimation != null)
            {
                pigAnimation.OnGestureStarted(evt.GestureId);
            }
        }

        private void OnGestureUpdated(GestureUpdatedEvent evt)
        {
            if (!stuntActive || currentActIndex < 0) return;
            if (ActPhaseGate.IsPlaceholderAct(currentActIndex)) return;

            if (pigAnimation != null)
            {
                pigAnimation.OnGestureUpdated(evt.GestureId, evt.Progress);
            }
        }

        private void OnGestureCompleted(GestureCompletedEvent evt)
        {
            if (!stuntActive || currentActIndex < 0) return;
            if (ActPhaseGate.IsPlaceholderAct(currentActIndex)) return;

            if (pigAnimation != null)
            {
                pigAnimation.OnGestureCompleted(evt.GestureId, evt.Accuracy);
            }
        }

        private void OnActProgress(ActProgressEvent evt)
        {
            actElapsed = evt.Progress01 * GetActDuration(evt.ActIndex);
        }

        private void OnStuntCompleted(StuntCompletedEvent evt)
        {
            stuntActive = false;
            const float againDelay = 1.0f;
            eventBus?.Publish(new AgainButtonReadyEvent(againDelay));
        }

        private void OnStuntFailed(StuntFailedEvent evt)
        {
            stuntActive = false;
            const float againDelay = 0.75f;
            eventBus?.Publish(new AgainButtonReadyEvent(againDelay));
        }

        private void OnAgainRequested(AgainRequestedEvent evt)
        {
            currentActIndex = -1;
            actElapsed = 0f;
        }

        private void OnActAnimation(int actIndex)
        {
            switch (actIndex)
            {
                case 0:
                    pigAnimation.OnActEntered(actIndex);
                    break;
                case 1:
                    pigAnimation.OnActEntered(actIndex);
                    pigAnimation.PlayStuntLoop();
                    break;
                case 5:
                    pigAnimation.OnActEntered(actIndex);
                    pigAnimation.PlayStuntStart();
                    break;
                case 6:
                    pigAnimation.OnActEntered(actIndex);
                    pigAnimation.PlayStuntLoop();
                    break;
                case 9:
                    pigAnimation.OnActEntered(actIndex);
                    break;
                case 10:
                    pigAnimation.OnActEntered(actIndex);
                    pigAnimation.PlaySuccess();
                    break;
                default:
                    if (actIndex >= 1 && actIndex <= 8)
                    {
                        pigAnimation.PlayStuntLoop();
                    }
                    break;
            }
        }

        private static string ResolveMotionFamily(StuntMotionType motion)
        {
            return motion switch
            {
                StuntMotionType.Hold => "Hold",
                StuntMotionType.LeanLeft or StuntMotionType.LeanRight or StuntMotionType.Pump => "Lean",
                StuntMotionType.Crouch => "Crouch",
                StuntMotionType.Pop => "Pop",
                StuntMotionType.WristRoll => "Flip",
                StuntMotionType.CounterRoll => "Counter",
                StuntMotionType.Level => "Level",
                StuntMotionType.Aim => "Aim",
                StuntMotionType.Absorb => "Absorb",
                StuntMotionType.Celebrate => "Celebrate",
                _ => "Hold"
            };
        }

        private static string ResolveMotionFamilyFromGesture(GestureStartedEvent evt)
        {
            if (evt.Intensity > 0.7f && evt.DurationSeconds < 0.4f)
            {
                return "Pop";
            }
            if (evt.Intensity > 0.5f && evt.DurationSeconds < 0.8f)
            {
                return "Flip";
            }
            return "Hold";
        }

        private static bool IsMotionAllowed(int actIndex, string motionFamily)
        {
            return ActPhaseGate.ActMotionFamilies.TryGetValue(actIndex, out var families)
                && families.Contains(motionFamily);
        }

        private static float GetActDuration(int actIndex)
        {
            return actIndex switch
            {
                0 => 5f,
                1 => 8f,
                2 => 10f,
                3 => 8f,
                4 => 6f,
                5 => 4f,
                6 => 8f,
                7 => 8f,
                8 => 6f,
                9 => 8f,
                10 => 8f,
                _ => 5f
            };
        }
    }
}
