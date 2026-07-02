# StuntPig Stunt Design v1

**Stunt name:** **Pig Kickflip Challenge**  
**Codename:** `STUNT_KICKFLIP_01`  
**Designer:** Founding Stunt Designer  
**Target duration:** **90 seconds** (acceptable range: 60–120s)  
**Discipline:** Skateboard kickflip (one stunt, one mastery path)

---

## Core Philosophy

### What makes StuntPig unique

StuntPig is not gesture recognition. It is **interactive stunt performance**.

| Other mobile games | StuntPig |
|--------------------|----------|
| Phone = button | Phone = **stunt controller** |
| Detect a motion, award points | **Direct** a ridiculous pig through a full performance |
| One input → one animation | Continuous physical dialogue between player and performer |
| Win / lose | **Land it, barely land it, or eat pavement** — then *Again* |

The player is the **stunt director**. The pig is the **performer**. The phone is the **board + balance + timing instrument** — held in both hands, never thrown. (Throwing the phone is unsafe and excludes players; Skatch-style air-toss is explicitly out of scope.)

StuntPig sells one fantasy:

> *"I'm helping this ridiculous pig pull off an impossible kickflip."*

Not: *"I flicked correctly."*  
Not: *"The classifier detected a flip."*

The KPI is not Continue. It is not Next Level. It is:

# **AGAIN**

---

## Design Council Synthesis

Subagent perspectives were stress-tested against each other. Strongest surviving decisions:

| Specialist | Pushed for | Challenge | Resolution |
|------------|-----------|-----------|------------|
| **Gameplay Designer** | 11-act structure, per-stage scoring | Too many acts = fatigue | Keep 11 acts but **merge UI beats** so player sees 5 emotional chapters |
| **Motion Choreographer** | Real kickflip physics fidelity | Over-precision kills mobile fun | **Theatrical physics** — readable motion beats, not simulation |
| **Sports Consultant** | Ollie → flip → catch → roll away | 90s is long for one trick | Stretch **approach + balance + roll-away**; the flip is the climax, not the whole stunt |
| **Mobile UX** | Short sessions | Mission asks 60–120s | 90s is one *performance*; recovery between attempts uses **existing** cooldown — not redesigned here |
| **Animation Director** | Pig comedy sells fails | Too much slapstick undermines mastery | Fails are funny **after** the player understands what they did wrong |
| **Camera Director** | Cinematic framing | Motion sickness from chase cam | **Fixed performance stage**; camera cuts, never chases player hands |
| **Behavioral Psychologist** | Variable reward | Random lucky feels cheap | Lucky = **earned rescue** on near-miss inputs, wired to existing near-miss / quality bonuses |
| **Retention Designer** | Stars + Again | Stars feel like school | **5-star style meter** fills *during* stunt; Again appears with landed energy |
| **Arcade Designer** | Combo chains | Combos punish experimentation | **Style meter** rewards risk; combo multiplier stays on existing score service |
| **Playtest Analyst** | Tutorial first | Tutorial kills Again impulse | **Act 0 is the tutorial** — first 5 seconds teach the contract |

---

## The Complete Stunt

### Emotional chapters (player-facing)

The player experiences **5 chapters**. Under the hood, **11 acts** drive motion, scoring, and failure.

```
CHAPTER 1 — ROLL IN          (Acts 0–2)   ~23s
CHAPTER 2 — SET UP           (Acts 3–4)   ~14s
CHAPTER 3 — AIR GAME         (Acts 5–7)   ~20s
CHAPTER 4 — STICK IT         (Acts 8–9)   ~14s
CHAPTER 5 — CELEBRATE        (Act 10)     ~8s
Transitions + breathers      ~11s
────────────────────────────────────────────
TOTAL                                   ~90s
```

### Act map

```
START → APPROACH → BALANCE → BUILD SPEED → CROUCH → LAUNCH
   → ROTATE → CORRECT → PREPARE LANDING → ABSORB → CELEBRATE → Again?
```

