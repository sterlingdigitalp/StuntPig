# StuntPig v0.1 UI / UX Layer

## What Was Built

The prototype now has a first player-facing HUD while keeping every developer tool available.

- `PigGameHUDController` is the new player HUD implementation.
- `GameHUDController` remains available as the legacy debug HUD.
- `PrototypeWiring` now exposes `Hud Controller Mode` with `Pig` as the default.
- Developer diagnostics are hidden behind the in-HUD `Dev` button.
- Existing keyboard debug flow remains intact: Space, S, F, L, R, Backspace, plus motion debug G/C when Device motion mode is active.

The HUD favors glanceable information over final art. It is built at runtime with Unity uGUI so the scene stays playable without prefab setup.

**Runtime layout requirement:** `PrototypeWiring` stretches both the `UI` canvas root and `GameHUD` to full screen before `PigGameHUDController` builds `PigHUDRoot`. Without that stretch, Unity's default 100×100 `RectTransform` squeezes the entire HUD into a tiny corner.

## HUD Architecture

`PigGameHUDController` implements `IGameUIController`, so the existing `UIEventBridge` still drives the baseline loop:

- state changes
- score changes
- recovery timer updates
- result display

The HUD also subscribes directly to richer `EventBus` events for v0.1 details that the original UI contract did not expose:

- `ChaosChangedEvent`
- `RecoveryTimerStartedEvent`
- `RecoveryTimerReducedEvent`
- `RecoveryTimerExpiredEvent`
- `GestureStartedEvent`
- `GestureUpdatedEvent`
- `GestureCompletedEvent`
- `GestureFailedEvent`
- `StuntResolutionDetailsEvent`
- `PigAnimationCueEvent`
- `ForceResetEvent`

This keeps the contract stable while allowing the player HUD to show chaos, gesture quality, confidence, and score/chaos deltas.

## Main HUD

The default portrait layout uses three zones:

- Top: score, chaos, combo, state badge, motion calibration.
- Center: gesture status, confidence/quality text, gesture progress bar, result banner.
- Bottom: recovery timer, recovery progress, ready pop, large start button.

The bottom button is intentionally thumb-friendly for one-handed testing. The HUD uses high-contrast panels and outlined text for outdoor readability on phone screens.

## Recovery Experience

Recovery is shown as:

- remaining seconds text
- horizontal countdown fill
- state copy that changes from `Recovering` to `Ready!`

This is not final animation, but it makes the cooldown feel live and gives QA an obvious signal when another stunt can start.

## Gesture Feedback

During a stunt, the gesture panel responds to motion events:

- `GestureStartedEvent`: shows detected state.
- `GestureUpdatedEvent`: fills progress and shows confidence/quality.
- `GestureCompletedEvent`: locks progress to full and reports accuracy.
- `GestureFailedEvent`: resets progress and shows the failure reason.

The UI intentionally avoids dense raw sensor data in player mode. Raw motion values remain in Developer Mode through the motion overlay.

## Result Screen

The result banner appears over the center of the screen for:

- success
- fail
- lucky save

It displays score gained, chaos gained, combo multiplier, and simple tags for saved, near miss, or quick recovery when those system flags are present.

## Calibration UI

When `DeviceMotionInputProvider` is active, the top calibration strip shows its calibration state:

- unsupported
- uncalibrated
- pending
- calibrated

The `Recalibrate` button calls `DeviceMotionInputProvider.RequestCalibration()`. In Stub motion mode, the strip reads `Motion: Stub` and disables recalibration.

## Developer Mode

The `Dev` button opens the diagnostic panel and toggles existing developer tools:

- `SystemsBuilder.ShowDebugTuningPanel`
- `DeviceMotionInputProvider.ShowDebugOverlay`
- `PigAnimationDebugController.EnableAnimationDebugKeys`
- HUD event log

This hides the tuning panel, motion overlay, animation preview keys, and event log during normal player testing without removing them.

## Screen Flow

```mermaid
flowchart LR
    Ready["Ready HUD"] --> Stunt["Gesture Feedback"]
    Stunt --> Result["Result Banner"]
    Result --> Recovery["Recovery Countdown"]
    Recovery --> Ready
    Ready --> Calibration["Calibration Strip"]
    Calibration --> Ready
    Ready --> Dev["Developer Mode"]
    Dev --> Ready
```

## How To Enable

In `Assets/_Project/Scenes/Prototype.unity`:

1. Select `PrototypeBootstrap`.
2. On `PrototypeWiring`, set `Hud Controller Mode` to `Pig`.
3. Press Play.

`Pig` is the default for new runtime wiring. Set `Hud Controller Mode` to `Legacy` to restore the original text debug HUD.

## Editor Test

1. Press Play in `Prototype.unity`.
2. Use Space to start a stunt.
3. Use S, F, or L to resolve success, fail, or lucky save.
4. Watch score, chaos, combo, result, and recovery update.
5. Use **R during Recovering** to reduce the recovery timer (~1s per press). R has no effect outside Recovering.
6. Use Backspace to reset.
7. Press `Dev` to reveal systems tuning, motion overlay, animation preview keys, and the HUD event log.

For Device motion simulation in Editor:

1. Set `Motion Provider Mode` to `Device`.
2. Press Play.
3. Press Space to start.
4. Press G to simulate the whip gesture.
5. Press C or the HUD `Recalibrate` button to recalibrate.

## Device Test

1. Build to iOS or Android.
2. Keep `Motion Provider Mode` on `Auto`; mobile builds select `DeviceMotionInputProvider`.
3. Hold the phone naturally and wait for calibration, or tap `Recalibrate`.
4. Tap `Start stunt`.
5. Perform a short whip/flip motion.
6. Confirm the HUD shows gesture progress, confidence/quality, result, score/chaos gain, and recovery.
7. Tap `Dev` only when tuning sensor thresholds.

## Known Limitations

- Runtime-built uGUI only; no prefab, theme system, or final art.
- Recovery uses a fill bar rather than a final circular countdown.
- The start button is a prototype touch path; keyboard Space remains the primary editor loop.
- Calibration UI polls the active `DeviceMotionInputProvider` instead of using a dedicated calibration event.
- No settings menu, inventory, progression, achievements, social, GPS, or leaderboard UI was added.

## Future UI Roadmap

- Replace runtime-built HUD with prefab variants once art direction stabilizes.
- Add real pig iconography and a circular recovery timer.
- Promote calibration state to a UI-specific event when the motion layer grows.
- Add safe-area handling for notches and rounded displays.
- Add localization-ready string ownership.
- Add Play Mode screenshot checks for portrait and small-screen readability.

## Handoff Notes

Gameplay:

- No gameplay systems were changed.
- The HUD starts stunts by publishing `StuntStartRequestedEvent("touch")`.

Motion:

- Calibration and gesture state are read from `DeviceMotionInputProvider`.
- Developer Mode controls the motion debug overlay.

Animation:

- Developer Mode controls animation preview keys.
- `PigAnimationCueEvent` is shown only in the HUD event log.

Audio:

- No audio/haptic wiring changed.
- Result and animation cue events remain available for audio polish.

Systems:

- Developer Mode controls the systems tuning panel.
- `StuntResolutionDetailsEvent` drives result detail copy.

QA:

- Test both `Hud Controller Mode` values.
- Test Stub motion in Editor and Device motion simulation with G/C.
- Verify Developer Mode does not stay enabled after toggling it off.
