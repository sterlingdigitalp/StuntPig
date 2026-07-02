# StuntPig v0.1 Integration Certification

## Executive Summary

Overall readiness: **Not Ready**

The v0.1 vertical slice has the right architectural shape and most subsystem boundaries are present, but it is **not ready for the first real-device playtest**. Static audit found a compile-time blocker in `PrototypeWiring`, a critical EventBus ordering defect that can make completed gestures resolve as failed/default results, and several runtime integration issues that would make a hands-on playtest misleading.

Certification decision: **NO**

## Verification Methodology

- Read all v0.1 handoff documents:
  - `STUNTPIG_V01_FOUNDATION.md`
  - `STUNTPIG_V01_MOTION_SENSOR.md`
  - `STUNTPIG_V01_CHARACTER_ANIMATION.md`
  - `STUNTPIG_V01_SYSTEMS.md`
  - `STUNTPIG_V01_AUDIO_HAPTICS.md`
  - `STUNTPIG_V01_UI_UX.md`
- Performed static source inspection across `Assets/_Project/Scripts`, tests, scene YAML, asmdefs, package manifest, and project settings.
- Built a publish/subscribe EventBus graph from source references.
- Delegated read-only subsystem audits to specialized subagents:
  - Architecture / Contracts Auditor
  - PrototypeWiring / Scene Auditor
  - EventBus / Gameplay Flow Auditor
  - Motion Pipeline Auditor
  - Animation Integration Auditor
  - Audio / Haptics Integration Auditor
- Used Agent Reach with Exa/web to confirm Unity 6 command-line test and assembly definition reference guidance from Unity documentation.

## Architecture Verification

Status: **FAIL**

The intended Core / Integrations / Debug / Tests architecture exists, and contracts are compact. However, animation implementation files live under `Assets/_Project/Scripts/Animation`, which is compiled by `StuntPig.Core.asmdef`, while their namespace is `StuntPig.Integrations.Animation`. That violates the documented ownership boundary and can confuse future assembly dependency work.

The Foundation documentation also omits the actual `StuntPig.Audio` assembly.

## Runtime Wiring

Status: **FAIL**

`PrototypeWiring` exposes the required modes:

- Motion: `Auto`, `Stub`, `Device`
- Animation: `Auto`, `Stub`, `Pig`
- Feedback: `Auto`, `Stub`, `Pig`
- HUD: `Legacy`, `Pig`

Blocking issue: `PrototypeWiring` calls `AssignPrivateField(bootstrap, "_autoInitializeOnStart", false)`, but `AssignPrivateField` accepts a `UnityEngine.Object` value. A `bool` argument cannot bind to that method signature, so the integration assembly will not compile.

Additional issues:

- Re-running `BuildIfNeeded()` creates duplicate legacy HUD labels.
- `GameRoot.Awake()` validates references before `PrototypeWiring` assigns private fields, producing false missing-reference errors.
- Feedback `Stub` mode disables the whole `Audio` parent, which also contains the pig audio debug panel and bus hierarchy.

## EventBus

Status: **FAIL**

Critical issue: `EventBus.Publish` invokes subscribers in reverse subscription order. `GameBootstrap` initializes `StuntController` before `GameStateMachine`, so the state machine receives `GestureCompletedEvent` / `GestureFailedEvent` before the stunt session records the gesture result. The state machine transitions to `Resolving`, `StuntActiveState.Exit()` ends the session, and `StuntResolver` can resolve from stale/default session data.

Result: successful real gestures can score as fail/default, and forced lucky paths can miss intended outcome logic.

Other findings:

- `StuntResolvedEvent` is currently orphaned; consumers use `StuntResolutionDetailsEvent` and `ResultShownEvent`.
- The initial `Idle -> Ready` transition can be missed by scene bridges because bootstrap initialization happens before bridge `Start()` subscriptions.
- No circular event chains were found.

## Gameplay Flow

Status: **FAIL**

Expected flow exists on paper:

`Launch -> Ready -> StuntActive -> Gesture -> Resolving -> Result -> Recovering -> Ready`

However, the gesture completion ordering defect means the flow can terminate with the wrong result. Timeout failure is less affected because `StuntController.Tick()` marks the timeout before publishing the failure event.

State guards are otherwise sane: invalid transitions are ignored, recovery blocks immediate restarts, and force reset is reentrancy-guarded.