---

### Act 0 — START / Commit

| Field | Design |
|-------|--------|
| **Objective** | Commit to the run. Calibrate body + phone. |
| **Player motion** | Hold phone horizontally at chest height, two hands. **Hold steady** 2s (neutral pose). Optional: short **forward lean** to "point the pig at the ramp." |
| **Failure condition** | Excessive jitter during hold → `False Start` (pig slips off board before roll-in). |
| **Recovery opportunity** | Auto-retry act (no full fail) — pig wobbles, player re-steadies. 2 attempts, then soft fail to Act 0 restart. |
| **Lucky possibility** | None (commitment must be intentional). |
| **Animation** | Pig taps hoof, looks at player, ears perk (`ReadyPop`). |
| **Audio** | Crowd murmur swell + pig worried grunt → confident oink on steady hold. |
| **Reward** | +10 **Commit** (style meter tick) |
| **Time** | **5s** |

---

### Act 1 — APPROACH

| Field | Design |
|-------|--------|
| **Objective** | Roll toward the launch zone with rhythm. |
| **Player motion** | **Pump carving**: tilt phone **left** (1.5s) → **right** (1.5s) → **left** (1.5s). Each tilt 15–25° roll. Feels like pushing a skateboard. |
| **Failure condition** | Miss two consecutive pump beats → `Dead Roll` (pig loses speed, comedy slide). |
| **Recovery opportunity** | Third pump with **exaggerated lean** recovers speed (teaches bigger motion). |
| **Lucky possibility** | Barely completing pump rhythm on last beat → `Sloppy Speed` (+chaos, still advances). |
| **Animation** | Pig shifts weight, tail wags, board wheels implied by body sway. |
| **Audio** | Rhythmic wheel tick SFX synced to pump beats; pig happy oinks on good pumps. |
| **Reward** | +15 per clean pump (max +45), +10 **Rhythm Bonus** if all 3 perfect |
| **Time** | **8s** |

---

### Act 2 — BALANCE

| Field | Design |
|-------|--------|
| **Objective** | Stay centered on the board while rolling faster. |
| **Player motion** | **Micro-balance**: continuous small tilts to keep dot in center of HUD balance lane. Left correction ↔ right correction. |
| **Failure condition** | Dot outside lane >2.5s cumulative → `Rail Bite` (pig toe catches, stumble). |
| **Recovery opportunity** | Sharp opposite tilt within 0.4s of edge → `Saved Lean` (style + chaos, no act fail). |
| **Lucky possibility** | Dot exits lane at 2.4s then snaps back → near-miss flag → eligible for **Miracle Lean** at resolution if later fail. |
| **Animation** | Pig arms windmill, knees bend, ears pin back when dot nears edge. |
| **Audio** | Tension drone rises with edge proximity; relief ping on center return. |
| **Reward** | +20 base, +40 **Perfect Lean** if never leave center zone |
| **Time** | **10s** |

---

### Act 3 — BUILD SPEED

| Field | Design |
|-------|--------|
| **Objective** | Hit target speed before the ramp lip. |
| **Player motion** | Two **power pumps**: aggressive forward tilt (phone top edge dips toward ground 20°) then release to neutral. Repeat twice. |
| **Failure condition** | Under-speed at ramp lip → `Soft Lip` (weak pop setup — carries penalty into Act 5, not instant fail). |
| **Recovery opportunity** | Over-pump on second stroke → pig looks terrified but speed maxes (high chaos, teaches over-input). |
| **Lucky possibility** | Speed 90–99% of target → `Almost Fast Enough` tag for lucky pop assist in Act 5. |
| **Animation** | Pig crouches lower each pump, nostrils flare, shadow stretches. |
| **Audio** | Whoosh layers stack per pump; music intensity step-up. |
| **Reward** | +25 per pump, +30 **Max Speed** bonus |
| **Time** | **8s** |

---

### Act 4 — CROUCH

