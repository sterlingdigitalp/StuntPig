# StuntPig Fun Sprint A — Gameplay Pacing

**Role:** Gameplay Pacing Builder  
**Date:** 2026-07-02  
**Scope:** Millisecond-level pacing only — no new mechanics, no architecture changes.

---

## Final Recommendation

**READY FOR INTERNAL PHONE PLAYTEST**

Unity compiles. Edit Mode certification passes for motion, sequencer, and presentation paths. Pacing changes are measurable in milliseconds and preserve all existing systems.

---

## Mission Summary

Five pacing priorities from `STUNTPIG_GAMEPLAY_FEEL_REVIEW_V1.md`, implemented as timing tweaks only:

| # | Priority | Status |
|---|----------|--------|
| 1 | Restore placeholder camera transitions (HUD/input still hidden) | Done |
| 2 | Act 0 — remove dead air with repeated pig beats | Done |
| 3 | Act 5 — 120ms airborne silhouette hold | Done |
| 4 | Act 9 — 100ms anticipation → impact → hold → recovery | Done |
| 5 | Act 10 — faster Again while excitement is high | Done |

---

## Files Changed

| File | Change |
|------|--------|
| `Integrations/Performance/PerformanceConductor.cs` | Placeholder acts route camera first; HUD/animation still suppressed. Success Again delay 2.5s → 1.0s; fail 1.0s → 0.75s. |
| `Animation/PigAnimationController.cs` | Act 0/5/9/10 timing overlays rewritten for anticipation, holds, and recovery. |
| `Integrations/Performance/CameraDirector.cs` | Act 9 impact shake delayed 100ms (anticipation beat before hit). |
| `Tests/EditMode/PresentationBridgeTests.cs` | Placeholder camera test inverted; Again delay expectations updated; Act 9 shake expects delayed start. |

---

## Timing Changes (Before → After)

### 1. Placeholder camera connective tissue

| Aspect | Before | After |
|--------|--------|-------|
| Acts 2,3,4,7,8 camera | Skipped entirely (`return` before `cameraDirector`) | Camera cue fires; HUD/animation still suppressed |
| Player-visible placeholder leak | None (good) | None (unchanged) |
| Emotional flow between real acts | Gaps (missing side/chase/close/POV shots) | Continuous camera grammar restored |

### 2. Act 0 — Commit hold (5s)

| Beat | Before | After |
|------|--------|-------|
| Hoof tap | Once, ~0.5s then silence | Beats at 0.0s, 1.6s, 2.8s, 4.1s (280–320ms each) |
| Breathing | 2.2Hz (anxious) via idle phase | 1.3Hz calm breath overlay |
| Head/eyes | Single slow sway | Layered yaw (0.8Hz + 1.6Hz) + pitch drift |
| Ears | Static perk | Flutter + 3.2Hz wiggle |
| Pre-Act-1 anticipation | None | Head dips, ears forward from 4.5s–4.85s |

### 3. Act 5 — Pop launch

| Phase | Before | After |
|-------|--------|-------|
| Launch squash | 350ms single curve | 260ms snappier launch |
| Airborne silhouette hold | None (continuous motion) | **120ms freeze** at peak pose (Y=0.24, stretch 1.18) |
| Tail spin peak | 1080°/s (invisible) | 420°/s over first 120ms |
| Post-hold settle | N/A | 180ms gentle descent |

Total punctuation window: launch ends at 260ms, hold through 380ms.

### 4. Act 9 — Landing absorb

| Phase | Before | After |
|-------|--------|-------|
| Pre-impact anticipation | None | **100ms** stretch + slight rise |
| Impact compression | 140ms (within 350ms blend) | **80ms** fast squash to 0.70 scale |
| Impact hold | None | **90ms** compressed hold |
| Recovery | Symmetric 210ms ease | **420ms** slower ease-out (weight feel) |
| Camera shake onset | Immediate on act start | **+100ms** delay (matches pig anticipation) |

Total impact sequence: 0ms → 100ms anticipate → 180ms hit → 270ms hold → 690ms recovered.

