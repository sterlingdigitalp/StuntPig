# StuntPig Gameplay Feel Review v1

**Date:** 2026-07-02
**Role:** Gameplay Feel Builder
**Question:** Is this actually fun?
**Method:** Design-doc review, implementation inspection, and independent critique passes. Direct 30-run manual phone play was not available from this environment, so all feel calls below are playtest predictions grounded in current runtime code.

---

## Executive Read

StuntPig is starting to become fun, but it is not yet reliably "one more try."

The prototype has the right ingredients: a readable pig, a silly premise, cinematic camera beats, physical phone motions, a stunt arc, and an Again loop. The strongest moments are obvious even from code: the pop, the orbiting flip, the landing squash, the lucky-save camera, and the victory crane. Those are real game-feel seeds.

The main risk is not missing systems. The risk is dead air. Several acts fire one good beat, then sit inside an 8-second window. The player may feel the stunt happened, then the game kept waiting. StuntPig needs more millisecond-level timing texture: small holds, delayed tails, earlier eye contact, sharper impacts, shorter dead tails, louder punctuation, and clearer motion feedback.

**Recommendation:** READY FOR INTERNAL PHONE PLAYTEST

Not ready for external playtest. It needs real-player observation first, because the current classifier-to-motion mapping is likely to create confusion before the pig can fully win people over.

---

## Important Runtime Observation

The current `PerformanceConductor.OnActStarted` returns early for placeholder acts before calling `cameraDirector.OnActStarted`. That means acts 2, 3, 4, 7, and 8 no longer leak HUD prompts, but their intended camera transition shots also do not run.

This is a feel issue, not just an engineering issue. The hidden placeholder acts were supposed to be invisible connective tissue. Right now they may become missing connective tissue.

**Micro recommendation:** keep placeholders hidden from HUD and input, but allow camera transitions to run. This is likely a sub-day repair and has high impact on pacing.

---

## Overall Feel Score

Scale: 1 = weak, 10 = excellent. Scores are predicted from implementation, not measured player data.

| Category | Score | Explanation |
|---|---:|---|
| Fun | 6.5 | The premise and peak beats are funny. The pig can already create smiles. The long idle waits and unclear motion reads will suppress repeat fun. |
| Responsiveness | 6 | Animation responds immediately when events fire, but motion-family classification currently maps most gestures to Pop, Flip, or Hold. Pump and Absorb may not feel reliably understood. |
| Comedy | 6 | The tail helicopter, squash, wide pop shot, and lucky-save camera are good comedy foundations. The timing still lacks enough pause-punchline-hold moments. |
| Character | 6.5 | The pig breathes, taps, leans, squashes, hops, and bows. Lovability is emerging, but it needs more eye contact, asymmetry, fear/recovery beats, and post-fail optimism. |
| Motion | 5.5 | The physical fantasy is good, but first-time players may still feel like they are satisfying a sensor. Act 1 and Act 9 are highest confusion risks. |
| Camera | 7 | The shot grammar is strong. Pop cut, flip orbit, impact low shot, lucky signature, and crane celebration are all good. Missing placeholder camera transitions reduce flow. |
| Audio | 4.5 | Procedural tones prove routing, but they likely sound synthetic/debuggy. Audio needs accent timing, ducking, and stronger punctuations more than new content. |
| Replayability | 6 | Again is wired, but the full run includes too much waiting. Players will press Again if they laugh or almost land it, but unclear fails will reduce impulse. |

---

## Emotional Timeline

Target arc:

Curiosity -> Commitment -> Momentum -> Tension -> Terror -> Hope -> Relief -> Triumph

| Emotion | Current Strength | Notes |
|---|---|---|
| Curiosity | Medium-high | Pink primitive pig plus stunt premise invites curiosity immediately. |
| Commitment | Medium | Act 0 establishes a contract, but 5 seconds of hold can feel inactive after the first hoof tap. |
| Momentum | Weak-medium | Act 1 has a lean rhythm, but camera is static and the act is long. Momentum depends too much on the player imagining speed. |
| Tension | Weak | Placeholder setup beats are hidden, and camera transitions may currently be skipped. The pre-pop coil is undercut. |
| Terror | Medium | Act 5 pop and Act 6 tail/head chaos create danger. Act 6 may become visual noise if too extreme. |
| Hope | Weak | Catch/aim placeholder beats are hidden, and their cameras may not run. Hope needs one readable recovery/catch beat. |
| Relief | Medium | Act 9 squash and impact shot are strong, but the 8-second act can feel like waiting after the landing. |
| Triumph | Medium-high | Act 10 has hop, spin, bow, crane. The beats are front-loaded and the final seconds risk going quiet. |

