# StuntPig Stunt Sequencer

**Role:** Stunt Sequencer Builder  
**Version:** v1  
**First script:** `STUNT_KICKFLIP_01` (Pig Kickflip Challenge)  
**Mission:** Execute every stunt as a choreographed act sequence — data-driven, not hardcoded.

---

## 1. Architecture Overview

The Stunt Sequencer is the runtime engine that turns a stunt definition into a directed performance. It does **not** replace Motion, Animation, Camera, Audio, or UI. It **orchestrates** them by publishing act-level events on the shared `EventBus`.

```
StuntDefinition (data asset / factory)
        │
        ▼
StuntSequencerService ── subscribes to gesture + lifecycle events
        │
        ▼
StuntSequencer ── act loop, timers, routing
        │
        ▼
EventBus ── ActStarted, ActCompleted, StuntCompleted, …
        │
   ┌────┴────┬──────────┬─────────┐
   ▼         ▼          ▼         ▼
 Motion   Animation   Camera    Audio / HUD
 (future)  (future)  (future)  (future)
```

### Design principles

| Principle | Implementation |
|-----------|----------------|
| Data-driven | `StuntDefinition` + `StuntActDefinition` — no Kickflip logic in the sequencer core |
| Additive | Sequencer is opt-in via `GameConfig.EnableStuntSequencer` |
| No regression | Legacy single-gesture flow unchanged when sequencer disabled |
| Event sync | All layers subscribe to sequencer events; sequencer never calls them directly |

### Core types

| Type | Location | Responsibility |
|------|----------|----------------|
| `StuntDefinition` | `Sequencer/StuntDefinition.cs` | Stunt metadata + ordered act list |
| `StuntActDefinition` | `Sequencer/StuntActDefinition.cs` | Per-act objective, motion, windows, cues, routing |
| `StuntDefinitionAsset` | `Sequencer/StuntDefinitionAsset.cs` | ScriptableObject wrapper for editor assets |
| `StuntSequencer` | `Sequencer/StuntSequencer.cs` | Act loop, evaluation, transitions, event emission |
| `StuntSequencerService` | `Sequencer/StuntSequencerService.cs` | EventBus wiring, definition registry, tick bridge |
| `KickflipStuntDefinitionFactory` | `Sequencer/KickflipStuntDefinitionFactory.cs` | First stunt script — data only, not engine logic |

---

## 2. Runtime Diagram

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Running: TryStart / Restart
    Running --> Transitioning: Act complete / recover-and-advance
    Running --> Completed: EndsStuntOnSuccess
    Running --> Failed: FailPolicy exhausted
    Transitioning --> Running: Next act
    Transitioning --> Completed: No more acts
    Completed --> [*]
    Failed --> [*]
```

### Per-frame tick path

```
GameBootstrap.Update()
  └── GameStateMachine.Tick()
        └── StuntActiveState.Tick()
              └── StuntSequencerService.Tick(deltaTime)
                    └── StuntSequencer.Tick(deltaTime)
                          ├── Transitioning → wait TransitionDelaySeconds → AdvanceToNextAct
                          └── Running → EvaluateActProgress (timers / timeout)
```

### Gesture path

```
GestureCompletedEvent / GestureFailedEvent
  └── StuntSequencerService
        └── StuntSequencer.OnGestureCompleted / OnGestureFailed
              ├── Success → CompleteCurrentAct
              └── Failure → HandleActFailure (policy routing)
```

### State machine deferral

When the sequencer is active, `GameStateMachine` **defers** immediate `StuntActive → Resolving` on gesture events. Resolution waits for `StuntCompletedEvent` or `StuntFailedEvent`.

```
GestureCompleted (mid-performance)
  └── StateMachine: deferred (sequencer still Running)
StuntCompletedEvent
  └── StateMachine: StuntActive → Resolving → Result
