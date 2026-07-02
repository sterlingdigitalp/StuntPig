# StuntPig Playtest Protocol v1

**Role:** Founding Playtest Builder  
**Stunt:** Skateboard Kickflip (`STUNT_KICKFLIP_01`)  
**Core Question:** Can one stunt make people instinctively press **AGAIN** without being told?  
**Exit KPI:** 7 of 10 people press Again 10+ times within 15 minutes without prompting.

---

## 1. Guiding Philosophy

### 1.1 The Purpose Is Not to Validate Code

Analytics tell you what happened. Telemetry tells you when. A/B tests tell you which. None of them tell you **why** someone pressed Again.

This playtest exists to discover whether StuntPig is **fun**. Fun is not a number. Fun is not a retention curve. Fun is the moment a person who has never seen the game looks at the pig, tilts the phone, fails spectacularly, laughs, and immediately presses **AGAIN** without being asked.

### 1.2 Watch What They Do, Not What They Say

People are terrible at explaining their own behavior. They will say "I pressed Again because I wanted a better score" when the real reason was "the pig's panicked face made me laugh and I wanted to see it again."

The observation sheet captures what the observer sees. The interview captures what the player believes. The gap between them is where the truth lives.

### 1.3 One Question, Ten Answers

Never ask:
> "Did you like it?"

Always discover:
> "What made you press Again?"

Every person will give a different answer. That collection of answers is the foundation document for the entire game.

### 1.4 Protect Against Confirmation Bias

The design team believes the stunt is fun. That belief is a liability. Every playtest session must be structured to **disprove** the hypothesis, not confirm it. If the observer finds themselves defending the game in their notes, they have failed.

---

## 2. Phase 1: The Silent Test

### 2.1 Setup

| Element | Specification |
|---------|---------------|
| Device | iOS or Android phone with prototype build installed |
| Build config | Motion Provider Mode = Auto, HUD Controller Mode = Pig |
| Environment | Quiet room, seated at a table or comfortable chair |
| Lighting | Normal indoor lighting, no glare on screen |
| Recording | Video camera on a tripod, capturing player's hands, face, and phone screen |
| Observer position | Behind and to the side — visible but not in the player's direct line of sight |
| Session duration | 10 minutes max — timer starts when phone is handed over |
| Participants per session | 1 |

### 2.2 The Script

The observer says exactly:

> "Try this."

Then hands the phone to the participant.

That is the entire script for Phase 1.

### 2.3 During the Session: Do Nothing

| DO | DO NOT |
|----|--------|
| Observe silently | Explain controls |
| Take notes | Answer questions |
| Record video | Coach, encourage, or react |
| Note the timestamp of events | Interrupt the flow |
| Capture exact player quotes | Smile, nod, or give nonverbal feedback |

If the player asks a question:
- If they ask "what do I do?": remain silent for 3 seconds. If they persist, say "just try things."
- If they ask "is this right?": remain silent. Do not validate or correct.
- If they ask "can I try again?": remain silent. Do not answer. Let them discover the Again button on their own.
- If they ask about technical issues (crash, freeze): say "thank you for telling me" and note it. Do not fix during the session.

### 2.4 When to End Phase 1

End the session when:
- 10 minutes have elapsed, OR
- The player puts the phone down voluntarily and does not pick it up for 30 seconds, OR
- The player explicitly says "I'm done" or "I don't want to play anymore."

Do **not** end the session if the player is in a flow state beyond 10 minutes. Let them finish their current attempt, then gently take the phone.

---

## 3. Observation Framework

### 3.1 What to Watch For

| Signal | What it looks like | What it means |
|--------|-------------------|---------------|
| **Confusion** | Head tilt, furrowed brow, repeated same motion, looking at phone from different angle | The game's communication is failing |
| **Laughter** | Audible laugh, chuckle, snort | Comedy timing is working — note *what* caused it |
| **Smiles** | Smile, grin, smirk (not laughing) | Enjoyment, satisfaction, warmth toward the pig |
| **Surprise** | Eyes widen, mouth opens, sharp inhale, phone jolt | Unexpected outcome — lucky save, sudden fail |
| **Frustration** | Sigh, eye roll, muttered complaint, tense grip | The challenge feels unfair or unclear |
| **Curiosity** | Leaning in, examining the pig, trying different motions | Engagement with the system — good sign |
| **Again press** | Thumb moves to the bottom of the screen unprompted | The core loop is working |
| **Physical posture** | Leaning forward (engaged), leaning back (bored), tensing (stressed), relaxing (comfortable) | Emotional state readable through body |
| **Grip changes** | Tightening grip (tension), loosening grip (relief), shifting grip (discomfort), two-hand to one-hand (confidence) | Physical comfort with controls |
| **Comments** | Any spoken words, muttered, exclaimed, whispered | Capture verbatim |

