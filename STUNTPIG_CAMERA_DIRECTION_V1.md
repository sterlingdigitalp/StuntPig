# StuntPig Camera Direction v1

**Stunt:** Pig Kickflip Challenge (`STUNT_KICKFLIP_01`)  
**References:** `STUNTPIG_STUNT_DESIGN_V1.md` · `STUNTPIG_MOTION_CHOREOGRAPHY_V1.md` · `STUNTPIG_ANIMATION_CHOREOGRAPHY_V1.md`  
**Role:** Camera Director  
**Status:** Design complete — no code, no gameplay changes

---

## Director's Thesis

The camera does not document input. It **directs feeling**.

The player already has motion in their hands. The pig already has performance in the world. The camera's job is to make the player feel:

- **Commitment** before the roll-in
- **Rhythm** during approach
- **Danger** during balance
- **Anticipation** before pop
- **Weightlessness** in the air
- **Panic** during rotation
- **Hope** during catch
- **Impact** on landing
- **Disbelief** on lucky save
- **Triumph** on celebration

When the camera works, nobody remembers it. They remember **the pig**.

> Ask every shot: *What should the player feel right now?*  
> Never: *Where should the camera go?*

---

## Specialist Council — Challenge Log

| Specialist | Push | Counter | Resolution |
|------------|------|---------|------------|
| **Film Director** | Orbit every air moment | Mobile nausea, 90s runtime | **One orbit per run** — Act 6 only |
| **Pixar Layout** | Pig face always center | Board readability in flip | **Framing priority swaps** per act — face OR board, never neither |
| **Cinematographer** | Shallow DOF cinematic blur | Placeholder pig needs clarity | **Deep focus** v0.1; DOF reserved for Act 0 + Act 10 |
| **Gameplay Camera** | Dynamic FOV on speed | Disorienting zoom pulses | **FOV locked per shot**; speed = dolly only in Act 3 |
| **Sports Broadcast** | Multi-cam instant cuts | Stunt is continuous performance | **Max 1 hard cut per act**; blends elsewhere |
| **Comedy Director** | Freeze frame every fail | Kills Again pace | Freeze **only** Lucky Save + selected wipeouts |
| **Accessibility** | Handheld shake everywhere | Vestibular discomfort | Shake **Act 9 impact only**; amplitude slider 0–100% |
| **Mobile UX** | Full-screen pig, no HUD | Score/state unreadable | **Safe action zone** — pig in center 70% width; HUD in letterbox margins |

---

## Performance Stage (World Volume)

All Kickflip camera choreography assumes a **fixed performance stage** — not an infinite world.

| Element | Spec |
|---------|------|
| **Stage footprint** | 12m × 8m roll-in plaza + launch lip |
| **Pig anchor** | World origin; board on ground plane Y=0 |
| **Camera rig** | Virtual dolly on rails **around stage**, never parented to phone |
| **Lighting key** | 48° directional (matches runtime `PrototypeKeyLight`) |
| **Background** | Simple sky + ground gradient v0.1; crowd silhouettes v2 |

**Rule:** Camera follows **pig transform + board transform**. Never player device pose.

---

## Camera Grammar (Reusable Vocabulary)

Future disciplines (BMX, slackline, parkour, jungle gym, ninja) compose shots from this library.

### Shot types

| ID | Name | Distance | Height | FOV | Motion | Emotional use |
|----|------|----------|--------|-----|--------|---------------|
| `S_HERO_M` | Hero Medium | 4.5m | 1.1m (chest) | 42° | Slow Push | Connection, commitment |
| `S_HERO_L` | Hero Low | 3.2m | 0.6m (knee) | 48° | Slow Push / Hold | Anticipation, danger |
| `S_SIDE_M` | Side Medium | 5.0m | 1.0m | 40° | Subtle Handheld | Balance, silhouette |
| `S_TRACK_L` | Low Tracking | 4.0m | 0.4m | 50° | Lateral Dolly | Rhythm, roll-in |
| `S_CHASE_R` | Rear Chase | 5.5m | 1.2m | 38° | Accelerating Dolly | Speed, determination |
| `S_WIDE_S` | Wide Side | 7.0m | 1.5m | 35° | Static / Snap Cut | Air silhouette, launch |
| `S_ORBIT_Q` | Quarter Orbit | 5.0m radius | 1.3m | 40° | 90° Arc (slow) | Flip spectacle |
| `S_CLOSE_F` | Front Close | 2.8m | 0.9m | 45° | Crash Zoom | Catch, reaction |
| `S_POV_P` | Pig POV Proxy | 1.2m forward of snout | 0.5m | 55° | Stabilized forward | Ground rush, aim |
| `S_IMPACT_L` | Low Impact | 3.0m | 0.25m | 52° | Shake + Hold | Landing, consequence |
| `S_CELEB_W` | Celebration Wide | 8.5m | 2.5m | 32° | Crane Up | Triumph, poster frame |
| `S_COMEDY_P` | Comedy Pause | 3.5m | 1.0m | 42° | **Hold** (no drift) | Wipeout beat, fourth wall |

