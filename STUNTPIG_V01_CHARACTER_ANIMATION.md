# StuntPig v0.1 Character & Animation Layer

Prototype pig animation for the first playable StuntPig build. Connects visible pig reactions to gameplay state, stunt results, and motion gesture events.

## What Was Built

- **`PigAnimationController`** — production-facing prototype controller implementing `IStuntAnimationController` and optional `IStuntGestureAnimation`
- **`PigPlaceholderFactory`** — runtime primitive pig (capsule body, sphere head, snout, ears, legs, tail, eyes, shadow)
- **`PigRig`** — transform references for the placeholder hierarchy
- **`PigAnimationDebugController`** — optional number-key animation previews (1–6)
- **Additive contracts** — `PlayReady()` on `IStuntAnimationController`, `IStuntGestureAnimation`, `PigAnimationPhase`, `PigAnimationCueType`
- **Animation event hooks** — `PigAnimationPhaseEnteredEvent`, `PigAnimationCueEvent` on `EventBus`
- **`AnimationEventBridge` extensions** — Idle vs Ready split, gesture forwarding when controller supports it
- **`PrototypeWiring` animation mode** — choose Stub or Pig (Pig default in prototype)

`StubAnimationController` remains available for log-only debugging.

## Placeholder Pig Structure

```
PigVisual
└── PigRoot
    └── Body (Capsule, pink)
        ├── Head (Sphere)
        │   ├── Snout (Cube)
        │   ├── Ear_L / Ear_R (Cubes)
        │   ├── Eye_L / Eye_R (Spheres)
        ├── Tail (Cylinder)
        └── Leg_FL / Leg_FR / Leg_BL / Leg_BR (Cylinders)
Shadow (Cylinder, dark, flat)
```

Built at runtime by `PigPlaceholderFactory` when `PigAnimationController` awakens. Colliders are stripped. Materials use built-in Standard/Diffuse shaders for maximum compatibility.

**Replacement path:** Swap the factory output for an imported rig prefab. Keep `PigRig` references (or map them in the Inspector) and replace procedural logic with Animator states over time.

## Animation Controller Architecture

```
EventBus
  ├── GameStateChangedEvent ──► AnimationEventBridge ──► IStuntAnimationController
  ├── ResultShownEvent      ──► AnimationEventBridge ──► PlaySuccess/Fail/LuckySave
  ├── Gesture*Event         ──► AnimationEventBridge ──► IStuntGestureAnimation (Pig only)
  │
  └── PigAnimation*Event ◄── PigAnimationController.EmitCue / EnterPhase
```

| Component | Role |
|-----------|------|
| `AnimationEventBridge` | Maps gameplay events to animation API |
| `PigAnimationController` | Procedural motion per phase + gesture overlay |
| `PigPlaceholderFactory` | Builds placeholder mesh hierarchy |
| `StubAnimationController` | Log-only fallback |

## Animation States

| Phase | Trigger | Visible behavior |
|-------|---------|------------------|
| **Idle** | `Idle` state | Gentle breathing, head sway, ear flutter |
| **Ready** | `Ready` state / timer complete | Anticipation lean, ear perk, foot tap, ready pop |
| **Stunt start** | `StuntActive` entry | Squash → stretch launch |
| **Stunt loop** | `StuntActive` hold | Spin wobble, leg splay, tail wag |
| **Success** | `ResultShown` Success | Victory hop, spin, tail wag, color flash |
| **Fail** | `ResultShown` Fail | Flop/crash tilt, collapsed legs |
| **Lucky save** | `ResultShown` LuckySave | Absurd bounce-back wobble |
| **Recovery** | `Recovering` state | Exhausted slump, panting |
| **Ready again** | `Recovering → Ready` | `PlayReady()` + `RecoveryExhale` cue |

All motion is procedural (transforms in `Update`) — no Animator Controller required for v0.1.

## Event Mapping

### Gameplay → Animation (`AnimationEventBridge`)

| Game event | Animation call |
|------------|----------------|
| `Idle` | `PlayIdle()` |
| `Ready` | `PlayReady()` |
| `StuntActive` | `PlayStuntStart()` + `PlayStuntLoop()` |
| `Recovering` | `PlayRecovery()` |
| `Result Success` | `PlaySuccess()` |
| `Result Fail` | `PlayFail()` |
| `Result LuckySave` | `PlayLuckySave()` |

### Gesture → Animation (`IStuntGestureAnimation`, pig only)

| Gesture event | Pig reaction |
|---------------|--------------|
| `GestureStarted` | Wind-up kick cue, gesture overlay active |
| `GestureUpdated` | Lean, shake, stretch scaled by `progress` |
| `GestureCompleted` | Bounce/impact cues scaled by `accuracy` |
| `GestureFailed` | Crash cue, overlay stops |

### Animation → Audio/Haptics hooks (`EventBus`)

