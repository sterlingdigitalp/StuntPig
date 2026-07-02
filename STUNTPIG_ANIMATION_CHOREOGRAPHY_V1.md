# StuntPig Animation Choreography v1

**Role:** Animation Choreographer  
**Discipline:** Skateboard Kickflip (`STUNT_KICKFLIP_01`)  
**Target Pig:** Placeholder pig (capsule body, sphere head, cube snout, cube ears, cylinder tail, cylinder legs)  
**Prime Directive:** The player never thinks "I tilted my phone." They think "The pig almost lost it!"

---

## 1. Animation Philosophy

### 1.1 The Pig Is Not a Puppet

The pig is a **performer** with agency, fear, determination, and a sense of humor. Every phone motion produces an **emotional reaction** in the pig, not a mechanical movement. The pig tries its best. Sometimes it succeeds gloriously. Sometimes it fails spectacularly. It is always lovable.

### 1.2 Continuous, Not Discrete

```
DON'T: Start animation → play → stop → wait for input
DO:    Input → pig reacts → input changes → pig reacts → input stops → pig recovers → settles
```

There is no "idle while waiting." There is only "pig is ready, watching, breathing, anticipating." The pig should feel alive at every millisecond.

### 1.3 The 0.2 Second Rule

Every player motion must produce a visible pig reaction within **0.2 seconds** (approximately 12 frames at 60fps). This includes:
- Initial anticipation (ears perk, eyes widen)
- Body weight shift in the correct direction
- Beginning of squash/stretch deformation

If the pig takes longer to respond, the player feels a disconnect between their motion and the performance.

### 1.4 Emotional Responsibility

The pig's emotional state is the **primary feedback channel**. The HUD shows numbers. The pig shows feelings. The player reads the pig's ears, eyes, and posture to understand whether they are succeeding or failing — often before the score tells them.

---

## 2. Squash & Stretch System

### 2.1 Volume-Conserved Deformation

The pig's body maintains constant volume during all squash/stretch:

```
Rest:    Body scale (1.0, 1.0, 1.0)
Squash:  Body scale (1.15, 0.85, 1.15)  — wider, shorter
Stretch: Body scale (0.85, 1.15, 0.85)  — narrower, taller
```

These are per-axis target values, reached via smooth interpolation over time.

### 2.2 Continuous Blend, Not Triggered States

Squash/stretch is a **continuous 2D blend** driven by:
- **X-axis strain**: lateral acceleration force (turns, leans, wobbles) → squash on side axis, stretch on vertical
- **Y-axis strain**: vertical acceleration force (landings, pops, drops) → squash on vertical, stretch on horizontal
- **Blend tree input**: speed of motion → intensity of deformation (0.0 = rest, 0.3 = subtle, 0.7 = exaggerated, 1.0 = comedic extreme)

### 2.3 Per-Body-Part Amplitude

| Part | Squash amplitude | Stretch amplitude | Notes |
|------|------------------|-------------------|-------|
| Body | ±15% | ±15% | Primary deformation center |
| Head | ±10% | ±10% | Follows body, delayed 2 frames |
| Snout | ±5% | ±5% | Subtle, for read |
| Ears | ±20% | ±25% | Max deformation — flop, pin, perk |
| Tail | ±10% | ±20% | Stretch on panic, curl on confidence |
| Legs | ±8% per leg | ±12% per leg | Independent per leg |

### 2.4 Squash/Stretch Event Map

| Gameplay event | Squash | Stretch | Duration | Curve |
|---------------|--------|---------|----------|-------|
| Act 0 ready anticipation | Body squashes subtly | — | 1.0s | ease-in-out |
| Act 1 pump lean | Side squash opposite lean | Side stretch toward lean | 0.4s | fast-in slow-out |
| Act 2 balance edge | Body squashes on edge side | — | 0.2s | sharp |
| Act 2 recovery | — | Full body stretch toward center | 0.3s | ease-out |
| Act 3 power pump | Crouch squash (vertical) | Release stretch (vertical) | 0.6s | slow-in fast-out |
| Act 4 hold crouch | Maximum vertical squash | — | holds while crouching | hold |
| Act 5 pop launch | — | Vertical full stretch | 0.3s | sharp ease-out |
| Act 6 flip spin | — | Body stretches toward rotation | 0.5s | ease-in-out |
| Act 7 catch | Squash on catch impact | — | 0.15s | sharp |
| Act 8 landing prep | — | Arms stretch toward ground | 0.4s | ease-in |
| Act 9 absorb landing | Maximum vertical squash | — | 0.25s | fast ease-out |
| Act 9 lucky save bounce | Absorb squash | Rebound full stretch | 0.6s | bounce curve |
| Act 10 victory | — | Body stretches tall, chest out | 0.5s | ease-out |
| Act 10 fail | Complete body collapse squash | — | 0.8s | ease-in |

---

## 3. The Pig's Emotional Vocabulary

### 3.1 Body Parts as Emotional Signals

| Emotion | Body | Head | Ears | Tail | Eyes | Legs |
|---------|------|------|------|------|------|------|
| Confident | Tall, chest out | Level, slight tilt up | Perked forward, wide | Curled up, wagging | Half-lidded, calm | Solid stance, planted |
| Focused | Leaning forward slightly | Locked forward | Pinned back slightly | Still, straight | Narrowed, intense | Slightly bent, ready |
| Nervous | Compact, shoulders up | Tucked down slightly | Twitching, alternating | Tucked between legs | Wide, darting | Shifting weight, unsteady |
| Determined | Low center of gravity | Down, chin tucked | Flat back | Straight out, stiff | Squinting, glare | Braced, wide stance |
| Terrified | Maximum compact | Snout leading, head back | Fully pinned | Stuffed between legs | Saucer-wide, whites visible | Splayed, trembling |
| Weightless | Neutral, arms floating | Relaxed back | Floating up | Straight out, limp | Wide, unfocused | Dangling, loose |
| Hopeful | Leaning forward, open | Lifted, eyes up | Half-perked forward | Curled up, tip twitching | Big, soft, catchlight bright | Tippy-toes |
| PANIC | Chaotic wobble, no center | Jerking, directionless | Flapping wildly | Helicopter spin | Spinning, unfocused | Independent scrambling |
| Relief | Body sags, shoulders drop | Head drops, then lifts | Flop down, then perk up | Uncurls slowly, wags | Close slowly, blink | Collapse, then re-plant |
| Triumph | Chest out, arms out, tall | Chin up, snout to sky | Fully perked, wide | High curl, rapid wag | Bright, crinkled at corners | Bouncing, energized |

### 3.2 Emotional Transition Timing

| Transition | Duration | Curve | Notes |
|-----------|----------|-------|-------|
| Confident → Focused | 0.5s | ease-in | Gradual lock-in |
| Focused → Nervous | 0.3s | sharp | Sudden doubt |
| Nervous → Determined | 0.6s | ease-out | Self-convincing |
| Determined → Terrified | 0.15s | instant | Trigger event |
| Terrified → Weightless | 0.1s | instant | Pop/liftoff |
| Weightless → Hopeful | 0.4s | ease-in | Air correction |
| Hopeful → PANIC | 0.2s | sharp | Rotation error |
| PANIC → Relief | 0.5s | ease-out | Landing success |
| Relief → Triumph | 0.3s | ease-out | Victory realization |