Weakest emotions: Momentum, Tension, Hope.

Highest-leverage emotional fix: restore the hidden camera connective beats while keeping HUD/input hidden.

---

## Act Review - Act 0: Commit

### Current Feel

Act 0 is intimate but too quiet. The pig breathes, head sways, ears flutter, and performs a hoof tap for the first 0.5 seconds. The design intent is that the pig watches the player and says, "Are we doing this?" The implementation currently risks saying, "Wait for the timer."

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 4 | This should not be explosive, but it should build anticipation. Currently too flat after first half-second. |
| Satisfying | 5 | Holding steady can feel good if feedback is obvious. Here, the pig feedback is subtle. |
| Funny | 5 | Hoof tap is funny, but too brief. |
| Readable | 7 | "Hold steady" is clear. |
| Responsive | 6 | Visual idle responds to phase, not continuous steadiness. |
| Memorable | 5 | Needs eye contact or a stronger "deal with the pig" moment. |

### Strengths

- The pig is alive before the stunt starts.
- Ear perk and hoof tap are good relationship signals.
- Hero medium shot supports emotional connection.

### Weaknesses

- 5 seconds is long for a first-time player if nothing clear changes.
- Hoof tap decays in 0.5 seconds, leaving dead air.
- Breath at 2.2Hz may read anxious rather than cute.
- No obvious countdown or build toward "go."

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Repeat hoof taps at about 0.5s, 1.6s, 2.8s, and 4.1s with slight variation. | Keeps the pig alive for the full hold. |
| 2 | Slow idle breath from 2.2Hz to around 1.2-1.4Hz. | Makes the pig calmer and more lovable. |
| 3 | Add a 100ms eye/ear anticipation just before Act 1. | Turns waiting into commitment. |
| 4 | Change prompt from "Hold steady..." to "Hold still... pig is watching." | Makes the action emotional, not technical. |
| 5 | Let the pig look toward camera/player at least once around 2s. | Builds care before danger. |

---

## Act Review - Act 1: Approach

### Current Feel

Act 1 should be the first moment where the phone stops feeling like a phone and starts feeling like a board. It is currently the highest-risk act for confusion because the prompt says "PUMP L <-> R," but the conductor's gesture-family resolver classifies by intensity and duration, not actual roll/lean shape.

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 5 | It should build speed, but the camera is mostly static. |
| Satisfying | 5 | Lean animation maps to rhythm, but may not line up with input. |
| Funny | 5 | The pig leaning can be funny if readable. |
| Readable | 5 | "Pump" is ambiguous for first-time players. |
| Responsive | 4 | The visual lean is procedural, but motion recognition may reject real pump attempts. |
| Memorable | 4 | It is a setup beat, not yet a story moment. |

### Strengths

- 15-degree body lean is readable.
- Tail follows lean, giving secondary motion.
- Audio intensity rises from Act 0.

### Weaknesses

- Pure sine lean can feel automatic rather than player-driven.
- Static camera undercuts the feeling of rolling speed.
- The 8-second duration is long if the player completes one gesture early.
- Wrong-motion feedback may contradict the player's body experience.

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Add a 2-4 frame tail delay behind body lean. | Makes motion organic instead of sine-wave mechanical. |
| 2 | Add tiny camera sway or lateral nudge synced around 0.75Hz. | Makes the phone feel like a board. |
| 3 | Rename prompt to "Lean left - right." | Reduces ambiguity. |
| 4 | Add a small pig head glance in the lean direction within 100ms. | Gives immediate feedback before body catches up. |
| 5 | Soften wrong-motion hint to "Try a bigger left-right lean." | Encourages instead of scolding. |

---

## Act Review - Act 5: Pop

### Current Feel

