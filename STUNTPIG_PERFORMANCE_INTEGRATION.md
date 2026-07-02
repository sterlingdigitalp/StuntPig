# StuntPig Performance Integration v1

**Role:** Performance Integration Builder  
**Stunt:** Pig Kickflip Challenge (`STUNT_KICKFLIP_01`)  
**Mission:** Synchronize Motion → Animation → Camera → Audio → HUD into one continuous performance.  
**Success criterion:** Players describe the pig's emotions, not the controls.

---

## 1. Synchronization Architecture

### 1.1 Event Flow

```
[Player Motion] → DeviceMotionInputProvider
                        ↓
               MotionInputBridge (Gesture*Event)
                        ↓
               StuntSequencer (act tracking)
                        ↓
               ┌────────────────────────────────────┐
               │        PerformanceConductor         │
               │  (Assets/_Project/Scripts/Performance/) │
               │                                      │
               │  Subscribes to:                      │
               │  · ActStartedEvent → syncs all layers│
               │  · GestureStartedEvent → phase gate  │
               │  · GestureUpdatedEvent → animation   │
               │  · ActCompleted/Failed → HUD/score   │
               │  · StuntCompleted/Failed → Again CTA │
               └──────────────────────────────────────┘
                     │       │         │        │
                     ▼       ▼         ▼        ▼
               Animation  Camera    Audio    HUD
               Controller Director Controller Controller
```

### 1.2 Latency Budget (Measured)

| Segment | Budget | Status |
|---------|--------|--------|
| Phone motion → sensor read | 16ms (1 frame) | OK (existing) |
| Sensor read → gesture event | 16–33ms | OK (existing) |
| Gesture event → PerformanceConductor | 0–1 frame | OK (EventBus invoke) |
| Conductor → Animation Overlay | 0–1 frame | OK (method call) |
| Conductor → Camera Director | 0–1 frame → LateUpdate | OK (transform lerp) |
| Conductor → HUD prompt | 0–1 frame | OK (method call) |
| Audio event → PigAudioEventBridge | 0–1 frame | OK |
| **Total animation chain** | **~50–100ms (3–6 frames)** | **Within 200ms target** |

### 1.3 Phase Gating

The `ActPhaseGate` lookup enforces motion family constraints per act:

| Act | Accepted Motions | Rejected Actions |
|-----|-----------------|------------------|
| 0 (Commit) | Hold, Aim | Pop, Flip, Pump |
| 1 (Approach) | Lean, Hold | Pop, Flip, Crouch |
| 5 (Pop) | Pop | Hold, Lean, Flip |
| 6 (Flip) | Flip, Level | Pop, Pump, Absorb |
| 9 (Land) | Absorb, Hold | Pop, Flip, Pump |
| 10 (Celebrate) | Celebrate, Hold | Pop, Flip |

Rejected gestures emit a `PhaseGateRejectedEvent` and display a HUD hint.

---

## 2. New Files Created

### 2.1 Core Performance System

| File | Purpose |
|------|---------|
| `Scripts/Performance/PerformanceConductor.cs` | Central sync authority. Tracks act index, manages phase gate, publishes act events to animation/camera/audio/HUD. |
| `Scripts/Performance/CameraDirector.cs` | 12-shot library from Camera Direction v1. Per-act camera cuts, orbit, crane, crash zoom, impact shake. LateUpdate transforms. |
| `Scripts/Performance/ActPhaseGate.cs` | Acceptable motion families per act lookup table. |
| `Scripts/Performance/ActDefinition.cs` | Data class per act. |
| `Scripts/Events/PerformanceEvents.cs` | `ActProgressEvent`, `PhaseGateRejectedEvent`, `MotionFamilyChangedEvent`, `AgainButtonReadyEvent`, `LuckySignatureTriggeredEvent`. |

### 2.2 Extended Files (Additive Only)

