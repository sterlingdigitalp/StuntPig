# StuntPig v0.1 Motion Sensor Layer

## What Was Built

The prototype now has a real, swappable motion input provider:

- `DeviceMotionInputProvider` implements `IMotionInputProvider`.
- `StubMotionInputProvider` remains available for Editor/debug work.
- `PrototypeWiring` chooses Stub in the Editor by default and Device on mobile builds.
- The existing keyboard debug loop remains intact: Space, S, F, L, R, and Backspace still publish directly to gameplay.

The provider emits the existing motion contract events:

- `GestureStarted`
- `GestureUpdated`
- `GestureCompleted`
- `GestureFailed`

`MotionInputBridge` continues to translate those provider events into the gameplay state machine events.

## Sensor Capture

The provider uses Unity's legacy mobile sensor APIs because the project does not currently include the Unity Input System package.

- Acceleration: `Input.acceleration`
- Gyroscope support check: `SystemInfo.supportsGyroscope`
- Gyroscope enable: `Input.gyro.enabled = true`
- Rotation rate: `Input.gyro.rotationRateUnbiased`, falling back to `Input.gyro.rotationRate` if needed
- Attitude: `Input.gyro.attitude`, converted from gyro handedness with `new Quaternion(q.x, q.y, -q.z, -q.w)`

Unity API references:

- https://docs.unity3d.com/ScriptReference/Input-acceleration.html
- https://docs.unity3d.com/ScriptReference/Input-gyro.html
- https://docs.unity3d.com/ScriptReference/Gyroscope.html
- https://docs.unity3d.com/ScriptReference/SystemInfo-supportsGyroscope.html

If no gyro is available, the provider still runs from acceleration data and uses an acceleration-only fallback for the MVP gesture.

## Calibration

Calibration captures the current phone pose as neutral:

- Neutral acceleration baseline: current `Input.acceleration`
- Neutral attitude baseline: current converted `Input.gyro.attitude`, when gyro is available

Every frame after calibration:

- Acceleration is normalized as `rawAcceleration - neutralAcceleration`.
- Attitude is normalized as `Quaternion.Inverse(neutralAttitude) * rawAttitude`.
- The provider exposes calibration state in the debug overlay.

Manual recalibration:

- Press `C` while the provider is active.
- Or use the `Calibrate Neutral Motion` context menu on `DeviceMotionInputProvider`.

Keep the phone in the intended neutral play pose when pressing `C`.

## Filtering

The provider includes a basic signal-processing pass:

- Spike clamp on acceleration magnitude.
- Dead zone for tiny acceleration deltas.
- Low-pass smoothing on calibrated acceleration.
- Spike clamp on gyro rotation rate magnitude.

Raw acceleration, calibrated acceleration, filtered acceleration, gyro rotation rate, and threshold hit flags are visible in the provider debug overlay.

## Flip / Whip Gesture

The first MVP stunt gesture is a short flip/whip motion.

When gyro is available, the detector starts only when both are true:

- Filtered acceleration exceeds the start acceleration threshold.
- Gyro rotation rate exceeds the start gyro threshold.

It completes when all are true:

- The gesture has lasted at least the minimum gesture duration.
- Accumulated gyro angular motion exceeds the angular threshold.
- Peak acceleration exceeds the completion acceleration threshold.

It fails with a timeout when it remains active longer than the maximum gesture duration.

Without gyro, the fallback starts and completes using acceleration burst thresholds only.

## Tunable Thresholds

Thresholds are in `DeviceMotionInputSettings`, serialized on `DeviceMotionInputProvider`:

- `forceDeviceSensorsInEditor`
- `allowEditorSimulation`
- `autoCalibrateOnEnable`
- `requireCalibration`
- `gyroUpdateInterval`
- `accelerationLowPassAlpha`
- `accelerationDeadZone`
- `maxAccelerationMagnitude`
- `maxGyroMagnitude`
- `startGyroRadPerSecond`
- `startAccelerationG`
- `completeAccelerationG`
- `requiredAngularMotionRadians`
- `minGestureDuration`
- `maxGestureDuration`
- `gestureCooldownSeconds`
- `updateEventInterval`
- `recalibrateKey`
- `simulateGestureKey`
- `simulatedGestureDuration`
- `showDebugOverlay`
- `logEmittedEvents`

The defaults are intentionally practical, not final. Tune on a real phone.

## Debug Overlay

When enabled, the provider draws an on-screen debug panel showing:

- raw acceleration
- filtered acceleration
- gyro rotation rate
- calibration state
- current gesture state
- threshold hits
- last emitted motion event

The overlay is controlled by `showDebugOverlay` on `DeviceMotionInputSettings`.

## Editor Testing

Default Editor behavior remains Stub provider.

1. Open `Assets/_Project/Scenes/Prototype.unity`.
2. Press Play.
3. Use the existing debug controls:
   - Space starts a stunt.
   - S completes success.
   - F completes fail.
   - L triggers lucky-save path.
   - R reduces recovery timer.
   - Backspace resets.

To test the device provider path in Play Mode:

1. Select `PrototypeBootstrap`.
2. On `PrototypeWiring`, set `Motion Provider Mode` to `Device`.
3. Press Play.
4. Press Space to enter `StuntActive`.
5. Press `G` to emit a simulated flip/whip gesture.
6. Press `C` to recalibrate.

Editor simulation is only a wiring and lifecycle test. It is not a replacement for real device tuning.

## iOS / Android Device Testing

1. Build and run the prototype on an iOS or Android device.
2. Use the default `Auto` motion provider mode. On mobile, `PrototypeWiring` selects `DeviceMotionInputProvider`.
3. Hold the phone in the neutral play pose.
4. Press `C`, or rely on auto-calibration at provider enable.
5. Press Space to start a stunt.
6. Perform a short, deliberate flip/whip motion.
7. Watch the debug overlay:
   - Calibration should read `Calibrated`.
   - Acceleration and gyro magnitudes should spike during the motion.
   - Threshold flags should turn true.
   - Last emitted event should progress from started to updated to completed, or failed on timeout.
8. Confirm gameplay transitions from `StuntActive` to result/recovery after completion or failure.

## Known Limitations

- Gesture classification is intentionally simple and threshold-based.
- No multi-profile calibration.
- No axis-specific trick classification.
- No persistence of calibration values.
- No Input System package integration yet.
- Unity Remote may help with quick checks, but real device builds are required for meaningful tuning.
- The provider does not auto-start a stunt; gameplay still requires `StuntStartRequestedEvent`, currently Space in the prototype.

## Handoff Notes

Gameplay:

- No contract changes were made.
- Continue consuming `GestureStartedEvent`, `GestureUpdatedEvent`, `GestureCompletedEvent`, and `GestureFailedEvent`.
- Accuracy/progress currently maps from normalized threshold progress.

UI:

- The provider exposes calibration and gesture state through public properties and `GetDebugSummary()`.
- A future UI can replace the temporary `OnGUI` overlay.

Audio / Haptics:

- Use existing gameplay events for result feedback.
- For input ticks, listen to `GestureStartedEvent` and possibly `GestureUpdatedEvent` once tuning stabilizes.

Systems:

- Tune `DeviceMotionInputSettings` values on representative devices.
- If tuning grows, promote the settings to a shared ScriptableObject asset.

QA:

- Verify Stub mode in Editor.
- Verify Device mode simulation in Editor with `G`.
- Verify Android/iOS real sensor path.
- Test gyro unavailable behavior on hardware or emulator/device profiles where possible.
- Confirm existing debug keys are unaffected.