This is one of the strongest beats. A hard cut to wide shot plus a squash/stretch launch is exactly the kind of decisive punctuation StuntPig needs. If the phone motion reads, this is where players first smile.

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 8 | Hard cut plus launch squash sells the jump. |
| Satisfying | 7 | Pop maps cleanly to a snappy motion. |
| Funny | 7 | Tiny pig launching in a wide shot is inherently funny. |
| Readable | 8 | "POP!" is clear. |
| Responsive | 7 | Event-to-animation is immediate. |
| Memorable | 8 | This is likely the first clip players remember. |

### Strengths

- Hard cut creates impact.
- Squash to stretch communicates launch clearly.
- Wide framing gives the pig air and silhouette.
- Pop is a simple verb players understand.

### Weaknesses

- Phase squash (0.22s) and act-specific squash (0.35s) can double-hit the same idea.
- Tail spin at 1080 degrees/second is likely invisible.
- No micro-hold on the apex; player may miss the funniest silhouette.

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Make Act 5 launch squash faster, around 0.24-0.28s. | Pop should be snappy, not gummy. |
| 2 | Add a 90-150ms camera/pose hold at the first airborne silhouette. | Lets the laugh land. |
| 3 | Reduce tail spin to a visible 420-500rpm or add a slower first sweep. | Makes the gag readable. |
| 4 | Make the StuntStart squash smaller than the Act 5 squash. | Avoids duplicate rubber feeling. |
| 5 | Add a 40-80ms audio crack accent on launch. | Punctuates the physical snap. |

---

## Act Review - Act 6: Flip

### Current Feel

Act 6 is the hero moment. The quarter orbit, wrist roll, tail helicopter, and max audio intensity are exactly where StuntPig can become memorable. The danger is visual noise and duration fatigue.

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 8 | Orbit plus flip is the most cinematic beat. |
| Satisfying | 6 | Strong if motion reads; weak if classifier rejects the roll. |
| Funny | 7 | Tail helicopter is a good gag. |
| Readable | 6 | Board/flip readability is limited by placeholder pig and no board. |
| Responsive | 6 | Gesture progress affects spin/tail, but response quality depends on motion recognition. |
| Memorable | 8 | This is the signature spectacle beat. |

### Strengths

- The only orbit in the run feels special.
- Tail RPM jump is a strong comedy signal.
- Max audio intensity matches the trick climax.
- Camera duration of 4s inside an 8s act gives spectacle time.

### Weaknesses

- Head oscillation at 8Hz and 25 degrees may be too frantic.
- Tail jumps binary from 60 to 600rpm, which may read as noise.
- The 8-second act may continue after the satisfying flip moment is over.
- Missing catch/aim camera beats after Act 6 weaken the Hope portion of the arc.

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Reduce head shake to 5-6Hz or reduce angle to 14-18 degrees. | Keeps comedy readable. |
| 2 | Ramp tail from 60 to 420-500rpm over 0.25s instead of hard jump. | Makes panic feel physical. |
| 3 | Shorten blend into orbit to 0.3-0.35s. | Hero shot arrives with confidence. |
| 4 | Ease orbit faster in first second, slower in final second. | Feels cinematic, not mechanical. |
| 5 | Restore close/POV camera transition beats after Act 6 while keeping HUD hidden. | Rebuilds Hope before landing. |

---

## Act Review - Act 9: Land

### Current Feel

Act 9 should be the emotional climax: terror into relief. It has the right ingredients: low camera, impact shake, 70% squash, and lucky-save support. The main weakness is symmetry and waiting. A 0.35s squash inside an 8-second act can feel like one good hit followed by dead time.

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 7 | The low impact camera creates stakes. |
| Satisfying | 6 | Squash is strong, but recovery is too quick and symmetrical. |
| Funny | 6 | Pancake/lucky potential is high; normal landing less funny. |
| Readable | 7 | "BEND!" is clear. |
| Responsive | 5 | Absorb may classify as Hold depending on motion data. |
| Memorable | 7 | Lucky save can become the brand moment. |

### Strengths

- 70% body squash is bold and readable.
- Impact shake now routes from shot definition.
- Low camera creates consequence.
- Lucky signature camera can create disbelief and laughter.

### Weaknesses

- Impact needs a tiny pause before the hit.
- Recovery from squash is too even; real impact needs shock, hold, rebound.
- 8 seconds is long after impact if no new emotional beat fills it.
- Absorb input may not be recognized as distinct from generic Hold.

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Add an 80-120ms pre-impact visual/audio hold. | Makes the hit heavier and funnier. |
| 2 | Keep squash compressed for 2-4 frames before recovery. | Sells impact. |
| 3 | Make recovery slower than compression, around 0.45-0.5s total. | Feels like weight, not a bounce UI. |
| 4 | Front-load shake: biggest first 80ms, decay by 0.35s. | More impact, less vibration. |
| 5 | Change prompt to "BEND on landing!" | Adds timing context. |