### Motion primitives

| ID | Name | Timing | Ease | Use |
|----|------|--------|------|-----|
| `M_PUSH_SLOW` | Slow Push | 2–4s | ease-in-out | Act 0, Act 4 hold |
| `M_DOLLY_LAT` | Lateral Dolly | sync to pump BPM 80 | linear + micro ease-out per beat | Act 1 |
| `M_DOLLY_ACCEL` | Accel Chase | 3–6s ramp | ease-in | Act 3 |
| `M_CUT_HARD` | Hard Cut | 0 frames | cut | Act 5 pop max 1× |
| `M_ZOOM_CRASH` | Crash Zoom | 0.25s | ease-in sharp | Act 7 catch |
| `M_ORBIT_SLOW` | Slow Orbit | 4–6s | ease-in-out | Act 6 only |
| `M_SHAKE_IMP` | Impact Shake | 0.35s | decay envelope | Act 9 |
| `M_CRANE_UP` | Crane Up | 3s | ease-out | Act 10 |
| `M_FREEZE` | Freeze Hold | 8–12 frames | hold | Lucky Save signature |
| `M_LETTERBOX` | Letterbox Pulse | 0.2s in, hold 0.5s | ease | Lucky Save branding |

### Transition types

| ID | Name | Duration | When |
|----|------|----------|------|
| `T_BLEND` | Cross blend | 0.4–0.6s | Default act → act |
| `T_CUT` | Hard cut | 0 | Pop, catch, lucky freeze exit |
| `T_MATCH` | Match-on-action | 0.2s overlap | Act 1 pump, Act 9 impact |
| `T_BREATHE` | Green pulse hold | 1–2s | Between chapters; camera static |

---

## Framing Rules (Global)

### Readability checklist — every act must pass

| Question | Pass condition |
|----------|----------------|
| **Pig orientation** | Head + snout vector readable within 0.5s glance |
| **Board orientation** | Deck plane visible or implied (shadow counts) |
| **Balance** | Lateral lean readable as silhouette OR shadow skew |
| **Danger** | Edge proximity shown via pig ears/body + negative space |
| **Success** | Landing stability visible before score UI |
| **Failure** | Fail pose holds center frame ≥0.5s |

If any answer is **no** → redesign shot before tuning FOV.

### Composition rules

1. **Pig occupies 28–45% of frame height** during performance acts (not tiny, not claustrophobic).
2. **Look room:** pig faces into open frame space (not into edge).
3. **Horizon placement:** low third during roll-in; mid during air; low during impact.
4. **HUD safe zone:** keep pig/board in central 70% × 65% — UI overlays outer margins.
5. **Cut discipline:** never cut mid-squash, mid-wobble (per animation §11.3).
6. **Motion budget:** ≤25°/s camera angular velocity except `M_SHAKE_IMP` and `M_ZOOM_CRASH`.

### Accessibility overlays (design)

| Option | Effect |
|--------|--------|
| **Reduce Camera Motion** | Disable handheld + cut orbit to 45° |
| **Reduce Shake** | `M_SHAKE_IMP` amplitude 0–100% |
| **Steady Framing** | Replace `M_DOLLY_LAT` with static side shot Act 1 |
| **High Contrast Silhouette** | Boost rim light on pig edge for balance acts |

---

## Master Shot List (Kickflip)

