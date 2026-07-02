# StuntPig Motion Choreography v1

**Stunt:** Pig Kickflip Challenge (`STUNT_KICKFLIP_01`)  
**Reference:** `STUNTPIG_STUNT_DESIGN_V1.md`  
**Role:** Motion Choreographer  
**Status:** Design complete — no code, no system changes

---

## Choreography Thesis

The player is not triggering classifiers. They are **conducting a 90-second duet** with a pig.

The phone is an **instrument** — like a conductor's baton fused with a skate deck. The player's torso sets tempo. Forearms shape weight transfer. Wrists speak the flip. The pig answers within 200ms.

Success feels like:

> *"I landed that."*

Failure feels like:

> *"I know exactly what my body did wrong."*

Never:

> *"The game didn't read my input."*

---

## Specialist Council — Challenge Log

| Specialist | Initial push | Counter-challenge | Final decision |
|------------|--------------|-------------------|----------------|
| **Sports movement** | Mirror real skateboard foot timing | Real ollie is <1s; our stunt is 90s | **Theatrical skate** — lower body = phone tilt; flip = wrist only |
| **Physical therapist** | Ban all wrist rolls — RSI risk | Flip is brand identity | **Burst wrist rolls only** in Acts 6–7; max 2 per run; 3s recovery before/after |
| **Mobile ergonomics** | Portrait one-thumb | Two-hand performance needs stability | **Primary: landscape deck grip**; portrait = accessibility profile |
| **Motion recognition** | 11 separate ML classifiers | Latency + false positives | **Phase-gated threshold windows** — only one motion family active per act |
| **Arcade designer** | Bigger motions = more fun | Big motions fatigue at Again ×10 | **Intensity budget** — 18s high / 42s medium / 30s low per run |
| **Playtest analyst** | Tight expert windows day one | Empty playtests | Ship **Easy** tolerances first; tighten from telemetry |

---

## Neutral Play Pose (NPP)

All choreography assumes calibration in **Neutral Play Pose** unless accessibility profile overrides.

### Primary — Landscape Deck Grip (recommended)

| Attribute | Specification |
|-----------|---------------|
| **Body** | Standing or sitting; feet shoulder-width; knees soft |
| **Elbows** | Tucked at ribs **or** forearms resting on lap/cafe table (arm support reduces shoulder fatigue 25–35% per ergonomics literature) |
| **Hands** | Two hands, thumbs on **top** long edge, fingers under deck |
| **Phone** | Landscape, screen toward face, top edge = board nose |
| **Height** | Sternum to chin — never overhead |
| **Grip pressure** | Firm enough to feel tilt; loose enough to roll wrist for flip |

**Why landscape:** Roll = carve. Pitch = pump/crouch/pop. Gyro roll around long axis = kickflip. Matches `DeviceMotionInputProvider` attitude + gyro paths naturally.

### Accessibility — Portrait Director Grip

| Attribute | Specification |
|-----------|---------------|
| **Body** | Seated strongly recommended |
| **Hands** | Two hands on short edges OR one hand support + one wrist driver |
| **Phone** | Portrait, bottom edge toward body |
| **Trade-off** | Flip becomes **pitch flick** instead of roll; thresholds widen +20%; Expert/Legendary disabled until portrait tuning pass |

### Safety Contract (non-negotiable)

- Phone **never released** — no throw, toss, catch, spin in air
- No full-arm windmill; no overhead swing
- Stunt playable **seated on bus bench** (crowded environment)
- One failed flip ≠ wrist punishment; player can Immediately Again after recovery

---

## Intensity Budget (per 90s run)

Prevents "uncomfortable after 10 repetitions."

| Intensity | Acts | Total time | Physical load |
|-----------|------|------------|---------------|
| **Low** | 0, 8, 10 + transitions | ~30s | Static hold, micro-tilts |
| **Medium** | 1, 2, 3, 4, 7 | ~42s | Rhythmic tilts, sustained balance |
| **High** | 5, 6, 9 | ~18s | Explosive flicks + burst wrist roll |

**Between Again attempts:** existing recovery cooldown = **forearm shakeout** (design intent: 5–8s minimum before next run).