### 3.2 Timing Signals

Record the **timestamp** (MM:SS relative to session start) of each observed signal. This creates a timeline the team can overlay with game state data.

### 3.3 The 12-Second Rule

If the player goes 12 seconds without any observable emotional signal (no smile, no frown, no laugh, no confusion, no vocal), note it. Silence is a signal. The game has lost their attention.

---

## 4. Observation Sheets

### 4.1 Per-Session Observation Sheet (Printable)

```
╔══════════════════════════════════════════════════════════╗
║              STUNTPIG PLAYTEST OBSERVATION              ║
║                    Session # ____                        ║
╠══════════════════════════════════════════════════════════╣
║ Participant ID: ___________  Date: ___________           ║
║ Observer: ________________  Build: ___________           ║
║ Device: __________________  Start time: ________        ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  TIMELINE                                                ║
║  ──────────────────────────────────────────────────────  ║
║  MM:SS │ Signal │ Detail                                ║
║  ──────│────────│────────────────────────────────────── ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║  ____:__│ ________ │ __________________________________  ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  FIRSTS                                                  ║
║  ──────────────────────────────────────────────────────  ║
║  Time to first smile:      ______ (MM:SS)                ║
║  Time to first laugh:      ______ (MM:SS)                ║
║  Time to first "Again":    ______ (MM:SS)                ║
║  Time to first vocal:      ______ (MM:SS)                ║
║  Time to first confusion:  ______ (MM:SS)                ║
║  Time to phone-down:       ______ (MM:SS)                ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  AGAIN TRACKING                                          ║
║  ──────────────────────────────────────────────────────  ║
║  Total Again presses:      ______                        ║
║  Voluntary (unprompted):   ______                        ║
║  After prompting:          ______                        ║
║  Time between attempts:    __, __, __, __, __ (seconds)  ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  PHYSICAL OBSERVATIONS                                   ║
║  ──────────────────────────────────────────────────────  ║
║  Starting grip:  Loose / Normal / Tight                  ║
║  Grip changes:   ____________________________________   ║
║  Posture arc:    ____________________________________   ║
║  Phone movement: Small / Moderate / Wild                 ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  VERBATIM QUOTES                                         ║
║  ──────────────────────────────────────────────────────  ║
║  ____:__ "____________________________________________" ║
║  ____:__ "____________________________________________" ║
║  ____:__ "____________________________________________" ║
║  ____:__ "____________________________________________" ║
║  ____:__ "____________________________________________" ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  SILENT PERIODS (12+ seconds, no observable signal)      ║
║  ──────────────────────────────────────────────────────  ║
║  ____:__–____:__  Duration: ___s                         ║
║  ____:__–____:__  Duration: ___s                         ║
║  ____:__–____:__  Duration: ___s                         ║
║                                                          ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  SESSION SUMMARY                                         ║
║  ──────────────────────────────────────────────────────  ║
║  Player handed phone to someone else?   Yes / No         ║
║  Player asked "can I try again?"         Yes / No        ║
║  Player asked for help?                  Yes / No        ║
║  Player completed a full stunt?          Yes / No        ║
║  Player got a Lucky Save?                Yes / No        ║
║  Player landed a 5-star run?             Yes / No        ║
║                                                          ║
╚══════════════════════════════════════════════════════════╝
```

### 4.2 Per-Attempt Tracking Sheet (Printable — Use One Per Attempt)