| Field | Design |
|-------|--------|
| **Objective** | Load the legs before pop. |
| **Player motion** | **Slow dip**: rotate phone forward around horizontal axis (nose down 25–35°) over 2s, hold 1s, then pre-tension **snap-back** prep. |
| **Failure condition** | Early release (dip <1.5s) → `Premature Pop Setup` (reduced air time Act 5–7). |
| **Recovery opportunity** | Over-crouch (hold >2s) → pig makes nervous squeak; player can still release with reduced flip window (+comedy). |
| **Lucky possibility** | Crouch quality 0.85–0.94 → `Spring Loaded` — bonus flip rotation speed in Act 6. |
| **Animation** | Pig squashes (`StuntLaunch` preload), tail tucked, eyes wide. |
| **Audio** | Low compression creak; pig worried vocal; heartbeat sub-bass. |
| **Reward** | +35 **Clean Crouch**, +20 hold-steady bonus |
| **Time** | **6s** |

---

### Act 5 — LAUNCH / POP

| Field | Design |
|-------|--------|
| **Objective** | Snap the tail — get the pig airborne. |
| **Player motion** | **Quick upward flick**: phone nose snaps up 30–45° in <0.35s (acceleration spike + gyro kick). The phone *pops* like a tail hit. |
| **Failure condition** | Weak pop (accel below threshold) → `Belly Flop` instant fail OR low air (hard landing in Act 9). |
| **Recovery opportunity** | Slightly late pop still clears lip → `Late Pop` (half flip credit, Act 6–7 harder). |
| **Lucky possibility** | Pop at 92% power + good crouch tag → **Lucky Hangtime** (+0.5s air correction window Acts 6–8). |
| **Animation** | Board + pig leave ground (`StuntLaunch`), legs tuck, dust puff. |
| **Audio** | Sharp deck crack SFX + pig scared squeal → excited squeal if clean. |
| **Reward** | +50 pop, +30 **Clean Snap** |
| **Time** | **4s** |

---

### Act 6 — ROTATE (The Kickflip)

| Field | Design |
|-------|--------|
| **Objective** | Initiate board flip — one clean rotation. |
| **Player motion** | **Wrist roll flick**: roll phone around its long axis (like flicking a skateboard with ankle). Target: ~360° board rotation *represented* by 90–120° phone roll rate burst over 0.4–0.7s. |
| **Failure condition** | Under-rotation → `Half Flip` (pig lands on edge in Act 9). Over-rotation → `Overflip` (board keeps spinning in Act 7). |
| **Recovery opportunity** | Slight under-rotation with strong pop → enters Act 7 with **Rescue Window** highlighted. |
| **Lucky possibility** | Rotation 340–359° at peak → classic near-miss → **Lucky Save** candidate at landing if player nails Act 8–9. |
| **Animation** | Board visual spins; pig hovers above spin axis; tail helicopter for comedy. |
| **Audio** | Spinning whoosh; rising pitch until rotation peak. |
| **Reward** | +80 **Flip Initiated**, +40 **Full Rotation** if within target band |
| **Time** | **8s** |

---

### Act 7 — CORRECT ROTATION

| Field | Design |
|-------|--------|
| **Objective** | Kill extra spin or finish incomplete spin — **catch the board**. |
| **Player motion** | **Counter-roll**: opposite wrist motion to freeze rotation; then **level phone** flat (parallel to ground) within 0.5s. |
| **Failure condition** | Board not level at catch marker → `Missed Catch` (fail) or `Board Bounce` (chaos landing). |
| **Recovery opportunity** | One-handed panic wobble then stabilize → `Ugly Catch` (+chaos, continue). |
| **Lucky possibility** | Catch with board 10° off but feet on bolts → **Bolt Slider** lucky landing in Act 9 (existing LuckySave path). |
| **Animation** | Pig hooves reach for grip tape; `GestureKick` intensity tied to correction effort. |
| **Audio** | Catch slap on success path; pig worried → relieved vocal. |
| **Reward** | +60 **Catch**, +25 **Clean Freeze** |
| **Time** | **8s** |