## Motion

Status: **FAIL**

Passes:

- `StubMotionInputProvider` and `DeviceMotionInputProvider` both implement `IMotionInputProvider`.
- Device provider includes calibration, filtering, spike clamp, dead zone, debug overlay, gyro fallback, and Editor simulation.
- `PrototypeWiring` selects Stub in Editor and Device on mobile when mode is `Auto`.

Issues:

- The core gesture ordering bug prevents motion completion from reliably reaching scoring as intended.
- HUD caches any `DeviceMotionInputProvider` component even in Stub mode, so Editor Stub mode can show device calibration UI and enable recalibration incorrectly.
- Bridge subscription is one-shot; manually wired scenes that bootstrap later can silently miss motion binding.
- Gyro progress uses `Max(accelerationProgress, angularProgress)`, so UI/accuracy can show 100% before all completion criteria are satisfied.
- No-gyro fallback starts on `CompleteAccelerationG`, not `StartAccelerationG`, making that setting misleading.

## Character

Status: **FAIL**

Passes:

- Pig animation implements the expected animation contract.
- Result, ready, recovery, and gesture overlay hooks exist.
- Gameplay does not wait on animation completion, so animation cannot directly deadlock gameplay.

Issues:

- Initial Ready animation/cue can be missed because the pig event bus is bound after `GameBootstrap.Initialize()`.
- `AnimationEventBridge` calls `PlayStuntStart()` and `PlayStuntLoop()` back-to-back, so the launch animation phase is immediately overwritten.
- Gesture animation forwards all gesture events without validating active gameplay ownership.
- Replacement/custom rigs can null-ref if required `PigRig` references are missing.

## Audio

Status: **FAIL**

Passes:

- Pig audio is the default feedback path.
- Bus routing exists for Master, Music, SFX, Pig, and UI.
- Haptics are abstracted and no-op on unsupported platforms.
- Debug panel covers mute, bus sliders, cue log, replay, and haptic tests.

Issues:

- Result audio can double-fire through both result and animation cue routes.
- Music loop volume scale is lost after mute/slider changes because `ApplyVolumes()` restores loop volume to the raw effective bus volume.
- Mute does not mute haptics.
- Initial Ready transition/cue can be missed.
- The public `IGameFeedbackController` contract is much narrower than the default pig audio route, which depends on concrete `PigFeedbackController` methods.

## UI

Status: **FAIL**

Passes:

- `PigGameHUDController` covers score, chaos, combo, state, gesture, recovery, calibration, result, and developer mode.
- Legacy `GameHUDController` remains available through HUD mode selection.
- Developer mode toggles systems panel, motion overlay, animation preview keys, and HUD log.

Issues:

- The project currently cannot compile because of `PrototypeWiring`.
- Pig HUD receives overlapping events through both `UIEventBridge` and direct subscriptions.
- Stub mode calibration UI is wrong because it finds a disabled `DeviceMotionInputProvider`.
- `ForceReset` handling contains a duplicate assignment and does not reset every displayed field.
- UI can show stale/off-state gesture events because direct gesture subscriptions are not gated by gameplay state/session ownership.

## Systems

Status: **CONDITIONALLY PASS**

Lucky, score, chaos, recovery, simulation, and runtime tuning are present and internally coherent enough for prototype use.

Risks:

- Runtime tuning mutates live runtime configs directly. This is acceptable for v0.1 but should be isolated before beta.
- No ScriptableObject assets are present under `Assets/_Project/ScriptableObjects/Config`; runtime defaults are relied on.
- Simulation exists but cannot be trusted as certification evidence until Unity tests can run.

## Contracts

Status: **FAIL**

Passes:

- Motion, animation, UI, audio, and haptic contracts exist.
- Bridges generally route EventBus events into contracts or default implementation surfaces.

Issues:

- `IGameFeedbackController` is too narrow for the shipped default audio feature set.
- `PigAudioEventBridge` couples to concrete `PigFeedbackController`.
- Animation implementation namespace and assembly placement are inconsistent.
- Integrations depends on `StuntPig.Debug`, which is acceptable for prototype but not a clean production boundary.

## Scene

Status: **CONDITIONALLY PASS**

Passes:

- `Prototype.unity` is included in build settings.
- Scene contains `Main Camera` with one `AudioListener` and `PrototypeBootstrap`.
- No missing script GUID was found in scene YAML.