---

## Act Review - Act 10: Celebrate

### Current Feel

Act 10 is emotionally right but too front-loaded. The pig hops, spins, bows, and perks ears, but the final visible character beat is around 3.7 seconds in an 8-second act. The player may want Again before the game offers it.

### Scores

| Attribute | Score | Notes |
|---|---:|---|
| Exciting | 6 | It is payoff, not challenge. |
| Satisfying | 7 | Crane and hop sell success. |
| Funny | 6 | Bow and ear perk are charming but brief. |
| Readable | 8 | "LANDED!" is obvious. |
| Responsive | 5 | Player has little to do here. |
| Memorable | 7 | Crane-wide victory can be a poster moment. |

### Strengths

- Crane up gives victory scale.
- Hop, spin, bow, and flash create celebration texture.
- Again appears naturally after completion.

### Weaknesses

- Celebration tail is too long after last character beat.
- Ear perk is late but tiny.
- Again appears after Act 10 completes plus delay, so the player may wait too long.
- Audio intensity drops to 0.6, which may underplay victory.

### Micro Improvements

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Move ear perk earlier to around 0.8-1.0s. | Pig looks delighted when player feels success. |
| 2 | Move bow to 2.6-3.0s and hold it 0.4s. | Makes the bow readable. |
| 3 | Add a tiny late ear twitch or player look around 5.5s. | Fills the long celebration tail. |
| 4 | Show Again earlier or reduce success delay if Act 10 remains 8s. | Protects replay impulse. |
| 5 | Slightly raise celebration audio intensity or add a short sting. | Makes success feel less polite. |

---

## Pig Performance Review

### Does the Pig Steal the Show?

Not yet, but it can.

The pig currently reads as alive and cute, but not consistently as a brave performer with thoughts. Most of its behavior comes from clean sine waves and timed transforms. The player will see a funny animated object. The next step is to make them see a little animal trying its best.

### What Works

- Breathing, head sway, and ear flutter prevent statue feel.
- Hoof tap is the right kind of character detail.
- Tail helicopter is the strongest comedy body-part idea.
- Landing squash makes the pig physically vulnerable.
- Victory hop/bow gives optimism.

### What Is Missing

- Eye contact during Act 0 and Act 10.
- Asymmetry: one ear late, one leg trembling, one tiny recovery wobble.
- Hesitation before danger: tiny holds make bravery visible.
- Recovery after impact: the pig should process the scare for a beat.
- Post-fail reassurance: the pig should look okay and eager before Again.

### Would Players Care If The Pig Wiped Out?

Some will, but not enough yet. They will laugh at a pancaked pig if the timing is good. They will care about the pig when it looks at them, hesitates, tries, fails, and then signals "I'm okay, let's go again." The current implementation has pieces of that but not the full emotional chain.

---

## Camera Feel Review

The camera is currently the strongest feel layer. It has a real emotional vocabulary: hero, low track, wide pop, orbit, impact, crane, lucky signature. It can make the stunt feel bigger.

The biggest camera problem is connective tissue. The hidden placeholder acts were supposed to carry balance, speed, crouch, catch, and aim shot beats. If those camera transitions are skipped, the stunt becomes a sequence of only six emotional beats instead of a continuous performance.

### Camera Micro Priorities

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Let placeholder acts still drive camera while hiding HUD/input. | Restores flow without exposing fake acts. |
| 2 | Add pre-impact hold before Act 9 shake. | Builds tension. |
| 3 | Make Act 1 camera sway slightly. | Creates roll-in momentum. |
| 4 | Hold Act 5 airborne silhouette 90-150ms. | Lets pop read as a gag. |
| 5 | Extend Lucky freeze from 0.133s to 0.18-0.22s. | Makes disbelief visible. |

---

## Audio Feel Review

Audio is functional but probably not fun yet. Procedural tones and sweeps are useful for proving routing, but they risk sounding like debug instruments. The fastest improvement is not new soundtrack content. It is timing: small accents, short silence, and stronger hits.