---

## Motion Grammar (Complete Vocabulary)

Reusable across all future StuntPig disciplines.

### Grammar notation

- **°** = phone tilt from neutral attitude (post-calibration)
- **g** = filtered acceleration magnitude (gravity-normalized units, ~1g = hold)
- **ω** = gyro rotation rate (rad/s), axis in device space
- **τ** = act duration window
- **⊕** = optional / style bonus

### Atom table

| ID | Name | Body | Hands | Wrist | Arms | Phone orientation | τ | Intensity | Beginner | Expert |
|----|------|------|-------|-------|------|-------------------|---|-----------|----------|--------|
| `G0` | **Hold** | Still torso | Two-hand deck | Neutral | Forearms level | Landscape flat ±3° | 1–3s | Low | Looser ±6° | ±1.5° |
| `G1` | **Lean Left** | Weight left ankle | Two-hand | Roll left | Left elbow soft | Roll −12° to −22° | 0.8–2s | Med | −10° min | −18° ±2° |
| `G2` | **Lean Right** | Weight right ankle | Two-hand | Roll right | Right elbow soft | Roll +12° to +22° | 0.8–2s | Med | +10° min | +18° ±2° |
| `G3` | **Pump** | Chest dips forward | Two-hand | Snap pitch down→up | Elbows drive forward | Pitch −15° burst, release | 0.4–0.8s | Med-High | −10° enough | −22° crisp |
| `G4` | **Crouch** | Hips back, spine hinge | Two-hand | Slow pitch down | Elbows close to ribs | Pitch −25° to −35° hold | 2–3s hold | Med | −20° hold 1s | −33° hold 2s |
| `G5` | **Pop** | Small knee bounce | Two-hand | Sharp pitch up flick | Wrist extension only | Pitch +30° to +45° in <0.35s | <0.35s | **High** | +22° fast | +40° decisive |
| `G6` | **Wrist Roll** | Torso frozen | Two-hand | Roll burst along long axis | Arms locked | ω_long peak 3.5–6 rad/s | 0.4–0.7s | **High** | 2.5 rad/s min | 5.5 rad/s controlled |
| `G7` | **Counter Roll** | Torso frozen | Two-hand | Opposite roll | Micro-correction | ω_long opposite 2–4 rad/s | 0.3–0.6s | **High** | Any stop spin | Precise 1:1 cancel |
| `G8` | **Level** | Still | Two-hand | Return flat | Stable | Attitude within ±5° all axes | 0.3–1s | Med | ±10° | ±3° |
| `G9` | **Aim** | Lean torso slightly | Two-hand | Fine pitch | Small forearm shift | Pitch offset ±4° to ±10° | 1–3s | Low-Med | ±6° | ±3° |
| `G10` | **Absorb** | Knees dip IRL ⊕ | Two-hand | Quick pitch down on cue | Elbows drop | Pitch −15° to −25° in 0.3s | 0.3s + 1.5s hold | **High** | −12° timed | −22° on frame |
| `G11` | **Celebrate** | Chest lift ⊕ | One or two hand | Upward pitch +10° ⊕ | Arms raise slightly | Optional gentle shake | 2–4s | Low | Any joy motion | Minimal, held |
| `G12` | **Breathe** | Deep breath | Grip relax | Neutral | Drop shoulders | Flat | 1–2s | Rest | Built into transitions | — |

### Combo sequences (future reuse)

| Combo ID | Chain | Future stunt examples |
|----------|-------|----------------------|
| `C_ROLL_IN` | Hold → Lean L → Lean R → Lean L | Longboard carve, surf paddle |
| `C_SPEED` | Pump → Pump | Slalom, hill bomb |
| `C_AIR` | Crouch → Pop → Wrist Roll → Counter Roll → Level | Kickflip, shove-it, 180 |
| `C_STICK` | Aim → Absorb → Hold | Landing any discipline |
| `C_VICTORY` | Celebrate → Hold | Universal |

---

## Act-by-Act Choreography

Each act maps to grammar atoms. Sensor sections follow choreography.

---