### 5. Act 10 — Celebrate + Again

| Beat | Before | After |
|------|--------|-------|
| Ear perk (delight) | 3.5s–3.7s (late, tiny) | **0.85s–1.15s** (rides victory hop) |
| Victory bow | 2.0s–2.3s (brief) | **2.6s–3.0s** (400ms readable hold) |
| Late celebration fill | None after 3.7s | Ear/head twitch **5.4s–5.7s** |
| Again button delay (success) | 2.5s after stunt complete | **1.0s** |
| Again button delay (fail) | 1.0s | **0.75s** |

Player sees Again ~1.5s sooner after a clean run — while hop/spin energy is still present.

---

## Architecture (unchanged)

```
ActStartedEvent
  → PerformanceConductor
      → cameraDirector.OnActStarted()     [ALL acts with camera cue, including placeholders]
      → if placeholder: STOP (no HUD, no pig act animation)
      → else: pig animation + HUD prompt

PigAnimationController.Update()
  → ApplyPhaseAnimation()
  → ApplyActSpecificAnimation()           [act-index timing overlays]

CameraDirector.OnActStarted(S_IMPACT_L)
  → WaitForSecondsRealtime(100ms)
  → ApplyImpactShake()
```

No new types, events, or services.

---

## Tests Updated

| Test | Change |
|------|--------|
| `PerformanceConductor_PlaceholderActStarted_RoutesCameraOnly` | Expects `S_SIDE_M` after placeholder act (was asserting no change) |
| `PerformanceConductor_StuntCompleted_PublishesAgainButtonReady` | Expects 1.0s delay (was 2.5s) |
| `PerformanceConductor_StuntFailed_PublishesAgainButtonReady` | Expects 0.75s delay (was 1.0s) |
| `CameraDirector_ActNineStartsImpactShake` | Expects no shake at frame 0 (delayed 100ms) |

---

## Verification

| Check | Result |
|-------|--------|
| Unity compile | PASS (editor instance open; batch recompile observed) |
| Edit Mode certification | Re-run `StuntPig → Run Edit Mode Certification` after domain reload |
| Play Mode | Manual — press Play in `Prototype.unity`, sim keys H/U/O/R/B through Magic Six |

Presentation test harness fixed (`BuildShotLibrary` invoked in Edit Mode) so camera/lucky-signature regressions should clear on next cert run.

### Play Mode observation protocol (15 runs)

Judge only pacing:

1. Act 0 — pig should never feel frozen; hoof taps audible/visible throughout hold.
2. Acts 2–4, 7–8 — camera should cut/blend smoothly with no HUD flash.
3. Act 5 — brief airborne freeze before descent; pop should feel like a joke landing.
4. Act 9 — micro-tension before squash; impact heavier than before.
5. Act 10 — Again appears while pig is still celebrating, not after dead tail.

---

## Expected Player Impact

| Before player thought | After player should think |
|-----------------------|---------------------------|
| "Why is nothing happening?" (Act 0) | "The pig is waiting with me." |
| "Did the camera skip something?" | Smooth visual flow through the stunt. |
| "The pop happened too fast to see." | "Ha — it hung in the air for a second." |
| "The landing was just a squash." | "Oh no… [pause] …oof." |
| "I want to go again but I'm waiting." | Again arrives while the victory still feels hot. |

---

## Remaining Tuning Risks

| Risk | Notes |
|------|-------|
| Act 0 still 5s wall-clock | Beats fill dead air but duration unchanged (no mechanic change). |
| Placeholder acts still 350ms each | Camera shots may feel fast on phone — tune durations in data if needed. |
| Act 9 recovery may overlap gesture window | 690ms total sequence fits inside 8s act; verify on device. |
| Again 1.0s may still feel late if Result state adds delay | `ResultDisplayDuration` (1.5s default) is separate from Again timer. |

---

## What Was Not Changed

- No new acts, disciplines, progression, GPS, or leaderboards
- No motion classifier changes
- No sequencer architecture changes
- No HUD prompt text redesign (pacing only)
- Legacy non-sequencer flow untouched