| # | Act | Shot ID | Start (T+) | End (T+) | Transition in | Transition out |
|---|-----|---------|------------|----------|---------------|----------------|
| 1 | 0 | `S_HERO_M` | 0:00 | 0:05 | fade from black | `T_BLEND` |
| 2 | 1 | `S_TRACK_L` | 0:05 | 0:13 | `T_BLEND` | `T_MATCH` |
| 3 | 2 | `S_SIDE_M` | 0:13 | 0:23 | `T_BLEND` | `T_BLEND` |
| 4 | 3 | `S_CHASE_R` | 0:23 | 0:31 | `T_BLEND` | `T_BLEND` |
| 5 | 4 | `S_HERO_L` | 0:31 | 0:37 | `T_BLEND` | `M_PUSH_SLOW` hold |
| 6 | 5 | `S_WIDE_S` | 0:37 | 0:41 | `T_CUT` on pop frame | `T_CUT` |
| 7 | 6 | `S_ORBIT_Q` | 0:41 | 0:49 | `T_BLEND` | `T_BLEND` |
| 8 | 7 | `S_CLOSE_F` | 0:49 | 0:57 | `T_BLEND` | `M_ZOOM_CRASH` |
| 9 | 8 | `S_POV_P` | 0:57 | 1:03 | `T_BLEND` | `T_BLEND` |
| 10 | 9 | `S_IMPACT_L` | 1:03 | 1:11 | `T_MATCH` impact | `T_CUT` or `T_BLEND` |
| 11 | 10 | `S_CELEB_W` | 1:11 | 1:19 | `T_BLEND` | crane hold → UI |

**Lucky Save override:** Act 9 shot 10 replaced by `S_LUCKY_SIGNATURE` (see below).

---

## Act-by-Act Camera Choreography

Timing references **Normal** difficulty, 60fps, synced to `STUNTPIG_MOTION_CHOREOGRAPHY_V1.md` timeline.

---

### Act 0 — START / Commit (5s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_HERO_M` — Hero Medium |
| **Distance** | 4.5m from pig chest |
| **Height** | 1.1m (player eye level seated/standing) |
| **Lens / FOV** | 42° (prototype baseline) |
| **Camera motion** | `M_PUSH_SLOW` — 0.15m dolly-in over 4s |
| **Transition** | In: 0.5s fade from black. Out: 0.5s `T_BLEND` to Act 1 |
| **Framing priority** | **Face + eye contact** > board. Pig centered, slight look room above ears |
| **Readability** | Full body + board visible; pig taps hoof without blocking face |
| **Emotional goal** | **Intimacy + contract** — "We do this together" |

**Feel:** Opening shot of a sports documentary — quiet arena, one athlete locks eyes with coach.

**Animation sync:** Cut to Act 1 only on **committed snout-forward pose** (animation §11.3).

---

### Act 1 — APPROACH (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_TRACK_L` — Low Tracking |
| **Distance** | 4.0m lateral, parallel to roll path |
| **Height** | 0.4m (wheel height) |
| **Lens / FOV** | 50° |
| **Camera motion** | `M_DOLLY_LAT` — travels with pig 1.2m left-right sync to pump beats (BPM 80) |
| **Transition** | `T_BLEND` 0.5s from Act 0. Out: `T_MATCH` on third pump extension |
| **Framing priority** | **Legs + board wheels** > face. Low horizon, pig legs in lower third |
| **Readability** | Each pump visible as weight shift; shadow stretches on ground |
| **Emotional goal** | **Rhythm + momentum** — "We're rolling now" |

**Feel:** Skate film follow-cam — wheels and pavement, not face yet.

**Comedy opportunity:** Missed pump → brief `S_COMEDY_P` 0.4s hold on pig crawling (`Dead Roll`) before resuming tracking.

---

### Act 2 — BALANCE (10s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_SIDE_M` — Side Medium |
| **Distance** | 5.0m perpendicular to board roll axis |
| **Height** | 1.0m |
| **Lens / FOV** | 40° |
| **Camera motion** | Subtle handheld: ±0.03m position noise, 0.5Hz — **not** synced to player jitter |
| **Transition** | `T_BLEND` 0.5s. Out: `T_BLEND` 0.5s |
| **Framing priority** | **Silhouette lean** > facial detail. Board edge + pig outline |
| **Readability** | Lean angle obvious vs vertical reference (lip edge in background) |
| **Emotional goal** | **Tension + micro-danger** — "Don't fall off" |

**Feel:** Tightrope documentary side shot — the audience sees wobble as shape, not numbers.

**Comedy opportunity:** `Rail Bite` toe catch → snap zoom 0.2s to hoof, hold 0.3s, pig flail — then return to side medium.

---

