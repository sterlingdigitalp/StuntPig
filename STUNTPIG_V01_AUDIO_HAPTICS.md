# StuntPig v0.1 Audio & Haptics Layer

Event-driven sound and haptic feedback for the prototype stunt loop. Gameplay never plays audio directly — all reactions flow through `EventBus` subscriptions.

## What Was Built

- **`PigFeedbackController`** — replaces stub as default; implements `IGameFeedbackController`
- **`PigAudioEventBridge`** — single EventBus subscriber for pig audio (avoids double-fire with legacy bridge)
- **`ProceduralClipFactory`** — runtime placeholder clips (no audio asset files)
- **`PigSoundLibrary`** — gameplay + pig vocal clip profiles
- **`AudioBusRouter`** — Master / Music / SFX / Pig / UI routing
- **`MusicDirector`** — ambient / menu / intensity layer framework (no shipped soundtrack)
- **`HapticService`** — Tiny / Small / Medium / Heavy vibration profiles
- **`AudioDebugPanel`** — mute, bus sliders, cue log, replay, haptic test (toggle **P**)
- **`StubFeedbackController`** — preserved for log-only fallback

## Architecture

```
EventBus
  ├── GameStateChangedEvent      ──┐
  ├── Gesture*Event              ──┤
  ├── ResultShownEvent           ──┼──► PigAudioEventBridge ──► PigFeedbackController
  ├── RecoveryTimer*Event        ──┤         │
  ├── PigAnimationCueEvent       ──┤         ├── AudioBusRouter (SFX/Pig/UI/Music)
  └── PigAnimationPhaseEntered   ──┘         ├── MusicDirector
                                             ├── HapticService
                                             └── AudioCueLog
```

**Stub path:** `FeedbackEventBridge` → `StubFeedbackController` (log only). Disabled when pig audio is active.

**No gameplay changes:** State machine, motion provider, and stunt resolver are untouched.

## Mixer / Bus Architecture

| Bus | Purpose | v0.1 content |
|-----|---------|--------------|
| **Master** | Global multiplier | Volume slider |
| **Music** | Ambient/menu/intensity loops | Procedural low pads |
| **SFX** | Gameplay stings, ticks, launches | Procedural sweeps/tones |
| **Pig** | Vocals + animation-synced layers | Oinks, grunts, boings |
| **UI** | Timer/ready chimes | Short tones |
| **Haptics** | Abstracted via `IHapticDriver` | Not a Unity bus — parallel output |

Future: replace per-bus `AudioSource` groups with `AudioMixer` groups without changing event mapping.

## Pig Vocal Layer

| Vocal | Used for |
|-------|----------|
| Happy | Ready pop, timer complete |
| Worried | Gesture kick / input |
| Scared | Gesture fail |
| Exhausted | Recovery slump |
| Surprised | Lucky save |
| Victory | Success |
| Crash | Fail / crash cues |

All vocals are procedural placeholder oinks/sweeps — swap clips in `PigSoundLibrary` later.

## Haptic Profiles

| Profile | Duration (approx) | Typical use |
|---------|-----------------|-------------|
| **Tiny** | 8ms | Ready pop, timer reduce, loop ticks |
| **Small** | 18ms | Gesture kick, stunt launch, lucky |
| **Medium** | 38ms | Success, impact |
| **Heavy** | 65ms | Fail, crash |

Desktop/editor: haptics no-op gracefully. Test via Audio Debug Panel buttons.

## Music Framework (No Soundtrack)

`MusicDirector` states:

- **Silent** — no loop
- **Menu** — idle/bootstrap
- **Ambient** — ready / recovery
- **Intensity** — stunt active

Procedural loops are ultra-quiet placeholders. Future content drops into the same states without code changes.

## Event → Cue Mapping

### Gameplay events (`PigAudioEventBridge`)