### Act 0 — START / Commit

**Grammar:** `G0` (+ optional forward `G9`)

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body posture** | Seated, back supported | Standing, athletic stance |
| **Hand position** | Two-hand deck, relaxed | Two-hand, 1cm from body center |
| **Wrist** | Neutral, no flick | Neutral, deliberate stillness |
| **Arms** | Forearms on lap | Elbows at ribs, shoulders down |
| **Phone** | Landscape flat | Landscape flat |
| **Duration** | Hold 2.0s (min 1.5s) | Hold 2.5s |
| **Intensity** | Low | Low |

**Choreography beat:** Pig taps hoof → player meets pig's eyes → stillness = contract → optional 5° forward lean = "we're going."

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | \(\| \vec{a}_{filt} \| \) ∈ [0.92g, 1.08g]; variance σ² < 0.004 (Easy) / 0.001 (Expert) |
| **Gyro** | \(\| \vec{\omega} \| \) < 0.35 rad/s sustained |
| **Attitude** | Roll, pitch, yaw within hold cone |

#### Confidence & quality

```
confidence = clamp(1 - variance(‖a‖) / holdVarianceMax, 0, 1)
quality    = confidence × stillDuration / targetDuration
```

#### Tolerance (Normal)

| Parameter | Easy | Normal | Hard | Expert | Legendary |
|-----------|------|--------|------|--------|-----------|
| Hold cone (roll/pitch) | ±6° | ±4° | ±3° | ±2° | ±1.5° |
| Min hold time | 1.2s | 1.5s | 1.8s | 2.0s | 2.2s |
| Jitter grace | 3 spikes | 2 | 1 | 0 | 0 |

#### Recovery window

- Jitter spike <0.25s → ignored (2 grace hits on Easy)
- After 2 failed hold attempts → soft reset Act 0, **no full run fail**

#### Likely false positives

- Notification vibration, laughter shake, walking while holding → **suppress** if accel frequency >8Hz or GPS speed >0.5 m/s (future gate; document for QA)

---

### Act 1 — APPROACH (Pump Carve)

**Grammar:** `G1` → `G2` → `G1` (rhythm 1.5s per beat)

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Seated sway with tilts | Standing weight transfer L-R-L |
| **Hands** | Two-hand, allow 3° lag | Two-hand, locked to deck |
| **Wrist** | Roll phone with wrist, not arm | Wrist-only roll, frozen forearms |
| **Arms** | Gentle pendulum | No arm travel |
| **Phone** | Roll ±10° min per beat | Roll ±18° ±2° per beat |
| **Duration** | 8s (3 beats + 0.5s settle) | 8s tight metronome |
| **Intensity** | Medium | Medium |

**Choreography beat:** *Left push… right push… left push* — like pumping a longboard. Player hears kick drum; body follows.

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Lateral component alternates sign each beat; peak 0.15–0.35g per beat |
| **Gyro** | Roll axis ω dominant; \|ω_roll\| 0.8–2.5 rad/s during transitions |
| **Attitude** | Roll zero-crossing every 1.2–1.8s |

#### Confidence

```
beatScore_i = 1 if roll peak ∈ [targetMin, targetMax] within beatWindow
confidence  = beatsHit / 3
quality     = mean(smoothness of roll curve) × confidence
```

#### Tolerance (roll peak per beat, Normal)

| Tier | Min roll | Max roll | Beat window |
|------|----------|----------|-------------|
| Easy | 8° | 28° | 1.0–2.2s |
| Normal | 12° | 24° | 1.2–1.8s |
| Hard | 14° | 22° | 1.3–1.7s |
| Expert | 16° | 20° | 1.4–1.6s |
| Legendary | 17° | 19° | 1.45–1.55s |

#### Recovery window

- Miss 1 beat → next beat at 1.5× amplitude still recovers (teaches bigger motion)
- Miss 2 consecutive → `Dead Roll` unless Act 1 beat 3 exaggerated (roll ≥24° Easy)

#### False positives

- Single sharp lean without return → not a beat; require zero-cross within 2.5s
- Bus lurch → ignore if gyro + accel spike without player-led roll smoothness