Risks:

- Most runtime objects are generated by `PrototypeWiring`, so scene YAML alone cannot prove play-mode validity.
- Runtime false missing-reference logs are expected from `GameRoot.Awake()` ordering.

## Debug Systems

Status: **CONDITIONALLY PASS**

Passes:

- Keyboard controls remain available.
- Systems panel, motion overlay, animation preview keys, HUD debug panel, audio debug panel, and simulation exist.
- Most debug panels default hidden.

Risks:

- Audio debug panel toggles independently with `P`, not via the HUD Developer Mode toggle.
- Mute does not mute haptics.
- Integrations depends on the runtime Debug assembly.

## Tests

Status: **FAIL**

Tests present:

- `GameStateMachineTests`
- `AudioCueMappingTests`
- `PigAnimationControllerTests`
- `SystemsBuilderTests`

Issues:

- Unity CLI was not available in this environment.
- `dotnet`, `csc`, and `mcs` were not available.
- `Packages/manifest.json` does not include `com.unity.test-framework`, while `StuntPig.Tests.asmdef` references Unity Test Runner assemblies and `nunit.framework.dll`.
- Existing state-machine tests do not catch the gesture result ordering defect.

## Documentation

Status: **FAIL**

Docs are useful and mostly aligned with intended responsibilities, but several items are stale or incomplete:

- Foundation assembly list omits `StuntPig.Audio`.
- Audio docs refer to `PrototypeBootstrap` in places while code centers on `PrototypeWiring`.
- Motion and UI docs state Stub mode should show Stub behavior, but current Pig HUD can surface disabled Device provider calibration.
- Documentation does not mention the EventBus reverse-order hazard.

## Critical Issues

These block the first real-device playtest:

1. `PrototypeWiring` compile blocker: `AssignPrivateField` cannot accept `false` as `UnityEngine.Object`.
2. Gesture completion/failure can resolve before `StuntController` records the session result.
3. Unity test runner cannot be verified here, and the Test Framework package is absent from `Packages/manifest.json`.

## Non-Critical Issues

These can wait until after the compile and result-order blockers are fixed:

- Duplicate legacy HUD labels on repeated `BuildIfNeeded()`.
- False `GameRoot` missing-reference logs during runtime construction.
- Initial Ready visual/audio cue can be missed.
- Result audio stacks through result and animation routes.
- Music loop volume can jump after debug mute/slider changes.
- Mute does not mute haptics.
- Pig HUD gets overlapping direct and bridged UI events.
- Stub mode calibration UI can display Device state.
- No-gyro motion settings are misleading.
- Missing `.meta` files for several new C# files.

## Technical Debt

- Move animation implementation files into the integration assembly or rename/restructure assembly boundaries.
- Broaden or split audio contracts so default audio does not depend on concrete implementation methods.
- Add deterministic Play Mode tests for the full event loop, including successful gesture scoring.
- Add tests for all `PrototypeWiring` mode combinations.
- Add safe-area and prefab-backed HUD work before beta.
- Separate prototype debug assemblies from production runtime assemblies.
- Promote calibration state changes to events instead of UI polling.

## Commands / Checks Executed

- Read v0.1 documents and attached audit brief.
- `agent-reach doctor --json`
- Agent Reach Exa searches for Unity command-line tests and asmdef references.
- `rg --files` source inventory.
- `rg` publish/subscribe event scan.
- `rg` conflict-marker scan.
- Duplicate type-name scan.
- Missing `.meta` scan for C# files.
- asmdef and package manifest inspection.
- `Prototype.unity` / build settings static inspection.
- Tool availability check for Unity / dotnet / csc / mcs.

Unity CLI status: **Unavailable** in this environment.

## Agent Reach Notes

Agent Reach usable channels during this audit included GitHub, YouTube, Bilibili search API, V2EX, RSS, Exa semantic search, and generic web reader. Login-backed social channels such as Reddit, Twitter/X, Facebook, Instagram, and XiaoHongShu were not configured.

External Unity sources consulted:

- Unity Test Framework command-line reference: https://docs.unity3d.com/6000.6/Documentation/Manual/test-framework/reference-command-line.html
- Unity run tests from command line: https://docs.unity3d.com/Manual/test-framework/run-tests-from-command-line.html
- Unity assembly definition references: https://docs.unity3d.com/6000.1/Documentation/Manual/assembly-definitions-referencing.html
- Unity assembly definition file format: https://docs.unity3d.com/6/Documentation/Manual/assembly-definition-file-format.html