**Rule:** Fast transitions (<0.3s) are driven by **gameplay events** (pop, impact, catch). Slow transitions are driven by **player continuous input** (leaning, pumping, balancing). The pig never changes emotion instantly without a clear gameplay cause.

### 3.3 The Emotional Arc (Full Stunt)

```
ACT 0        ACT 1-2     ACT 3-4     ACT 5      ACT 6      ACT 7      ACT 8     ACT 9        ACT 10
START ──► APPROACH ──► BUILD ──► LAUNCH ──► ROTATE ──► CATCH ──► AIM ──► LAND ──► CELEBRATE
  │          │           │          │          │          │         │       │          │
Confident  Focused    Nervous   Terrified Weightless Hopeful   PANIC   Relief   Triumph
              │                     │          │          │               │
           (ears pin)           (crouch)   (floating)  (reaching)    (impact)
```

If the run is going well, the arc compresses: Focused → Determined → Crouch → Triumph (no terror phase). If the run is chaotic, the pig cycles through the full spectrum including PANIC → Relief → Triumph (most memorable).

---

## 4. Act-by-Act Choreography

### 4.1 Act 0 — START / Commit (5s)

**Player motion:** Hold steady (2s), optional forward lean.

**Pig choreography:**

| Time | Motion | Squash/Stretch | Ears | Tail | Eyes | Notes |
|------|--------|----------------|------|------|------|-------|
| T+0.0 | Pig appears on board, looking at player | Rest | Flop neutral | Curled relaxed | Big blink | Arrival |
| T+0.3 | Hoof tap: one front leg lifts, taps board | Subtle body squash on tap side | Perk up 50% | Tip twitch | Look at hoof, back to player | "Alright, let's do this" |
| T+0.8 | Second hoof tap, both ears up | Body returns to tall | Fully perked | Curled tight | Locked on player | "Ready when you are" |
| T+1.5 | Forward lean (player input) | Body shifts forward 10° | Stream back slightly | Straightens | Squint, focused | Matching player lean |
| T+2.0 | Steady hold: deep breath | Body expands (inhale), settles | Perked, steady | Still | Calm, confident | Anticipation building |
| T+4.0 | Hold continues | Micro-wobble on idle | Occasional ear twitch | Subtle curl shift | Blink every 2s | Pig is ready |
| T+4.5 | Hold breaking (false start risk) | Body jitter increases | Ears alternate twitch | Tail tucks slightly | Slight worry crease | "Come on!" |
| T+5.0 | Transition to Act 1 | Body compresses 5% | Ears snap forward | Tail locks | Eyes narrow | Commit |

**Anticipation cue:** `ReadyPop` — pig takes final breath, shoulders up, snout points forward.

**Failure choreography — False Start:**

```
T+0.0    Pig wobbles
T+0.1    Eyes go wide
T+0.2    Front leg slips off board edge
T+0.3    Tail helicopter panic
T+0.5    Pig catches edge, wobble recovers
T+0.7    Pig looks at player with betrayed face
T+1.0    Shrug, reset position
```

**Anticipation timing:** The hold creates tension. The longer the player holds steady, the more the pig's anticipation builds (micro-vibrations, subtle leaning forward). At T+4.5 the pig starts to "break" the anticipation into micro-actions (weight shifts, hoof lifts) to signal impatience without resetting.

---

### 4.2 Act 1 — APPROACH (8s)

**Player motion:** Pump carving: tilt left (1.5s) → right (1.5s) → left (1.5s).

**Pig choreography:**

| Time | Motion | Squash/Stretch | Ears | Tail | Eyes | Notes |
|------|--------|----------------|------|------|------|-------|
| T+0.0 | Transition from Act 0 | — | Forward | Curled | Focused | — |
| T+0.2 | Player leans LEFT | Body center shifts LEFT 15° | Left ear folds slightly | Curved left | Look left | Immediate 0.2s response |
| T+0.5 | Lean stabilizes at peak | Side squash on left, stretch on right | Both ears stream left | Stream left | Squinting into lean | "Here we go" |
| T+1.2 | Player begins right transition | Body neutralizes | Ears returning to center | Tail straightening | Eyes follow trajectory | Weight shift |
| T+1.5 | Player reaches right | Body shifts RIGHT 15° | Right ear folds | Stream right | Look right | Second pump |
| T+1.8 | Lean stabilizes | Side squash right, stretch left | Ears stream right | Stream right | Squinting | Rhythm established |
| T+2.5–5.0 | Third pump cycle | Repeat pattern | — | — | — | Third pump |
| T+5.5 | Good pumps: pig happy | Body slightly bounces | Ears perked high | Wagging | Bright, happy | Rhythm bonus |
| T+5.5 | Missed pumps: pig worried | Body hunches | Ears droop | Tucked | Darting, worried | "Uh oh" |
| T+7.5 | Recovery pump (exaggerated lean) | Body over-corrects 20% | Flop then snap forward | Uncurl fast | Wide, determined | Last chance |

**Squash/stretch rhythm:** Each pump produces a squash/stretch wave through the pig:
1. Anticipation (50ms before pump): slight counter-squash
2. Peak lean (pump midpoint): maximum side squash
3. Recovery (pump release): overshoot stretch in opposite direction
4. Settle: return to neutral with 2-frame overshoot damping

**Secondary motion:** The pig's board (implied by body sway) should appear connected to the pig's legs — knees compress on each pump weight shift, decompress on recovery.

**Failure choreography — Dead Roll:**

```
T+0.0    Second pump missed — pig looks down at board
T+0.3    Third pump missed — pig looks back at player, worried
T+0.5    Speed visibly drops — pig starts pushing with one foot (comedy)
T+0.8    Board slows to crawl — pig hop-wobbles
T+1.0    Pig stops, looks at player, shrugs
T+1.5    Comedy slide — pig slides backward slowly, arms out
T+2.0    Frozen frame: pig mid-slide, deadpan expression
```

---

### 4.3 Act 2 — BALANCE (10s)

**Player motion:** Micro-balance corrections in HUD balance lane.

**Pig choreography:**

| Balance state | Body | Arms | Ears | Tail | Eyes | Audio cue |
|--------------|------|------|------|------|------|-----------|
| Center (safe) | Upright, relaxed | At sides, slight bend | Perked forward | Curled | Relaxed, soft | — |
| Near edge (warning) | Lean toward correction | Windmill outward on opposite side | Pin back slightly | Straightens | Wide, focused on lane | Tension drone |
| At edge (danger) | Maximum lean, body angled | Full windmill, both arms circling | Fully pinned | Tucked between legs | Saucers, whites visible | Warning ping |
| Recovery (saved) | Snap back to center with overshoot | Arms continue windmill 2 extra frames | Perk forward after 3-frame delay | Uncurl slowly | Wide → relief blink | Relief ping |

**Continuous balance loop:** Every 0.5s, the pig makes a micro-correction even at center — subtle weight shift, ear adjustment, eye refocus. This prevents the "statue" feeling.

**Squash/stretch during balance:**
- Moving toward edge: body stretches toward the direction of lean
- At edge: maximum body squash on the edge side
- Snap recovery: body stretches toward center, then overshoots, then settles with 2 damping bounces