---

### Act 2 — BALANCE

**Grammar:** alternating `G1` ↔ `G2` micro (continuous)

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Seated, core engaged | Standing, ankles micro-adjust |
| **Hands** | Two-hand | Two-hand |
| **Wrist** | Small continuous rolls ±5° | ±3° corrections |
| **Arms** | Still | Frozen |
| **Phone** | Stay in lane ±12° (Normal) | Lane ±8° |
| **Duration** | 10s | 10s |
| **Intensity** | Medium (fatigue-sensitive) | Medium |

**Ergonomic cap:** cumulative roll travel <180° total per Act 2 (prevents wrist scrub fatigue).

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Low magnitude oscillation; lateral 0.05–0.18g |
| **Gyro** | Frequent small sign changes; \|ω\| usually <1.5 rad/s |
| **Attitude** | Roll integrated drift tracked as lane position |

#### Confidence

```
lanePos = k × ∫ roll dt  (clamped)
confidence = 1 - (timeOutsideLane / actDuration)
quality    = 1 - (totalRollTravel / 180°)
```

#### Tolerance (lane half-width)

| Tier | Lane | Max outside cumulative |
|------|------|------------------------|
| Easy | ±18° | 4.0s |
| Normal | ±12° | 2.5s |
| Hard | ±8° | 2.0s |
| Expert | ±6° | 1.5s |
| Legendary | ±5° | 1.2s |

#### Recovery window

- Exit lane → **0.4s** to snap opposite ≥8° = `Saved Lean` (no fail credit)

#### False positives

- Holding constant tilt (not balancing) → lane drifts; after 1.5s warn HUD "correct!"

---

### Act 3 — BUILD SPEED

**Grammar:** `G3` → `G3`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Torso punches forward twice | Full hip hinge + extension |
| **Hands** | Two-hand | Two-hand |
| **Wrist** | Pitch snap | Sharp pitch, minimal rebound |
| **Arms** | Forward punch | Elbow drive, stop at end |
| **Phone** | Pitch dip −12° release | −22° release to neutral <0.5s |
| **Duration** | 8s (2 pumps + rest) | 8s |
| **Intensity** | Medium-High | Medium-High |

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Forward peak 0.35–0.75g per pump; bimodal peaks 2.5–4s apart |
| **Gyro** | Pitch ω spike 1.5–4 rad/s |
| **Attitude** | Pitch min then return within 0.6s |

#### Tolerance (pitch dip per pump)

| Tier | Min dip | Peak accel | Inter-pump gap |
|------|---------|------------|----------------|
| Easy | 10° | 0.25g | 2.0–5.0s |
| Normal | 15° | 0.35g | 2.5–4.0s |
| Hard | 18° | 0.45g | 2.8–3.5s |
| Expert | 20° | 0.55g | 3.0–3.3s |
| Legendary | 21° | 0.60g | 3.1–3.2s |

#### Recovery

- Under-speed → carry `Soft Lip` tag; second pump at 1.2× dip restores speed meter

#### False positives

- Walking stride → regular accel peaks; reject if no pitch-dominant attitude change

---

### Act 4 — CROUCH

**Grammar:** `G4`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Seated lean forward | Standing squat visual sync |
| **Hands** | Two-hand | Two-hand |
| **Wrist** | Slow pitch down | 2s controlled descent |
| **Arms** | Draw elbows in | Tension pose |
| **Phone** | −20° hold 1s | −33° hold 2s |
| **Duration** | 6s | 6s |
| **Intensity** | Medium | Medium |

**Ergonomic note:** sustained pitch hold uses **shoulders**, not wrist — safe for repeat play.

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Stable elevated forward component 0.1–0.25g during hold |
| **Gyro** | Low ω during hold; smooth pitch rate during entry |
| **Attitude** | Pitch in crouch band ≥ holdMinDuration |

#### Tolerance (pitch hold)

| Tier | Target band | Min hold | Early release fail |
|------|-------------|----------|-------------------|
| Easy | −20° to −38° | 0.8s | <0.6s |
| Normal | −25° to −35° | 1.0s | <1.5s |
| Hard | −27° to −34° | 1.2s | <1.6s |
| Expert | −30° to −33° | 1.5s | <1.7s |
| Legendary | −31° to −32° | 1.8s | <1.8s |

