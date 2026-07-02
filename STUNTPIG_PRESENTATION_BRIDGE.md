# StuntPig Presentation Bridge

## Summary

The Magic Six performance slice now routes sequencer act events into presentation without exposing placeholder acts to the player. Playable acts drive animation, camera, HUD prompts, music intensity, landing shake, celebration, and Again readiness. Placeholder acts remain internal timing beats.

Final recommendation: **NOT READY**

Reason: the bridge repairs are in place, but Unity batch verification could not complete because the installed editor failed licensing initialization. Open the project in a licensed Unity Editor and run Edit Mode tests before recertifying.

## Files Changed

| File | Change |
|---|---|
| `Assets/_Project/Scripts/Integrations/Performance/PerformanceConductor.cs` | Suppresses placeholder act presentation, keeps gesture animation off during placeholder beats, keeps Again readiness on stunt completion/fail. |
| `Assets/_Project/Scripts/Integrations/Performance/CameraDirector.cs` | Adds robust Lucky Signature subscriptions, sequencer lucky binding, null camera cue fallback, current-position blend starts, Act 9 impact shake wiring, and test-visible state. |
| `Assets/_Project/Scripts/Integrations/Audio/PigAudioEventBridge.cs` | Skips music intensity changes for placeholder acts. |
| `Assets/_Project/Scripts/Integrations/Animation/AnimationEventBridge.cs` | Lets `PerformanceConductor` own gesture animation while the sequencer is active, preserving legacy gesture animation when the sequencer is disabled. |
| `Assets/_Project/Scripts/Integrations/UI/PigGameHUDController.cs` | Suppresses placeholder gesture/score/fail prompts, publishes the registered kickflip stunt id from the player Start button, and applies safe area to the whole HUD root. |
| `Assets/_Project/Scripts/Sequencer/StuntSequencer.cs` | Publishes `ActProgressEvent` during running acts so presentation can track act progress. |
| `Assets/_Project/Tests/EditMode/PresentationBridgeTests.cs` | Adds regression tests for placeholder suppression, lucky camera binding, impact shake, blend start position, Again readiness, and act progress events. |
| `Assets/_Project/Tests/EditMode/PresentationBridgeTests.cs.meta` | Unity metadata for the new test file. |

## Event Flow

`StuntSequencer` publishes:

1. `ActStartedEvent`
2. `ActProgressEvent`
3. `ActCompletedEvent` or `ActFailedEvent`
4. `SequencerLuckyTriggeredEvent` when lucky rescue triggers
5. `StuntCompletedEvent` or `StuntFailedEvent`

`PerformanceConductor` consumes playable `ActStartedEvent` values and routes them to pig animation, camera, and HUD. `PigAudioEventBridge` consumes playable act starts for music intensity. `CameraDirector` consumes both `LuckySignatureTriggeredEvent` and `SequencerLuckyTriggeredEvent`. `PigGameHUDController` consumes `AgainButtonReadyEvent` and reveals Again after the configured delay.

Placeholder acts 2, 3, 4, 7, and 8 are intentionally ignored by camera, HUD prompts, music intensity, and gesture animation.

## Act Maps

### Animation

| Act | Animation |
|---:|---|
| 0 | `OnActEntered(0)` |
| 1 | `OnActEntered(1)` + `PlayStuntLoop()` |
| 5 | `OnActEntered(5)` + `PlayStuntStart()` |
| 6 | `OnActEntered(6)` + `PlayStuntLoop()` |
| 9 | `OnActEntered(9)` |
| 10 | `OnActEntered(10)` + `PlaySuccess()` |

### Camera

| Act | Shot |
|---:|---|
| 0 | `S_HERO_M` |
| 1 | `S_TRACK_L` |
| 5 | `S_WIDE_S` |
| 6 | `S_ORBIT_Q` |
| 9 | `S_IMPACT_L` + impact shake |
| 10 | `S_CELEB_W` |

### HUD