**Failure choreography — Rail Bite:**

```
T+0.0    Dot leaves lane — pig's front toe catches
T+0.1    Pig's body pitches forward 20°
T+0.2    Arms windmill in panic circles
T+0.3    One knee hits board
T+0.5    Pig face-plants onto board surface
T+0.7    Board wobbles, pig slides off edge
T+1.0    Pig lands on ground, board on top of pig
T+1.5    Pig peeks out from under board, eye visible
T+2.0    Freeze frame: pig under board, one eye visible, expression: "I meant to do that"
```

---

### 4.4 Act 3 — BUILD SPEED (8s)

**Player motion:** Two power pumps (aggressive forward tilt 20° → release).

**Pig choreography:**

| Time | Event | Body | Squash/Stretch | Ears | Tail | Eyes |
|------|-------|------|----------------|------|------|------|
| T+0.0 | Act 2 exit | Upright | Rest | Perked | Curled | Focused |
| T+0.2 | Player begins first power pump | Crouching | Vertical squash starts | Pin forward | Stiffens | Narrowing |
| T+0.5 | Pump peak (20° forward) | Deep crouch | Max vertical squash | Fully pinned | Straight, tense | Wide, intense |
| T+0.7 | Player releases | Springing up | Vertical stretch release | Snap forward 2-frame delay | Curl tight | Wide, excited |
| T+1.0 | Speed increase | Forward lean | Slight forward stretch | Stream back | Straight out | Happy squint |
| T+2.0 | Player begins second pump | Deeper crouch | More squash than first | Pinned harder | Tuck between legs | Slight worry |
| T+2.5 | Second pump peak | Maximum crouch | Body compressed to 80% height | Flattened | Stuffed | Eyes closed, gritting |
| T+3.0 | Second release | Explosive spring | Full vertical stretch overshoot | Snap forward, flop | Curl then helicopter | Wide, surprised |

**Speed-to-animation mapping:**
- 0–40% speed: Standard approach posture
- 40–70% speed: Crouch deepens, ears pin harder, nostrils flare
- 70–90% speed: Body vibrates with speed, shadow stretches, eyes water (comedy)
- 90–100% speed: Pig looks terrified but committed — maximum crouch, pinned ears, closed eyes

**Failure choreography — Soft Lip:**

```
T+0.0    Under-speed detected — pig tilts head, puzzled
T+0.3    Pig looks back at ramp, then at player
T+0.5    Pig does a "golf clap" sarcastically
T+0.8    Pig shrugs, prepares for weak pop
T+1.0    Pig taps board half-heartedly
T+1.5    Pig floats weakly into air, looking disappointed
```

---

### 4.5 Act 4 — CROUCH (6s)

**Player motion:** Slow dip (25–35° nose down over 2s), hold 1s, snap-back prep.

**Pig choreography:**

| Time | Event | Body | Squash/Stretch | Ears | Tail | Eyes |
|------|-------|------|----------------|------|------|------|
| T+0.0 | Player begins dip | Start crouch | Subtle squash begins | Lower 50% | Curl loosens | Wide, focused on ramp |
| T+0.5 | Player dipping deeper | Lower | Squash intensifying | Pinning gradually | Tucking gradually | Eyes tracking ramp lip |
| T+1.0 | Player at ~20° | Crouched | Body at 90% height | Pinned 75% | Almost tucked | Eyes at maximum width |
| T+1.5 | Player at ~30° dip | Deep crouch | Body at 85% height | Fully pinned | Tucked tight | Eyes bulging slightly |
| T+2.0 | Hold begins | Maximum hold | Body at 80% height | Pinned flat | Stuffed | Eyes squeezed shut |
| T+2.5 | Hold continues | Micro-shake | Hold squash | Twitch attempt | Tight curl | Eyes peek open, worried |
| T+3.0 | Hold continues | Visible leg shake | Body trembles | Flutter | Vibrating | Eyes dart side to side |
| T+3.5 | Player releases (pop prep) | Anticipation rise | Slight decompression | Half-perk | Uncurl start | Eyes snap open, determined |

**Squash/stretch during crouch:**
The longer the hold, the more the pig's body "complains":
- T+2.0: Hold is clean — pig is silent, focused
- T+3.0: Hold extended — pig makes a long, low, worried groan (vocal audio)
- T+4.0: Over-crouch — pig trembles, a small nervous squeak escapes
- T+4.5: Maximum over-crouch — pig's eyes water, one tear rolls down

**Failure choreography — Premature Pop Setup:**

```
T+0.0    Early release (<1.5s dip)
T+0.1    Pig pops upward but only rises 6 inches
T+0.2    Pig hovers at ankle height, legs still bent
T+0.3    Pig looks down at ground, confused
T+0.4    Pig looks at player, one eyebrow raised
T+0.6    Pig lands gently, board still on ground
T+0.8    Pig taps forehead: "My bad"
```

---

### 4.6 Act 5 — LAUNCH / POP (4s)

**Player motion:** Quick upward flick (snap up 30–45° in <0.35s).

**Pig choreography:**

| Frame (-3 to +6) | Event | Body | Head | Arms | Ears | Tail | Eyes |
|------------------|-------|------|------|------|------|------|------|
| -3 | Anticipation | Max squash | Tucked down | Gripping board | Pinned | Stuffed | Squeezed shut |
| -2 | Spring loading | Squash holds | Lower | Compress | Flat | Tense | Shut tighter |
| -1 | Release begins | Stretch starts | Rising | Pushing off | Unpin start | Uncurl | Opening |
| 0 | POP (tail impact) | Body launches | Snaps up | Arms out, up | Snap forward | Helicopter | WIDE OPEN |
| +1 | Liftoff | Full vertical stretch | Thrown back | Flailing | Streaming back | Spinning | Saucers |
| +2 | Air peak | Float | Leveling | Catch overhead | Floating up | Straight out | Wide, excited |
| +3 | Transition to rotate | Relax | Neutral | Tucking in | Settling | Curling back | Focused |

**Squash/stretch sequence:**
The pop produces a distinct 4-phase deformation:
1. **Pre-load squash** (-3 to -1): Body compresses to 75% height, 125% width (holds for spring tension)
2. **Snap stretch** (frame 0 to +1): Body stretches to 130% height, 80% width as pig leaves board
3. **Air float** (+2): Body returns to 105% height, neutral width
4. **Settle** (+3): Body to 100%, small ring (2–3 bounces)

**Pop quality mapping:**

| Pop quality | Pig reaction | Visual cue |
|------------|-------------|------------|
| Perfect (≥95%) | Clean launch, pig looks excited | Dust puff shape: clean circle |
| Good (75–94%) | Slight wobble at apex, pig grins | Dust puff: oval |
| Weak (50–74%) | Pig barely clears board, worried expression | Dust puff: small, sparse |
| Missed (<50%) | Belly flop onto ramp | No dust, just thud |

**Failure choreography — Belly Flop:**

```
T+0.0    Weak pop — pig looks down at board
T+0.1    Board barely leaves ramp
T+0.2    Pig's belly meets board surface
T+0.3    Pig's body splats across board
T+0.5    Pig slides down ramp face-first
T+0.8    Pig stops at bottom, slowly peels face off board
T+1.0    Pig looks up, dazed, cross-eyed
T+1.5    Frame holds: pig flat on board, gives weak thumbs up
```