#### Recovery

- Over-hold >2.5s → comedy squeak + reduced Act 6 window (no act fail)

#### False positives

- Dropping phone forward onto lap → large pitch + accel spike; reject if accel >1.2g sudden

---

### Act 5 — LAUNCH / POP

**Grammar:** `G5`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Small knee bounce | Explosive knee + ankle extension |
| **Hands** | Two-hand snap | Two-hand, wrists whip |
| **Wrist** | Upward flick | Max pitch velocity |
| **Arms** | Minimal | Locked, energy in wrist |
| **Phone** | +22° in 0.35s | +40° in 0.25s |
| **Duration** | 4s window, 1 attempt + 1 redo Easy | Single decisive flick |
| **Intensity** | **HIGH** |

**Choreography beat:** *kinetic pause* → **POP!** — audio cue precedes motion by 0.1s (player leads on Expert).

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Peak 0.75–1.4g; rise time <0.12s |
| **Gyro** | Pitch ω peak 4–9 rad/s; short burst <0.4s |
| **Attitude** | Δpitch >+25° from crouch exit |

Aligns with existing flip/whip detector magnitudes (`startAccelerationG` 0.45, `completeAccelerationG` 0.85, `startGyroRadPerSecond` 2.8) — Pop is **gateway** to air phase.

#### Recommended threshold ranges (Pop)

| Parameter | Easy | Normal | Hard | Expert | Legendary |
|-----------|------|--------|------|--------|-----------|
| Peak accel (g) | 0.55 | 0.70 | 0.80 | 0.90 | 1.00 |
| Pitch Δ° | 18 | 25 | 30 | 36 | 40 |
| Max rise time (s) | 0.45 | 0.35 | 0.30 | 0.28 | 0.25 |
| ω_pitch peak (rad/s) | 2.0 | 3.0 | 4.0 | 5.0 | 6.0 |

#### Recovery

- Late pop 0.1–0.25s after window → `Late Pop` path (weak air, continue)

#### False positives

- Sneezing jolt → high accel, no sustained pitch change; reject
- Stairs step → vertical accel without pitch attitude match

---

### Act 6 — ROTATE (Kickflip)

**Grammar:** `G6`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Frozen torso | Frozen — isolation drill |
| **Hands** | Two-hand | Two-hand |
| **Wrist** | Single roll flick along long axis | Tight roll, no follow-through flap |
| **Arms** | Locked | Locked |
| **Phone** | ω_long burst 2.5–6 rad/s | 5.0±0.5 rad/s peak |
| **Duration** | 8s window; flip in first 0.7s | 0.5s execution |
| **Intensity** | **HIGH** |

**PT rule:** max **1 wrist roll burst** per Act 6; 3s forearm rest before Act 7 (use airborne HUD time).

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Secondary; moderate lateral 0.2–0.5g |
| **Gyro** | **Primary.** Long-axis ∫ω dt → θ_flip. Target θ: 5.5–7.0 rad (partial phone roll representing full board flip) |
| **Attitude** | Roll changes 80–140° during burst |

Existing `requiredAngularMotionRadians` default **2.35** ≈ partial flip phone proxy. Recommend per-tier scaling:

| Tier | θ_required (rad) | ω_peak (rad/s) | Duration window |
|------|------------------|----------------|-----------------|
| Easy | 1.6 | 2.5 | 0.5–1.0s |
| Normal | 2.35 | 3.5 | 0.4–0.8s |
| Hard | 2.8 | 4.5 | 0.35–0.7s |
| Expert | 3.2 | 5.0 | 0.35–0.6s |
| Legendary | 3.5 | 5.5 | 0.35–0.55s |

#### Confidence

```
θ = ∫ ω_long dt over burst
confidence = 1 - |θ - θ_target| / θ_band
quality    = smoothness(ω curve) × (1 - overRotationPenalty)
```

#### Recovery