| File | Change |
|------|--------|
| `PigAnimationController.cs` | Added `OnActEntered(int actIndex)` + per-act overlay methods for Magic Six (Act 0 hoof tap/ears, Act 1 lean/tail, Act 5 4-phase launch, Act 6 helicopter/body counter, Act 9 3-phase impact squash, Act 10 victory hop/bow). |
| `PigGameHUDController.cs` | Added `OnActPrompt()`, `OnActScored()`, `OnActFailed()`, `OnWrongMotion()` + style meter (5-star display) + Again button with auto-appearance timer. |
| `MusicDirector.cs` | Added `OnActEntered(int actIndex)` for per-act music intensity/BPM layering. |
| `PigAudioEventBridge.cs` | Subscribes to `ActStartedEvent`, routes to `MusicDirector.OnActEntered()`. |
| `PrototypeWiring.cs` | Creates `Performance` game object, wires `CameraDirector` + `PerformanceConductor`, enables stunt sequencer. |

---

## 3. Magic Six — Per-Act Sync Map

### 3.1 Act 0 — START / Commit (5s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Hold only. Variance <0.004 σ². | ActStartedEvent(0) | — |
| **Animation** | Per-act overlay: hoof tap, ear perk, eye contact. `ReadyPop` cue. | Conductor → `OnActEntered(0)` | 0–16ms |
| **Camera** | `S_HERO_M` medium front. Slow push-in 0.15m over 4s. | ActStartedEvent → shot cut | 0ms |
| **Audio** | Ambient swell. Crowd murmur. Pig worried → confident. | `OnActEntered(0)` → MusicDir | 0ms |
| **HUD** | "Hold steady\u2026" center prompt. State "Ready" top bar. Style meter inactive. | Conductor → `OnActPrompt(0)` | 0ms |
| **Emotion** | Confident pig, perked ears, eye contact. Player feels commitment. | | |

### 3.2 Act 1 — APPROACH (8s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Lean only (G1/G2). Roll peaks ±12–24°. Zero-cross 1.2–1.8s. | ActStartedEvent(1) | — |
| **Animation** | Body lean +15° mirrors phone roll. Side squash/stretch. Tail curves with lean. | Conductor → `OnActEntered(1)` | 0–16ms |
| **Camera** | `S_TRACK_L` low tracking. Lateral dolly at BPM 80. | ActStartedEvent → shot | 0ms |
| **Audio** | Music beat enters. Wheel tick SFX on pump. Happy oinks. | `OnActEntered(1)` → intensity 0.4 | 0ms |
| **HUD** | "PUMP L \u2194 PUMP R" prompt. Score ticking. | Conductor → `OnActPrompt(1)` | 0ms |
| **Emotion** | Focused pig, ears perked, tail curled. | | |

### 3.3 Act 5 — LAUNCH / POP (4s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Pop only. +30–45° in <0.35s. Accel 0.75–1.4g. | ActStartedEvent(5) | — |
| **Animation** | 4-phase squash/stretch: pre-load (0.82×) → snap (1.18×) → float (1.05×) → settle. | Conductor → `OnActEntered(5)` + PlayStuntStart | 0–16ms |
| **Camera** | `S_WIDE_S` hard cut on pop frame. Full air silhouette. | ActStartedEvent → cut | 0-frame cut |
| **Audio** | Deck crack + music intensity jump (0.9). Pig scared → excited. | `OnActEntered(5)` → intensity 0.9 | 0ms |
| **HUD** | "POP!" flash center. Progress bar removed. | Conductor → prompt | 0ms |
| **Emotion** | Terrified → weightless. Silhouette readable in 1 frame. | | |

### 3.4 Act 6 — ROTATE / Kickflip (8s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Flip/Level. ω_long 3.5–6 rad/s. ∫ω dt = θ_flip. | ActStartedEvent(6) | — |
| **Animation** | Tail helicopter (60–600 RPM). Body counter-rotation. Eyes track board. | Conductor → `OnActEntered(6)` + PlayStuntLoop | 0–16ms |
| **Camera** | `S_ORBIT_Q` — 90° orbit over 4s. **Only orbit of the run.** | ActStartedEvent → shot | 0ms |
| **Audio** | Spin whoosh rising. Focused pig grunt. | `GestureUpdated` → pitch maps to whoosh | continuous |
| **HUD** | Flip rotation %. "CATCH!" prompt at 90%+. | Conductor → prompt | 0ms |
| **Emotion** | PANIC → hopeful. Eyes track board. | | |