| Event | When | Suggested audio use |
|-------|------|---------------------|
| `PigAnimationPhaseEnteredEvent` | Phase boundary | State ambiences |
| `PigAnimationCue(ReadyPop)` | Enter Ready | Alert pop |
| `PigAnimationCue(StuntLaunch)` | Stunt start | Whoosh |
| `PigAnimationCue(GestureKick)` | Gesture started | Input tick |
| `PigAnimationCue(Impact)` | Gesture complete | Hit |
| `PigAnimationCue(Crash)` | Fail gesture / fail result | Thud |
| `PigAnimationCue(Bounce)` | Success / lucky | Boing |
| `PigAnimationCue(SuccessPose)` | Success result | Cheer layer |
| `PigAnimationCue(LuckySaveMoment)` | Lucky result | Comedic sting |
| `PigAnimationCue(RecoverySlump)` | Recovery start | Exhale/wheeze |
| `PigAnimationCue(RecoveryExhale)` | Recovery → Ready | Refresh sound |

Audio builder: subscribe to `PigAnimationCueEvent` and `PigAnimationPhaseEnteredEvent` on `EventBus`. Gameplay result audio via `FeedbackEventBridge` remains authoritative.

## How Other Builders Plug In

| Builder | Integration |
|---------|-------------|
| **Gameplay** | No changes required; state machine drives animation through existing bridge |
| **Motion/Sensor** | Gesture events auto-forward when pig controller active; test with `G` simulated gesture in Device mode |
| **UI** | No direct coupling; pig is world-space visual |
| **Audio/Haptics** | Subscribe to `PigAnimationCueEvent` / `PigAnimationPhaseEnteredEvent` |
| **Systems** | Future `PigAnimationTuning` ScriptableObject can expose amplitudes/durations |

## Enable Pig Animation Controller

**Default:** `PrototypeWiring` uses `Animation Controller Mode = Pig`.

To switch back to stub logs:

1. Select `PrototypeBootstrap` in `Prototype.unity`
2. On `PrototypeWiring`, set **Animation Controller Mode** to `Stub`
3. Press Play

To force pig mode explicitly, set mode to `Pig`.

## Debug Controls

### Gameplay (unchanged)

| Key | Action |
|-----|--------|
| `Space` | Start stunt |
| `S` | Force success |
| `F` | Force fail |
| `L` | Force lucky |
| `R` | Reduce timer |
| `Backspace` | Reset |
| `G` | Simulated gesture (Device motion mode) |
| `C` | Recalibrate motion (Device motion mode) |

### Animation preview (optional)

| Key | Action |
|-----|--------|
| `1` | Force idle |
| `2` | Force ready |
| `3` | Force success |
| `4` | Force fail |
| `5` | Force lucky save |
| `6` | Force recovery |

## Test Instructions

### Unity Editor

1. Open `/Users/sterlingdigital/StuntPig`
2. Open `Assets/_Project/Scenes/Prototype.unity`
3. Confirm `PrototypeWiring` → **Animation Controller Mode = Pig**
4. Press Play — pink placeholder pig appears in front of camera
5. Run loop:
   - `Space` → pig wind-up + stunt wobble
   - `S` → victory hop
   - Wait/`R` → recovery slump → ready pop
   - `F` / `L` → flop vs absurd save
6. Optional: `1`–`6` to preview individual poses

### Device testing

1. Build to iOS/Android (or use Device motion mode in Editor)
2. `Space` → perform flip/whip or press `G` (Editor Device mode)
3. Confirm pig wobble intensity follows gesture progress in overlay + visible motion

### Edit Mode tests

Run `PigAnimationControllerTests` in Unity Test Runner (requires Test Framework package).

## Known Limitations

- Procedural only — no Mecanim state machine or blend trees
- Single placeholder pig; no wardrobe or discipline variants
- Material flash on success mutates runtime material color (not URP-safe for batching)
- No IK, physics, or root motion
- Gesture overlay only during `StuntStart` / `StuntLoop`
- Unity CLI not available on CI machine — Play Mode not auto-verified here
- Pig faces +Z; camera at `(0,1,-10)` — reposition `PigVisual` for different camera rigs

## Contract Changes (Additive Only)

```csharp
// IStuntAnimationController — added:
void PlayReady();

// New optional capability:
interface IStuntGestureAnimation { ... }

// New EventBus events:
PigAnimationPhaseEnteredEvent
PigAnimationCueEvent
```

`StubAnimationController` implements `PlayReady()` as a log line. No `GameRoot` validation changes.

## Key Files

| File | Purpose |
|------|---------|
| `Scripts/Animation/PigAnimationController.cs` | Main prototype controller |
| `Scripts/Animation/PigPlaceholderFactory.cs` | Primitive pig builder |
| `Scripts/Animation/PigRig.cs` | Hierarchy references |
| `Scripts/Integrations/Animation/AnimationEventBridge.cs` | Event routing |
| `Scripts/Integrations/PrototypeWiring.cs` | Stub/Pig selection |
| `Scripts/Contracts/Animation/*` | Interfaces and enums |
| `Scripts/Events/GameEvents.cs` | Pig animation hook events |