### Audio Micro Priorities

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Duck music 100ms before Act 9 impact, then restore on hit. | Silence makes impact funny. |
| 2 | Add 40-80ms act-enter stings for Pop, Flip, Land, Celebrate. | Punctuates emotional beats. |
| 3 | Raise Act 10 success sting/intensity briefly above 0.6. | Makes victory less polite. |
| 4 | Add small pump ticks in Act 1 if available from existing audio routing. | Gives rhythm without new UI. |
| 5 | Make Lucky Save gasp/sting timing match freeze. | Sells disbelief. |

---

## Motion Feel Review

The phone does not yet reliably disappear. The fantasy is correct, but the implementation still risks feeling like a sensor because the current `ResolveMotionFamilyFromGesture` is very coarse:

- High intensity and duration under 0.4s becomes Pop.
- Medium intensity and duration under 0.8s becomes Flip.
- Everything else becomes Hold.

That means Lean/Pump/Absorb/Celebrate can be structurally hard to classify from the generic event fields unless earlier systems already encode those differences elsewhere. This will show up as first-time players saying, "I did it, but it did not read it."

### Motion Micro Priorities

| Rank | Improvement | Why |
|---:|---|---|
| 1 | Make wrong-motion hints describe correction, not classifier result. | Protects trust. |
| 2 | Bias Act 1 feedback toward "bigger left-right lean" instead of rejection. | Reduces early frustration. |
| 3 | Add clearer timing words to Act 9: "BEND on landing." | Absorb needs timing context. |
| 4 | Hide developer terms "Confidence" and "Quality" in first-time flow if possible. | Keeps player in performance fantasy. |
| 5 | Prefer partial encouragement on ambiguous input. | Keeps Again impulse alive. |

---

## The Again Analysis

### Would I Immediately Press Again?

After a funny fail or a lucky save: yes.

After a clean full success: probably once or twice.

After an unclear Act 1 or Act 9 rejection: no.

### Why People Will Press Again

- They almost landed Act 9.
- The pig pancaked or tail-helicoptered and made them laugh.
- The orbit made the trick feel bigger than the prototype art.
- The Again button is obvious and direct.
- The pig looks resilient instead of injured.

### Why People Will Not Press Again

- They did not understand Pump.
- They did not understand why Bend failed.
- The intro took too long.
- The celebration took too long before Again.
- The HUD felt like debug telemetry instead of a performance.
- The phone felt like a classifier target, not a board.

### Again Timing Prediction

| Outcome | Press Again Likelihood | Reason |
|---|---|---|
| Fail Act 1 | Low-medium | Too early, likely confusing. |
| Fail Act 5 | Medium | Pop fail can be funny and quick. |
| Fail Act 6 | Medium-high | Player understands they need a bigger flip. |
| Fail Act 9 | High if funny, low if unclear | Landing is emotionally loaded. |
| Lucky Save | Very high | This is the best "one more try" trigger. |
| Clean Success | Medium-high | Depends on whether Again appears before celebration energy fades. |

---

## First Phone Playtest Prediction

### First Five Observations Real Players Will Make

1. **They will smile at the pig before understanding the controls.**
Evidence: primitive pink pig, breathing, hoof tap, ears, broad comedy premise.

2. **They will ask or silently wonder what "PUMP L <-> R" means.**
Evidence: prompt is abstract, and "pump" can mean shake, tilt, push, or bounce.

3. **They will overperform Pop and Flip.**
Evidence: POP and Flip are exciting words, while motion prompts do not clearly limit amplitude.

4. **They will laugh if they see a strong Act 5/6/9 physical gag.**
Evidence: squash/stretch, hard cut, orbit, tail helicopter, impact camera.

5. **They will hesitate at Again if the result/celebration timing feels finished before the button appears.**
Evidence: Act 10 is 8 seconds, visible beats mostly done by 3.7s, Again delay follows stunt completion.

### Where They Will Smile

- Act 0 hoof tap if visible.
- Act 5 pop wide shot.
- Act 6 tail helicopter/orbit.
- Act 10 bow/hop.

### Where They Will Laugh

- Weak pop or chaotic flip.
- Lucky Save, if the freeze holds long enough.
- Any fail where the pig looks at the player afterward.

### Where They Will Get Confused