```

---

## 3. Event Flow

### Sequencer events (synchronization layer)

| Event | When | Consumers (planned) |
|-------|------|---------------------|
| `ActStartedEvent` | Act entered | Motion gate, animation pose, camera cut, audio layer, HUD prompt |
| `ActCompletedEvent` | Act succeeded | Style meter, combo, transition VFX |
| `ActFailedEvent` | Act failed (before recovery routing) | Feedback, camera shake |
| `ActRecoveredEvent` | RecoverOnce / RecoverAndAdvance | Comedy recovery animation |
| `SequencerLuckyTriggeredEvent` | Lucky routing on near-miss | Lucky VFX, chaos bump |
| `StuntCompletedEvent` | Full performance success | Resolve, celebrate, Again CTA |
| `StuntFailedEvent` | Performance failed | Resolve, fail pose, Again CTA |
| `StuntRestartedEvent` | Sequencer reset (start / restart) | Reset subsystems |
| `AgainRequestedEvent` | Player taps Again | UI input |
| → `StuntStartRequestedEvent` | Again bridge | State machine + session |

> **Note:** `SequencerLuckyTriggeredEvent` is namespaced to avoid collision with resolution-level lucky events in `StuntResolutionDetailsEvent`.

### Typical success flow (Magic Six slice)

```
StuntStartRequestedEvent("STUNT_KICKFLIP_01")
  → ActStarted(0, commit)
  → ActCompleted(0) → transition
  → ActStarted(1, approach)
  → … placeholders 2–4 auto-skip …
  → ActStarted(5, pop) → ActCompleted(5)
  → ActStarted(6, flip) → ActCompleted(6)
  → … placeholders 7–8 …
  → ActStarted(9, land) → ActCompleted(9)
  → ActStarted(10, celebrate) → ActCompleted(10)
  → StuntCompletedEvent
  → Resolving → Result
```

### Again loop

```
AgainRequestedEvent(stuntId)
  → GameStateMachine.PrepareForAgainRestart()  // Result/Recovering → Ready
  → StuntStartRequestedEvent(stuntId)
  → StuntRestartedEvent
  → ActStarted(0)