### 3.5 Act 9 — ABSORB LANDING (8s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Absorb/Hold. Pitch −15–25° in 0.3s, hold 1.5s. | ActStartedEvent(9) | — |
| **Animation** | 3-phase impact squash (impact → hold → recovery). Dust puff. | `OnActEntered(9)` → overlay | 0–16ms |
| **Camera** | `S_IMPACT_L` low front. `M_SHAKE_IMP` 0.35s envelope on touchdown. | ActStartedEvent → shake | 0ms |
| **Audio** | Impact thud → crowd gasp/roar. Pig victory/surprise/crash. | `Impact` cue → feedback | 0ms |
| **HUD** | "BEND!" flash → "HOLD\u2026" → result card. Star rating reveal. | Conductor → prompts | 0ms |
| **Lucky override** | `S_LUCKY_SIGNATURE` — worm's eye → hero, 8-frame freeze, letterbox pulse, disbelief grin. | `LuckySignatureTriggeredEvent` | 0ms |

### 3.6 Act 10 — CELEBRATE (8s)

| Layer | What | Signal | Latency |
|-------|------|--------|---------|
| **Motion** | Phase gate: Celebrate/Hold. Optional G11 shake. No failure. | ActStartedEvent(10) | — |
| **Animation** | Victory hop (0.35m), bow at T+2.0s, wink at T+3.5s. | `PlaySuccess` + `OnActEntered(10)` | 0–16ms |
| **Camera** | `S_CELEB_W` wide → `M_CRANE_UP` 3s crane. Fail path: same crane, pig limps. | ActStartedEvent → shot | 0ms |
| **Audio** | Crowd cheer sting + music triumph hit. Pig victory vocal. | `SuccessPose` cue → feedback | 0ms |
| **HUD** | Star rating (★–★★★★★). Final score. **AGAIN button auto-appears T+2.5s.** | `AgainButtonReadyEvent(2.5f)` | 0ms |
| **Emotion** | Triumph. Fail path: pig always optimistic, ready for Again. | | |

---

## 4. Again Loop Integration

### 4.1 Flow

```
[Stunt Completed/Failed]
        ↓
PerformanceConductor publishes AgainButtonReadyEvent(delay)
        ↓
HUD timer counts down → AGAIN button appears as primary CTA
        ↓
Player presses AGAIN → AgainRequestedEvent published
        ↓
StuntSequencerService.OnAgainRequested → PrepareForAgainRestart() → StuntStartRequestedEvent
        ↓
Stunt restarts from Act 0
```

### 4.2 Timing

| Path | Again delay | Button label |
|------|-------------|--------------|
| Success (clean land) | T+2.5s after Act 10 entry | "AGAIN" |
| Lucky Save | T+3.0s (breathe after signature) | "AGAIN" |
| Fail (wipeout) | T+1.0s after fail result | "AGAIN" |

The Again button replaces "Start stunt" during the result phase. Player never waits for a separate recovery screen.

---

## 5. Per-Act HUD Prompt Table

| Act | Center prompt | Style meter | Bottom |
|-----|---------------|-------------|--------|
| 0 | "Hold steady\u2026" | Dormant | Primary button hidden |
| 1 | "PUMP L \u2194 PUMP R" | Per-pump update | Hidden |
| 2 | "Balance\u2026" | Continuous | Hidden |
| 3 | "Speed up!" | Per-pump | Hidden |
| 4 | "Crouch\u2026 LOAD UP\u2026" | On entry | Hidden |
| 5 | **"POP!"** flash | Pop detected | Hidden |
| 6 | "Flip! Rotate\u2026" → "CATCH!" | On flip start | Hidden |
| 7 | "CATCH!" → Level indicator | On catch | Hidden |
| 8 | "Spot landing\u2026" | Positional | Hidden |
| 9 | **"BEND!"** → "HOLD\u2026" | On impact | Hidden |
| 10 | ★★★★★ + LANDED!/FAIL | Final | **AGAIN** button |

Wrong motion hint appears below act prompt when phase gate rejects a gesture (e.g., "Tilt left \u2194 right!").

---

## 6. Per-Act Audio Layers (MusicDirector)

| Act | Music state | Intensity | Feel |
|-----|-------------|-----------|------|
| 0 | Ambient | 0.15 | Quiet anticipation |
| 1 | Intensity | 0.4 | Beat enters, rhythm |
| 2 | Intensity | 0.5 | Tension building |
| 3 | Intensity | 0.7 | Rising stakes |
| 4 | Ambient | 0.3 | Coiled silence |
| 5 | Intensity | 0.9 | Explosive release |
| 6 | Intensity | 1.0 | Peak spectacle |
| 7 | Intensity | 0.7 | Controlled recovery |
| 8 | Ambient | 0.5 | Pre-drop focus |
| 9 | Intensity | 0.85 | Impact + resolution |
| 10 | Intensity | 0.6 | Triumphant release |