- Under-rotate 85–95% θ → Act 7 `Rescue Window` HUD pulse

#### False positives

- Shaking phone anger-style → oscillating ω; reject if sign changes >4 in 0.3s
- Walking corner turn → sustained yaw, not burst roll

---

### Act 7 — CORRECT ROTATION

**Grammar:** `G7` → `G8`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Still | Still |
| **Hands** | Two-hand panic OK | Two-hand precise |
| **Wrist** | Opposite roll then freeze | 1:1 cancel spin |
| **Arms** | Minimal | Locked |
| **Phone** | Level ±10° | Level ±3° |
| **Duration** | 8s | 8s |
| **Intensity** | **HIGH** then medium |

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Gyro** | Counter ω opposite sign to Act 6; ∫ω dt ≈ −θ_flip ±15% |
| **Attitude** | Roll/pitch within level cone ≤0.5s after counter |

#### Tolerance (level cone after catch)

| Tier | Level cone | Counter timing |
|------|------------|----------------|
| Easy | ±12° | ≤1.0s after flip peak |
| Normal | ±8° | ≤0.7s |
| Hard | ±6° | ≤0.55s |
| Expert | ±4° | ≤0.45s |
| Legendary | ±3° | ≤0.40s |

#### Recovery

- Ugly catch: level ±15° but stable 0.5s → `Ugly Catch` continue

#### False positives

- Dropping wrists post-flip → gradual drift; distinguish from intentional Level

---

### Act 8 — PREPARE LANDING

**Grammar:** `G8` + `G9`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Slight forward hinge | Micro torso aim |
| **Hands** | Two-hand | Two-hand |
| **Wrist** | Fine pitch adjust | ±3° aim |
| **Arms** | Stable | Stable |
| **Phone** | Reticle align | Reticle center ±5% |
| **Duration** | 6s | 6s |
| **Intensity** | Low-Medium |

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Low; gentle 0.05–0.12g adjustments |
| **Attitude** | Pitch offset maps to reticle Y; roll to reticle X |

#### Tolerance

| Tier | Reticle dead zone | Misalign fail time |
|------|-------------------|-------------------|
| Easy | 18% radius | >2.0s cumulative |
| Normal | 12% | >1.0s |
| Hard | 9% | >0.8s |
| Expert | 6% | >0.6s |
| Legendary | 4% | >0.5s |

#### False positives

- Wind gust outdoors → slow attitude drift; widen dead zone if GPS wind flag (future)

---

### Act 9 — ABSORB LANDING

**Grammar:** `G10` → `G0`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Real knee dip on touchdown cue | Synced knee dip |
| **Hands** | Two-hand pitch down | Decisive absorb |
| **Wrist** | Quick pitch −12° | −22° on marker |
| **Arms** | Drop with knees | Controlled drop |
| **Phone** | Dip in 0.3s, hold 1.5s | Frame-perfect |
| **Duration** | 8s | 8s |
| **Intensity** | **HIGH** then low |

**Choreography beat:** *BEND!* (audio) → knees + phone dip together → *HOLD…* → pig sticks.

#### Sensor expectations

| Signal | Expectation |
|--------|-------------|
| **Accelerometer** | Impact spike 0.6–1.2g at touchdown marker ±0.15s |
| **Gyro** | Brief pitch ω 2–5 rad/s |
| **Attitude** | Pitch −12° to −25° within timing gate |

#### Tolerance (timing gate from touchdown cue)

| Tier | Dip window | Hold after | Miss dip |
|------|------------|------------|----------|
| Easy | ±0.35s | 1.0s | fail soft |
| Normal | ±0.25s | 1.5s | fail |
| Hard | ±0.20s | 1.5s | fail |
| Expert | ±0.15s | 1.8s | fail |
| Legendary | ±0.12s | 2.0s | fail |

#### Lucky Save (design)

- Failed flip/catch flags + absorb in top 10% timing + quality → `LuckySave` narrative
- Maps to existing near-miss + excellent gesture bonus inputs

#### False positives

- Stomping foot instead of phone dip → accel spike without attitude pitch coupling

---

### Act 10 — CELEBRATE