---

### 4.7 Act 6 — ROTATE (The Kickflip) (8s)

**Player motion:** Wrist roll flick (90–120° roll rate burst over 0.4–0.7s).

**Pig choreography:**

| Rotation phase | Body | Head | Arms | Ears | Tail | Eyes | Board |
|---------------|------|------|------|------|------|------|-------|
| Spin start | Tucked, compact | Follows board | Tucked at sides | Pinned back | Helicopter | Locked on board | Begins spin |
| Mid-rotation | Slight body counter-rotation | Snout follows board arc | One arm points at board | Streaming in spin arc | Still helicopter | Tracking board rotation | At 180° |
| ¾ rotation | Body leaning toward board | Head tilted, watching | Reaching for board | Flapping from air resistance | Windmilling | Wide, tracking | At 270° |
| Full rotation | Body aligning for catch | Head leveling | Arms extending | Perking forward | Curling | Focused catch | At 360° |
| Over-rotation | Body pulled by board momentum | Head snap following | Flailing to re-catch | Pinned again | Helicopter back on | Panic | Beyond 360° |

**Rotation speed mapping:**
The pig's body rotation rate = player wrist roll rate × 0.3 (pig rotates slower than the board — the board spins, the pig orbits). The pig's eyes **track the board** at all times — eye movement is the most readable signal of rotation quality.

**Squash/stretch during rotation:**
- During clean spin: body stretches slightly toward the axis of rotation (centrifugal effect)
- During over-rotation: body stretches more as pig tries to "reach" the spinning board
- During under-rotation: body compresses as pig curls to "help" the spin

**Comedy note:** The pig's tail acts as a helicopter rotor during spin — it spins in the opposite direction of the board to suggest the pig is using it as a stabilizer. This has zero functional effect and is pure comedy.

**Failure choreography — Half Flip:**

```
T+0.0    Board under-rotated (visible)
T+0.1    Pig notices — eyes go wide
T+0.2    Pig's hoof reaches for board — misses
T+0.3    Pig looks at receding board, then at ground
T+0.4    Pig does "uh oh" mouth shape
T+0.5    Board lands upside down
T+0.6    Pig lands on board edge, one leg on each side
T+0.7    Pig straddles board in air, confused
T+0.8    Pig and board fall together, pig hugging board
```

**Failure choreography — Overflip:**

```
T+0.0    Board keeps spinning past 360°
T+0.2    Pig's eyes follow board, head rotating
T+0.4    Pig's whole body starts rotating to follow
T+0.6    Pig becomes horizontal, still spinning
T+0.8    Pig is now a blur — ears, tail, legs all centrifugal
T+1.0    Board finally visible again — pig dizzy, spiral eyes
T+1.2    Pig shakes head, stars fly out (comedy)
T+1.4    Pig attempts catch while still dizzy
```

---

### 4.8 Act 7 — CORRECT ROTATION / CATCH (8s)

**Player motion:** Counter-roll to freeze rotation, level phone.

**Pig choreography:**

| Catch quality | Body | Arms | Ears | Tail | Eyes | Board outcome |
|--------------|------|------|------|------|------|--------------|
| Perfect catch | Solid, centered | Hooves grip tape exactly | Perked forward | Curled relaxed | Focused, half-lidded | Flat under feet |
| Ugly catch | Wobbling, recovering | One hoof on, one scrambling | Alternating perk/flop | Helicopter then settle | Wide, relieved | 10° off, saved |
| Missed catch | Reaching, empty | Both hooves grab air | Pinned, worried | Stuffed | Saucers, panicked | Spinning away |
| Bolt Slider (lucky) | One leg off, compensating | Hooves on bolts, sliding | One pin, one perk | Vibrating | Wide, disbelieving | 10° off, feet on bolts |

**Catch sound sync:** The catch moment (frame 0) should sync with an audio slap/hit. The pig's body should "absorb" the catch with a micro-squash, then settle.

**Squash/stretch on catch:**
- Frame -2 (before catch): Maximum arm stretch reaching for board
- Frame 0 (catch impact): Full body squash as hooves meet grip tape
- Frame +2 (catch held): Stable, slight decompression
- Frame +4 (settle): Neutral

**Failure choreography — Missed Catch:**

```
T+0.0    Board not level — pig's hooves swipe through air
T+0.1    Pig slaps own face in frustration
T+0.2    Board bounces off pig's head
T+0.3    Pig rubs head, looks at board falling away
T+0.5    Pig points at board accusingly
T+0.7    Board flies off screen
T+0.8    Pig crosses arms, angry
T+1.0    Pig looks at player: "Your fault"
```

---

### 4.9 Act 8 — PREPARE LANDING (6s)

**Player motion:** Level + aim (hold flat, slight forward/back tilt for reticle).

**Pig choreography:**

| Alignment | Body | Arms | Ears | Tail | Eyes | Legs |
|----------|------|------|------|------|------|------|
| Perfect aligned | Diagonal descend, stable | Arms out for balance | Stream up and back | Straight out behind | Locked on landing spot | Together, ready to bend |
| Slightly misaligned | Body tilted, compensating | One arm higher for balance | One ear up, one down | Curved toward misalignment | Darting between spot and feet | Spreading to compensate |
| Wrong foot forward | Twisted torso | Arms counter-rotating | Both pinned | Stuffed | Wide, worried | One forward, one back |

**Landing anticipation:** As the ground approaches, the pig's expression follows a distinct arc:
- T+0.0 (high): Confident, focused
- T+0.3 (ground getting close): Slight worry crease
- T+0.6 (ground closer): Eyes widen
- T+0.9 (impact imminent): Eyes maximum wide, mouth opens slightly
- T+1.0 (impact): Eyes closed, teeth gritted

**Failure choreography — Wrong Foot Forward:**

```
T+0.0    Pig looks down at feet
T+0.2    Pig notices feet are swapped
T+0.3    Pig tries to swap feet mid-air — fails
T+0.5    Pig lands with feet crossed
T+0.6    Pig wobbles on crossed feet
T+0.8    Pig untangles feet, board wobbles
T+1.0    Pig strikes "ta-da" pose despite the chaos
```

---

### 4.10 Act 9 — ABSORB LANDING (8s)

**Player motion:** Impact dip (quick downward tilt 15–25° within 0.3s, hold steady 1.5s).

**Pig choreography — Perfect Landing:**

| Frame | Event | Body | Squash/Stretch | Ears | Legs | Eyes |
|-------|-------|------|----------------|------|------|------|
| -5 | Wheels touch | Pre-impact alert | — | Perk forward | Extending | Wide, on target |
| -3 | Board touches ground | — | — | — | Beginning bend | — |
| 0 | IMPACT | Body hits | MAXIMUM SQUASH (70% height) | Snap down | Full compression | Squeezed shut |
| +2 | Impact hold | Sag | Hold at squash | Flop down | Bent fully | Eyes still shut |
| +4 | Absorb recovery | Body rising | Decompressing | Beginning to perk | Straightening slowly | Peek open |
| +6 | Stick hold | Tall | Settling at 100% | Perked, testing | Solid | Open, bright |
| +8 | Landing secure | Confident stance | Neutral bounce | Perked fully | Planted | Bright, proud |

