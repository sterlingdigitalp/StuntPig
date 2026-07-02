using System;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    [Serializable]
    public sealed class DeviceMotionInputSettings
    {
        [Header("Runtime")]
        [SerializeField] private bool forceDeviceSensorsInEditor;
        [SerializeField] private bool allowEditorSimulation = true;
        [SerializeField] private bool autoCalibrateOnEnable = true;
        [SerializeField] private bool requireCalibration = true;
        [SerializeField] private float gyroUpdateInterval = 0.0167f;

        [Header("Filtering")]
        [SerializeField, Range(0.01f, 1f)] private float accelerationLowPassAlpha = 0.22f;
        [SerializeField] private float accelerationDeadZone = 0.08f;
        [SerializeField] private float maxAccelerationMagnitude = 4f;
        [SerializeField] private float maxGyroMagnitude = 14f;

        [Header("Flip / Whip Gesture")]
        [SerializeField] private float startGyroRadPerSecond = 2.8f;
        [SerializeField] private float startAccelerationG = 0.45f;
        [SerializeField] private float completeAccelerationG = 0.85f;
        [SerializeField] private float requiredAngularMotionRadians = 2.35f;
        [SerializeField] private float minGestureDuration = 0.08f;
        [SerializeField] private float maxGestureDuration = 1.1f;
        [SerializeField] private float gestureCooldownSeconds = 0.35f;
        [SerializeField] private float updateEventInterval = 0.05f;

        [Header("Editor Debug")]
        [SerializeField] private KeyCode recalibrateKey = KeyCode.C;
        [SerializeField] private KeyCode simulateGestureKey = KeyCode.G;
        [SerializeField] private KeyCode simulateHoldKey = KeyCode.H;
        [SerializeField] private KeyCode simulatePumpKey = KeyCode.U;
        [SerializeField] private KeyCode simulatePopKey = KeyCode.O;
        [SerializeField] private KeyCode simulateWristRollKey = KeyCode.R;
        [SerializeField] private KeyCode simulateAbsorbKey = KeyCode.B;
        [SerializeField] private float simulatedGestureDuration = 0.55f;
        [SerializeField] private bool showDebugOverlay;
        [SerializeField] private bool logEmittedEvents;

        public bool ForceDeviceSensorsInEditor => forceDeviceSensorsInEditor;
        public bool AllowEditorSimulation => allowEditorSimulation;
        public bool AutoCalibrateOnEnable => autoCalibrateOnEnable;
        public bool RequireCalibration => requireCalibration;
        public float GyroUpdateInterval => Mathf.Max(0.001f, gyroUpdateInterval);
        public float AccelerationLowPassAlpha => Mathf.Clamp01(accelerationLowPassAlpha);
        public float AccelerationDeadZone => Mathf.Max(0f, accelerationDeadZone);
        public float MaxAccelerationMagnitude => Mathf.Max(0.1f, maxAccelerationMagnitude);
        public float MaxGyroMagnitude => Mathf.Max(0.1f, maxGyroMagnitude);
        public float StartGyroRadPerSecond => Mathf.Max(0f, startGyroRadPerSecond);
        public float StartAccelerationG => Mathf.Max(0f, startAccelerationG);
        public float CompleteAccelerationG => Mathf.Max(0f, completeAccelerationG);
        public float RequiredAngularMotionRadians => Mathf.Max(0f, requiredAngularMotionRadians);
        public float MinGestureDuration => Mathf.Max(0f, minGestureDuration);
        public float MaxGestureDuration => Mathf.Max(MinGestureDuration + 0.01f, maxGestureDuration);
        public float GestureCooldownSeconds => Mathf.Max(0f, gestureCooldownSeconds);
        public float UpdateEventInterval => Mathf.Max(0.01f, updateEventInterval);
        public KeyCode RecalibrateKey => recalibrateKey;
        public KeyCode SimulateGestureKey => simulateGestureKey;
        public KeyCode SimulateHoldKey => simulateHoldKey;
        public KeyCode SimulatePumpKey => simulatePumpKey;
        public KeyCode SimulatePopKey => simulatePopKey;
        public KeyCode SimulateWristRollKey => simulateWristRollKey;
        public KeyCode SimulateAbsorbKey => simulateAbsorbKey;
        public float SimulatedGestureDuration => Mathf.Max(0.05f, simulatedGestureDuration);
        public bool ShowDebugOverlay => showDebugOverlay;
        public bool LogEmittedEvents => logEmittedEvents;

        public void SetShowDebugOverlay(bool enabled)
        {
            showDebugOverlay = enabled;
        }
    }
}
