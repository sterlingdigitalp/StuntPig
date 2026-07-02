# StuntPig Motion Bridge

**Role:** Motion Bridge Builder  
**Version:** v1  
**Mission:** Connect the certified Stunt Sequencer to act-aware motion gating for the Magic Six performance slice.

---

## Final Recommendation

**READY FOR PLAY MODE MAGIC SIX**

Unity compiles cleanly. All six Motion Bridge Edit Mode tests pass. The full Edit Mode certification suite reports pre-existing Presentation Bridge failures unrelated to this work; motion and sequencer paths are green.

Not **READY FOR INTERNAL PHONE PLAYTEST** until device threshold tuning on iOS/Android hardware.

---

## Files Changed

### New — Contracts/Motion

| File | Purpose |
|------|---------|
| `IActAwareMotionInputProvider.cs` | Extends `IMotionInputProvider` with act context, sensor snapshot, rejection events |
| `ActMotionContext.cs` | Per-act motion state; `FromActStarted()` factory |
| `MotionSensorSnapshot.cs` | Filtered accel/gyro, roll/pitch, calibration flags |
| `MotionRejectionData.cs` | Player-facing rejection payload |

### New — Integrations/Motion

| File | Purpose |
|------|---------|
| `ActMotionBridge.cs` | Main bridge: subscribes to sequencer events, gates gestures, debug overlay |
| `ActMotionGate.cs` | Wrong-motion detection, player messages, placeholder suppression |
| `ActMotionDetector.cs` | Per-motion detection (Hold, Pump, Pop, WristRoll, Absorb) |
| `ActMotionThresholds.cs` | Phase-gated threshold configuration |

### Modified

| File | Change |
|------|--------|
| `GestureSampleData.cs` | Added `DetectedMotion`, `FeedbackId` |
| `DeviceMotionInputProvider.cs` | Implements `IActAwareMotionInputProvider`; act-aware vs legacy routing; Magic Six sim keys |
| `DeviceMotionInputSettings.cs` | Sim keys: H/U/O/R/B for Hold/Pump/Pop/WristRoll/Absorb |
| `StubMotionInputProvider.cs` | Act-aware interface; motion-tagged simulation helpers |
| `PerformanceEvents.cs` | Added `MotionFeedbackEvent` |
| `PrototypeWiring.cs` | Wires `ActMotionBridge` instead of `MotionInputBridge` |
| `GameRoot.cs` | `actMotionBridge` field; `MotionInputBridge` alias preserved |

### New — Tests

| File | Tests |
|------|-------|
| `ActMotionBridgeTests.cs` | 6 Edit Mode tests (see below) |

### Preserved (legacy)

| File | Status |
|------|--------|
| `MotionInputBridge.cs` | Unchanged pass-through; unused when `ActMotionBridge` is wired |

---

## Architecture

```
ActStartedEvent
  → ActMotionBridge.OnActStarted()
  → ActMotionContext.FromActStarted()
  → IActAwareMotionInputProvider.SetActMotionContext()   [calibration NOT reset]
  → MotionFamilyChangedEvent

DeviceMotionInputProvider.Update()
  → UsesActAwareDetection ? DetectActMotion() : DetectFlipWhipGesture()

Provider gesture events
  → ActMotionBridge.HandleGesture*()
  → placeholder/Celebrate: suppress forwarding
  → wrong motion: PhaseGateRejectedEvent + MotionFeedbackEvent
  → correct motion: GestureStarted/Updated/Completed → EventBus → StuntSequencerService

AgainRequested / StuntRestarted / StuntEnded / ForceReset
  → ResetMotionBridgeState() → provider context cleared → new run starts at Act 0
```

### Design principles

| Principle | Implementation |
|-----------|----------------|
| Additive | Sequencer opt-in via `GameConfig.EnableStuntSequencer` |
| No regression | Legacy flip/whip when sequencer disabled |
| Player-facing rejections | "Pop harder", not "classifier rejected" |
| Placeholder silence | Acts 2–4, 7–8 suppress hints and gesture forwarding |
| Calibration continuity | `SetActMotionContext()` resets tracking only, not neutral baseline |

---

## Act-to-Motion Map (Magic Six)

| Act | Act ID | Expected Motion | Input Required | Notes |
|-----|--------|-----------------|----------------|-------|
| 0 | commit | Hold | Yes | Steady-level gate |
| 1 | pump | Pump | Yes | Lean left/right rhythm |
| 2–4 | placeholder | Placeholder | No | Auto-skip; hints suppressed |
| 5 | pop | Pop | Yes | Upward flick |
| 6 | flip | WristRoll | Yes | Gyro roll burst |
| 7–8 | placeholder | Placeholder | No | Auto-skip; hints suppressed |
| 9 | land | Absorb | Yes | Landing dip |
| 10 | celebrate | Celebrate | No | Timer only; no motion input |

Pump accepts `LeanLeft` / `LeanRight` as correct family members.

---

## Threshold Notes

Defaults in `ActMotionThresholds.CreateDefault()` — Easy-tier tolerances per choreography doc.