---

### Act 8 — PREPARE LANDING

| Field | Design |
|-------|--------|
| **Objective** | Spot the landing — align body for impact. |
| **Player motion** | **Level + aim**: hold phone flat; slight **forward/back tilt** to align landing vector (dot in landing reticle). |
| **Failure condition** | Reticle misaligned >1s → `Wrong Foot Forward` (pig lands crooked — style hit, possible fail on Expert+). |
| **Recovery opportunity** | Last-moment micro-tilt correction → `Hero Adjustment` (+style). |
| **Lucky possibility** | Reticle 85% aligned with high chaos run → **Miracle Stance** eligible. |
| **Animation** | Pig spots ground, arms out, ears stream back. |
| **Audio** | Wind rush diminishes; crowd anticipates; pig breath. |
| **Reward** | +40 **Spot Landing** |
| **Time** | **6s** |

---

### Act 9 — ABSORB LANDING

| Field | Design |
|-------|--------|
| **Objective** | Bend knees on impact — stick the landing. |
| **Player motion** | **Impact dip**: on touchdown cue, quick downward phone tilt (15–25°) within 0.3s, then **hold steady** 1.5s. |
| **Failure condition** | Stiff legs (no dip) → `Pancake` fail. Early dip → `Collapsing Pig` fail. Late dip → **Lucky Save** roll if near-miss flags stacked. |
| **Recovery opportunity** | Ugly dip but steady hold → `Survival Stance` (low score, still lands). |
| **Lucky possibility** | **Primary Lucky moment**: pig should have crashed (failed rotation OR bad catch) but player nails absorb timing → `LuckySave` outcome — pig bounces from belly to feet (`LuckySaveMoment`). |
| **Animation** | Impact squash (`Impact`), knees bend, dust cloud; fail = `Crash`; lucky = absurd bounce. |
| **Audio** | Impact thud; crowd gasp → roar on stick; pig victory or surprised vocal. |
| **Reward** | +100 **Landed**, +50 **Stuck It** if hold perfect |
| **Time** | **8s** |

---

### Act 10 — CELEBRATE

| Field | Design |
|-------|--------|
| **Objective** | Sell the victory — earn the Again impulse. |
| **Player motion** | **Triumph hold**: raise phone slightly (upward tilt 10°) OR shake once for **pig hype** (optional style). No failure — this is payoff. |
| **Failure condition** | None (run already resolved). |
| **Recovery opportunity** | N/A |
| **Lucky possibility** | N/A (lucky already resolved in Act 9 if applicable). |
| **Animation** | `SuccessPose`, victory hop, star burst, pig takes bow. |
| **Audio** | Crowd cheer, music sting, pig victory vocal, haptic celebration pattern. |
| **Reward** | +25 **Showboat** optional, final star rating revealed |
| **Time** | **8s** |

---

## Motion Timeline (Second-by-Second)

Approximate **Normal** difficulty timing from stunt start (T=0):