```
╔══════════════════════════════════════════════════════════╗
║           STUNTPIG ATTEMPT TRACKING                      ║
║              Attempt # ____  Session # ____              ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  Attempt start time:  _____:_____ (MM:SS)                ║
║  Attempt end time:    _____:_____ (MM:SS)                ║
║  Duration:            _____ seconds                      ║
║                                                          ║
║  HIGHEST ACT REACHED:  (circle)                          ║
║    0   1   2   3   4   5   6   7   8   9   10            ║
║                                                          ║
║  FAILURE REASON (if applicable):                         ║
║    False Start / Dead Roll / Rail Bite / Soft Lip        ║
║    Premature Pop / Belly Flop / Half Flip / Overflip     ║
║    Missed Catch / Wrong Foot / Pancake / Collapsing Pig ║
║    Other: _________________________________              ║
║                                                          ║
║  RECOVERY:                                               ║
║    None / Recovery Pump / Saved Lean / Ugly Catch        ║
║    Survival Stance / Lucky Save / Hero Adjustment        ║
║                                                          ║
║  OUTCOME:   Fail / Lucky Save / Landed                   ║
║  STAR RATING (if landed):  ★  ★★  ★★★  ★★★★  ★★★★★     ║
║                                                          ║
║  PLAYER PRESSED AGAIN?  Yes / No / Automatically         ║
║  Time since last attempt: _____ seconds                  ║
║                                                          ║
║  DOMINANT EMOTION (circle one):                          ║
║  Confused  Frustrated  Neutral  Amused  Excited  Proud   ║
║  Surprised  Determined  Bored  Other: ___________        ║
║                                                          ║
║  NOTES:                                                  ║
║  ______________________________________________________  ║
║  ______________________________________________________  ║
║  ______________________________________________________  ║
║                                                          ║
╚══════════════════════════════════════════════════════════╝
```

### 4.3 Post-Session Summary Sheet (Printable)

```
╔══════════════════════════════════════════════════════════╗
║           STUNTPIG POST-SESSION SUMMARY                  ║
║                    Session # ____                        ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  TOTAL ATTEMPTS:     ______                              ║
║  TOTAL AGAIN PRESSES: ______                             ║
║  AGAIN RATE:         ______ / total attempts             ║
║                                                          ║
║  MOST COMMON FAILURE: ________________________________  ║
║  MOST COMMON RECOVERY: ________________________________ ║
║  HIGHEST ACT REACHED (any attempt): __                   ║
║                                                          ║
║  BEHAVIORAL SUMMARY                                      ║
║  ──────────────────────────────────────────────────────  ║
║  Did the player figure out the controls alone?  Y / N   ║
║  Did the player develop a strategy?             Y / N   ║
║  Did the player talk to the pig?                Y / N   ║
║  Did the player anthropomorphize the pig?       Y / N   ║
║  Did the player get frustrated with controls?   Y / N   ║
║  Did the player laugh at failures?              Y / N   ║
║  Did the player celebrate successes?            Y / N   ║
║                                                          ║
║  FUN SIGNALS (check all observed):                       ║
║  ☐ Spontaneous laughter                                  ║
║  ☐ Verbal excitement ("YES!", "NO!", "OH!")              ║
║  ☐ Handed phone to someone else                          ║
║  ☐ Repeated same motion to see pig reaction              ║
║  ☐ Commented on the pig's personality                    ║
║  ☐ Said "one more try" unprompted                        ║
║  ☐ Physical celebration (fist pump, lean back)           ║
║  ☐ Expressed empathy for the pig ("poor pig")            ║
║                                                          ║
╚══════════════════════════════════════════════════════════╝
```

---

## 5. Interview Guide

### 5.1 Rules

| DO | DO NOT |
|----|--------|
| Ask open-ended questions | Ask yes/no questions |
| Ask about specific moments you observed | Ask "did you like it?" |
| Let silence hang — they will fill it | Lead the witness |
| Ask "what was happening when ___?" | Suggest what they should have felt |
| End by asking what they would tell a friend | Ask for feature requests |

### 5.2 Post-Session Interview Protocol

Transition from play to interview naturally:

> "Thank you. I'm going to ask you a few questions about what that was like. There are no wrong answers — I'm trying to understand what you experienced."

**Phase 1: Free Recall (2 minutes)**

> "Tell me about what just happened. Start wherever you want."

Allow unstructured narration. Do not interrupt. Take notes. The player's first words out of their mouth are the most honest signal they will give.

**Phase 2: Specific Moments (5 minutes)**

Pick 3–4 moments from your observation timeline and ask about each:

> "I noticed at [MM:SS] you [did specific thing / made a specific face / said a specific thing]. What was happening there?"

Examples:
- "I noticed at 1:30 you laughed. What was happening?"
- "I noticed at 3:15 you tilted your head and looked confused. What was going through your mind?"
- "I noticed at 5:45 you pressed Again very quickly. What made you want to try again right then?"

