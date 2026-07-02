# StuntPig v0.1 Foundation

Gameplay skeleton for the first functional StuntPig prototype. This document describes what was built, how to test it, and how parallel builders should plug in.

## What Was Built

- **Unity project shell** with `Assets/_Project` layout, assembly definitions, and `Prototype.unity`
- **Core game loop** from launch through stunt, resolution, result, recovery, and replay
- **State machine** with six states and validated transitions
- **Event bus** for decoupled integration between gameplay and feature teams
- **Scoring framework** with base score, combo multiplier placeholder, chaos placeholder, and outcome hooks
- **Recovery timer** with reduce-timer support and replay gating
- **Lucky engine** with configurable chance and debug force-lucky path
- **Integration contracts** for motion, animation, UI, audio/haptics, and systems tuning
- **Debug keyboard controls** for full loop testing without sensors
- **Runtime prototype wiring** (`PrototypeWiring`) so the scene is playable without manual inspector setup
- **Edit Mode tests** for core state-machine flow (requires Unity Test Framework package in Editor)

## Folder Structure

```
StuntPig/
├── Assets/_Project/
│   ├── Scenes/Prototype.unity          # Main prototype scene
│   ├── Scripts/
│   │   ├── Core/                       # Bootstrap, config, context, score/recovery services
│   │   ├── StateMachine/States/        # Idle, Ready, StuntActive, Resolving, Result, Recovering
│   │   ├── Events/                     # EventBus + game events
│   │   ├── Stunt/                      # Session, controller, resolver
│   │   ├── Scoring/                    # ScoreCalculator, combo, chaos placeholders
│   │   ├── Recovery/                   # IRecoveryTimer contract
│   │   ├── Lucky/                      # LuckyEngine + config
│   │   ├── SystemsBuilder/             # Runtime tuning overlay
│   │   ├── Contracts/                  # Motion, Animation, UI, Audio interfaces
│   │   ├── Integrations/               # Bridges + stubs + PrototypeWiring
│   │   └── Debug/                      # Keyboard debug controls
│   ├── Prefabs/                        # Reserved for builder handoff
│   ├── Animation/                      # Placeholder
│   ├── Audio/                          # Placeholder
│   ├── UI/                             # Placeholder
│   ├── Tests/EditMode/                 # State machine tests
│   ├── Docs/                           # Builder notes
│   └── ScriptableObjects/Config/       # Create tuning assets here
├── Packages/manifest.json
├── ProjectSettings/
└── STUNTPIG_V01_FOUNDATION.md
```

### Assemblies

| Assembly | Purpose |
|----------|---------|
| `StuntPig.Core` | State machine, events, scoring, recovery, lucky, contracts |
| `StuntPig.Integrations` | MonoBehaviour bridges and stub implementations |
| `StuntPig.Debug` | Debug input |
| `StuntPig.Tests` | Edit Mode tests (Editor only) |

## State Machine

```
Idle ──GameInitialized──► Ready ──StuntStartRequested──► StuntActive
                                                           │
                              GestureCompleted / GestureFailed
                                                           ▼
                                                      Resolving
                                                           │
                                                      (score + lucky)
                                                           ▼
                                                        Result
                                                           │
                                                   (display timer)
                                                           ▼
                                                     Recovering
                                                           │
                                              RecoveryTimerExpired
                                                           ▼
                                                        Ready
```

| State | Purpose |
|-------|---------|
| `Idle` | App bootstrap; no player stunt input |
| `Ready` | Accepts stunt start; replay unlocked |
| `StuntActive` | Motion gestures tracked; stunt session live |
| `Resolving` | Lucky + scoring evaluation |
| `Result` | Result shown to UI/animation/audio |
| `Recovering` | Recovery timer running; replay blocked |

**Guards**

- `Ready → StuntActive` only from `Ready`
- `Recovering → StuntActive` blocked (must wait for timer expiry)
- `ForceResetEvent` returns to `Idle`, then immediately `Ready`

## Core Loop (Runtime)

1. `PrototypeWiring` builds `GameRoot`, bridges, HUD, and debug input
2. `GameBootstrap.Initialize()` wires services and starts at `Idle`
3. `GameInitializedEvent` moves to `Ready`
4. Debug **Space** publishes `StuntStartRequestedEvent`
5. Motion gestures (or debug S/F/L) complete the stunt
6. `ResolvingState` runs `StuntResolver` + `ScoreCalculator`
7. `ResultState` publishes `ResultShownEvent`, then enters `Recovering`
8. `RecoveryTimerService` counts down; **R** reduces timer
9. Timer expiry returns to `Ready` for replay

## Integration Contracts

### Motion / Sensor Engineer

**Interface:** `StuntPig.Contracts.Motion.IMotionInputProvider`

Emit via provider events (bridged to `EventBus` by `MotionInputBridge`):

- `GestureStarted`
- `GestureUpdated`
- `GestureCompleted`
- `GestureFailed`

Replace `StubMotionInputProvider` with your SDK adapter implementing the same interface.

### Character / Animation Builder

**Interface:** `StuntPig.Contracts.Animation.IStuntAnimationController`

Subscribe through `AnimationEventBridge` (state + result driven):

- `PlayIdle()`
- `PlayStuntStart()` / `PlayStuntLoop()`
- `PlaySuccess()` / `PlayFail()` / `PlayLuckySave()`
- `PlayRecovery()`

Replace `StubAnimationController` with Animator-driven implementation.