### Act 3 — BUILD SPEED (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_CHASE_R` — Rear Chase |
| **Distance** | Starts 6.0m, closes to 5.0m |
| **Height** | 1.2m |
| **Lens / FOV** | 38° |
| **Camera motion** | `M_DOLLY_ACCEL` — closing speed matches speed meter fill |
| **Transition** | `T_BLEND` 0.4s. Out: `T_BLEND` as pig enters crouch |
| **Framing priority** | **Crouch profile + shadow stretch** > face |
| **Readability** | Nostrils flare visible; shadow elongation = speed proxy |
| **Emotional goal** | **Escalation + nerves** — "Going faster than planned" |

**Feel:** Marathon camera behind runner — closing distance = rising stakes.

**Comedy opportunity:** Over-pump terrified pig face visible in rear chase before snap back to profile.

---

### Act 4 — CROUCH (6s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_HERO_L` — Hero Low |
| **Distance** | 3.2m |
| **Height** | 0.6m (lip level) |
| **Lens / FOV** | 48° |
| **Camera motion** | `M_PUSH_SLOW` 0.08m in during hold peak; static otherwise |
| **Transition** | `T_BLEND` 0.4s. Out: hold 0.3s on max squash → `T_CUT` to Act 5 |
| **Framing priority** | **Snout + front truck + vertical squash** |
| **Readability** | Compression visible — pig height drops in frame |
| **Emotional goal** | **Coiled anticipation** — "Something big is coming" |

**Feel:** Boxing weigh-in low angle — power loaded in stillness.

**Comedy opportunity:** Over-crouch nervous squeak → micro push-in on trembling snout (0.5s).

---

### Act 5 — LAUNCH / POP (4s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_WIDE_S` — Wide Side |
| **Distance** | 7.0m |
| **Height** | 1.5m |
| **Lens / FOV** | 35° |
| **Camera motion** | Static until pop frame → **`T_CUT`** (hard) — no dolly during air start |
| **Transition** | **Hard cut** on pop apex (frame 0 launch). Out: cut to orbit at air peak |
| **Framing priority** | **Full air silhouette** — pig + board separated from ground |
| **Readability** | Clear negative space under board; ground line visible |
| **Emotional goal** | **Release + weightlessness** — "WE'RE UP!" |

**Feel:** Olympic long-jump wide — one frame of pure flight shape.

**Comedy opportunity:** `Belly Flop` weak pop → wide holds pig on ground, 0.6s `S_COMEDY_P`, pig never left frame.

---

### Act 6 — ROTATE / Kickflip (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_ORBIT_Q` — Quarter Orbit (signature spectacle) |
| **Distance** | 5.0m radius |
| **Height** | 1.3m |
| **Lens / FOV** | 40° |
| **Camera motion** | `M_ORBIT_SLOW` — 90° arc over 4s, begins at flip initiation |
| **Transition** | `T_BLEND` 0.3s from wide side. Out: `T_BLEND` to close front |
| **Framing priority** | **Board spin focal**; pig body peripheral but trackable |
| **Readability** | Board rotation readable ≥270° visible; pig eyes findable at orbit start/end |
| **Emotional goal** | **Spectacle + controlled panic** — "The trick is happening" |

**Feel:** Figure skating broadcast orbit — one heroic rotation per performance.

**Rule:** **Only orbit of the run.** No other act orbits in v1.

**Comedy opportunity:** Overflip helicopter tail → orbit continues but FOV +2° briefly to fit chaos in frame.

---

### Act 7 — CORRECT / Catch (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_CLOSE_F` — Front Close |
| **Distance** | 2.8m |
| **Height** | 0.9m |
| **Lens / FOV** | 45° |
| **Camera motion** | `M_ZOOM_CRASH` — 2.8m → 2.2m in 0.25s on catch contact |
| **Transition** | `T_BLEND` 0.3s. Out: `T_BLEND` to POV |
| **Framing priority** | **Hooves + board top** > face |
| **Readability** | Catch moment centered; board bolts visible |
| **Emotional goal** | **Hope + precision** — "Got it back!" |

**Feel:** Catch camera in juggling documentary — hands (hooves) and object sharp.

**Comedy opportunity:** `Ugly Catch` — crash zoom overshoots, snap back, pig wobble centered.

---