| Time | Act | Player does | Pig does | HUD shows |
|------|-----|-------------|----------|-----------|
| 0:00 | 0 | Hold steady | Hoof tap, eye contact | "Hold steady…" |
| 0:03 | 0 | Forward lean (optional) | Nods | "Let's roll!" |
| 0:05 | 1 | Tilt left pump | Lean left | Pump beat L |
| 0:07 | 1 | Tilt right pump | Lean right | Pump beat R |
| 0:09 | 1 | Tilt left pump | Lean left | Pump beat L |
| 0:13 | 2 | Micro-balance corrections | Windmill arms | Balance lane |
| 0:23 | 3 | Power pump 1 | Crouch | Speed meter |
| 0:27 | 3 | Power pump 2 | Lower crouch | Speed meter |
| 0:31 | 4 | Slow crouch dip | Squash | "Load up…" |
| 0:34 | 4 | Hold crouch | Shake | Hold ring |
| 0:37 | 5 | **POP flick up** | Launch | "POP!" |
| 0:39 | 6 | Wrist roll flip | Board spins | Flip meter |
| 0:43 | 6 | Maintain rotation | Air pose | Rotation % |
| 0:47 | 7 | Counter-roll | Hooves reach | "Catch!" |
| 0:50 | 7 | Level phone | Board under feet | Level indicator |
| 0:55 | 8 | Align reticle | Spot ground | Landing marker |
| 0:61 | 9 | **Impact dip** | Touchdown | "BEND!" |
| 0:63 | 9 | Hold steady | Stick | "HOLD…" |
| 0:69 | 10 | Triumph raise | Victory hop | ★★★★★ |
| 0:72 | 10 | — | Bow | **LANDED!** |
| 0:77 | — | Result card | Celebrate loop | Score + **Again?** |
| 0:90 | — | Existing recovery → Ready | Cooldown slump | Timer (existing) |

**Breathing room:** 1–2s soft transitions between acts where HUD pulses green — player can relax grip without failing.

---

## Required Phone Motions (Summary)

All motions assume **portrait or landscape lock** per calibration (existing `DeviceMotionInputProvider` neutral pose). Player **holds** the phone throughout.

| Motion ID | Physical action | Sensor signature | Acts |
|-----------|-----------------|------------------|------|
| `M_HOLD` | Steady two-hand hold | Low accel variance, low gyro | 0, 9, 10 |
| `M_LEAN_L` | Roll phone left | Negative roll tilt | 1, 2 |
| `M_LEAN_R` | Roll phone right | Positive roll tilt | 1, 2 |
| `M_PUMP` | Forward dip + release | Pitch dip spike | 3 |
| `M_CROUCH` | Slow nose-down pitch | Sustained pitch 25–35° | 4 |
| `M_POP` | Fast nose-up flick | High accel Z + short gyro spike | 5 |
| `M_FLIP_ROLL` | Wrist roll along long axis | Gyro dominant axis burst | 6 |
| `M_COUNTER` | Opposite wrist roll | Inverse gyro burst | 7 |
| `M_LEVEL` | Return to flat | Attitude → neutral | 7, 8 |
| `M_AIM` | Fine pitch adjust | Small sustained pitch offset | 8 |
| `M_ABSORB` | Quick nose-down on cue | Timed pitch dip after landing marker | 9 |
| `M_HYPE` | Optional victory shake | Short oscillation | 10 |

**Design rule:** Every motion maps to something **the pig's body does** within 0.2s. No invisible "success" states.

---

## Failure States (Per Act)

| Act | Fail name | What player did wrong | What it teaches | Comedy beat |
|-----|-----------|----------------------|-----------------|-------------|
| 0 | False Start | Jittery hands | Calm before stunt | Pig slips, looks betrayed |
| 1 | Dead Roll | Missed pump rhythm | Rhythm matters | Pig crawls on board |
| 2 | Rail Bite | Bad balance | Micro-corrections | Toe catch, arms flail |
| 3 | Soft Lip | Too slow | Commit to pumps | Pig taps lip, shrugs |
| 4 | Premature Pop | Released crouch early | Patience on load | Pig launches at ankle height |
| 5 | Belly Flop | Weak pop | Decisive flick | Pig never leaves ground |
| 6 | Half Flip | Under-rotated | Full wrist commitment | Board upside-down |
| 6 | Overflip | Over-rotated | Controlled flick | Board becomes helicopter |
| 7 | Missed Catch | Didn't level | Catch is active | Board flies away |
| 8 | Wrong Foot | Bad aim | Landing setup | Pig lands switch, confused |
| 9 | Pancake | Stiff landing | Absorb impact | Flattened pig pancake |
| 9 | Collapsing Pig | Too early dip | Timing on impact | Pig folds wrong |

**Fairness rule:** Every fail replay shows **one icon** of the missed motion on the result card. Player always knows what to fix on Again.