**Phase 3: The Core Question (2 minutes)**

> "Was there a moment where you stopped thinking about the controls and just reacted?"

Wait. Let them think.

> "Was there a moment where you started caring about what happened to the pig?"

Wait. Let them think.

> "What made you press Again?"

Ask this even if they only pressed Again once. Even if they never pressed Again. The answer to this question — in every form — is the foundation of StuntPig.

**Phase 4: Difficulty and Clarity (2 minutes)**

> "What was the hardest part?"

> "What was the clearest part?"

> "Was there a moment where you knew exactly what you did wrong?"

**Phase 5: The Pig (1 minute)**

> "What did you think of the pig?"

Do not prompt further. Let them answer. The words they choose (cute, annoying, funny, stupid, lovable, scary) tell you everything about the character's emotional impact.

**Phase 6: Close (1 minute)**

> "If you had to describe this to a friend in one sentence, what would you say?"

This is the most important question. Their answer is the game's elevator pitch — or its epitaph.

---

## 6. Bug Report Template

### 6.1 Bug Categories — Never Mix

Bug reports must be categorized into exactly one of these types:

| Category | Label | Examples |
|----------|-------|----------|
| Engineering | `[ENG]` | Crash, freeze, black screen, input not registering, audio crackling, performance drop |
| Gameplay confusion | `[GP]` | Player didn't understand what to do, didn't see the prompt, didn't know they failed |
| Animation | `[ANIM]` | Pig clipped through board, stuck in pose, transition looked wrong, response felt delayed |
| Motion | `[MOTION]` | Gesture not detected, false positive, threshold felt wrong, calibration failed |
| Camera | `[CAM]` | Disorienting cut, view blocked, motion sickness, wrong framing |
| UI | `[UI]` | Buttons unreadable, text too small, element off-screen, touch target wrong size |
| Fun | `[FUN]` | Player looked bored, didn't laugh at fail, didn't press Again, put phone down |

### 6.2 Bug Report Form (Printable)

```
╔══════════════════════════════════════════════════════════╗
║                 STUNTPIG BUG REPORT                      ║
║                    Bug # ____                            ║
╠══════════════════════════════════════════════════════════╣
║                                                          ║
║  TYPE:  ENG / GP / ANIM / MOTION / CAM / UI / FUN       ║
║  SEVERITY:  Critical / Major / Minor / Observation       ║
║  SESSION: #____  ATTEMPT: #____  TIMESTAMP: MM:SS       ║
║                                                          ║
║  WHAT HAPPENED:                                          ║
║  ______________________________________________________  ║
║  ______________________________________________________  ║
║                                                          ║
║  WHAT THE PLAYER DID:                                    ║
║  ______________________________________________________  ║
║                                                          ║
║  WHAT THE PLAYER SAID (verbatim):                        ║
║  "____________________________________________________" ║
║                                                          ║
║  WHAT WAS EXPECTED:                                      ║
║  ______________________________________________________  ║
║                                                          ║
║  PLAYER EMOTION AT MOMENT:                               ║
║  ______________________________________________________  ║
║                                                          ║
║  REPRODUCIBLE?  Yes / No / Unknown                       ║
║  REPRO STEPS (if known):                                 ║
║  1. _________________________________________________    ║
║  2. _________________________________________________    ║
║  3. _________________________________________________    ║
║                                                          ║
╚══════════════════════════════════════════════════════════╝
```

### 6.3 Bug Triage Rules

| Severity | Definition | Response |
|----------|------------|----------|
| Critical | Session cannot complete, game crashes, input stops working | Fix before next playtest session |
| Major | Player cannot understand or complete a core action | Fix before next playtest round |
| Minor | Player can complete the stunt but the experience is degraded | Log, fix in current sprint |
| Observation | Not a bug but a notable player behavior or reaction | Discuss in team review, may not need fixing |

### 6.4 The Fun Bug Special Case

`[FUN]` bugs are **not bugs**. They are signals that a design assumption is wrong.