### UI / UX Builder

**Interface:** `StuntPig.Contracts.UI.IGameUIController`

Subscribe through `UIEventBridge`:

- `OnStateChanged(previous, new)`
- `OnScoreChanged(score, comboMultiplier)`
- `OnTimerChanged(remainingSeconds)`
- `OnResultShown(outcome)`

Replace `GameHUDController` or provide an alternate `IGameUIController` implementation.

### Audio / Haptics Builder

**Interface:** `StuntPig.Contracts.Audio.IGameFeedbackController`

Subscribe through `FeedbackEventBridge`:

- `OnInputDetected()`
- `OnSuccess()` / `OnFail()` / `OnLuckySave()`
- `OnTimerComplete()`

Replace `StubFeedbackController` with real audio/haptic triggers.

### Systems Builder

**Components:** `SystemsBuilder`, `TuningProfile`, `CooldownConfig`, `LuckyEngineConfig`

Runtime tuning hooks:

- Lucky chance override via `LuckyEngine.BaseChance`
- Recovery duration override via `CooldownConfig` → `RecoveryConfig`
- Force lucky debug via `SystemsBuilder.SetForceLucky(true)`
- Score tuning via `ScoreConfig` ScriptableObject fields

Attach `SystemsBuilder` to `GameRoot` and assign a `TuningProfile` asset.

## Scoring (Placeholder)

```
award = round((baseScore + chaosScore) * comboMultiplier)
```

| Outcome | Base (default) |
|---------|----------------|
| Success | 100 + accuracy bonus |
| LuckySave | 50 |
| Fail | 0 (partial accuracy score possible) |

- **Combo:** `ComboTracker` increments on non-fail outcomes; placeholder multiplier
- **Chaos:** `ChaosScoreCalculator` returns `0` (hook ready)

## Recovery Timer

- Starts on `Recovering` entry
- Publishes `RecoveryTimerStartedEvent`, `RecoveryTimerTickEvent`, `RecoveryTimerReducedEvent`, `RecoveryTimerExpiredEvent`
- `ReduceTimerRequestedEvent` accepted (used by debug **R** and future squat system)
- **Runtime only** in v0.1 (no persistence)
- Default duration: 3s (configurable via `RecoveryConfig`)

## Debug Controls

| Key | Action |
|-----|--------|
| `Space` | Start stunt |
| `S` | Force success (auto-starts stunt if Ready) |
| `F` | Force fail |
| `L` | Force lucky save path (sets `ForceLucky`, then fails gesture) |
| `R` | Reduce recovery timer by 1 second |
| `Backspace` | Force reset to Ready |

Console logs from stub animation/audio controllers confirm event flow.

## How Other Builders Plug In

1. Open `Assets/_Project/Scenes/Prototype.unity`
2. Enter Play Mode — `PrototypeWiring` auto-builds the hierarchy
3. Replace the relevant **stub** with your implementation (same interface)
4. Assign your component on `GameRoot` serialized fields (or disable `PrototypeWiring` and wire manually)
5. Subscribe to `EventBus` events only if you need lower-level access; prefer the provided interfaces

**Parallel workstreams**

| Builder | Swap target | Primary contract |
|---------|-------------|------------------|
| Motion/Sensor | `StubMotionInputProvider` | `IMotionInputProvider` |
| Character/Animation | `StubAnimationController` | `IStuntAnimationController` |
| UI/UX | `GameHUDController` | `IGameUIController` |
| Audio/Haptics | `StubFeedbackController` | `IGameFeedbackController` |
| Systems | `TuningProfile` assets | `SystemsBuilder` |

## Intentionally Out of Scope (v0.1)

- Final art, characters, VFX
- Backend, accounts, cloud save
- GPS / location features
- Social, leaderboards, monetization, store
- Real motion sensor SDK integration
- Production UI polish
- Balanced scoring/economy tuning
- Timer persistence across sessions

## Test Instructions

### Unity Editor (recommended)

1. Open `/Users/sterlingdigital/StuntPig` in Unity 6 (or 2022.3+)
2. Open `Assets/_Project/Scenes/Prototype.unity`
3. Press Play
4. Use debug keys to run the full loop:
   - `Space` → state becomes `StuntActive`
   - `S` → `Result` shows Success, score increases
   - Wait (or `R`) → recovery ends → `Ready`
   - `F` / `L` → verify fail and lucky outcomes
   - `Backspace` → reset

### Edit Mode tests

Install **Test Framework** package if prompted, then run `StuntPig.Tests` from the Unity Test Runner.

### Verification status

**Unity CLI was not available** on the build machine (`unity` not in PATH, no Unity Editor detected under `/Applications/Unity`). Automated Play Mode tests were not executed.

Manual verification checklist:

- [ ] Project opens without script compile errors
- [ ] Play Mode reaches `Ready` on start
- [ ] Debug loop completes through recovery
- [ ] HUD updates state, score, timer, result
- [ ] Console shows stub animation/audio logs

## Key Files

| File | Role |
|------|------|
| `Core/GameBootstrap.cs` | Scene entry, service wiring |
| `StateMachine/GameStateMachine.cs` | Transition validation |
| `Stunt/StuntResolver.cs` | Outcome + score resolution |
| `Integrations/PrototypeWiring.cs` | Auto scene setup |
| `Debug/DebugInputController.cs` | Keyboard testing |
| `Events/GameEvents.cs` | All integration events |
| `Contracts/**` | Builder interfaces |