---

## Lucky Opportunities (Per Act)

Lucky is **not random luck**. It rescues **almost-success** using existing `LuckyEngine` near-miss / quality / streak signals.

| Act | Lucky name | Trigger (design intent) | Player feeling | Outcome |
|-----|------------|-------------------------|----------------|---------|
| 1 | Sloppy Speed | Last-beat rhythm save | "That was messy but OK" | Continue + chaos |
| 2 | Miracle Lean | Edge exit + instant recovery | "How did I save that?" | Near-miss flag |
| 3 | Almost Fast Enough | 90–99% speed | Sets up Act 5 assist | Tag only |
| 4 | Spring Loaded | Good-not-perfect crouch | "I felt the spring" | Act 6 bonus |
| 5 | Lucky Hangtime | Weak pop + great setup | "Barely got air" | +air window |
| 6 | Near Flip | 340–359° rotation | "So close" | LuckySave eligible |
| 7 | Bolt Slider | Ugly catch, feet on | "I can't believe I caught it" | Continue + chaos |
| 9 | **Lucky Save** | Bad air but perfect absorb | **"I can't believe I landed that"** | `LuckySave` result |
| 9 | Miracle Stance | Misaligned but absorbed | Spectacular recovery | `LuckySave` + high chaos |

**Lucky Save** should feel like **skill expression under pressure**, not a slot machine. Weight rolls toward players with high gesture quality in Acts 6–8 even on fail paths (existing `ExcellentGestureChanceBonus`).

---

## Scoring (Per Act)

Running **Style Score** updates every act. Feeds existing `ScoreCalculator` / `ChaosScoreCalculator` at resolution.

| Act | Base | Bonus tag | Max act points | Chaos notes |
|-----|------|-----------|----------------|-------------|
| 0 Commit | +10 | Steady | 10 | — |
| 1 Approach | +15/pump | Rhythm +10 | 55 | Sloppy speed +5 chaos |
| 2 Balance | +20 | Perfect Lean +40 | 60 | Edge time + chaos |
| 3 Speed | +25/pump | Max Speed +30 | 80 | Over-pump +15 chaos |
| 4 Crouch | +35 | Hold +20 | 55 | Over-crouch +10 chaos |
| 5 Pop | +50 | Clean Snap +30 | 80 | Weak pop ends run |
| 6 Flip | +80 | Full Rotation +40 | 120 | Overflip +20 chaos |
| 7 Catch | +60 | Clean Freeze +25 | 85 | Ugly catch +25 chaos |
| 8 Prepare | +40 | Hero Adjust +15 | 55 | — |
| 9 Land | +100 | Stuck It +50 | 150 | Lucky Save +75 chaos |
| 10 Celebrate | +25 | Showboat +10 | 35 | — |

**Theoretical perfect run:** ~885 points before combo multiplier.

**Star rating (display only, same stunt):**

| Stars | Threshold | Label |
|-------|-----------|-------|
| ★ | Land anything | `Landed` |
| ★★ | ≥450 | `Clean` |
| ★★★ | ≥600 | `Stylish` |
| ★★★★ | ≥720 + no act fails | `Pro` |
| ★★★★★ | ≥820 + Perfect Lean + Full Rotation | `Legendary` |

---

## Difficulty Progression (Easy → Legendary)

**Same stunt. Same acts. Same duration.** Only precision, telegraphy, and forgiveness change.

| Tier | Balance lane | Timing windows | HUD coaching | Lucky weight | Fail comedy |
|------|--------------|----------------|--------------|--------------|-------------|
| **Easy** | Wide lane (±18°) | +40% window | Full verb prompts ("TILT LEFT") | Higher near-miss assist | Extra forgiving pig faces |
| **Normal** | Standard (±12°) | Baseline | Icons + short verbs | Standard | Standard |
| **Hard** | Narrow (±8°) | −20% window | Icons only | Lower assist | Snappier fail animations |
| **Expert** | Narrow + drift | −35% window | Minimal | Lucky only on near-perfect near-miss | Less hand-holding |
| **Legendary** | Narrow + drift + noise | −50% window | **Style meter only** | Lucky rare; mastery required | Fail tells are still clear |