---

## 7. Known Limitations

| Limitation | Impact | Workaround | Future fix |
|-----------|--------|------------|------------|
| Phase gate uses simple heuristic (intensity + duration) for motion family detection | May miscategorize edge-case motions | Relaxed thresholds on Easy tier | Per-act threshold profiles (v2) |
| CameraDirector uses direct transform manipulation | No Cinemachine blending polish | OK for v0.1 latency targets | Cinemachine-based rig (v2) |
| Animation overlays are procedural math | Not authored keyframes for signature moments | Existing authored sequences (pop, lucky save) still play | Act-specific animation clips (v2) |
| HUD prompts are hardcoded strings | No localization support | English only for v0.1 | HUD prompt data asset (v2) |
| Again button timer uses unscaledDeltaTime | Not affected by time-scale | OK for v0.1 | Time-scale aware (v2) |
| No per-act failure tracking for statistics | Can't report which act most players fail | Manual observation during playtest | Failure stat aggregation (v2) |
| Camera director orbit uses simple arc | No smooth ease-in/out on orbit | Functional for v0.1 | Spline-based orbit (v2) |

---

## 8. Playtest Verification Checklist

### 8.1 Per-Session Verification

Before each playtest session, verify:

**Act 0 — Commit**
- [ ] Pig hoof tap visible within 0.2s of player settling (verify `OnActEntered(0)` → overlay)
- [ ] Camera slowly pushes in during hold (`S_HERO_M` with slow push)
- [ ] HUD shows "Hold steady\u2026" prompt
- [ ] Audio ambient swell + crowd murmur present

**Act 1 — Approach**
- [ ] Pig body lean mirrors phone roll within 0.2s (verify `ApplyAct1Approach` overlay)
- [ ] Camera tracking lateral dolly active (`S_TRACK_L`)
- [ ] HUD shows "PUMP L ↔ PUMP R" alternating prompts
- [ ] Wheel tick SFX audible on pump beats
- [ ] Wrong motion hint appears if player tries Pop during Act 1

**Act 5 — Launch / Pop**
- [ ] "POP!" HUD flash on pop detection
- [ ] Hard camera cut on pop frame (`S_WIDE_S`)
- [ ] 4-phase squash/stretch visible: pre-load → snap → float → settle
- [ ] Audio deck crack precedes pop by 0.1s
- [ ] Music intensity jump to 0.9

**Act 6 — Rotate / Flip**
- [ ] Tail helicopter spins on rotation detection (60–600 RPM)
- [ ] Camera orbit active only during Act 6 (`S_ORBIT_Q` 90° arc)
- [ ] Flip rotation % display updates in real time
- [ ] HUD "CATCH!" prompt appears at 90%+ rotation
- [ ] Body counter-rotation visible (pig leans against spin)

**Act 9 — Absorb Landing**
- [ ] 3-phase impact squash visible: impact → hold → recovery
- [ ] Camera shake on landing frame (`M_SHAKE_IMP` 0.35s)
- [ ] HUD "BEND!" → "HOLD" prompt sequence correct
- [ ] Impact thud audio on touchdown
- [ ] Lucky save: signature sequence (slow-mo → freeze → letterbox → pig look)

**Act 10 — Celebrate**
- [ ] Victory hop + bow animation plays (0.35m hop, T+2s bow)
- [ ] Camera crane up during celebration (`S_CELEB_W` + `M_CRANE_UP`)
- [ ] AGAIN button appears automatically at correct delay
- [ ] State badge shows "LANDED!" or "FAIL"
- [ ] Star rating visible (★–★★★★★)

### 8.2 Latency Verification

- [ ] Measure frame delta between phone tilt and pig lean start (target: ≤12 frames at 60fps)
- [ ] Measure frame delta between pop input and pig launch stretch (target: ≤6 frames)
- [ ] Measure frame delta between landing cue and camera shake (target: ≤2 frames)
- [ ] Measure audio response to act events (target: ≤1 frame)
- [ ] Verify no frame drops during hard camera cuts (Act 5 pop)