```

---

## 4. Act Model

Each `StuntActDefinition` owns:

| Field | Purpose |
|-------|---------|
| `Objective` / `DisplayName` | Designer intent (HUD / docs) |
| `ExpectedMotion` | `StuntMotionType` vocabulary for motion gating |
| `AdvanceMode` | How the act completes |
| `FailPolicy` | What happens on failure |
| `DurationSeconds` | Act timer / timeout window |
| `TransitionDelaySeconds` | Breather between acts |
| `SuccessAccuracyThreshold` | Gesture success cutoff |
| `LuckyQualityThreshold` | Near-miss band for lucky routing |
| `AnimationCue` / `CameraCue` / `AudioCue` | Subsystem hooks (string IDs) |
| `ScoringHookId` | Style meter chapter hook |
| `ScoreBase` / `ScoreBonus` | Per-act style accumulation |
| `IsPlaceholder` | Marks acts not yet in performance slice |
| `EndsStuntOnSuccess` | Terminal act (e.g. celebrate) |
| `NextActIndex` | Optional non-linear routing (-1 = sequential) |

### Advance modes

| Mode | Behavior |
|------|----------|
| `Timer` | Auto-advance after `DurationSeconds` |
| `GestureSuccess` | Advance on successful gesture; timeout → failure |
| `TimerOrGestureSuccess` | Gesture can advance early; else timer completes |
| `PlaceholderSkip` | Short auto-skip for unimplemented acts |

### Fail policies

| Policy | Behavior |
|--------|----------|
| `RecoverOnce` | One retry per act, then stunt fails |
| `EndStunt` | Immediate stunt failure |
| `LuckyOrEndStunt` | Lucky roll on near-miss; else fail |
| `RecoverAndAdvance` | Publish recovery, advance with penalty (placeholders) |

---

## 5. Magic Six (Initial Scope)

Kickflip acts with full runtime behavior:

| Act | ID | Motion | Advance | Fail policy |
|-----|-----|--------|---------|-------------|
| 0 | commit | Hold | TimerOrGestureSuccess | RecoverOnce |
| 1 | approach | Pump | GestureSuccess | RecoverOnce |
| 5 | pop | Pop | GestureSuccess | EndStunt |
| 6 | flip | WristRoll | GestureSuccess | RecoverOnce |
| 9 | land | Absorb | GestureSuccess | LuckyOrEndStunt |
| 10 | celebrate | Celebrate | Timer | EndStunt (terminal) |

Acts 2–4 and 7–8 are **placeholders** (`PlaceholderSkip` + `RecoverAndAdvance`) so the full 11-act timeline exists without blocking the performance slice.

---

## 6. Extension Model (Future Stunts)

New stunts require **data only**:

1. Create a `StuntDefinitionAsset` (or factory) with a unique `StuntId`.
2. Define acts with motion types, advance modes, fail policies, and cues.
3. Register via `StuntSequencerService.RegisterDefinition()`.
4. Start with `StuntStartRequestedEvent(stuntId)`.

No changes to `StuntSequencer` core unless adding a new `ActAdvanceMode` or `ActFailPolicy`.

### Example: future "Pig Backflip"

```csharp
var definition = new StuntDefinition
{
    StuntId = "STUNT_BACKFLIP_01",
    DisplayName = "Pig Backflip Challenge",
    Acts = new List<StuntActDefinition>
    {
        // Act 0: run-in, Act 1: jump, …
    }
};
sequencerService.RegisterDefinition(definition);
```

### Integration checklist for new layers

- [ ] Motion: subscribe to `ActStartedEvent`, gate gestures by `ExpectedMotion`
- [ ] Animation: map `AnimationCue` to poses on `ActStartedEvent`
- [ ] Camera: map `CameraCue` to shot IDs on `ActStartedEvent`
- [ ] Audio: map `AudioCue` to layers on `ActStartedEvent`
- [ ] HUD: show `DisplayName` / objective on `ActStartedEvent`, hide on `ActCompletedEvent`

---

## 7. Implementation Notes

### Enable flag

Set `GameConfig.EnableStuntSequencer = true` (inspector or runtime). `GameBootstrap` registers `KickflipStuntDefinitionFactory.CreatePerformanceSlice()` when enabled.

### Session timeout

`StuntSequencerService` sets `StuntSession.TimeoutSeconds` from `StuntDefinition.TotalTimeoutSeconds` (90s for Kickflip) after the legacy `StuntController.Begin()` call. Sequencer timeout wins due to `EventBus` publish order.

### Scoring during performance

Per-act `ScoreBase` + `ScoreBonus` accumulate in `_totalStyleScore` and ship in `StuntCompletedEvent.TotalStyleScore`. Final resolution still flows through existing `StuntResolver` + `ScoreCalculator`.

### Lucky evaluation

Act-level lucky uses injected `LuckyEngine.Evaluate()` via `LuckyRollContext`. Distinct from post-resolution lucky in `ResolvingState`.

### Restart / stop

- `StuntSequencer.Restart()` — internal reset + `StuntRestartedEvent`
- `StuntSequencer.Stop()` — idle (used on `ForceResetEvent`)
- `AgainRequestedEvent` — `PrepareForAgainRestart()` + equivalent `StuntStartRequestedEvent`

---

## 8. Tests

### Edit Mode (`Assets/_Project/Tests/EditMode/StuntSequencerTests.cs`)

| Test | Verifies |
|------|----------|
| `LegacyFlow_WithoutSequencer_StillResolvesOnSingleGesture` | No regression when disabled |
| `Sequencer_StartsActZero_OnRegisteredStuntStart` | Act 0 entry + `commit` id |
| `Sequencer_DefersGestureResolutionUntilStuntCompletes` | State machine deferral |
| `Sequencer_MagicSixSlice_CompletesPerformanceAndResolves` | Full 0→1→5→6→9→10 slice |
| `AgainRequested_PublishesEquivalentStuntStart` | Again → StuntStart bridge |
| `AgainRequested_FromResult_RestartsPerformanceSlice` | Again loop from Result |
| `Sequencer_FailedStunt_TransitionsToResolving` | Act 5 hard-fail routing |

### Baseline regression

All pre-existing Edit Mode tests (`GameStateMachineTests`, `GestureOrderingRegressionTests`, `PigAnimationControllerTests`, `SystemsBuilderTests`, `AudioCueMappingTests`) must continue to pass.

### Run certification

```
Unity menu: StuntPig → Run Edit Mode Certification
```

Or trigger from CLI while Editor is open:

```bash
touch Logs/run-certification.trigger
# Poll Logs/certification-status.txt
```

---

## 9. File Map

```
Assets/_Project/Scripts/Sequencer/
  ActAdvanceMode.cs
  ActFailPolicy.cs
  KickflipStuntDefinitionFactory.cs
  StuntActDefinition.cs
  StuntDefinition.cs
  StuntDefinitionAsset.cs
  StuntMotionType.cs
  StuntSequencer.cs
  StuntSequencerService.cs

Assets/_Project/Scripts/Events/
  SequencerEvents.cs

Assets/_Project/Scripts/StateMachine/
  GameStateMachine.cs          # deferral + PrepareForAgainRestart
  States/StuntActiveState.cs   # sequencer tick

Assets/_Project/Tests/EditMode/
  StuntSequencerTests.cs
```

---

## 10. Success Criteria

- [x] Stunt executes as act sequence, not single gesture
- [x] Magic Six acts playable; placeholders auto-skip
- [x] Clean event surface for Motion / Animation / Camera / Audio / UI
- [x] Data-driven extension path for future stunts
- [x] Legacy flow preserved when sequencer disabled
- [x] Again loop supported
- [ ] Subsystem bridges (Motion/Animation/Camera) — next integration phase

**The engine is ready. Kickflip is the first script. The next stunt is a spreadsheet, not a refactor.**