using System;
using StuntPig.Contracts.Motion;
using StuntPig.Core.Sequencer;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    public enum MotionCalibrationState
    {
        Unsupported,
        Uncalibrated,
        Pending,
        Calibrated
    }

    public enum MotionGestureState
    {
        Idle,
        Started,
        Tracking,
        Completed,
        Failed,
        TimedOut
    }

    public sealed class DeviceMotionInputProvider : MonoBehaviour, IActAwareMotionInputProvider
    {
        public event Action<GestureSampleData> GestureStarted;
        public event Action<GestureSampleData> GestureUpdated;
        public event Action<GestureSampleData> GestureCompleted;
        public event Action<GestureSampleData> GestureFailed;
        public event Action<MotionRejectionData> MotionRejected;

        [SerializeField] private DeviceMotionInputSettings settings = new DeviceMotionInputSettings();

        private readonly ActMotionGate actMotionGate = new ActMotionGate();
        private ActMotionDetector actMotionDetector;
        private ActMotionContext actContext = ActMotionContext.Legacy;
        private StuntMotionType editorSimulatedMotion = StuntMotionType.None;

        private bool isEnabled;
        private bool sensorsActive;
        private bool gyroAvailable;
        private bool calibrationRequested;
        private bool simulatedGestureActive;
        private bool startThresholdHit;
        private bool accelerationThresholdHit;
        private bool gyroThresholdHit;
        private bool restoreSensorStateAfterSimulationFrame;

        private float gestureElapsed;
        private float gestureCooldownRemaining;
        private float updateElapsed;
        private float accumulatedAngularMotion;
        private float peakAcceleration;
        private float simulatedGestureElapsed;

        private Vector3 neutralAcceleration;
        private Quaternion neutralAttitude = Quaternion.identity;
        private Vector3 rawAcceleration;
        private Vector3 calibratedAcceleration;
        private Vector3 filteredAcceleration;
        private Vector3 rawGyroRotationRate;
        private Vector3 clampedGyroRotationRate;
        private Quaternion rawAttitude = Quaternion.identity;
        private Quaternion calibratedAttitude = Quaternion.identity;
        private string lastEmittedMotionEvent = "None";

        public MotionCalibrationState CalibrationState { get; private set; } = MotionCalibrationState.Uncalibrated;
        public MotionGestureState GestureState { get; private set; } = MotionGestureState.Idle;
        public bool IsCalibrated => CalibrationState == MotionCalibrationState.Calibrated;
        public bool GyroAvailable => gyroAvailable;
        public bool SensorsActive => sensorsActive;
        public Vector3 RawAcceleration => rawAcceleration;
        public Vector3 CalibratedAcceleration => calibratedAcceleration;
        public Vector3 FilteredAcceleration => filteredAcceleration;
        public Vector3 GyroRotationRate => clampedGyroRotationRate;
        public Quaternion CalibratedAttitude => calibratedAttitude;
        public string LastEmittedMotionEvent => lastEmittedMotionEvent;
        public ActMotionContext ActContext => actContext;
        public bool UsesLegacyDetection => !actContext.SequencerEnabled;
        public bool UsesActAwareDetection =>
            actContext.SequencerEnabled && actMotionGate.RequiresMotionInput(actContext.ExpectedMotion);
        public bool ShowDebugOverlay
        {
            get => settings.ShowDebugOverlay;
            set => settings.SetShowDebugOverlay(value);
        }

        private void Awake()
        {
            actMotionDetector = new ActMotionDetector(actMotionGate);
        }

        public void SetActMotionContext(ActMotionContext context)
        {
            actContext = context;
            actMotionDetector ??= new ActMotionDetector(actMotionGate);
            actMotionDetector.ResetTracking();
            ResetGesture();
        }

        public MotionSensorSnapshot GetSensorSnapshot()
        {
            return actMotionDetector.BuildSnapshot(
                filteredAcceleration,
                clampedGyroRotationRate,
                gyroAvailable,
                IsCalibrated);
        }

        public void Enable()
        {
            actMotionDetector ??= new ActMotionDetector(actMotionGate);
            isEnabled = true;
            ResetGesture();
            ConfigureSensors();

            CalibrationState = sensorsActive || CanSimulateInEditor()
                ? MotionCalibrationState.Uncalibrated
                : MotionCalibrationState.Unsupported;

            if (settings.AutoCalibrateOnEnable)
            {
                RequestCalibration();
            }

            UnityEngine.Debug.Log(
                $"{nameof(DeviceMotionInputProvider)} enabled. SensorsActive={sensorsActive}, GyroAvailable={gyroAvailable}.",
                this);
        }

        public void Disable()
        {
            isEnabled = false;
            sensorsActive = false;
            simulatedGestureActive = false;
            ResetGesture();

            if (gyroAvailable)
            {
                Input.gyro.enabled = false;
            }

            UnityEngine.Debug.Log($"{nameof(DeviceMotionInputProvider)} disabled.", this);
        }

        [ContextMenu("Calibrate Neutral Motion")]
        public void RequestCalibration()
        {
            calibrationRequested = true;
            CalibrationState = sensorsActive || CanSimulateInEditor()
                ? MotionCalibrationState.Pending
                : MotionCalibrationState.Unsupported;
        }

        public string GetDebugSummary()
        {
            return
                $"Device Motion\n" +
                $"Sensors: {(sensorsActive ? "Active" : "Inactive")}  Gyro: {(gyroAvailable ? "Yes" : "No")}\n" +
                $"Calibration: {CalibrationState}\n" +
                $"Raw Accel: {FormatVector(rawAcceleration)}\n" +
                $"Filtered Accel: {FormatVector(filteredAcceleration)} |mag|={filteredAcceleration.magnitude:0.00}\n" +
                $"Gyro Rate: {FormatVector(clampedGyroRotationRate)} |mag|={clampedGyroRotationRate.magnitude:0.00}\n" +
                $"Gesture: {GestureState}  Progress={CalculateProgress():0.00}\n" +
                $"Act: {(actContext.ActIndex >= 0 ? actContext.ActIndex.ToString() : "-")}  Expected: {actContext.ExpectedMotion}\n" +
                $"Mode: {(UsesActAwareDetection ? "Act-aware" : "Legacy flip/whip")}\n" +
                $"Thresholds: start={startThresholdHit} accel={accelerationThresholdHit} gyro={gyroThresholdHit}\n" +
                $"Last Event: {lastEmittedMotionEvent}\n" +
                $"Keys: {settings.RecalibrateKey}=calibrate {settings.SimulateHoldKey}=hold {settings.SimulatePumpKey}=pump\n" +
                $"      {settings.SimulatePopKey}=pop {settings.SimulateWristRollKey}=roll {settings.SimulateAbsorbKey}=absorb";
        }

        private void Update()
        {
            if (!isEnabled)
            {
                return;
            }

            if (Input.GetKeyDown(settings.RecalibrateKey))
            {
                RequestCalibration();
            }

            var deltaTime = Time.deltaTime;
            if (deltaTime <= 0f)
            {
                return;
            }

            if (sensorsActive)
            {
                CaptureSensorSample();
            }
            else if (CanSimulateInEditor())
            {
                CaptureEditorNeutralSample();
            }

            if (calibrationRequested)
            {
                CalibrateNeutral();
            }

            UpdateEditorSimulation(deltaTime);

            if (!sensorsActive || (settings.RequireCalibration && !IsCalibrated))
            {
                return;
            }

            actMotionDetector.TickWrongMotionCooldown(deltaTime);

            if (UsesActAwareDetection)
            {
                DetectActMotion(deltaTime);
            }
            else
            {
                DetectFlipWhipGesture(deltaTime);
            }

            if (restoreSensorStateAfterSimulationFrame)
            {
                var gestureStillActive = GestureState == MotionGestureState.Started ||
                    GestureState == MotionGestureState.Tracking;
                if (!gestureStillActive)
                {
                    restoreSensorStateAfterSimulationFrame = false;
                    sensorsActive = ShouldUseDeviceSensors();
                    gyroAvailable = SystemInfo.supportsGyroscope;
                }
            }
        }

        private void OnGUI()
        {
            if (!settings.ShowDebugOverlay)
            {
                return;
            }

            var rect = new Rect(16f, 132f, 430f, 210f);
            GUI.Box(rect, GUIContent.none);
            GUI.Label(new Rect(rect.x + 10f, rect.y + 8f, rect.width - 20f, rect.height - 16f), GetDebugSummary());
        }

        private void ConfigureSensors()
        {
            gyroAvailable = SystemInfo.supportsGyroscope;
            sensorsActive = ShouldUseDeviceSensors();

            if (gyroAvailable && sensorsActive)
            {
                Input.gyro.updateInterval = settings.GyroUpdateInterval;
                Input.gyro.enabled = true;
            }
        }

        private bool ShouldUseDeviceSensors()
        {
            if (Application.isMobilePlatform)
            {
                return true;
            }

            return Application.isEditor && settings.ForceDeviceSensorsInEditor;
        }

        private bool CanSimulateInEditor()
        {
            return Application.isEditor && settings.AllowEditorSimulation;
        }

        private void CaptureSensorSample()
        {
            rawAcceleration = Input.acceleration;

            if (gyroAvailable)
            {
                rawGyroRotationRate = Input.gyro.rotationRateUnbiased;
                if (rawGyroRotationRate == Vector3.zero)
                {
                    rawGyroRotationRate = Input.gyro.rotationRate;
                }

                rawAttitude = GyroToUnity(Input.gyro.attitude);
            }
            else
            {
                rawGyroRotationRate = Vector3.zero;
                rawAttitude = Quaternion.identity;
            }

            ProcessSample();
        }

        private void CaptureEditorNeutralSample()
        {
            rawAcceleration = Vector3.zero;
            rawGyroRotationRate = Vector3.zero;
            rawAttitude = Quaternion.identity;
            ProcessSample();
        }

        private void ProcessSample()
        {
            calibratedAcceleration = rawAcceleration - neutralAcceleration;
            calibratedAcceleration = Vector3.ClampMagnitude(calibratedAcceleration, settings.MaxAccelerationMagnitude);

            if (calibratedAcceleration.magnitude < settings.AccelerationDeadZone)
            {
                calibratedAcceleration = Vector3.zero;
            }

            filteredAcceleration = Vector3.Lerp(
                filteredAcceleration,
                calibratedAcceleration,
                settings.AccelerationLowPassAlpha);

            clampedGyroRotationRate = Vector3.ClampMagnitude(rawGyroRotationRate, settings.MaxGyroMagnitude);
            calibratedAttitude = gyroAvailable
                ? Quaternion.Inverse(neutralAttitude) * rawAttitude
                : Quaternion.identity;
        }

        private void CalibrateNeutral()
        {
            calibrationRequested = false;
            neutralAcceleration = rawAcceleration;
            neutralAttitude = gyroAvailable ? rawAttitude : Quaternion.identity;
            calibratedAcceleration = Vector3.zero;
            filteredAcceleration = Vector3.zero;
            CalibrationState = MotionCalibrationState.Calibrated;
            lastEmittedMotionEvent = "Calibrated";
        }

        private void DetectActMotion(float deltaTime)
        {
            if (gestureCooldownRemaining > 0f)
            {
                gestureCooldownRemaining -= deltaTime;
                if (gestureCooldownRemaining <= 0f)
                {
                    ResetGesture();
                }

                return;
            }

            var snapshot = GetSensorSnapshot();

            if (actMotionDetector.TryEmitWrongMotion(actContext, snapshot, out var rejection))
            {
                MotionRejected?.Invoke(rejection);
            }

            if (!actMotionGate.RequiresMotionInput(actContext.ExpectedMotion))
            {
                return;
            }

            if (GestureState == MotionGestureState.Idle)
            {
                if (actMotionDetector.TryAdvanceActGesture(
                    actContext,
                    snapshot,
                    deltaTime,
                    GestureState,
                    out _,
                    out var detected,
                    out _))
                {
                    BeginActGesture(detected);
                }

                return;
            }

            if (GestureState != MotionGestureState.Started && GestureState != MotionGestureState.Tracking)
            {
                return;
            }

            GestureState = MotionGestureState.Tracking;
            gestureElapsed += deltaTime;
            updateElapsed += deltaTime;

            if (actMotionDetector.TryAdvanceActGesture(
                actContext,
                snapshot,
                deltaTime,
                GestureState,
                out var progress,
                out var detectedMotion,
                out var feedbackId))
            {
                if (updateElapsed >= settings.UpdateEventInterval)
                {
                    updateElapsed = 0f;
                    EmitGestureUpdated(progress, detectedMotion, feedbackId);
                }

                if (progress >= 1f && string.IsNullOrEmpty(feedbackId))
                {
                    GestureState = MotionGestureState.Completed;
                    EmitGestureCompleted(progress, detectedMotion, feedbackId);
                    FinishGesture();
                    return;
                }

                if (!string.IsNullOrEmpty(feedbackId))
                {
                    GestureState = MotionGestureState.Failed;
                    EmitGestureFailed(feedbackId, detectedMotion);
                    FinishGesture();
                }

                return;
            }

            if (gestureElapsed > actContext.ActDurationSeconds + 0.5f)
            {
                GestureState = MotionGestureState.TimedOut;
                EmitGestureFailed("timed_out", actContext.ExpectedMotion);
                FinishGesture();
            }
        }

        private void BeginActGesture(StuntMotionType detectedMotion)
        {
            GestureState = MotionGestureState.Started;
            gestureElapsed = 0f;
            updateElapsed = 0f;
            actMotionDetector.BeginGestureTracking();
            EmitGestureStarted(0.1f, detectedMotion, string.Empty);
        }

        private void DetectFlipWhipGesture(float deltaTime)
        {
            if (gestureCooldownRemaining > 0f)
            {
                gestureCooldownRemaining -= deltaTime;
                if (gestureCooldownRemaining <= 0f)
                {
                    ResetGesture();
                }

                return;
            }

            var accelerationMagnitude = filteredAcceleration.magnitude;
            var gyroMagnitude = gyroAvailable ? clampedGyroRotationRate.magnitude : 0f;

            accelerationThresholdHit = accelerationMagnitude >= settings.StartAccelerationG;
            gyroThresholdHit = gyroAvailable && gyroMagnitude >= settings.StartGyroRadPerSecond;
            startThresholdHit = gyroAvailable
                ? accelerationThresholdHit && gyroThresholdHit
                : accelerationMagnitude >= settings.CompleteAccelerationG;

            if (GestureState == MotionGestureState.Idle)
            {
                if (startThresholdHit)
                {
                    BeginGesture(accelerationMagnitude, gyroMagnitude);
                }

                return;
            }

            if (GestureState != MotionGestureState.Started && GestureState != MotionGestureState.Tracking)
            {
                return;
            }

            GestureState = MotionGestureState.Tracking;
            gestureElapsed += deltaTime;
            updateElapsed += deltaTime;
            peakAcceleration = Mathf.Max(peakAcceleration, accelerationMagnitude);
            accumulatedAngularMotion += gyroMagnitude * deltaTime;

            if (updateElapsed >= settings.UpdateEventInterval)
            {
                updateElapsed = 0f;
                EmitGestureUpdated(CalculateProgress());
            }

            if (HasCompletedGesture())
            {
                GestureState = MotionGestureState.Completed;
                EmitGestureCompleted(CalculateProgress());
                FinishGesture();
                return;
            }

            if (gestureElapsed > settings.MaxGestureDuration)
            {
                GestureState = MotionGestureState.TimedOut;
                EmitGestureFailed("Timed out");
                FinishGesture();
            }
        }

        private void BeginGesture(float accelerationMagnitude, float gyroMagnitude)
        {
            GestureState = MotionGestureState.Started;
            gestureElapsed = 0f;
            updateElapsed = 0f;
            peakAcceleration = accelerationMagnitude;
            accumulatedAngularMotion = 0f;

            if (gyroAvailable)
            {
                accumulatedAngularMotion = gyroMagnitude * Time.deltaTime;
            }

            EmitGestureStarted(CalculateProgress());
        }

        private bool HasCompletedGesture()
        {
            if (gestureElapsed < settings.MinGestureDuration)
            {
                return false;
            }

            if (!gyroAvailable)
            {
                return peakAcceleration >= settings.CompleteAccelerationG;
            }

            return accumulatedAngularMotion >= settings.RequiredAngularMotionRadians
                && peakAcceleration >= settings.CompleteAccelerationG;
        }

        private float CalculateProgress()
        {
            var accelerationProgress = settings.CompleteAccelerationG > 0f
                ? peakAcceleration / settings.CompleteAccelerationG
                : 0f;
            var angularProgress = settings.RequiredAngularMotionRadians > 0f
                ? accumulatedAngularMotion / settings.RequiredAngularMotionRadians
                : 0f;

            return Mathf.Clamp01(Mathf.Max(accelerationProgress, angularProgress));
        }

        private void FinishGesture()
        {
            gestureCooldownRemaining = settings.GestureCooldownSeconds;
            gestureElapsed = 0f;
            updateElapsed = 0f;
            accumulatedAngularMotion = 0f;
            peakAcceleration = 0f;
            startThresholdHit = false;
            accelerationThresholdHit = false;
            gyroThresholdHit = false;
        }

        private void ResetGesture()
        {
            GestureState = MotionGestureState.Idle;
            gestureElapsed = 0f;
            updateElapsed = 0f;
            accumulatedAngularMotion = 0f;
            peakAcceleration = 0f;
            startThresholdHit = false;
            accelerationThresholdHit = false;
            gyroThresholdHit = false;
        }

        private void UpdateEditorSimulation(float deltaTime)
        {
            if (!CanSimulateInEditor())
            {
                return;
            }

            if (Input.GetKeyDown(settings.SimulateGestureKey))
            {
                BeginEditorSimulation(StuntMotionType.WristRoll);
            }

            if (Input.GetKeyDown(settings.SimulateHoldKey))
            {
                BeginEditorSimulation(StuntMotionType.Hold);
            }

            if (Input.GetKeyDown(settings.SimulatePumpKey))
            {
                BeginEditorSimulation(StuntMotionType.Pump);
            }

            if (Input.GetKeyDown(settings.SimulatePopKey))
            {
                BeginEditorSimulation(StuntMotionType.Pop);
            }

            if (Input.GetKeyDown(settings.SimulateWristRollKey))
            {
                BeginEditorSimulation(StuntMotionType.WristRoll);
            }

            if (Input.GetKeyDown(settings.SimulateAbsorbKey))
            {
                BeginEditorSimulation(StuntMotionType.Absorb);
            }

            if (!simulatedGestureActive)
            {
                return;
            }

            simulatedGestureElapsed += deltaTime;
            var normalizedTime = Mathf.Clamp01(simulatedGestureElapsed / settings.SimulatedGestureDuration);
            var wave = Mathf.Sin(normalizedTime * Mathf.PI);
            ApplyEditorSimulationSample(editorSimulatedMotion, wave, normalizedTime);
            ProcessSample();

            if (normalizedTime >= 1f)
            {
                simulatedGestureActive = false;
                restoreSensorStateAfterSimulationFrame = true;
            }
        }

        private void EmitGestureStarted(float normalizedIntensity)
        {
            EmitGestureStarted(normalizedIntensity, StuntMotionType.WristRoll, string.Empty);
        }

        private void EmitGestureUpdated(float normalizedIntensity)
        {
            EmitGestureUpdated(normalizedIntensity, StuntMotionType.WristRoll, string.Empty);
        }

        private void EmitGestureCompleted(float normalizedIntensity)
        {
            EmitGestureCompleted(normalizedIntensity, StuntMotionType.WristRoll, string.Empty);
        }

        private void EmitGestureFailed(string reason)
        {
            EmitGestureFailed(reason, StuntMotionType.None);
        }

        private void EmitGestureStarted(float normalizedIntensity, StuntMotionType detectedMotion, string feedbackId)
        {
            Emit("GestureStarted", GestureStarted, normalizedIntensity, true, gestureElapsed, detectedMotion, feedbackId);
        }

        private void EmitGestureUpdated(float normalizedIntensity, StuntMotionType detectedMotion, string feedbackId)
        {
            Emit("GestureUpdated", GestureUpdated, normalizedIntensity, true, gestureElapsed, detectedMotion, feedbackId);
        }

        private void EmitGestureCompleted(float normalizedIntensity, StuntMotionType detectedMotion, string feedbackId)
        {
            Emit("GestureCompleted", GestureCompleted, normalizedIntensity, true, gestureElapsed, detectedMotion, feedbackId);
        }

        private void EmitGestureFailed(string feedbackId, StuntMotionType detectedMotion)
        {
            Emit($"GestureFailed: {feedbackId}", GestureFailed, 0f, false, gestureElapsed, detectedMotion, feedbackId);
        }

        private void BeginEditorSimulation(StuntMotionType motion)
        {
            simulatedGestureActive = true;
            simulatedGestureElapsed = 0f;
            editorSimulatedMotion = motion;
            sensorsActive = true;
            gyroAvailable = true;
            CalibrationState = MotionCalibrationState.Calibrated;
        }

        private void ApplyEditorSimulationSample(StuntMotionType motion, float wave, float normalizedTime)
        {
            switch (motion)
            {
                case StuntMotionType.Hold:
                    rawAcceleration = new Vector3(0f, -0.02f, 0f);
                    rawGyroRotationRate = Vector3.zero;
                    break;
                case StuntMotionType.Pump:
                    rawAcceleration = new Vector3(Mathf.Sin(normalizedTime * Mathf.PI * 4f) * 0.35f, -1f, 0f);
                    rawGyroRotationRate = Vector3.zero;
                    break;
                case StuntMotionType.Pop:
                    rawAcceleration = new Vector3(0f, -1f + wave * 1.6f, 0f);
                    rawGyroRotationRate = new Vector3(0f, 0f, wave * 2f);
                    break;
                case StuntMotionType.Absorb:
                    rawAcceleration = new Vector3(0f, -1f - wave * 0.55f, 0f);
                    rawGyroRotationRate = Vector3.zero;
                    break;
                default:
                    rawAcceleration = new Vector3(0f, wave * 1.35f, 0f);
                    rawGyroRotationRate = new Vector3(0f, 0f, wave * 12f);
                    rawAttitude = Quaternion.AngleAxis(normalizedTime * 180f, Vector3.forward);
                    break;
            }
        }

        private void Emit(
            string eventName,
            Action<GestureSampleData> callback,
            float normalizedIntensity,
            bool isValid,
            float durationSeconds,
            StuntMotionType detectedMotion = StuntMotionType.None,
            string feedbackId = null)
        {
            lastEmittedMotionEvent = eventName;
            var intensity = Mathf.Clamp01(normalizedIntensity);
            var confidence = isValid ? Mathf.Clamp01((intensity + CalculateProgress()) * 0.5f) : 0f;
            var quality = isValid ? Mathf.Clamp01((confidence + intensity) * 0.5f) : 0f;
            callback?.Invoke(new GestureSampleData(
                Time.time,
                intensity,
                isValid,
                confidence,
                quality,
                durationSeconds,
                detectedMotion,
                feedbackId));

            if (settings.LogEmittedEvents)
            {
                UnityEngine.Debug.Log($"{nameof(DeviceMotionInputProvider)} emitted {eventName}.", this);
            }
        }

        private static Quaternion GyroToUnity(Quaternion q)
        {
            return new Quaternion(q.x, q.y, -q.z, -q.w);
        }

        private static string FormatVector(Vector3 value)
        {
            return $"({value.x:0.00}, {value.y:0.00}, {value.z:0.00})";
        }
    }
}