| Event | Audio | Haptic | Notes |
|-------|-------|--------|-------|
| `StuntActive` (state) | Music → Intensity; optional loop ticks | — | Launch SFX from anim cue when pig mode |
| `GestureStarted` | Input tick + worried vocal | Small | Skipped when animation-synced |
| `GestureCompleted` | Impact | Medium | Fallback when stub animation |
| `GestureFailed` | Crash + scared vocal | Heavy | Fallback when stub animation |
| `ResultShown` Success | Success sting + victory vocal | Medium | Authoritative outcome |
| `ResultShown` Fail | Fail sting + crash vocal | Heavy | |
| `ResultShown` LuckySave | Lucky sting + surprised vocal | Small | |
| `RecoveryTimerStarted` | Exhale (subtle) | Tiny | |
| `RecoveryTimerReduced` | UI blip | Tiny | |
| `RecoveryTimerExpired` | Ready chime + happy vocal | Small | |

### Animation cues (pig mode, preferred)

| Cue | Bus | Haptic |
|-----|-----|--------|
| `ReadyPop` | Pig | Tiny |
| `StuntLaunch` | SFX | Small |
| `GestureKick` | SFX | Small |
| `Impact` | Pig | Medium |
| `Crash` | Pig | Heavy |
| `Bounce` | Pig | Small |
| `SuccessPose` | Pig | — |
| `LuckySaveMoment` | Pig | Small |
| `RecoverySlump` | Pig | Tiny |
| `RecoveryExhale` | Pig | Tiny |

## Enable Pig Audio

**Default:** `PrototypeWiring` → **Feedback Controller Mode = Pig**

For stub logs only: set **Feedback Controller Mode = Stub** on `PrototypeBootstrap`.

## Debug Panel

Press **P** in Play Mode:

- Mute all
- Per-bus volume sliders (Master, Music, SFX, Pig, UI)
- Cue log (last 24 entries)
- Replay last cue
- Haptic test buttons (Tiny / Small / Med / Heavy)

## Testing

### Editor

1. Open `Prototype.unity` → Play
2. Confirm pig audio mode (default)
3. `Space` → launch whoosh + music intensity
4. `S` / `F` / `L` → distinct outcome sounds
5. `R` → timer reduce blip
6. Wait for recovery → exhale + ready chime
7. Press **P** → tune buses, test haptics

### Device

Build to iOS/Android for real haptics. Editor haptics are limited.

## Known Limitations

- Procedural audio only — not emotionally final, but architecturally complete
- No `AudioMixer` asset — bus routing uses grouped `AudioSource`s
- iOS haptics use coarse `Handheld.Vibrate()` (no AHAP patterns yet)
- `GestureUpdated` intentionally silent (spam risk)
- Some recovery sounds may overlap (timer start + anim slump) — kept subtle
- Unity CLI unavailable on build machine — manual Play Mode verification required

## Future Expansion

| Area | Path |
|------|------|
| Real clips | Replace `PigSoundLibrary` methods with `AudioClip` refs |
| Mixer asset | Map `AudioBusRouter` to `AudioMixerGroup` |
| Dynamic music | Feed intensity from chaos/combo into `MusicDirector` |
| Spatial audio | Add 3D sources on pig root — out of v0.1 scope |
| Localization | Vocal clip tables per locale |
| `StuntResolutionDetailsEvent` | Near-miss / miracle audio variants |

## Key Files

| File | Role |
|------|------|
| `Scripts/Audio/PigFeedbackController.cs` | Main controller |
| `Scripts/Integrations/Audio/PigAudioEventBridge.cs` | EventBus routing |
| `Scripts/Audio/AudioBusRouter.cs` | Bus volumes + playback |
| `Scripts/Audio/MusicDirector.cs` | Music layer framework |
| `Scripts/Audio/HapticService.cs` | Vibration profiles |
| `Scripts/Audio/AudioDebugPanel.cs` | Runtime debug UI |
| `Scripts/Integrations/PrototypeWiring.cs` | Stub/Pig selection |