**Precision scaling examples (Act 6 flip):**

| Tier | Rotation target | Acceptable band |
|------|-----------------|-----------------|
| Easy | 360° | 300–420° |
| Normal | 360° | 330–390° |
| Hard | 360° | 345–375° |
| Expert | 360° | 352–368° |
| Legendary | 360° | 358–362° |

---

## Camera Direction (Per Act)

**Principle:** Pig performs. Player directs. Camera never chases hands.

| Act | Shot | Framing | Movement |
|-----|------|---------|----------|
| 0 Start | Medium front | Pig + board full body | Slow push-in |
| 1 Approach | Low tracking | Board wheels, pig legs | Lateral dolly with pumps |
| 2 Balance | Side medium | Balance silhouette | Subtle handheld |
| 3 Speed | Rear chase | Pig crouch profile | Accelerating follow |
| 4 Crouch | Low hero | Snout + front truck | Hold, slight zoom |
| 5 Pop | Wide side | Full air silhouette | Quick cut on pop |
| 6 Rotate | Slow-mo orbit | Board spin focal | 90° arc |
| 7 Catch | Front close | Hooves + board | Snap zoom on catch |
| 8 Prepare | POV-ish (pig eyes) | Ground rushing up | Stabilize |
| 9 Land | Low front | Impact + dust | Shake on impact |
| 10 Celebrate | Wide crowd | Pig center stage | Crane up |

Cuts are **rhythmic**, not disorienting. Max 1 cut per act.

---

## Animation Notes (Per Act)

Maps to existing `PigAnimationPhase` / `PigAnimationCueType` where possible.

| Act | Primary phase | Cues |
|-----|---------------|------|
| 0 | `Ready` | `ReadyPop` |
| 1–3 | `StuntLoop` | `GestureKick` on pumps |
| 4 | `StuntStart` preload | squash pose |
| 5 | `StuntStart` | `StuntLaunch` |
| 6–8 | `StuntLoop` + gesture overlay | `GestureKick`, board spin procedural |
| 9 success | `Success` | `Impact`, `Bounce` |
| 9 fail | `Fail` | `Crash` |
| 9 lucky | `LuckySave` | `LuckySaveMoment`, `Bounce` |
| 10 | `Success` hold | `SuccessPose` |

**Comedy guardrails:** Fails peak at 0.5s slapstick, then freeze on readable pose so player processes mistake.

---

## Audio Notes (Per Act)

Maps to existing `PigFeedbackController` / `PigVocalType` buses.

| Act | Music | SFX | Pig vocal |
|-----|-------|-----|-----------|
| 0 | Ambient swell | Crowd murmur | Worried → confident |
| 1 | Beat enters | Wheel ticks | Happy on beat |
| 2 | Tension layer | Edge warning ping | Worried |
| 3 | Intensity +1 | Whoosh stacks | Excited |
| 4 | Drop out | Creak compression | Worried |
| 5 | Hit | Deck crack | Scared → excited |
| 6 | Rise | Spin whoosh | Focused grunt |
| 7 | Hold | Catch slap | Relieved |
| 8 | Pre-drop | Wind | Breath |
| 9 | Sting | Thud / gasp | Victory / Surprised / Crash |
| 10 | Cheer stem | Star chime | Victory |

**Haptics:** Light ticks on pump beats; Medium on pop; Heavy on landing; Tiny on near-miss saves.

---

## UI Notes (Per Act)

Uses existing HUD zones (top score/chaos, center gesture panel, bottom recovery/primary).