### Act 8 — PREPARE LANDING (6s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_POV_P` — Pig POV Proxy |
| **Distance** | 1.2m forward of snout (not true first-person — stabilized third) |
| **Height** | 0.5m |
| **Lens / FOV** | 55° |
| **Camera motion** | Forward drift 0.3m/s, **stabilized** — no head-bob from player |
| **Transition** | `T_BLEND` 0.4s. Out: `T_MATCH` into impact low |
| **Framing priority** | **Ground rush + landing zone**; pig ears in lower edge optional |
| **Readability** | Landing zone center; reticle alignment visible in world space |
| **Emotional goal** | **Imminent consequence** — "Ground is coming fast" |

**Feel:** Wingsuit approach cam — velocity without nausea (locked roll axis).

**Accessibility:** Reduce Camera Motion swaps to `S_SIDE_M` elevated 2.0m static wide.

---

### Act 9 — ABSORB LANDING (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_IMPACT_L` — Low Impact (success/fail) · `S_LUCKY_SIGNATURE` (lucky) |
| **Distance** | 3.0m |
| **Height** | 0.25m (ground level) |
| **Lens / FOV** | 52° |
| **Camera motion** | `M_SHAKE_IMP` 0.35s on touchdown; then **hold** 1.5s |
| **Transition** | `T_MATCH` impact frame. Out: `T_CUT` to celebration or result |
| **Framing priority** | **Impact + dust + pig stance** |
| **Readability** | Stick vs pancake vs lucky bounce distinct in silhouette |
| **Emotional goal** | **Consequence → relief or comedy** — "DID WE LAND IT?!" |

**Feel:** Stadium mat cam — impact you feel in chest.

#### Failure — Pancake

- Hold `S_IMPACT_L` through flatten
- `S_COMEDY_P` 0.5s freeze on pancake shape
- Pig reinflates in same frame (no cut)

#### Success — Stuck It

- Shake → hold steady → micro `M_PUSH_SLOW` 0.05m appreciation nod

---

### Act 10 — CELEBRATE (8s)

| Field | Specification |
|-------|---------------|
| **Shot type** | `S_CELEB_W` — Celebration Wide |
| **Distance** | 8.5m → 10.0m (crane) |
| **Height** | 2.5m → 3.5m |
| **Lens / FOV** | 32° |
| **Camera motion** | `M_CRANE_UP` 3s ease-out; static hold final 2s |
| **Transition** | `T_BLEND` 0.5s. Out: hold for result card overlay |
| **Framing priority** | **Pig center stage full body** |
| **Readability** | Victory hop entirely in frame; bow readable |
| **Emotional goal** | **Triumph + poster moment** — "LANDED! Again?" |

**Feel:** Medal ceremony crane — pig small in frame but radiant.

**Comedy fail path:** Same crane but pig limps with board — still dignified, never pathetic.

**Fourth wall:** T+4.0s pig wink — camera **does not** push in; pig walks closer to lens instead.

---

## The StuntPig Shot — Lucky Save Signature

**Shot ID:** `S_LUCKY_SIGNATURE`  
**Brand goal:** When players see this, they think *StuntPig* — not *lucky RNG*.

### Why this shot

Lucky Save is **earned absurdity**. The camera must sell disbelief before the pig sells comedy. Animation beats (§4.10): belly touch → spring bounce → feet land → grin at player.

### Sequence (60fps frame map)

| Frame | Time | Camera action | Player feels |
|-------|------|---------------|--------------|
| 0–6 | T+0.0–0.1 | `S_IMPACT_L` expect fail — tilt 2° down | "Oh no" |
| 7–18 | T+0.12–0.3 | **Ramp to 0.5× speed** — worm's eye, 0.2m lower | Time stretches |
| 19–24 | T+0.32–0.4 | Belly hit — **hold position**, no shake | "That's it—" |
| 25–32 | T+0.42–0.53 | Comedy spring up — `M_FREEZE` **8 frames** at feet-first contact | "—WAIT" |
| 33 | T+0.55 | `M_LETTERBOX` — 8% bars pulse in 4 frames | Brand stamp |
| 34–48 | T+0.57–0.8 | Speed → 1.0× — `M_ZOOM_CRASH` out to `S_HERO_M` | Release laugh |
| 49–72 | T+0.82–1.2 | Pig looks **directly into lens** — static hero | "I can't believe I landed that" |
| 73+ | T+1.2+ | Merge to Act 10 celebration crane | Triumph handoff |

### Signature framing