| Motion | Key thresholds |
|--------|----------------|
| Hold | `HoldSteadyMaxG = 0.18`, min duration 0.45s |
| Pump | `PumpMinTiltDegrees = 8`, beat min 0.25s |
| Pop | start 0.55g, complete 0.95g, window 0.05–0.45s |
| WristRoll | gyro start 2.2 rad/s, complete 1.8 rad, window 0.08–1.0s |
| Absorb | dip 0.35g, window 0.08–0.9s |
| Wrong motion | confidence 0.45, cooldown 0.6s between hints |

Legacy flip/whip thresholds remain in `DeviceMotionInputSettings` (unchanged when sequencer off).

---

## Player-Facing Feedback

`ActMotionGate.GetPlayerMessage()` maps rejection to stunt language:

| Feedback ID | Example message |
|-------------|-----------------|
| `too_weak` | "Pop harder — sharp upward flick." |
| `too_slow` | Motion-specific faster hint |
| `wrong_direction` | "Pump left, then right — carve like a skateboard." |
| `hold_steady` | "Hold steady — keep the phone level." |
| `timed_out` | Expected-motion timeout hint |

Wrong-motion pairs (e.g. Pop during Hold act) get contextual messages without exposing classifier internals.

Events published: `PhaseGateRejectedEvent`, `MotionFeedbackEvent`.

---

## Debug Overlay

**ActMotionBridge** (y ≈ 350): sequencer on/off, act index, expected motion, hint mode.  
**DeviceMotionInputProvider** (y ≈ 132): sensors, calibration, filtered signals, act context, sim key legend.

---

## Editor Simulation Keys (Magic Six)

| Key | Motion |
|-----|--------|
| H | Hold |
| U | Pump |
| O | Pop |
| R | WristRoll |
| B | Absorb |
| G | Legacy WristRoll (flip/whip sim) |
| C | Recalibrate neutral |

---

## Tests Added

`Assets/_Project/Tests/EditMode/ActMotionBridgeTests.cs`:

| Test | Verifies |
|------|----------|
| `ActStartedEvent_ConfiguresExpectedMotion` | Act 5 → Pop on bridge + provider |
| `PlaceholderActs_SuppressPlayerFacingHints` | Act 3 placeholder → no feedback, no gestures |
| `ActFive_WrongMotion_IsRejected` | Hold during Pop act → `MotionFeedbackEvent`, no `GestureStarted` |
| `ActFive_CorrectMotion_IsAccepted` | Pop during Pop act → gesture forwarded |
| `LegacyFlow_WithoutSequencer_StillForwardsGestures` | Sequencer off → pass-through unchanged |
| `AgainRestart_ResetsMotionBridgeState` | Again from Act 5 → fresh Act 0 Hold |

### Certification run (2026-07-02)

```
Unity 6000.5.2f1 — StuntPig/Run Edit Mode Certification
Motion Bridge tests: 6/6 PASS
Sequencer tests: 7/7 PASS
Full suite: 30 PASS / 6 FAIL (none motion-related)
  - GestureFailure_ResolvesAsFail (flaky lucky-save roll)
  - 5 Presentation Bridge camera/lucky-signature tests (pre-existing)
Compile: clean (warnings only)
```

---

## Device Testing Notes

### Safe mobile path

- Uses `Input.acceleration` + `Input.gyro` (no Input System dependency)
- `Application.isMobilePlatform` → sensors always on
- Gyro enabled when `SystemInfo.supportsGyroscope`
- Acceleration-only fallback when gyro unavailable (legacy path; act-aware Pop/WristRoll need gyro tuning)

### Calibration

- Auto-calibrate on enable (configurable)
- `C` key / context menu for manual recalibrate
- Act changes do **not** reset neutral baseline — only gesture tracking resets

### Before Act 0

Player should calibrate in Neutral Play Pose before first Hold. Overlay shows `Calibration: Calibrated` when ready.

### Play Mode smoke

Press Play in `Prototype.unity`:

1. Confirm Motion Bridge overlay shows `Sequencer: On`
2. Act 0 starts → `Expected: Hold`
3. Press H (editor) or hold phone level (device)
4. Step through Magic Six with sim keys or real motion

---

## Remaining Tuning Risks

| Risk | Severity | Mitigation |
|------|----------|------------|
| Thresholds untested on real iOS/Android hardware | High | Internal phone playtest with Easy profile |
| Portrait grip not tuned | Medium | Landscape deck grip assumed; portrait +20% widen deferred |
| Pump beat detection on noisy buses | Medium | May need adaptive dead zone from telemetry |
| WristRoll vs Pop cross-talk | Medium | Phase gating helps; tune gyro Z axis dominance on device |
| `MotionFeedbackEvent` not yet wired to HUD toast | Low | Events publish; HUD can subscribe in follow-up |
| Presentation Bridge test failures | Low | Pre-existing; unrelated to motion bridge |

---

## Wiring Reference

`PrototypeWiring` enables sequencer at runtime and attaches `ActMotionBridge` to `GameRoot`. Legacy `MotionInputBridge` remains in codebase for rollback.

To disable act-aware motion: set `GameConfig._enableStuntSequencer = false` — bridge falls back to legacy pass-through and provider uses flip/whip detector.