| Act | Center panel | Top bar | Bottom |
|-----|--------------|---------|--------|
| 0 | "Hold steady" | State: Ready | Start stunt (existing) |
| 1 | Pump L/R indicators | Style score ticking | — |
| 2 | Balance lane + dot | Chaos if sloppy | — |
| 3 | Speed meter | Combo preview | — |
| 4 | Crouch hold ring | — | — |
| 5 | POP! flash | — | — |
| 6 | Flip rotation % | — | — |
| 7 | Level + catch | — | — |
| 8 | Landing reticle | — | — |
| 9 | BEND / HOLD | — | — |
| 10 | ★★★★★ + LANDED! | Final score | **Again?** (primary button) |

**Again button** replaces "Start stunt" on result — same `StuntStartRequestedEvent` path after existing recovery gate clears.

**Developer mode:** Unchanged. Act debug overlay shows act index + motion ID for QA.

---

## Fun Analysis — Why Press **Again?**

### The Again loop psychology

```
Fail funny → know what to fix → short recovery (existing) → Again
     ↑                                              ↓
     └──────── almost had it (lucky/near-miss) ←────┘
```

### Ten Again triggers (design targets)

1. **Mastery clarity** — Every fail names one motion fix. Next run starts with intent, not confusion.
2. **90-second performance** — Not a 2s trick. Player invests emotionally before the flip climax.
3. **Chapter pacing** — Flip is Act 6 of 11. Player builds confidence for 40s before the hard part.
4. **Running score** — Style meter climbing makes quitting feel like abandoning a combo.
5. **Near-miss lucky** — "I can't believe I landed that" creates stories players retell.
6. **Comedy fails** — Pancake pig is shareable; anger converts to laughter in <3s.
7. **Star chase** — "I had four stars — one more run for five."
8. **Physical skill expression** — Player feels their wrist *did* the flip, not the game.
9. **Pig relationship** — Pig looks at player on Act 0; player wants to not let pig down.
10. **No punishment wall** — Existing recovery is short; Again is always the obvious next action.

### What we deliberately avoid

- Random loot boxes
- New content gates
- "Continue?" energy-depletion patterns
- Unfair surprise fails (all fails telegraphed 0.5s early via HUD color)

### Success metric for playtest

> If 7/10 testers press **Again** at least **10 times** in a 15-minute session without being prompted, the founding stunt works.

---

## Integration Notes (For Builders — Not Implementation)

This document is design-only. When implementation begins:

| Existing system | How this stunt uses it |
|-----------------|------------------------|
| `StuntActive` state | Entire 90s performance lives in one session |
| `GestureStarted/Updated/Completed/Failed` | One gesture window per act (or sub-window) |
| `StuntResolver` + `LuckyEngine` | Lucky Save on Act 9 near-miss stack |
| `ScoreCalculator` / `ChaosScoreCalculator` | Per-act weights feed resolution breakdown |
| `PigAnimationController` | Phase per chapter; cues per act |
| `PigFeedbackController` | Audio/haptic table above |
| `PigGameHUDController` | Act prompts + style meter + Again CTA |
| Recovery timer | Between runs only — **not redesigned** |

**Out of scope (per mission):** GPS, progression trees, leaderboards, new disciplines, code.

---

## Appendix — Subagent Challenge Log (Abbreviated)

**Gameplay vs Motion:**  
Motion wanted real skate physics. Gameplay won on **theatrical readability** — the flip reads at arm's length on a phone screen.

**Psychology vs Arcade:**  
Arcade wanted combo break on fail. Psychology won — **style meter persists partial credit** on recoverable act fails so Again feels productive.

**Camera vs UX:**  
Camera wanted orbit on every act. UX vetoed — **max one cut per act** to prevent nausea.

**Retention vs Designer:**  
Retention wanted shorter stunt for session length. Designer held **90s** — the investment makes the flip payoff sweeter and Again more personal.

---

## Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Status | Design complete — awaiting implementation greenlight |
| Next step | Motion choreographer prototypes Acts 1, 5, 6, 9 in device playtest |
| KPI | Again × 10 unprompted |

**Design for delight. Design for mastery. Design for laughter. Design for: "One more try."**