**Grammar:** `G11` → `G0`

| Dimension | Beginner | Expert |
|-----------|----------|--------|
| **Body** | Smile, shoulders up | Controlled victory |
| **Hands** | One-hand raise OK | Two-hand triumph |
| **Wrist** | Gentle +10° pitch or single shake | Minimal |
| **Arms** | Optional reach | Still |
| **Phone** | Upward presentation | Held high |
| **Duration** | 8s | 8s |
| **Intensity** | Low |

No failure. Optional `G11` adds +10 showboat if shake detected (oscillation 2–4 Hz, 0.1–0.25g).

---

## Global Sensor Architecture (Design)

### Phase gating

Only one motion family accepted per act. Prevents Act 5 pop reading Act 1 carve.

```
activeMotion ∈ {Hold, Lean, Pump, Crouch, Pop, Flip, Counter, Level, Aim, Absorb, Celebrate}
```

### Confidence model (unified)

```
confidence = 0.40 × magnitudeScore
           + 0.35 × timingScore
           + 0.15 × stabilityScore
           + 0.10 × phaseMatchScore
```

| Component | Meaning |
|-----------|---------|
| **magnitudeScore** | Peak vs target (accel, ω, or attitude Δ) |
| **timingScore** | Entry within act window; beat sync for rhythm acts |
| **stabilityScore** | Low post-motion jitter (Hold, Level, Absorb) |
| **phaseMatchScore** | Correct motion family for act |

### Quality model (unified)

```
quality = confidence × smoothness × commitment
```

| Factor | Penalty |
|--------|---------|
| **smoothness** | Jerk > threshold mid-motion (hesitation) |
| **commitment** | Started motion but reversed before 40% completion |

Feeds existing `GestureSampleData.Confidence` / `Quality` fields.

### Recommended global filter baselines

Inherited from `DeviceMotionInputSettings` — choreography recommends **no change** to defaults until device pass; tune per profile:

| Parameter | Choreography note |
|-----------|-------------------|
| `accelerationLowPassAlpha` | 0.22 — good for Pump/Pop; Act 2 may want 0.28 smoother |
| `accelerationDeadZone` | 0.08g — raise to 0.10 for Act 2 balance noise |
| `startGyroRadPerSecond` | 2.8 — Pop/Flip gateway |
| `requiredAngularMotionRadians` | 2.35 — Act 6 Normal tier |
| `gestureCooldownSeconds` | 0.35 — insert **0.5s** between Act 5→6 for wrist safety |
| `maxGestureDuration` | 1.1s — sufficient for single flip burst |

### Accelerometer vs gyro authority

| Acts | Primary | Secondary |
|------|---------|-----------|
| 0, 2, 8, 10 | Attitude stability | Accel variance |
| 1, 3, 4, 9 | Attitude pitch/roll | Accel peaks |
| 5, 6, 7 | Gyro ω + ∫ω dt | Accel burst timing |

---

## Human Factors Checklist

| Factor | Choreography response |
|--------|----------------------|
| **Wrist fatigue** | High-intensity wrist only Acts 6–7; <2s total ω burst per run |
| **Shoulder fatigue** | Encourage lap/arm support; Acts 1–4 use torso not shoulders |
| **One-hand** | Portrait profile + Easy tier; not Legendary |
| **Accessibility** | Seated mode; wider tolerances; optional beat auto-assist on Easy |
| **10× Again** | Intensity budget + recovery shakeout between runs |
| **Outdoor play** | Seated/standing stable; no spin; brightness HUD |
| **Crowded** | Elbow tuck; phone at chest not extended |
| **Vision** | Audio beats before motion cues on Normal+; haptic metronome on pump |

### Motions to avoid (banned)

- Phone throw / toss / air spin
- Overhead arm swing
- Repeated violent shake (>3 per minute)
- Sustained wrist rotation >1.0s
- Full-body spin with phone extended

---

## Future Reusable Motion Library

### Tier 1 — Atoms (12)

`G0` Hold · `G1` Lean L · `G2` Lean R · `G3` Pump · `G4` Crouch · `G5` Pop · `G6` Wrist Roll · `G7` Counter Roll · `G8` Level · `G9` Aim · `G10` Absorb · `G11` Celebrate · `G12` Breathe