| Attribute | Value |
|-----------|-------|
| **Angle** | 18° low hero — worm's eye rising to chest hero |
| **FOV** | 52° impact → 42° hero |
| **Freeze** | 8 frames (133ms) at foot landing — **only** freeze in entire stunt besides optional fail pancake |
| **Letterbox** | Brief 8% top/bottom bars — StuntPig brand pulse (v2: logo glint in bar) |
| **Audio sync** | Crowd gasp at frame 19; sting at frame 33 |
| **Pig blocking** | Feet + board center; face enters frame on look-to-player |

### Reuse beyond kickflip

Any discipline lucky save can invoke `S_LUCKY_SIGNATURE` if:

1. Performer hits ground/belly/line wrong first
2. Absurd recovery to stable stance
3. Direct-to-camera disbelief beat

BMX: belly on bars → feet on pedals. Slackline: sit on line → stand. Parkour: face plant → roll to feet. Ninja: slip → flourish recovery.

---

## Comedy Framing Catalog

| Act | Trigger | Camera beat | Duration | Intent |
|-----|---------|-------------|----------|--------|
| 0 | False start jitter | Micro wobble on pig slip | 0.3s | Betrayed trust |
| 1 | Dead roll | `S_COMEDY_P` low on crawling pig | 0.6s | Rhythm fail funny |
| 2 | Rail bite | Snap to hoof, flail | 0.5s | Physical comedy |
| 3 | Over-pump terror | Rear chase holds scared eyes | 0.4s | Speed fear |
| 4 | Over-crouch | Push-in trembling snout | 0.5s | Nervous energy |
| 5 | Belly flop | Wide static, pig never airborne | 0.8s | Anticlimax |
| 6 | Helicopter tail | Orbit widens +2° FOV | 0.6s | Absurd spectacle |
| 7 | Missed catch | Board exits frame — empty hold 0.3s | 0.5s | Loss punchline |
| 8 | Wrong foot | Landing crooked — side wobble | 0.4s | Confusion |
| 9 | Pancake | Freeze flat pig 0.5s | 0.5s | Slapstick read |
| 9 | **Lucky Save** | **`S_LUCKY_SIGNATURE`** | 1.2s | **Brand moment** |
| 10 | Fail salad | Crane wide, pig shrugs with board | 1.0s | Optimistic again |
| Any | Pig looks at camera | `S_COMEDY_P` hold, no push | 0.4–0.8s | Fourth wall |

**Comedy timing rule:** **Pause → punchline → hold.** Never cut before the hold.

---

## Camera Timing Reference

### Global constants (60fps)

| Parameter | Value |
|-----------|-------|
| Base frame rate | 60 fps |
| Default blend | 0.5s (30 frames) |
| Hard cut | 0 frames |
| Max handheld offset | ±0.03m |
| Max shake amplitude (100%) | 0.12m position, 1.5° rotation |
| Reduce Shake (50%) | 0.06m / 0.75° |
| Orbit angular speed | 22.5°/s (90° in 4s) |
| Slow-mo factor | 0.5× (Lucky only) |

### Ease curves (design names → implementation hint)

| Curve ID | Use | Character |
|----------|-----|-----------|
| `EASE_IO` | Push, crane, orbit | Smooth broadcast |
| `EASE_IN_SHARP` | Crash zoom, pop cut | Punch |
| `EASE_OUT_SOFT` | Post-impact hold | Relief |
| `LINEAR_BEAT` | Pump dolly | Musical sync |
| `DECAY_SHAKE` | Impact | Fast attack, slow decay |
| `HOLD_FLAT` | Freeze, comedy pause | Zero velocity |

### Shake envelope (Act 9 impact)

```
amplitude
   │ █
   │ █▄
   │ █▄__
   │ █▄_______
   └────────────► time
   0   0.1s  0.35s
```

- Attack: 1 frame
- Peak: frames 2–4
- Decay: exponential to 0 by 0.35s

### Hold table

| Moment | Hold duration | Why |
|--------|---------------|-----|
| Act 4 crouch peak | 0.3s | Anticipation |
| Act 5 pop apex | 0.15s | Silhouette read |
| Act 9 impact | 0.25s shock + 1.5s stick | Consequence |
| Lucky freeze | 0.133s (8f) | Brand |
| Fail pancake | 0.5s | Teach + laugh |

---

## Emotional Goals (Chapter Map)