**Squash/stretch during landing — the most important squash in the stunt.**

The landing squash has three distinct phases:
1. **Impact squash** (frames 0–2): Body compresses to 70% height, 135% width. One frame of "shock" where the pig doesn't move — the impact registers.
2. **Hold squash** (frames 2–4): Body stays compressed. The pig "absorbs" — knees bend deeper, arms come down for balance.
3. **Recovery stretch** (frames 4–6): Body springs back to neutral with 2-frame overshoot bounce. Ears perk last.

**Squash amplitude by landing quality:**

| Landing quality | Squash amount | Recovery bounce | Dust cloud | Pig reaction |
|----------------|---------------|-----------------|------------|-------------|
| Perfect | 70% height | 0 overshoot bounces | Clean puff, dissipates fast | Calm, like butter |
| Good | 75% height | 1 small bounce | Medium puff | Confident nod |
| Survival stance | 65% height | 2 chaotic bounces | Large cloud | Wobble, windmill, then recover |
| Lucky save | 60% height | 3+ comedy bounces | Explosive dust | Absurd bounce back |
| Fail (pancake) | 50% height | 0 — stays flat | Maximum dust cloud | Flat pig |

**Failure choreography — Pancake:**

```
T+0.0    No dip — stiff legs
T+0.1    Board touches — legs don't bend
T+0.2    Pig's entire body goes rigid
T+0.3    Pig is launched upward from impact bounce
T+0.4    Pig lands flat on board — face first
T+0.5    Pig is a perfect pancake shape on the board
T+0.6    Pig slides off board sideways
T+0.7    Pig lands on ground, still pancaked
T+0.8    Pig slowly reinflates (pumps air back into body)
T+1.0    Pig is back to normal, looks dizzy
```

**Lucky Save choreography (the signature moment):**

```
T+0.0    Player should have failed (bad rotation OR bad catch)
T+0.1    Pig begins to fall — eyes wide, mouth O-shape
T+0.2    Pig's belly touches board surface
T+0.3    Board bounces off ground edge
T+0.4    Pig bounces upward from belly — comedy spring
T+0.5    Pig flips in air, arms pinwheeling
T+0.6    Pig lands on feet — surprised
T+0.7    Pig looks down at own feet, shocked
T+0.8    Pig looks at player, huge grin, thumbs up
T+1.0    Pig takes a bow
T+1.5    Pig does a "can you believe it?" gesture
```

The Lucky Save should produce an **audience gasp** reaction. The pig's disbelief is the emotional cue the player mirrors. The bounce should be absurd enough that the player laughs.

---

### 4.11 Act 10 — CELEBRATE (8s)

**Player motion:** Triumph hold (raise phone slightly 10°) + optional victory shake.

**Pig choreography — Success:**

| Time | Event | Body | Ears | Tail | Eyes | Arms |
|------|-------|------|------|------|------|------|
| T+0.0 | Landing confirmed | Slight sag of relief | Perk up from landing | Uncurl, wag | Soft relief blink | Drop to sides |
| T+0.5 | Realization | Chest puffs out | Full perk, wide angle | High curl wag | Bright, crinkled | Begin rising |
| T+1.0 | Victory hop | Small bounce | Flop on hop, perk on land | Wag fast | Happy squint | Pump fists |
| T+1.5 | Arms up | Tall stretch | Perked, spread | Wagging maximum | Bright, open | Overhead V |
| T+2.0 | Star burst moment | Lean back, chest forward | Ears back streaming | Straight, raised | Eyes closed, joyful | Still overhead |
| T+3.0 | Bow | Forward bend | Follow forward | High, wagging | Closed, humble | Out for bow |
| T+4.0 | Look at player | Rise from bow | Point at player with ear | Point tail at player | One eye wink | Thumb point |
| T+5.0 | Result card | Idle celebration loop | Perked, occasional flutter | Gentle wag | Bright, engaged | Occasional victory gesture |

**Failure choreography (still funny):**

| Time | Event | Body | Ears | Tail | Eyes |
|------|-------|------|------|------|------|
| T+0.0 | Crash done | Face down on board | Flop to sides | Limp | Dazed |
| T+0.5 | First movement | One ear twitch | Slow perk | Weak curl | One eye opens |
| T+1.0 | Sitting up | Slow push-up | One perk, one flop | Straight | Both eyes, confused |
| T+1.5 | Board retrieval | Crawl to board | Flopping with motion | Drag on ground | Sheepish |
| T+2.0 | Pig holds up board | Board in front | Peeking over board | Between legs | One eye peeking |
| T+2.5 | Shrug | Shoulders up | Both perk for shrug | Small wag | "What can you do?" |
| T+3.0 | Walk back to start | Limping slightly | One droop | Low wag | Determined again |
| T+5.0 | Ready for next attempt | Standing tall again | Perked | Curled | Focused |

---

## 5. Anticipation Timing Reference

Every act transition uses anticipation. Here is the frame-by-frame template:

### 5.1 Anticipation Pattern Template

```
Frame -8:  Body begins subtle counter-movement (1–2° opposite direction)
Frame -6:  Counter reaches peak (5% squash on counter side)
Frame -4:  Hold at counter (player can read "something is coming")
Frame -3:  Initial motion begins (first visible movement toward action)
Frame -2:  Acceleration — 50% to action pose
Frame -1:  Overshoot — 110% to action pose (maximum squash/stretch during anticipation)
Frame  0:  Action begins — pop, lean, impact, etc.
Frame +1:  Action extends through follow-through
Frame +2:  Overshoot continues
Frame +3:  Settle begins (first frame back toward neutral)
Frame +5:  Neutral
```

### 5.2 Act-Specific Anticipation Durations

| Act transition | Anticipation duration | Key readability cue |
|---------------|----------------------|---------------------|
| Act 0 → Act 1 | 8 frames (0.13s) | Pig's ears snap forward |
| Act 1 pump 1→2 | 4 frames (0.07s) | Quick weight shift — almost no anticipation (rapid action) |
| Act 3 pump 1→2 | 6 frames (0.10s) | Deeper counter-squash than Act 1 — building intensity |
| Act 4 pop prep | 5 frames (0.08s) | Maximum counter-squash, eyes squeeze shut |
| Act 5 pop | 3 frames (0.05s) | Near-zero anticipation — must be reactive to player flick |
| Act 6 flip | 4 frames (0.07s) | Pig's eyes lock on board, head tilts |
| Act 7 catch | 6 frames (0.10s) | Arms reach toward board |
| Act 9 landing | 5 frames (0.08s) | Legs begin bending before impact |
| Act 10 victory | 8 frames (0.13s) | Pig's chest puffs out, then hop |

### 5.3 Anticipation and Player Input

Anticipation **before** player input = pig predicting (feels psychic, wrong).
Anticipation **during** player input = pig reacting (correct, responsive).
Anticipation **during** input but before action peak = pig preparing (feels correct — this is the sweet spot).

**Rule:** The pig's anticipation phase should overlap with the player's **input ramp-up**, not precede it. The pig never moves before the player starts to move. This keeps the pig feeling like a responsive performer, not a mind-reader.

