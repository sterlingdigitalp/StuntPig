using System;
using StuntPig.Contracts.Motion;
using StuntPig.Core.Sequencer;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    public sealed class StubMotionInputProvider : MonoBehaviour, IActAwareMotionInputProvider
    {
        public event Action<GestureSampleData> GestureStarted;
        public event Action<GestureSampleData> GestureUpdated;
        public event Action<GestureSampleData> GestureCompleted;
        public event Action<GestureSampleData> GestureFailed;
        public event Action<MotionRejectionData> MotionRejected;

        private ActMotionContext actContext = ActMotionContext.Legacy;
        private bool isEnabled;

        public ActMotionContext ActContext => actContext;
        private readonly ActMotionGate actMotionGate = new ActMotionGate();

        public bool UsesLegacyDetection => !actContext.SequencerEnabled;
        public bool UsesActAwareDetection =>
            actContext.SequencerEnabled && actMotionGate.RequiresMotionInput(actContext.ExpectedMotion);

        public void SetActMotionContext(ActMotionContext context)
        {
            actContext = context;
        }

        public MotionSensorSnapshot GetSensorSnapshot()
        {
            return new MotionSensorSnapshot(Vector3.zero, Vector3.zero, 0f, 0f, false, true);
        }

        public void Enable()
        {
            isEnabled = true;
            UnityEngine.Debug.Log($"{nameof(StubMotionInputProvider)} enabled.", this);
        }

        public void Disable()
        {
            isEnabled = false;
            UnityEngine.Debug.Log($"{nameof(StubMotionInputProvider)} disabled.", this);
        }

        public void SimulateGestureStarted(float normalizedIntensity = 1f)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureStarted?.Invoke(CreateSample(normalizedIntensity));
        }

        public void SimulateGestureUpdated(float normalizedIntensity = 1f)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureUpdated?.Invoke(CreateSample(normalizedIntensity));
        }

        public void SimulateGestureCompleted(float normalizedIntensity = 1f)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureCompleted?.Invoke(CreateSample(normalizedIntensity));
        }

        public void SimulateGestureFailed(float normalizedIntensity = 0f)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureFailed?.Invoke(CreateSample(normalizedIntensity, isValid: false));
        }

        public void SimulateGestureStarted(
            float normalizedIntensity = 1f,
            StuntMotionType detectedMotion = StuntMotionType.None,
            string feedbackId = null)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureStarted?.Invoke(CreateSample(normalizedIntensity, true, detectedMotion, feedbackId));
        }

        public void SimulateGestureCompleted(
            float normalizedIntensity = 1f,
            StuntMotionType detectedMotion = StuntMotionType.None,
            string feedbackId = null)
        {
            if (!isEnabled)
            {
                return;
            }

            GestureCompleted?.Invoke(CreateSample(normalizedIntensity, true, detectedMotion, feedbackId));
        }

        private GestureSampleData CreateSample(
            float normalizedIntensity,
            bool isValid = true,
            StuntMotionType detectedMotion = StuntMotionType.None,
            string feedbackId = null)
        {
            return new GestureSampleData(
                Time.time,
                normalizedIntensity,
                isValid,
                isValid ? normalizedIntensity : 0f,
                isValid ? normalizedIntensity : 0f,
                0f,
                detectedMotion,
                feedbackId);
        }
    }
}