### Tier 2 — Combos (5)

`C_ROLL_IN` · `C_SPEED` · `C_AIR` · `C_STICK` · `C_VICTORY`

### Tier 3 — Discipline packs (future)

| Discipline | Likely atom reuse |
|------------|-------------------|
| Heelflip | `C_AIR` with inverted roll axis |
| Longboard carve | `C_ROLL_IN` extended |
| Parkour vault | `G3` Pump + `G5` Pop + `G10` Absorb |
| Surf snap | `G1/G2` + `G5` + `G8` |
| BMX hop | `G4` + `G5` + `G9` |

### Tier 4 — Difficulty scaling function (conceptual)

```
tolerance(tier) = baseTolerance × tierMultiplier[tier]
tierMultiplier = { Easy: 1.4, Normal: 1.0, Hard: 0.8, Expert: 0.65, Legendary: 0.5 }
```

Same function across all future stunts.

---

## Playtest Observations to Collect

### Per-session (required)

| ID | Observation | Method |
|----|-------------|--------|
| P1 | Again count in 15 min unprompted | Observer tally |
| P2 | Act of first fail (histogram) | Telemetry / survey |
| P3 | "I landed that" vs "game read wrong" (Likert) | Post-run 1-question |
| P4 | Physical discomfort location (wrist/shoulder/none) | Post-session checklist |
| P5 | Grip mode used (landscape/portrait/seated) | Self-report |
| P6 | Outdoor vs indoor | Environment tag |

### Per-act (sensor tuning)

| ID | Data | Target |
|----|------|--------|
| A0 | Hold variance distribution | 90% success Easy first try |
| A1 | Beat peak roll histogram | Bimodal at ±15° Normal |
| A2 | Time outside lane | Mean <1.2s Normal |
| A3 | Pump pitch peaks | Two distinct peaks 3s apart |
| A4 | Crouch hold duration | Mean 1.2s Normal |
| A5 | Pop peak accel vs fail | Clear gap >0.15g |
| A6 | ∫ω dt success vs fail | Separable clusters |
| A7 | Level time after flip | Mean <0.6s Normal |
| A8 | Reticle offset at land | Mean <8% Normal |
| A9 | Absorb timing delta | Mean ±0.18s Normal |
| A10 | Celebrate optional rate | >40% players do something |

### False positive log (required)

| ID | Scenario | Did it trigger? |
|----|----------|-----------------|
| F1 | Walk 10 steps while playing | |
| F2 | Laugh / cough jolt | |
| F3 | Notification buzz | |
| F4 | Switch grip hand | |
| F5 | Put phone down mid-act | |
| F6 | Bus / train vibration | |

### Council questions for playtest

1. Does Act 2 balance feel like **dancing** or **fighting the sensor**?
2. After a fail, can player name the **body part** they fix? (wrist vs lean vs timing)
3. Is Pop + Flip comfortable on **10th consecutive Again**?
4. Do players **lean torso** instead of wrist on flip? (If >30%, add HUD "wrist only")
5. Does seated play score within 15% of standing? (Accessibility pass)

---

## Handoff to Implementation (when approved)

| Layer | Consumes |
|-------|----------|
| Motion engineer | Phase gating, threshold tables, confidence/quality formulas |
| Animation | Grammar beat → `PigAnimationCueType` timing offsets ≤0.2s |
| Audio | Pump metronome BPM 80; Pop pre-cue 100ms |
| UI | Act prompt verbs map 1:1 to grammar names |
| QA | Playtest observation sheet above |

**This document does not modify** `DeviceMotionInputProvider`, `DeviceMotionInputSettings`, or any runtime system.

---

## Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Stunt | Pig Kickflip Challenge |
| Primary grip | Landscape Deck |
| Atoms | 12 |
| Combos | 5 |
| Next step | Device prototype Acts **1, 5, 6, 9** on iOS + Android |

**Design motion players will enjoy repeating. Design for the duet. Design for the wrist-safe flip. Design for Again.**