If three separate players show the same `[FUN]` signal (bored at the same act, confused by the same prompt, didn't laugh at the same fail), treat it with the same urgency as a Critical `[ENG]` bug. The game's core loop is breaking.

---

## 7. Prioritization Framework

### 7.1 How to Interpret Feedback

| Scenario | Frequency | What it means | Action |
|----------|-----------|---------------|--------|
| One player crashes | 1/10 | Device or build issue | Engineering investigates |
| Five players laugh at the same fail | 5/10 | Comedy beat is working | Protect it, do not change |
| One player can't understand Act 5 Pop | 1/10 | Individual learning style | Log, monitor in next round |
| Five players can't understand Act 5 Pop | 5/10 | Design failure | Redesign Pop feedback immediately |
| One player doesn't press Again | 1/10 | Individual preference | Ignore |
| Seven players don't press Again | 7/10 | Core loop is broken | Stop, restructure, retest |
| Players invent their own strategies | Any | System has depth | Document, may inform design |
| Players talk to the pig | Any | Character connection | The pig is working |

### 7.2 Priority Matrix

```
                       ┌─────────────────────────────────────┐
                       │         FREQUENCY                    │
                       │    Low              High             │
                       │  (1-2 players)    (5+ players)       │
            ┌──────────┼──────────────────┬──────────────────┤
            │  High    │ Individual issue │ SYSTEMIC PROBLEM │
            │ (fun     │ Fix if easy      │ Fix immediately   │
            │  broken) │ Log otherwise    │ Redesign may be   │
            │          │                  │ needed            │
  SEVERITY  ├──────────┼──────────────────┼──────────────────┤
            │  Low     │ Noise            │ PATTERN ALERT    │
            │ (minor   │ Ignore           │ Watch, may become │
            │  friction)│                  │ systemic          │
            └──────────┴──────────────────┴──────────────────┘
```

### 7.3 The Three-Player Rule

If three consecutive players exhibit the same unexpected behavior or reaction, it is no longer an outlier. It is a pattern. Stop assuming it will fix itself and investigate.

Examples:
- Three players press Again before the result card finishes → Again button needs to appear faster
- Three players don't understand what Motion Crouch means → prompt text is wrong
- Three players laugh at the Pancake fail → that animation is a keeper

### 7.4 The One-Player Rule Exception

If one player says something that surprises you, write it down. If the same surprise comes up in the next session, it graduates to the Three-Player Rule. Sometimes one player articulates what ten others felt but couldn't express.

---

## 8. Decision Tree

```
START: Player receives phone.
│
├── Player asks "what do I do?"
│   └── Observer says nothing → wait 3s
│       ├── Player figures it out → note discovery time
│       └── Player asks again → "just try things" → note
│
├── Player completes first attempt
│   ├── Presses Again immediately (≤2s) → STRONG SIGNAL
│   ├── Presses Again after hesitation (2-10s) → SIGNAL
│   ├── Presses Again after 10s+ → WEAK SIGNAL
│   └── Does not press Again → COUNTER-SIGNAL → why?
│
├── Player's first attempt outcome
│   ├── Success → were they surprised? happy? confused?
│   ├── Lucky Save → did they laugh? did they understand?
│   └── Fail → what act? what was their reaction?
│       ├── Laughed → keep fail animation
│       ├── Frustrated → is the fail fair? readable?
│       └── Confused → does the fail teach?
│
├── Player behavior during session
│   ├── Increasing engagement (leaning in, faster Again) → GAME IS WORKING
│   ├── Flat engagement (steady pace, neutral affect) → IS IT FUN?
│   └── Decreasing engagement (longer pauses, looking away) → GAME IS LOSING THEM
│       ├── When did the decline start? → note act timestamp
│       └── What happened right before? → note event
│
├── Player ends session
│   ├── Naturally (put phone down, satisfied) → what was the last thing they did?
│   ├── Frustrated (sigh, put down abruptly) → what was the breaking point?
│   └── Interrupted (10 minutes elapsed, still engaged) → EXTENDED SESSION — strong signal
│
└── After interview
    ├── Answers core question clearly ("I pressed Again because...")
    │   → Key insight document
    ├── Struggles to answer core question
    │   → The Again impulse may be pre-conscious — look at behavioral data
    └── Answers are about score/stars, not the pig
        → The emotional connection may not be forming
```

### 8.1 Decision Tree for Session Count

```
AFTER 5 SESSIONS:
│
├── 4+ players pressed Again 10+ times
│   → The core loop works. Continue Phase 1, expand to 15 players.
│
├── 2-3 players pressed Again 10+ times
│   → Core loop has potential. Identify what the high-Again players did differently.
│   → Interview those players specifically about their Again trigger.
│
└── 0-1 players pressed Again 10+ times
    → Core loop is failing. STOP Phase 1.
    → Review all observation sheets. Find the pattern.
    → What act are players failing at most? What emotion is dominant?
    → Is the pig connecting? Are the fails funny?
    → Redesign based on findings. Do not run 5 more sessions with a broken loop.
```

---

## 9. Session Protocol

### 9.1 Before Each Session

| Task | Done? |
|------|-------|
| Confirm build is installed and working | ☐ |
| Test gesture detection with a quick play | ☐ |
| Charge device to at least 80% | ☐ |
| Set up camera, check framing (face + hands + screen) | ☐ |
| Prepare observation sheets (session + 10 attempt sheets) | ☐ |
| Prepare interview guide on a separate clipboard | ☐ |
| Set a 10-minute timer (silent, on your wrist/desk) | ☐ |
| Remove all distractions from the table | ☐ |
| Silence your own phone | ☐ |
| Review the script: "Try this." Nothing else. | ☐ |

### 9.2 During Each Session

| Minute | Observer focus |
|--------|---------------|
| 0:00–0:30 | First reaction. Initial grip. Do they hold it naturally? |
| 0:30–2:00 | First attempt. How do they start? Do they press Again? |
| 2:00–5:00 | Learning arc. Are they improving? Getting frustrated? |
| 5:00–7:00 | Engagement peak or decline. Are they in flow? |
| 7:00–10:00 | Fatigue or deepening engagement. Do they want to stop? |

### 9.3 After Each Session

| Task | Done? |
|------|-------|
| Save video file with session number | ☐ |
| Complete the post-session summary sheet | ☐ |
| Review all attempt sheets for completeness | ☐ |
| File any bug reports immediately | ☐ |
| Write a 3-sentence gut reaction before reviewing notes | ☐ |
| Transfer observation timeline to digital format | ☐ |
| Prepare for next session (reset session number, fresh sheets) | ☐ |

---

## 10. Participant Recruitment

### 10.1 Criteria

| Include | Exclude |
|---------|---------|
| People who play mobile games (any genre) | Team members or their friends/family |
| People who do NOT play mobile games | Anyone who has seen a previous build |
| Age 18–50 | Professional game testers |
| Mixed gender | Anyone with prior knowledge of the test |
| Mix of phone OS (iOS + Android) | — |

### 10.2 Minimum Viable Sample

Phase 1 requires **10 participants** minimum. 15 is better.

Do not run fewer than 10. With fewer than 10, a single outlier (someone who hated mobile games before arriving) can distort the entire dataset.

### 10.3 Participant Briefing (Pre-Session)

> "Thank you for coming. I'm going to ask you to play a game for a few minutes. I won't explain anything — I just want to see what happens naturally. Afterward, I'll ask you a few questions. There are no right or wrong answers. The game is being tested, not you. Any questions before we start?"

Answer only clarifying questions about logistics (where to sit, how long). Do not answer questions about the game.

---

## 11. Success Criteria

### 11.1 Primary KPI

**7 of 10 participants press Again at least 10 times within 15 minutes without prompting.**

This is the exit criterion. If this is met, the stunt's core loop is working and the team can proceed to Phase 2 (multi-stunt, difficulty tuning, longer sessions).

### 11.2 Secondary Signals

| Signal | Target | Why it matters |
|--------|--------|----------------|
| Time to first Again | <60s | The loop closes quickly |
| Average attempt duration | 30–90s | Acts are the right length |
| Voluntary replay rate | >80% of attempts followed by Again | Again is instinctive, not considered |
| Time to first smile | <30s | The pig connects immediately |
| Time to first laugh | <120s | Comedy lands early |
| Hand phone to someone else | ≥3 of 10 | Players become evangelists |
| Say "can I try again?" unprompted | ≥5 of 10 | Again is top-of-mind |
| Anthropomorphize the pig | ≥6 of 10 | Character connection is forming |
| Complete a full stunt | ≥7 of 10 | The full arc is achievable |

### 11.3 Counter-Signals (Red Flags)

| Signal | Threshold | Action |
|--------|-----------|--------|
| Players ask for help | ≥5 of 10 | Core loop is not self-evident |
| Players don't press Again | ≥4 of 10 | Again impulse is missing |
| Players frustrated (not laughing) | ≥5 of 10 | Fails are not funny — redesign |
| Players bored (silent 12s+ periods) | ≥5 of 10 | Engagement is failing |
| Players drop out before 5 min | ≥3 of 10 | The game loses people early |
| Players don't notice the pig | ≥5 of 10 | Character is not connecting |

### 11.4 What Success Looks Like (Qualitative)

Success is not a number. Success is:

- A player who has never seen the game laughs at a fail, looks at the pig, and presses Again without hesitation.
- A player who says "I can't believe that pig" and means it fondly.
- A player who finishes their session and immediately asks "can my friend try?"
- A player who, ten minutes later, is still trying to get a clean run.
- A player who, in the interview, describes a specific moment with the pig — not a score, not a mechanic, but a personality moment.

### 11.5 What Success Does NOT Look Like

- A player who methodically optimizes their score and never reacts emotionally.
- A player who says "it's fine" and hands the phone back.
- A player who needs the controls explained.
- A player who never fails but also never laughs.

StuntPig is not a precision instrument. It is a comedy performance. If the player is not laughing at the pig, the game is not working.

---

## 12. Post-Session Team Review

### 12.1 Review Cadence

After every **5 sessions**, the full team reviews:

1. All observation sheets
2. All interview notes
3. All bug reports (sorted by category)
4. Video clips of the top 3 most interesting moments per session

### 12.2 Review Agenda

> **Check bias at the door.** Every designer will defend their work. The playtest is the referee.

| Agenda item | Time | Lead |
|-------------|------|------|
| Review primary KPI progress | 5 min | Playtest Builder |
| Watch top 3 video moments from each session | 10 min | Playtest Builder |
| Review `[FUN]` bugs first (before any engineering bug) | 10 min | Whole team |
| Review `[ENG]` / `[MOTION]` / `[ANIM]` critical bugs | 5 min | Engineering lead |
| Review `[GP]` and `[UI]` observations | 10 min | Design lead |
| One question for each team member: "What surprised you?" | 10 min | Whole team |
| Decide: continue Phase 1, redesign, or stop | 5 min | Whole team |

### 12.3 The "Protect the Fun" Rule

If a `[FUN]` bug and an `[ENG]` bug conflict (e.g., fixing the crash would also remove the comedy bounce), the team must discuss whether the fun is more important than the fix. Sometimes a bug is a feature. The playtest decides.

---

## 13. Phase 1 Exit Document

Before moving to Phase 2, produce:

| Document | Content |
|----------|---------|
| Core findings summary | 1-page: what worked, what didn't, what surprised us |
| Again trigger analysis | What specifically made people press Again (quotes + behavior) |
| Failure comedy ranking | Every fail type ranked by laugh frequency |
| Pig connection report | Did players bond with the pig? What moments created connection? |
| Motion tuning report | Which gestures worked, which didn't, threshold observations |
| Phase 2 recommendations | What to keep, what to change, what to investigate further |

---

## 14. Guardrails

### 14.1 Do Not

| Action | Why |
|--------|-----|
| Explain the controls | Defeats the purpose — the game must teach itself |
| Apologize for the prototype | Undermines the player's trust in their own experience |
| Laugh at the player's fails | Makes them self-conscious |
| React to their reactions | Your face gives away what you consider "correct" |
| Fix bugs between sessions | Distorts the dataset — players experience different builds |
| Recruit the same player twice | Learning effects invalidate the data |
| Lead the interview | You will hear what you want to hear |

### 14.2 Ethical Notes

| Principle | Practice |
|-----------|----------|
| Informed consent | Participant knows they are being recorded and observed |
| Right to withdraw | Participant can stop at any time, no questions asked |
| Anonymity | Session data is identified by number only |
| No deception | The game is a prototype in development — stated upfront |
| Comfort | If a participant shows genuine distress (not game frustration), stop the session |

---

## 15. Version

| Field | Value |
|-------|-------|
| Version | 1.0 |
| Author | Founding Playtest Builder |
| Status | Ready for review with UX Researcher, Behavioral Psychologist, Arcade Designer, Product Researcher, Mobile Gaming Researcher, Human Factors Specialist, Survey Designer, Data Analyst |
| Next step | Cross-discipline review, print observation sheets, recruit 10 participants |

**Never ask "Did you like it?" Always discover: "What made you press Again?"**