| Chapter | Acts | Dominant feeling | Camera strategy |
|---------|------|------------------|-----------------|
| **ROLL IN** | 0–2 | Trust → rhythm → tension | Connect (hero) → track low → side silhouette |
| **SET UP** | 3–4 | Escalation → coil | Chase closing → low hero push |
| **AIR GAME** | 5–7 | Release → spectacle → hope | Wide cut → orbit → crash zoom catch |
| **STICK IT** | 8–9 | Dread → impact | POV rush → low impact / lucky signature |
| **CELEBRATE** | 10 | Triumph / comedy resilience | Crane wide poster |

---

## Future Discipline Compatibility

Camera grammar is **discipline-agnostic**. Discipline packs swap stage layout + shot sequence, not vocabulary.

| Discipline | Stage difference | Shot sequence reuse | New shots needed |
|------------|------------------|---------------------|------------------|
| **BMX** | Larger ramp, faster approach | `TRACK_L`, `CHASE_R`, `WIDE_S`, `IMPACT_L`, `CELEB_W` | `S_JUMP_FOLLOW` — follow over spine |
| **Slackline** | Narrow line volume, height | `SIDE_M`, `HERO_L`, `COMEDY_P`, `LUCKY_SIGNATURE` | `S_LINE_TIGHT` — long tele side |
| **Parkour** | Urban blocks, vertical | `CHASE_R`, `POV_P`, `WIDE_S`, `IMPACT_L` | `S_WALL_H` — horizontal wall run |
| **Jungle Gym** | Bars + platforms | `HERO_M`, `CLOSE_F`, `ORBIT_Q` (bars not board) | `S_BAR_UNDER` — worm's eye bars |
| **Ninja** | Warped wall, steps | `HERO_L`, `TRACK_L`, `CELEB_W` | `S_STEP_R` — rhythmic step cuts |

### Discipline camera template

```
ESTABLISH (Hero) → APPROACH (Track/Chase) → DANGER (Side) → SETUP (Low Hero)
→ EXECUTION (Wide/Cut) → PEAK (Orbit/Close) → RESOLUTION (POV/Impact)
→ SIGNATURE LUCKY (if applicable) → CELEBRATE (Crane Wide)
```

Kickflip is the **reference implementation** of this template.

---

## Sync With Animation & Motion

| Cut boundary | Camera waits for pig pose | Motion act end |
|--------------|---------------------------|----------------|
| 0→1 | Snout forward, ears perked | Hold complete |
| 1→2 | Mid-pump extension | Beat 3 settle |
| 4→5 | Max squash hold | Crouch peak |
| 5→6 | Air apex stretch | Pop frame 0 |
| 6→7 | Rotation complete facing board | Flip integral done |
| 7→8 | Hooves on board settled | Level achieved |
| 8→9 | Arms out spotting | Reticle aligned |
| 9→10 | Chest up landed OR lucky grin | Absorb hold done |

**Camera never leads animation.** If pose not readable, **delay cut** up to 0.2s (12 frames).

---

## Playtest Observations (Camera-Specific)

| ID | Question | Pass |
|----|----------|------|
| C1 | Can player identify pig lean direction without HUD? | Y/N per act 1–2 |
| C2 | Is board spin readable in Act 6 orbit? | Y/N |
| C3 | Does Act 8 POV cause discomfort (1–5 nausea)? | ≤2 target |
| C4 | Does Lucky Save read as **skill** not **RNG**? | Qualitative |
| C5 | Can player replay 10× without camera fatigue? | Y/N |
| C6 | Fail pose readable ≥0.5s center frame? | Y/N per fail type |
| C7 | Does pig occupy ≥28% frame height in Acts 1–9? | Measure |
| C8 | Lucky signature recognized on second viewing? | Brand test |

---

## Handoff Notes (Implementation — Future)

| System | Consumes this doc |
|--------|-------------------|
| Cinemachine / custom rig | Shot IDs, distances, FOV, ease curves |
| Animation | Cut frame table §Sync |
| Audio | Gasps/stings on Lucky frames |
| UI | Safe zone margins; letterbox on Lucky |
| QA | Playtest observation sheet |

**This document does not modify** `Prototype.unity`, `PrototypeWiring.ConfigureMainCamera()`, gameplay, or motion systems.

---

## Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Shots in grammar | 12 types + 1 signature |
| Motion primitives | 10 |
| Kickflip hard cuts | 2 (Act 5 pop, Lucky exit) |
| Orbits per run | 1 (Act 6) |
| Next step | Layout previs Acts 5–6–9 + Lucky signature animatic |

**The camera becomes invisible. The player only remembers the pig.**