| Act | Prompt |
|---:|---|
| 0 | Hold steady |
| 1 | Pump left/right |
| 5 | POP |
| 6 | Flip/rotate |
| 9 | BEND |
| 10 | LANDED |

Again appears through `AgainButtonReadyEvent`: 2.5 seconds after success, 1.0 second after fail.

### Audio

| Act | Music intent |
|---:|---|
| 0 | Ambient commitment |
| 1 | Low intensity rhythm |
| 5 | High intensity pop |
| 6 | Peak intensity flip |
| 9 | High intensity landing |
| 10 | Celebration intensity |

Placeholder acts no longer change music state.

## Bugs Fixed

1. `CameraDirector.SetEventBus` now uses guarded subscribe/unsubscribe helpers so Lucky Signature binding works after bootstrap and does not double-subscribe.
2. Non-cut camera blends now capture the current camera transform as the blend start, preventing snaps from stale/default positions.
3. Orbit direction remains captured once at orbit start.
4. `S_IMPACT_L` now triggers `ApplyImpactShake`.
5. HUD safe area now constrains the whole `PigHUDRoot` instead of shifting individual panels.
6. Again timing is explicit through `AgainButtonReadyEvent` and covered by tests.
7. The HUD Start button now publishes `STUNT_KICKFLIP_01`, matching the registered Magic Six stunt.
8. `SequencerLuckyTriggeredEvent` now reaches `CameraDirector`.

## Tests Added

`PresentationBridgeTests` adds:

- `PerformanceConductor_PlaceholderActStarted_DoesNotRouteCamera`
- `CameraDirector_SetEventBus_BindsLuckySignatureAfterBootstrap`
- `CameraDirector_SetEventBus_BindsSequencerLuckySignature`
- `CameraDirector_ActNineStartsImpactShake`
- `CameraDirector_NonCutBlendStartsFromCurrentCameraPosition`
- `PerformanceConductor_StuntCompleted_PublishesAgainButtonReady`
- `PerformanceConductor_StuntFailed_PublishesAgainButtonReady`
- `StuntSequencer_RunningAct_PublishesActProgress`

## Verification

Commands/checks run:

- Required design/runtime docs read.
- Conflict marker scan: clean.
- Duplicate C# filename scan: clean.
- asmdef/package scan: `com.unity.test-framework` is present, tests reference `StuntPig.Core`, `StuntPig.Integrations`, and `StuntPig.Audio`.
- Unity CLI attempted with `/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath /Users/sterlingdigital/StuntPig -runTests -testPlatform EditMode`.

Unity availability:

- Unity editor binary exists.
- Batch tests did not run because licensing failed:
  - `Licensing initialization failed`
  - failed connection to `LicenseClient-sterlingdigital`

Play Mode verification:

- Not completed in this environment because Unity batch mode could not initialize licensing.

## Agent Reach Subagents Used

Agent Reach was not needed for web research. Multi-agent subagents used:

- Compile/architecture auditor
- Magic Six mapping auditor
- Test coverage auditor

## Manual Verification Steps

1. Open `/Users/sterlingdigital/StuntPig` in Unity 6000.5.2f1 or a compatible licensed Unity Editor.
2. Open the prototype scene.
3. Press Play.
4. Tap Start stunt. Confirm the Magic Six starts instead of stopping on an unknown `touch` stunt id.
5. Confirm only acts 0, 1, 5, 6, 9, and 10 show HUD prompts.
6. Confirm placeholder acts 2, 3, 4, 7, and 8 do not flash camera cuts, prompts, wrong-motion hints, or music changes.
7. Confirm Act 9 landing triggers visible camera shake.
8. Complete the stunt and confirm Act 10 celebration plays and Again appears clearly after the delay.
9. Run Edit Mode tests, especially `PresentationBridgeTests` and `StuntSequencerTests`.

## Remaining Polish Risks

- Audio still maps by act index rather than directly playing named `AudioCue` ids.
- Animation cue routing is still index-based in `PerformanceConductor`.
- Safe area behavior needs visual confirmation on a notched phone.
- Play Mode and real-device verification are blocked until Unity licensing is available.
