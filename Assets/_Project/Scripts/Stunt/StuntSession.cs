using System;

namespace StuntPig.Core.Stunt
{
    /// <summary>
    /// Mutable runtime data for the currently active stunt attempt.
    /// </summary>
    public sealed class StuntSession
    {
        public string StuntId { get; private set; }
        public int ActiveGestureId { get; private set; }
        public float ElapsedSeconds { get; private set; }
        public float TimeoutSeconds { get; private set; }
        public bool IsActive { get; private set; }
        public bool GestureCompleted { get; private set; }
        public bool GestureFailed { get; private set; }
        public float GestureAccuracy { get; private set; }
        public float GestureConfidence { get; private set; }
        public float GestureQuality { get; private set; }
        public float GestureDurationSeconds { get; private set; }
        public float GestureIntensity { get; private set; }
        public string FailureReason { get; private set; }
        public StuntOutcome? ResolvedOutcome { get; private set; }

        public void Begin(string stuntId, float timeoutSeconds)
        {
            StuntId = stuntId ?? string.Empty;
            TimeoutSeconds = Math.Max(0f, timeoutSeconds);
            ElapsedSeconds = 0f;
            ActiveGestureId = 0;
            GestureCompleted = false;
            GestureFailed = false;
            GestureAccuracy = 0f;
            GestureConfidence = 0f;
            GestureQuality = 0f;
            GestureDurationSeconds = 0f;
            GestureIntensity = 0f;
            FailureReason = null;
            ResolvedOutcome = null;
            IsActive = true;
        }

        public void SetActiveGesture(int gestureId)
        {
            ActiveGestureId = gestureId;
        }

        public void ResetGestureState(int gestureId)
        {
            ActiveGestureId = gestureId;
            GestureCompleted = false;
            GestureFailed = false;
            GestureAccuracy = 0f;
            FailureReason = null;
        }

        public void SetTimeoutSeconds(float timeoutSeconds)
        {
            TimeoutSeconds = Math.Max(0f, timeoutSeconds);
        }

        public void RecordGestureMetrics(
            float confidence,
            float quality,
            float durationSeconds,
            float intensity)
        {
            GestureConfidence = Math.Clamp(confidence, 0f, 1f);
            GestureQuality = Math.Clamp(quality, 0f, 1f);
            GestureDurationSeconds = Math.Max(0f, durationSeconds);
            GestureIntensity = Math.Clamp(intensity, 0f, 1f);
        }

        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            ElapsedSeconds += Math.Max(0f, deltaTime);
        }

        public bool HasTimedOut()
        {
            return TimeoutSeconds > 0f && ElapsedSeconds >= TimeoutSeconds;
        }

        public void MarkGestureCompleted(
            float accuracy,
            float confidence = 1f,
            float quality = 0f,
            float durationSeconds = 0f,
            float intensity = 0f)
        {
            GestureCompleted = true;
            GestureFailed = false;
            GestureAccuracy = Math.Clamp(accuracy, 0f, 1f);
            RecordGestureMetrics(confidence, quality, durationSeconds, intensity);
            FailureReason = null;
        }

        public void MarkGestureFailed(string reason)
        {
            GestureFailed = true;
            GestureCompleted = false;
            FailureReason = reason;
            GestureAccuracy = 0f;
        }

        public void SetResolvedOutcome(StuntOutcome outcome)
        {
            ResolvedOutcome = outcome;
        }

        public void End()
        {
            IsActive = false;
        }

        public void Reset()
        {
            StuntId = string.Empty;
            ActiveGestureId = 0;
            ElapsedSeconds = 0f;
            TimeoutSeconds = 0f;
            IsActive = false;
            GestureCompleted = false;
            GestureFailed = false;
            GestureAccuracy = 0f;
            GestureConfidence = 0f;
            GestureQuality = 0f;
            GestureDurationSeconds = 0f;
            GestureIntensity = 0f;
            FailureReason = null;
            ResolvedOutcome = null;
        }
    }
}