## Recommended Fixes

Minimum fixes before recertification:

1. Fix `PrototypeWiring.AssignPrivateField` so it can assign non-`UnityEngine.Object` values, or assign `_autoInitializeOnStart` through a typed API.
2. Fix EventBus / initialization ordering so `StuntController` records gesture results before the state machine resolves.
3. Add or restore `com.unity.test-framework`, then run Edit Mode tests in Unity.
4. Add a regression test proving `GestureCompletedEvent(accuracy >= threshold)` resolves as `Success`.
5. Verify all `PrototypeWiring` mode combinations in Play Mode.

## Certification

Would I allow this build to proceed to its first real-device playtest?

**NO**

Engineering justification: the current vertical slice is not merely visually rough; it is not certifiable because it can fail to compile and, once compiled, can resolve real successful gestures as failed/default outcomes due to EventBus ordering. A real-device playtest would produce misleading gameplay, UI, audio, and tuning results until those blockers are fixed.

---

## Post-Repair Status (2026-07-02)

Surgical repairs applied per `STUNTPIG_V01_REPAIR_REPORT.md`.

| Critical blocker | Repair status |
|------------------|---------------|
| 1. `PrototypeWiring` compile failure | **Fixed** — `GameBootstrap.SetAutoInitializeOnStart(false)` |
| 2. Gesture result ordering | **Fixed** — `stateMachine.Initialize` before `stuntController.Initialize` |
| 3. Test Framework package | **Fixed** — `com.unity.test-framework` 1.4.5 in manifest |

Regression tests added: `GestureOrderingRegressionTests` (success / fail / lucky / wrong-order control).

**Updated recommendation: READY FOR RECERTIFICATION**

Unity Edit Mode test execution and Play Mode gesture verification remain required before upgrading to **READY FOR PLAYTEST**. Non-critical issues listed above are unchanged and intentionally deferred.

---

## RC-1 Recertification Status (2026-07-02)

Full report: `STUNTPIG_V01_RECERTIFICATION_REPORT.md`

| Phase | RC-1 result |
|-------|-------------|
| Unity Compile | **NOT VERIFIED** (static audit: PASS) |
| Packages | **PASS** |
| Edit Mode Tests (15) | **NOT VERIFIED** (static expectation: 15/15 PASS) |
| Runtime / Play Mode | **NOT VERIFIED** |
| Gameplay loop | **NOT VERIFIED** |
| PrototypeWiring | **CONDITIONAL PASS** (HUD + Stub motion calibration defect) |
| EventBus / gesture ordering | **PASS** (static + subagent) |
| Regression tests | **PASS** (static) |
| Device build | **NOT VERIFIED** |
| Console / performance | **NOT VERIFIED** |

**RC-1 recommendation: NOT READY**

**RC-1 certification: NO** — repairs are verified in source and guarded by regression tests, but Unity Editor/CLI was unavailable on the certification machine. Zero Edit Mode tests executed; zero Play Mode or device verification performed.

**Blockers cleared in source (awaiting Unity execution):**

1. `PrototypeWiring` compile — `SetAutoInitializeOnStart(false)` confirmed
2. Gesture ordering — `stateMachine.Initialize` before `stuntController.Initialize` confirmed
3. Test Framework — `com.unity.test-framework` 1.4.5 confirmed

**Remaining gate before playtest:** Open project in Unity 6000.0.34f1, run 15 Edit Mode tests, Play Mode success-path smoke test, optional device build.

---

## Unity Runtime Repair Status (2026-07-02)

Full report: `STUNTPIG_UNITY_RUNTIME_REPAIR.md`

| Phase | Result |
|-------|--------|
| Unity 6000.5.2f1 compile | **PASS** (0 errors) |
| Edit Mode tests | **PASS** (15/15) |
| Play Mode smoke test | **PASS** |
| Device build | **NOT VERIFIED** |

**Runtime recommendation: READY FOR PLAYTEST**

Key runtime repairs: `StuntPig.Debug`/`UnityEngine.Debug` namespace collision, `GameStateMachineTests` API alignment, `PrototypeWiring.EnsureChild<Transform>` Play Mode crash, Pig HUD Stub motion calibration fix, deterministic gesture-fail regression test.