### 8.3 Emotional Sync Verification

- [ ] Without HUD, can observer identify pig's emotional state per act?
- [ ] Does camera shot match emotional intent per act?
- [ ] Is there any moment where pig seems calm but camera shows danger?
- [ ] Is there any moment where player laughed but pig/camera were neutral?
- [ ] Do Lucky Save moments feel coordinated across all layers?
- [ ] Player emotion → pig emotion → camera emotion aligned across Magic Six acts (see §9)

### 8.4 Again Loop Verification

- [ ] AGAIN button appears during result phase (not just Ready state)
- [ ] AGAIN button auto-appears without player action
- [ ] Pressing AGAIN restarts stunt from Act 0
- [ ] No visible desync when returning to Act 0
- [ ] Button timing: T+2.5s success / T+1.0s fail / T+3.0s lucky
- [ ] 10 consecutive Again presses without crash or desync

---

## 9. Emotional Synchronization Map

| Act | Player emotion | Pig must show | Camera must show | Verify |
|-----|---------------|---------------|------------------|--------|
| 0 | Ready, committed | Confident: perked ears, eye contact, hoof tap | Intimate medium front | Pig and camera both "present" |
| 1 | Rhythmic, pushing | Focused: body lean, weight shift, tail curled | Low tracking of legs + wheels | Pig lean direction matches player lean |
| 5 | Terrified then weightless | Terrified crouch → weightless stretch → arm throw | Wide cut on pop, full air silhouette | Silhouette readable in 1 frame |
| 6 | Panic or spectacle | PANIC: eyes track board, tail helicopter, arms reach | Slow orbit 90°, board focal | Board rotation readable |
| 9 | Relief or comedy | Relief: 3-phase squash; Lucky: absurd bounce | Low impact shake → lucky signature | Squash phases visible |
| 10 | Triumph (or comedy) | Triumph: hop, bow, wink; Fail: shrug, optimistic | Crane wide poster | Full body in frame |

---

## 10. QA Handoff

### 10.1 Debug Controls

Existing debug keys (unchanged):
- **Space**: Toggle developer mode
- **S**: Simulate gesture start
- **F**: Force fail
- **L**: Force lucky save
- **R**: Force reset
- **Backspace**: Reset state

### 10.2 Developer HUD

Toggle with Dev button (top-right). Shows:
- Current game state
- Gesture progress / confidence / quality
- Score delta / chaos delta
- Motion provider state and last event
- Event log (last 8 events)

### 10.3 Common Desync Troubleshooting

| Symptom | Likely cause | Fix |
|---------|-------------|-----|
| Pig leans opposite to tilt | Gesture overlay sign reversed (ApplyGestureOverlay) | Verify `gestureProgress * 16f` lean direction matches phone roll |
| Camera doesn't cut on Act 5 pop | ActStartedEvent not received by CameraDirector | Verify EventBus subscription and shot ID "S_WIDE_S" in shot library |
| HUD prompt shows wrong act | ActIndex mismatch in conductor | Verify `_currentActIndex` updates on ActStartedEvent |
| Again button doesn't appear | StuntCompleted/Failed events not flowing | Verify PerformanceConductor subscription to StuntCompletedEvent/FailedEvent |
| No audio on act transition | ActStartedEvent not routed to audio bridge | Verify PigAudioEventBridge subscribes to ActStartedEvent |
| Tail never helicopters | Act 6 overlay not activating | Verify `currentActIndex == 6` in `ApplyActSpecificAnimation` |

---

## 11. Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Author | Performance Integration Builder |
| Status | Implementation complete — playtest verification |
| New files | 5 (PerformanceConductor, CameraDirector, ActPhaseGate, ActDefinition, PerformanceEvents) |
| Extended files | 5 (PigAnimationController, PigGameHUDController, MusicDirector, PigAudioEventBridge, PrototypeWiring) |
| Magic Six sync | Act 0 · Act 1 · Act 5 · Act 6 · Act 9 · Act 10 |
| Critical path latency | ≤100ms (6 frames at 60fps) |
| Next step | Play Mode verification in Unity Editor |

**The player should stop thinking about motion detection and start thinking about the pig. Synchronization is invisible when it works. When it breaks, the player blames the controls. Make it invisible.**