---

## 6. Wobble System

### 6.1 When Wobble Activates

Wobble activates when the player is in a **near-failure** or **high-chaos** state. It is the pig's physical manifestation of "almost lost it."

### 6.2 Wobble Parameters

| Parameter | Normal wobble | Panic wobble | Comedy wobble |
|-----------|--------------|--------------|---------------|
| Body rotation variance | ±2° | ±5° | ±12° |
| Head rotation variance | ±3° | ±8° | ±15° |
| Frequency | 8 Hz | 14 Hz | 20 Hz + random |
| Ear contribution | None | Flapping | Flapping + rotation |
| Leg contribution | None | Micro-bend alternating | Full independent scramble |
| Duration | 0.5s | Continuous while in danger | 1.5s after save |

### 6.3 Wobble Decay

When the player recovers from a near-fail state:
1. Panic wobble continues at full amplitude for 0.3s (the pig doesn't realize it's safe yet)
2. Wobble reduces to normal over 0.4s (pig relaxes)
3. Settle into neutral with 1–2 micro-bounces (pig's body "catches up" to safety)

This delay between gameplay recovery and pig emotional recovery creates the empathy moment — the player feels what the pig felt.

### 6.4 Signature Wobble Moments

| Act | Wobble moment | Wobble type | Comedy note |
|-----|---------------|-------------|-------------|
| 2 | Near edge recovery | Normal → panic | Ears flap audibly |
| 5 | Weak pop save | Panic | Pig's belly jiggles |
| 7 | Ugly catch | Panic | One leg briefly independent |
| 9 | Survival stance | Comedy | Whole pig wiggles like gelatin |
| 9 | Lucky save | Panic → comedy | Bounce produces ripple wobble through whole body |

---

## 7. Ear Choreography

The ears are the pig's **primary emotional signal** — more readable than the eyes at phone distance.

### 7.1 Ear States

| State | Position | Speed | Amplitude | Meaning |
|-------|----------|-------|-----------|---------|
| Relaxed | 45° outward | — | — | Comfortable |
| Perked forward | Pointed forward 30° | Fast (4 frames) | — | Alert, interested |
| Half-perked | 20° forward | Medium | — | Curious |
| Pinned back | Flat against head | Fast (3 frames) | — | Scared, defensive |
| One up, one down | Asymmetric | Medium | — | Confused, uncertain |
| Flopping | Following momentum | Passive | Full range | No control (panic/weightless) |
| Twitching | Alternating | Fast (2 frames) | Small | Nervous, processing |
| Streaming | Flat back, locked | — | — | High speed, focused |

### 7.2 Ear Reaction Timing

| Stimulus | Ear reaction time | Duration |
|----------|------------------|----------|
| Player initiates motion | 0.08s (5 frames) | Duration of motion + 0.2s |
| Danger detected | 0.05s (3 frames) | While danger present + 0.5s |
| Surprise | 0.03s (2 frames) | 0.3s snap back |
| Recovery from scare | 0.1s (6 frames) | Gradual perk |
| Confusion | 0.15s (9 frames) | Asymmetric hold |

### 7.3 Ear as Comedy Device

The ears should occasionally "have a mind of their own." When the pig is trying to look confident but is actually terrified, one ear perks while the other stays pinned — the ears betray the pig's true feelings.

---

## 8. Tail Choreography

### 8.1 Tail States

| State | Position | Motion | Meaning |
|-------|----------|--------|---------|
| Curled relaxed | Tight curl | Gentle wobble | Comfortable |
| Curled tight | Maximum curl | Still | Confident |
| Wagging | Loose curl | Side-to-side 3Hz | Happy |
| Straight out | No curl | Rigid | Focused |
| Tucked | Between legs | Still | Scared |
| Helicopter | Spinning | 360° rotation | Panic/comedy |
| Vibrating | Curled | High-frequency micro-oscillation | Nervous energy |
| Limp | Straight, hanging | Passive physics | Defeat/exhaustion |

### 8.2 Tail Reaction Timing

| Stimulus | Tail reaction time | Peak | Decay |
|----------|------------------|------|-------|
| Input detected | 0.12s (7 frames) | 0.3s | 0.5s |
| Danger | 0.08s (5 frames) | Immediate (tuck) | While danger persists + 1s |
| Victory | 0.1s (6 frames) | 0.5s (wag) | Continuous while celebrating |
| Panic | 0.05s (3 frames) | Helicopter | 0.3s after panic ends |

### 8.3 Tail Helicopter Spin Rate

| Panic level | RPM | Visual |
|-------------|-----|--------|
| Moderate | 60 RPM (1 Hz) | Visible rotation |
| High | 180 RPM (3 Hz) | Blur |
| Maximum (comedy) | 600 RPM (10 Hz) | Invisible — cartoon blur overlay |

---

## 9. Eye Choreography

### 9.1 Eye Shape States

| Expression | Shape | Iris position | Catchlight | Blink rate |
|-----------|-------|--------------|------------|------------|
| Calm | Half-lidded oval | Center | 1 small | 1 per 3s |
| Alert | Wide circle | Center | 2 small | 1 per 2s |
| Focused | Narrowed | Locked forward | Diminished | 1 per 5s |
| Worried | Wide, upper lid straight | Darting | 1 medium | 1 per 1.5s |
| Terrified | Maximum circle | Fixed on threat | Reflected whites | 1 per 0.8s |
| Happy | Inverted U (squint) | Center | 2 bright | 1 per 4s |
| Confused | One squint, one wide | Asymmetric | Offset | 1 per 2s |
| Surprised | Perfect circle | Center | Expanded whites | No blink for 0.5s |
| Disbelief | Wide, then slow squint | Fixed | Single large | Slow 1 per 1s |
| Determined | Narrowed, brow down | Forward hard | Reduced | No blink |

### 9.2 Eye Tracking Priority

The pig's eyes track objects in this priority order:

1. **The board** (during Acts 5–8 — rotation, catch, landing)
2. **The ground** (during Act 8–9 — landing approach)
3. **The player** (during Act 0, 10, fails — emotional connection)
4. **The ramp/lip** (during Act 4–5 — pop timing)

During high-chaos states, eye priority breaks down and eyes track randomly (panic).

### 9.3 Eyes and the 0.2s Rule

Eye movement is the **fastest pig reaction** available. When player input changes:
- Ears react at 0.08s
- Eyes react at 0.04s (2–3 frames)
- Body reacts at 0.12–0.2s (7–12 frames)

Eyes should ALWAYS move first. The player sees the pig's eyes flick, then the body follows. This creates the illusion that the pig is processing the input and reacting intentionally.

---

## 10. Procedural vs Authored Animation

### 10.1 What Is Procedural

| System | Approach | Why |
|--------|----------|-----|
| Squash/stretch | Math blend driven by player input + game state | Continuous deformation can't be authored per frame |
| Ear movement | Physics-like spring simulation with target poses | Ears need to react at variable speeds |
| Tail wag/helicopter | Math oscillation driven by emotional state | Infinite variation based on intensity |
| Eye tracking | Vector math toward tracked object | Must follow board through all rotation angles |
| Wobble | Noise function + physics simulation | Must respond dynamically to near-fail states |
| Leg positioning during balance | Math based on balance dot position | Infinite positions between left/right extremes |

### 10.2 What Is Authored (Keyframe / Animation Clip)

| System | Approach | Why |
|--------|----------|-----|
| Act 0 hoof tap | Authored sequence | Requires specific comic timing |
| Act 4 over-crouch tear | Authored sequence | Specific emotional beat |
| Act 5 pop launch | Authored sequence | Key moment needs precise, repeatable performance |
| Act 9 lucky save bounce | Authored sequence | Signature moment — must be perfect every time |
| Act 9 pancake | Authored sequence | Specific comedy beat |
| Act 10 victory hop/bow | Authored sequence | Climax — needs directed performance |
| Act 10 fail salad | Authored sequence | "The pig is okay" moment |

### 10.3 Blend Strategy

Authored clips are the **skeleton**. Procedural systems are the **flesh**.

For example, the Act 5 pop launch:
1. Authored clip: body spring, arm throw, head snap (skeleton — 8 frames)
2. Procedural overlay: squash/stretch intensity based on pop quality (flesh)
3. Procedural overlay: ear/tail secondary motion (detail)
4. Procedural overlay: wobble if pop was weak (correction)

### 10.4 Future Discipline Compatibility

This split ensures future disciplines (BMX, slackline, ninja, jungle gym, parkour) can:
- Reuse **authored emotional beats** (hoof tap, victory hop, failure shrug) — these are character-specific, not stunt-specific
- Reuse **procedural systems** (squash/stretch, wobble, ear/tail physics) — these are body-specific, not stunt-specific
- Authored **stunt-specific sequences** (pop, flip, landing) must be created per discipline

---

## 11. Camera Interaction

### 11.1 Camera-Responsive Pig Behavior

The pig is aware of the camera (and therefore the player's view). The pig will:
- Look directly at camera during Act 0 (eye contact — builds relationship)
- Look at camera during fails (comedy — broke the fourth wall)
- Look at camera during Act 10 victory (sharing triumph)

### 11.2 Camera Framing Support

The pig's animation should **read clearly** within each act's shot:

| Act | Shot type | Pig must | Pig must avoid |
|-----|-----------|----------|----------------|
| 0 | Medium front | Full body readable, face centered | Blocking own face with hoof |
| 1 | Low tracking | Leg and wheel motion visible | Upper body hiding leg motion |
| 2 | Side medium | Balance silhouette clear | Facing away from camera |
| 3 | Rear chase | Crouch depth readable | Blocking camera with body |
| 4 | Low hero | Snout, front truck, vertical stretch readable | Hiding face in crouch |
| 5 | Wide side | Full air silhouette | Spinning out of frame |
| 6 | Slow-mo orbit | Board spin focal, pig peripheral | Pig blocking board |
| 7 | Front close | Hooves + board | Face hidden behind hooves |
| 8 | POV-ish (pig eyes) | Ground rush + pig silhouette | — |
| 9 | Low front | Impact + dust readable | Landing outside frame center |
| 10 | Wide crowd | Pig center stage, full body | Crowd (none yet) hiding pig |

### 11.3 Posing for Camera Cuts

Camera cuts occur at act boundaries. The pig's pose at the **last frame before the cut** should read as a clear emotional state. The camera must not cut while the pig is in a transition pose (mid-squash, mid-wobble).

**Suggested cut frames:**

| Cut | Frame content | Emotional state to read |
|-----|---------------|----------------------|
| Act 0 → 1 | Pig commits — snout forward, ears perked | Determined |
| Act 1 → 2 | Pig at midpoint of pump — side stretch | Focused |
| Act 2 → 3 | Pig windmill recovery — arms out, wide eyes | Recovered |
| Act 3 → 4 | Pig at low crouch — body compressed | Loading |
| Act 4 → 5 | Pig at hold peak — maximum squash | Ready |
| Act 5 → 6 | Pig at air apex — full stretch | Launched |
| Act 6 → 7 | Pig at rotation completion — facing board | Focused |
| Act 7 → 8 | Pig with hooves on board — catch settled | Caught |
| Act 8 → 9 | Pig spotting ground — arms out | Preparing |
| Act 9 → 10 | Pig on board, solid — chest up | Landed |
| Act 10 → result | Pig victory hop — full stretch | Triumph |

---

## 12. Timing Reference Table

### 12.1 Full Stunt Timing

| Act | Duration | Pig phase | Emotional state | Key animation focal point |
|-----|----------|-----------|-----------------|--------------------------|
| 0 | 5s | Ready | Confident | Eyes on player, hoof tap |
| 1 | 8s | StuntLoop | Focused | Body lean rhythm, ear stream |
| 2 | 10s | StuntLoop | Focused → Nervous | Arm windmill, weight shift |
| 3 | 8s | StuntLoop | Nervous → Determined | Crouch depth, nostril flare |
| 4 | 6s | StuntStart preload | Determined → Terrified | Squash intensity, leg shake |
| 5 | 4s | StuntStart | Terrified → Weightless | Launch stretch, arm throw |
| 6 | 8s | StuntLoop | Weightless → PANIC | Body rotation, eye track |
| 7 | 8s | StuntLoop + gesture | PANIC → Hopeful | Arm reach, catch impact |
| 8 | 6s | StuntLoop | Hopeful → PANIC | Landing pose, ground spot |
| 9 | 8s | Success/Fail/LuckySave | Relief or PANIC | Impact squash, dust, bounce |
| 10 | 8s | Success hold | Triumph or comedy | Victory hop, bow, wink |

### 12.2 Response Time Budget

| Pig system | Budget from player input | Visual result |
|-----------|------------------------|---------------|
| Eye movement | 0–0.04s (0–2 frames) | Eyes flick first |
| Ear reaction | 0.04–0.08s (2–5 frames) | Ears perk/pin |
| Body weight shift | 0.08–0.15s (5–9 frames) | Body begins to move |
| Squash/stretch | 0.1–0.2s (6–12 frames) | Deformation follows body |
| Secondary motion (tail) | 0.15–0.25s (9–15 frames) | Tail reacts last |

### 12.3 Emotional Recovery Time

After a scare/failure moment:

| State | Full recovery time | Visible lingering |
|-------|-------------------|-------------------|
| Near miss (Act 2 balance save) | 1.5s | Ears twitch for 1s |
| Ugly catch (Act 7) | 2.0s | One leg shakes for 1.5s |
| Survival stance (Act 9) | 3.0s | Pig breathes heavily for 2s |
| Lucky save (Act 9) | 4.0s → transitions to triumph | Disbelief lasts 2s |
| Full fail (any act) | Recovery timer (existing) + 2s | Pig drags self up |

---

## 13. Animation Vocabulary — Future Reuse

### 13.1 Reusable Emotional Gestures

These gestures are **character-specific**, not stunt-specific. They should work across BMX, slackline, ninja, jungle gym, parkour:

| Gesture name | Description | Used in | Future disciplines |
|-------------|-------------|---------|-------------------|
| `ReadyPop` | Final breath before action | Act 0 | All |
| `WorriedLook` | Look at player, eyes wide, ears half-perked | Act 1, 2, 3 | All |
| `PanicHelicopter` | Tail spins in panic | Act 6, 7 | BMX (aerial), Parkour (big jump) |
| `ComedyShrug` | Shoulders up, ears up, "what can you do?" | Act 1 fail, Act 7 fail | All |
| `VictoryHop` | Small bounce, fists up | Act 10 | All |
| `DisbeliefBlink` | Slow blink, look again, double take | Act 9 lucky save | All |
| `BetrayedLook` | Stare at player, betrayed expression | Any fail | All |
| `SlapForehead` | Hoof to forehead, embarrassed | Any dumb fail | All |
| `HeroLanding` | One knee, one arm up, impact pose | Act 9 perfect | BMX, Ninja |
| `PigSpin` | Happy spin on the spot | Act 10 triumph | All |
| `ExhaustedSlump` | Body sags, head drops, heavy breath | Recovery phase | All |

### 13.2 Reusable Emotional Transitions

| Transition | Blend time | Curve | Purpose |
|-----------|-----------|-------|---------|
| `ConfidentToFocused` | 0.5s | Ease-in | Start of any stunt |
| `FocusedToNervous` | 0.3s | Sharp | First sign of trouble |
| `NervousToPanic` | 0.15s | Instant | Critical moment |
| `PanicToRelief` | 0.6s | Ease-out | Successful save |
| `ReliefToTriumph` | 0.4s | Ease-out | Victory realization |
| `TriumphToReady` | 0.8s | Ease-in-out | Setting up for next attempt |
| `FailToEmbarrassment` | 0.3s | Ease-out | After crash, pig processes |

### 13.3 Squash/Stretch Vocabulary (Reusable)

| Name | Body deformation | Duration | Use case |
|------|-----------------|----------|----------|
| `ImpactSquash` | 70% height, 135% width | 0.25s | Any landing, big impact |
| `LaunchStretch` | 130% height, 80% width | 0.3s | Any pop, jump, launch |
| `SideLeanSquash` | 90% height on lean side, 110% opposite | 0.2s | Any turning, leaning |
| `PanicCompress` | 80% height, 120% width, chaotic | While panicking | Any danger state |
| `TriumphExpand` | 110% height, 95% width | 0.5s | Any victory |
| `ComedyWobble` | Oscillating squash/stretch at 10Hz | 1.0s | Near-miss recovery |
| `GelatinBounce` | Full body oscillation after impact | 0.6s | Comedy landing, funny bounce |

---

## 14. Performance Guidelines

### 14.1 How the Pig Should Feel Per Act

| Act | The player should think | NOT |
|-----|------------------------|-----|
| 0 | "The pig is watching me, waiting for me" | "A countdown timer is running" |
| 1 | "I'm pushing the pig into the ramp" | "I'm tilting my phone left and right" |
| 2 | "The pig is struggling to stay on" | "I'm keeping a dot in a lane" |
| 3 | "The pig is getting scared of the speed" | "I'm filling a speed meter" |
| 4 | "The pig is loading up for the big moment" | "I'm holding a crouch position" |
| 5 | "WE'RE AIRBORNE!" | "I flicked upward" |
| 6 | "The board is spinning — the pig is flying!" | "I rolled my wrist" |
| 7 | "The pig is reaching for the board!" | "I counter-rolled" |
| 8 | "The ground is coming fast!" | "I'm aligning a reticle" |
| 9 | "DID WE LAND IT?!" | "I tilted down in time" |
| 10 | "WE DID IT! THE PIG IS CELEBRATING!" | "The score is showing" |

### 14.2 Failure: Teach, Don't Punish

Every failure animation follows this structure:
1. **Mistake** — pig realizes something is wrong (eyes widen, ears pin)
2. **Attempt correction** — pig tries to fix it (reach, grab, scramble)
3. **Failure** — pig can't fix it (comedy impact)
4. **Reaction** — pig processes the fail (look at player, shrug, betray)
5. **Reset** — pig is ready to try again (never defeated, always optimistic)

The **Attempt correction** frame is the most important — it shows the player what the correct input should have been. If the player under-rotated, the pig reaching for the board teaches: "I needed more rotation for the pig to catch it."

### 14.3 The Again Impulse

The pig's post-fail behavior is critical for the **Again** impulse:
- The pig never looks truly hurt (no pain — only comedy and embarrassment)
- The pig always looks ready to try again within 2 seconds of a fail
- The pig maintains eye contact with the player during fails — it says "I'm okay, let's go again" with its eyes
- The pig's optimism is contagious — if the pig is ready, the player is ready

---

## 15. Edge Cases

### 15.1 Player Does Nothing

If the player holds perfectly still during an act:
- Pig looks at player with curiosity
- After 2 seconds, pig does a small "hello?" gesture
- After 4 seconds, pig taps board impatiently
- After 6 seconds, pig sits down, crosses legs, waits
- Never auto-fails from lack of input — the pig just waits dramatically

### 15.2 Player Does Opposite Motion

If the player moves opposite to the expected direction:
- Pig immediately reacts in the player's actual direction
- After 0.2s, pig looks confused, then tries to work with it
- May lead to comedy recovery if the player commits

### 15.3 Player Stops Mid-Act

If the player goes from active motion to still:
- Pig continues the motion for 0.3s (momentum)
- Pig slows down, looks back at player
- Pig stops, expression: "Did you stop? Are we stopping?"
- After 1s, pig sits, waits

### 15.4 Extreme Input Speed

If the player moves extremely fast:
- Pig reacts at maximum speed
- The pig's body/head lags behind the motion (physical inertia)
- Pig's eyes go wide from the sudden motion
- Ears flop from the whiplash
- Adds a "Whoa!" comedy beat even if the input was correct

### 15.5 Gyro Noise / Accidental Input

If the player jitters:
- Pig's body accepts the average of the noise (low-pass filter built into motion system)
- Pig's ears flick at each jitter peak (ears are more sensitive)
- Pig looks slightly annoyed
- Subtle "calm down" gesture if sustained

---

## 16. Quality Checklist

Before the choreography is considered complete:

- [ ] Every act has a visually distinct pig state
- [ ] Player can tell the emotional state from silhouette alone
- [ ] 0.2s response rule is met for all motion inputs
- [ ] Squash/stretch is continuous, not binary
- [ ] Ears and tail provide secondary emotional read
- [ ] Failure animations teach, not punish
- [ ] Lucky save feels earned, not random
- [ ] Recovery from failure is comedic and optimistic
- [ ] All 11 acts have anticipation + follow-through
- [ ] Camera cuts at readable poses
- [ ] The pig looks at the player at least once per chapter
- [ ] The pig's eyes move before the body
- [ ] Wobble amplitude matches chaos level
- [ ] Vocalizations sync with animation events
- [ ] Haptics sync with impact/wobble moments

---

## 17. Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Author | Animation Choreographer |
| Status | Ready for review with Character Animation Director, Pixar-style Acting Specialist, Cartoon Timing Specialist, Camera Director, Comedy Writer, Gameplay Designer, Playtest Analyst |
| Next step | Cross-discipline review before integration with PigAnimationController |

**The pig is not a puppet. The pig is a performer. The phone is the stage. Every tilt, every flick, every wobble is a shared story between player and pig. Make them laugh. Make them care. Make them press Again.**