- Act 1 prompt.
- Wrong-motion hints that do not match their felt motion.
- Act 9 timing if Bend is not tied clearly to landing moment.
- Confidence/Quality HUD text.

### Where They Will Quit

- After two early Act 1 failures.
- After a landing fail they do not understand.
- During a long Act 10/result wait if Again is not visible.

### Where They Will Press Again

- Immediately after a funny fail with a clear cause.
- Immediately after a Lucky Save.
- After a 4-star/near-clean success if score/star feedback is clear.

---

## Top 25 Micro Improvements

Ranked by impact on fun, not engineering effort. All are intended as sub-day tuning/refinement items.

| Rank | Micro Improvement | Impact |
|---:|---|---|
| 1 | Let placeholder acts still drive camera while remaining hidden from HUD/input. | Restores emotional connective tissue. |
| 2 | Add a visible Act 0 countdown or repeated hoof/eye beats across the 5-second hold. | Prevents first-run dead air. |
| 3 | Change Act 1 prompt to "Lean left - right" or "Rock left - right." | Reduces first major confusion. |
| 4 | Add 2-4 frame tail delay on Act 1 lean. | Makes pig feel organic. |
| 5 | Add subtle Act 1 camera sway at pump rhythm. | Makes phone feel like board. |
| 6 | Hold Act 5 airborne silhouette for 90-150ms. | Lets the first big gag land. |
| 7 | Make Act 5 launch squash faster, around 0.24-0.28s. | Pop feels snappier. |
| 8 | Reduce or ramp Act 6 tail speed instead of instant 600rpm. | Keeps comedy readable. |
| 9 | Reduce Act 6 head shake frequency or angle. | Prevents visual noise. |
| 10 | Add 80-120ms pre-impact hold before Act 9 squash/shake. | Makes landing heavier and funnier. |
| 11 | Hold Act 9 squash for 2-4 frames before recovery. | Sells weight. |
| 12 | Make Act 9 recovery slower than compression. | Gives physical consequence. |
| 13 | Change Act 9 prompt to "BEND on landing!" | Adds timing clarity. |
| 14 | Front-load impact shake into first 80ms. | More punch, less buzz. |
| 15 | Move Act 10 ear perk to 0.8-1.0s. | Pig shares delight immediately. |
| 16 | Hold Act 10 bow for at least 0.4s. | Makes the bow readable. |
| 17 | Add a late Act 10 player-look/ear twitch around 5.5s. | Fills celebration tail. |
| 18 | Show Again earlier or show "Again in 2...1..." during delay. | Protects replay impulse. |
| 19 | Slow idle breath to 1.2-1.4Hz. | Makes pig calmer and cuter. |
| 20 | Offset head sway from breath by 0.08-0.15s. | Removes synchronized sine-wave feel. |
| 21 | Add audio duck 100ms before landing impact. | Silence sells comedy. |
| 22 | Add short audio stings for Pop, Flip, Land, Celebrate. | Gives emotional punctuation. |
| 23 | Extend Lucky freeze from 0.133s to 0.18-0.22s. | Makes disbelief readable. |
| 24 | Rename "Confidence" and "Quality" to less technical words or hide them in first-time mode. | Keeps fantasy intact. |
| 25 | Make wrong-motion hints corrective: "Bigger lean," "Quicker snap," "Dip on landing." | Prevents player distrust. |

---

## What Not To Do Yet

- Do not add progression.
- Do not add leaderboards.
- Do not add new stunt disciplines.
- Do not add GPS.
- Do not add a checkpoint system before seeing real player behavior.
- Do not make the HUD more complex.
- Do not solve fun with more content.

The prototype needs better seconds, not more systems.

---

## Final Recommendation

**READY FOR INTERNAL PHONE PLAYTEST**

### Gameplay Reasoning

The current build has enough emotional and physical material to learn from real players. The pig is visible, the stunt has a beginning/middle/end, the camera has peak moments, and Again exists. Internal testing should now answer whether the pig connection and motion fantasy survive first contact with human hands.

It is not ready for external playtest because the first-time motion language is still fragile. Act 1 and Act 9 can easily feel like sensor tests. The celebration and Again timing may also leak momentum. These are exactly the kinds of issues internal phone playtest should expose.

### The One Sentence Verdict

StuntPig is not yet "I can't stop," but it is close enough to "wait, let me try that pig again" to put in real hands.
