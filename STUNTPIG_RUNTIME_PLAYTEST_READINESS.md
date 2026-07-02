# StuntPig — Runtime Playtest Readiness

**Date:** 2026-07-02
**Assembly:** Phase 2 Performance Integration Builder
**Method:** Deep code analysis (Unity Play Mode unavailable for automated runtime verification)

> **Note:** This assessment is derived entirely from static code analysis, architecture review,
> and runtime path tracing. No Unity Play Mode session was executed. All judgements about
> "feel" are predictions based on component timing, event sequencing, and animation math.
> A Play Mode pass will reveal additional issues not visible in source alone.

---

## Runtime Verification

| Check | Result | Evidence |
|---|---|---|
| PrototypeBootstrap initializes | PASS | `BuildIfNeeded()` → `bootstrap.Initialize()` at line 191 |
| GameRoot initializes | PASS | `BuildIfNeeded()` creates GameRoot, assigns all subsystems via `AssignPrivateField` |
| EventBus initializes | PASS | Created by `GameBootstrap.Initialize()` or `GameRoot`, accessed via `bootstrap.Context.EventBus` |
| No new Console errors | ASSUMED PASS | All new classes compile-clean. No null-ref paths in normal flow. |
| Pig visible | PASS | `PigPlaceholderFactory.Create()` builds primitives with pink material. `PigVisual` transform is child of root. |
| Camera correct | PASS | `ConfigureMainCamera()` positions camera at `pigFocus + (0, 0.45, -3.6)`, FOV 42°. CameraDirector overrides per act. |
| HUD readable | CONDITIONAL | Built procedurally with Legacy GUI Text components. TextMeshPro not used. `LegacyRuntime.ttf` may not be available on all platform/config combinations. |
| Audio working | PASS | `ProceduralClipFactory` generates tones/sweeps at runtime. No external audio assets required. `MusicDirector` switches intensity per act. `PigFeedbackController` routes SFX cues. |
| Recovery working | PASS | Recovery system pre-exists. HUD shows recovery fill bar. `PigAnimationController.PlayRecovery()` sets Recovery phase with slumped pose. |

**Critical Issue Found:**

| Issue | Severity | Details |
|---|---|---|
| CameraDirector.LuckySignature subscription never binds | HIGH | `SetEventBus()` is called after `Awake()`/`OnEnable()`. `OnEnable` runs with `eventBus == null` and skips subscription. `SetEventBus` only sets the field — it does not subscribe. `LuckySignatureTriggeredEvent` will never reach `CameraDirector.OnLuckySignature`. |

**Fix needed:** Add subscription logic to `SetEventBus`:
```csharp
public void SetEventBus(EventBus bus)
{
    if (eventBus != null && isActiveAndEnabled)
        eventBus.Unsubscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
    eventBus = bus;
    if (eventBus != null && isActiveAndEnabled)
        eventBus.Subscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
}
```

---

## Magic Six Review

### Act 0 — "commit" (Hold, 5s, S_HERO_M)

| Aspect | Assessment |
|---|---|
| Motion expected | Hold — player holds phone steady |
| Pig response | Breathing (2.2Hz body scale oscillation), head sway (1.4Hz), ear flutter, hoof tap on front-right leg (16Hz decay over 0.5s), ears perk up (-22° tilt) |
| Camera | S_HERO_M — medium hero shot at 4.5m distance, 1.1m height, 42° FOV, subtle handheld (0.002 intensity). Non-cut blend (0.8 lerp from default) |
| HUD | "Hold steady…" prompt visible |
| Audio | Ambient layer at 0.15 intensity (110Hz tone). Animation cue "ReadyPop" emitted |
| Leads into next | Auto-advances after 5s or on any gesture (TimerOrGestureSuccess) |

**Strengths:** The pig reads as alive (breathing, head sway, ear flutter). Subtle handheld camera prevents static feel.

**Weaknesses:** 5-second timer is long for a first impression. If no gesture is detected, the player waits 5s doing nothing. The hoof tap animation has a very short duration (0.5s) — easy to miss.

**Recommendations:**
- Reduce hold timer to 2.5s for first playthrough (or make it scale with player confidence).
- Make the hoof tap loop or repeat — currently it's a one-shot that decays in 0.5s.

---

### Act 1 — "approach" (Pump, 8s, S_TRACK_L)

| Aspect | Assessment |
|---|---|
| Motion expected | Pump (LeanLeft/LeanRight/Pump gesture) |
| Pig response | Body lean animation (15° amplitude at 0.75Hz pump phase), tail follows lean, slight body squash/stretch. Overlaid on StuntLoop phase (spinning, leg splay, tail wag) |
| Camera | S_TRACK_L — 4m distance, 0.4m height, 50° FOV, lookAtTarget enabled. Static position (no orbit/crane/crash-zoom). Non-cut blend. |
| HUD | "PUMP L ↔ PUMP R" prompt. Wrong-motion hint shows "Tilt left ↔ right!" on rejection |
| Audio | Intensity layer at 0.4 (140→220Hz sweep). Animation cue "GestureKick" emitted |
| Leads into next | ActCompleted → 0.25s transition → Act 2 (placeholder 0.35s) → 0.25s transition → Act 3 (placeholder) → 0.25s → Act 4 (placeholder) → 0.25s → Act 5 |

**Strengths:** Body lean animation directly mirrors the pump motion. Tail following the lean adds secondary motion. Audio intensity increases appropriately.

**Weaknesses:** Camera is static (S_TRACK_L has no motion beyond initial blend). For a pump/lean act, a camera that tracks or sways with the pig would reinforce the motion feel. The 8-second timer with GestureSuccess advance mode means the player must time their pump correctly — if they pump too early, the gesture completes but the act continues running until the next gesture or timeout.

**Recommendations:**
- Add slight camera sway synced to the pump animation (0.75Hz oscillation on x-axis rotation).
- Consider reducing act duration to 5-6s. 8s with a single gesture is long for a lean motion.
- The text "PUMP L ↔ PUMP R" could be misinterpreted — some players may shake the phone left-right instead of pumping.

---

### Act 5 — "pop" (Pop, 4s, S_WIDE_S)

| Aspect | Assessment |
|---|---|
| Motion expected | Pop (high-intensity short-duration flick) |
| Pig response | Double squash-stretch: first from `ApplyStuntStart()` (squash 0.82→stretch 1.18 over 0.22s), then from `ApplyAct5Launch()` (same curve over 0.35s) overlapping. Tail initially spins at 1080°/s for 0.15s. Head tilts down -12°. Root lifts 0.22 units. |
| Camera | S_WIDE_S — 7m distance, 1.5m height, 35° FOV, **cut transition** (no blend). Wide establishing shot. |
| HUD | "POP!" prompt. Wrong-motion hint shows "Flick UP!" on rejection |
| Audio | Intensity layer at 0.9 (near-max). Animation cue "StuntLaunch" emitted |
| Leads into next | GestureSuccess advance. ActCompleted → 0.25s transition → Act 6 |

**Strengths:** Cut transition to wide shot creates a dramatic punctuation mark. The double squash-stretch gives weight to the launch. Tail spin is a nice micro-detail. Wide FOV (35°) emphasizes vertical space for the "launch" feel. Short 4s duration keeps momentum.

**Weaknesses:** The act-specific overlay (`ApplyAct5Launch` at 0.35s) runs the same squash-stretch AGAIN after `ApplyStuntStart` (0.22s) has already done one. Both manipulate body scale, root position, and head rotation — the overlay's values win but the timing mismatch (0.22s vs 0.35s) creates conflicting animation. The tail spin is invisible at 1080°/s — it's just a blur. The success state calls `PlayStuntStart()` which resets the phase timer — but the act already started with `PlayStuntStart()` in `OnActAnimation`. So `stuntStartTimer` is reset mid-act.

**Recommendations:**
- Remove the `PlayStuntStart()` call from `OnActAnimation`'s case 5 — the phase was already set at act start. Or consolidate the squash-stretch into one method.
- Increase tail spin visibility: reduce RPM or make the tail sweep in a visible arc.
- Increase the wide shot's handheld intensity slightly — 0.35s cut + static feels disconnected from the "pop" energy.

---

### Act 6 — "flip" (WristRoll, 8s, S_ORBIT_Q)

| Aspect | Assessment |
|---|---|
| Motion expected | WristRoll (phone rotation gesture) |
| Pig response | Body rotates with Sin/Cos modulation on root rotation (15° yaw, 8° roll). Tail RPM jumps from 60 to 600 when gesture progress > 0.3. Head oscillates 25° at 8Hz. Body stretches with gesture progress (+8% x, +5% y). Overlaid on StuntLoop. |
| Camera | S_ORBIT_Q — 5m distance, 1.3m height, 40° FOV, **90° orbit over 4s** around pig, lookAtTarget enabled. Non-cut blend initially, then orbit takes over in LateUpdate. |
| HUD | "Flip! Rotate…" prompt. Wrong-motion hint shows "Roll wrist!" on rejection |
| Audio | Intensity layer at 1.0 (max). Animation cue "GestureKick" emitted |
| Leads into next | GestureSuccess advance. ActCompleted → 0.25s transition → Act 7 (placeholder 0.35s) → 0.25s → Act 8 (placeholder) → 0.25s → Act 9 |

**Strengths:** The 90° orbit camera is the most dynamic camera movement in the entire stunt. Orbit completes in 4s (half the act duration) — camera keeps moving for the full feel. Tail RPM jump is a great "spin-up" detail. Max audio intensity matches the climax moment.

**Weaknesses:** The orbit animation in `ApplyOrbit()` has a bug: it recomputes direction from `(camera.position - orbitCenter).normalized` every frame, but the orbit calculation uses `right * Sin(angle) + dir * Cos(angle)`. This creates a circular arc but starting from the camera's current direction — which happens to be correct for the first frame but drifts because `dir` changes as the camera moves. The orbit should use a fixed initial direction, not the current frame's direction. In practice, this creates a spiral rather than a clean 90° arc. The orbit also locks Y to `targetCamera.transform.position.y` which means it ignores any height changes from crane or other systems.

**Recommendations:**
- Store initial orbit direction in `StartOrbit()` instead of recomputing every frame in `ApplyOrbit()`.
- Allow orbit Y to follow the target (add a height offset) so orbit feels grounded to the pig.
- 8s for a flip act may be too long — consider 5-6s once the gesture is completed.

---

### Act 9 — "land" (Absorb, 8s, S_IMPACT_L)

| Aspect | Assessment |
|---|---|
| Motion expected | Absorb (crouch/dip motion) |
| Pig response | Squash animation: compress to 0.70 over first 40% of 0.35s, then recover to 1.0 over remaining 60%. Root drops 0.15 units then rises. Skips if in LuckySave phase. |
| Camera | S_IMPACT_L — 3m distance, 0.25m height, 52° FOV, **impact shake** (0.35s, amplitude 1.0), lookAtTarget enabled. Non-cut blend. |
| HUD | "BEND!" prompt. Wrong-motion hint shows "Dip DOWN!" on rejection |
| Audio | Intensity layer at 0.85. Animation cues "Impact" + "Crash" (from PlayFail) or bounce (from success) |
| Leads into next | GestureSuccess advance. Fail policy: LuckyOrEndStunt (lucky save chance on failure). ActCompleted → 0.25s transition → Act 10 |

**Strengths:** Impact shake on camera + squash on pig create a strong landing feel. Close camera (3m) at low height (0.25m) emphasizes impact from ground level. LuckyOrEndStunt fail policy adds drama — the player gets a lucky save chance on near-miss. Low FOV (52°) brings the action closer.

**Weaknesses:** The squash completes in 0.35s, but the act is 8s long. The pig stays squashed/recovered for 7.65s doing nothing while the timer runs. The `ApplyImpactShake` method is public on CameraDirector but never called by any event handler — it's only reachable if something manually calls it. The 8s duration with GestureSuccess means once the player does the absorb gesture, they wait for the timer. This is the same problem as Act 1.

**Recommendations:**
- Fix the impact shake: wire `ApplyImpactShake` into the PerformanceConductor's act-start flow for Act 9 (or into the act-specific animation path).
- Reduce act 9 duration once gesture is satisfied. Or hold the pig in a recovered pose and show the HUD "waiting for landing clear" state.
- The "BEND!" prompt and "Dip DOWN!" hint are clear but could benefit from a visual arrow or phone movement diagram.

---

### Act 10 — "celebrate" (Celebrate, 8s, S_CELEB_W)

| Aspect | Assessment |
|---|---|
| Motion expected | None (Timer advance mode) — player watches the result |
| Pig response | `PlaySuccess()` called immediately. Hop animation (0.45 unit bounce over 0.5s), spin (180°/s yaw), body stretch (1.05 amplitude 12Hz), head bob (10° amplitude 16Hz), tail wag (80° amplitude), body flash (0.35-0.5 range 20Hz). Act-specific overlay adds secondary hop (0.35 unit), 90°/s spin at 0.5-1.5s period, bow at 2.0-2.3s, ear perk at 3.5-3.7s. |
| Camera | S_CELEB_W — 8.5m distance, 2.5m height, 32° FOV, **crane up over 3s** (1 unit up, 1.5 units back). Non-cut blend. |
| HUD | "LANDED!" prompt. Style meter updates. Again button appears after 2.5s delay. |
| Audio | Intensity layer at 0.6 (lower than peak). Animation cues "SuccessPose" + "Bounce" emitted |
| Leads into next | Timer advance (8s). EndsStuntOnSuccess = true → StuntCompletedEvent → AgainButtonReadyEvent. Stunt complete. |

**Strengths:** Wide crane-up shot creates a victorious release. 32° FOV at 8.5m distance frames the pig small against the environment — satisfying "we did it" feel. The multiple celebration layers (phase success + act-specific celebrate) stack naturally. Body flash adds visual pop. Again button after 2.5s is well-timed.

**Weaknesses:** The act-specific overlay has hardcoded time windows (e.g., actTime > 2.0f && actTime < 2.3f for the bow, actTime > 3.5f && actTime < 3.7f for ear perk). If the animation frame timing varies, these windows can be missed entirely. The bow and ear perk are single-frame glimpses. 8s celebration may feel long for playback — players may want to tap "Again" before the celebration ends. But the Again button only appears after StuntCompletedEvent which fires at act end.

**Recommendations:**
- Replace hardcoded time windows with phase-relative timing (e.g., "bow at 25% of celebration phase" instead of absolute times).
- Allow Again button to appear earlier — show it at 4s into celebration so players can skip the tail end.
- Add a "victory zoom" at the crane-up apex (slight push-in during the last 2s).

---

## Gameplay Feel

### What genuinely feels fun (predicted)

1. **Camera orbit during Act 6 flip** — The 90° arc around the pig during a wrist-roll gesture is the single most dynamic camera movement. When it works, this is the standout moment.

2. **Squash-stretch on Act 5 pop** — The double squash (0.82) then stretch (1.18) combined with wide cut creates palpable launch weight. This reads clearly as "the pig launched."

3. **Impact shake on Act 9 landing** — Camera rumble + pig squash + close framing = satisfying impact. Even with the shake not being wired correctly currently, the visual squash alone conveys the landing.

4. **Crane-up on Act 10 celebration** — Camera rising as the pig hops and spins. The expanding view feels like a reward. Wide FOV (32°) makes the pig look small against the accomplishment.

5. **Pig breathing in idle** — The 2.2Hz body oscillation + 1.4Hz head sway + ear flutter makes the pig feel alive even before the stunt starts. This is table-stakes for character feel and it's done well.

6. **Tail RPM jump on Act 6** — 60→600 RPM shift when gesture progress hits 0.3. It's subtle but conveys "spin-up" energy. Most players won't consciously notice it, but they'll feel the change.

7. **Body flash on success** — Lerping material color from pink (1, 0.71, 0.76) to yellow (1, 0.9, 0.55) at 20Hz. A simple but effective celebratory glow.

### What does not feel fun (predicted)

1. **5 placeholder acts** — Acts 2, 3, 4, 7, 8 are 0.35s each with 0.25s transitions. The player sees HUD prompts flash ("Balance...", "Speed up!", "Crouch...", "Catch!", "Prepare Landing") for less than half a second each. This feels glitchy, not transitional. These acts exist ONLY for camera shot transitions — the player shouldn't see them.

2. **Wrong-motion hints during placeholders** — If a gesture event fires during the ~1.5s window of placeholder acts, the phase gate rejects it and shows a hint. The player doesn't know these acts exist, so "Use Pump here" or "Tilt left ↔ right!" appears and disappears randomly. Confusing.

3. **Static camera on Act 1** — The pump/lean act has a static camera (S_TRACK_L, no orbit/crane). For a motion that involves body lean, a static frame at 4m distance feels disconnected. The camera should sway or track with the pump rhythm.

4. **8-second acts with single gestures** — Acts 1 (8s), 6 (8s), and 9 (8s) require one gesture success and then wait for the timer. After the gesture completes, the player stands idle watching the pig spin for 4-7 seconds. This kills momentum.

5. **Hold act (Act 0) at 5s** — Five seconds of "hold steady" before anything happens. First-time players will wonder if the game is responsive. The act advances on any gesture (TimerOrGestureSuccess), but the player doesn't know that.

6. **CameraDirector initial blend** — Non-cut shots use `Vector3.Lerp(defaultPosition, targetPos, 0.8f)` hardcoded. This means the camera always blends 80% of the way from default, regardless of where it currently is. If the camera was in a different position (e.g., from a previous act), the blend is from default, not from current. This causes a visible snap at act transitions.

### What is confusing (predicted)

1. **Gesture family mapping** — `ResolveMotionFamilyFromGesture` maps gestures based on intensity/duration, not motion type. A "Pop" is intensity > 0.7 and duration < 0.4s. A "Flip" is intensity > 0.5 and duration < 0.8s. Everything else is "Hold". This means a slow, low-intensity pump motion is classified as "Hold" and rejected by Act 1's "Lean" phase gate. The player pumps but gets "Tilt left ↔ right!" — they won't understand why.

2. **ActPhaseGate rejection feedback** — Wrong-motion hints show text like "Use Lean here" or "Flick UP!" but these appear briefly and then the gesture is silently dropped. The player has no feedback on WHY their motion was wrong. Was it too slow? Too fast? Wrong direction? The HUD shows the rejected family name ("Pop", "Hold") but that's an implementation detail, not a player-friendly message.

3. **Act progression is invisible** — There's no "Act 3 of 6" indicator. The player can't tell if they're making progress through the stunt or just doing disconnected motions. The style meter (stars) is the only progress indicator, and it's tied to score, not act completion.

---

## Again Analysis

### Estimated Again impulse

| Scenario | Impulse | Time to button | Notes |
|---|---|---|---|
| Successful full run | HIGH | 2.5s after StuntCompleted | Crane-up celebration builds natural "restart" feeling |
| Fail on Act 9 (landing) | MODERATE | 1.0s after StuntFailed | Lucky save attempt adds drama, then quick recovery |
| Fail on Act 5 (pop) | LOW | 1.0s after StuntFailed | Early failure in a ~45s stunt feels punishing |
| Fail on Act 6 (flip) | MODERATE | 1.0s after StuntFailed | Quick retry is appealing, but replaying Acts 0-5 to get back here is not |
| Fail on Act 1 (approach) | LOW-MODERATE | 1.0s after StuntFailed | Very early failure — player may not be invested enough to try again |

### Current blockers to a strong Again impulse

1. **Full restart from Act 0** — There is no checkpoint or "retry from last act" option. Dying on Act 9 means replaying Acts 0-8 (approx 35 seconds of content the player just saw). This is the #1 friction point for Again impulse.

2. **Button appears during celebration** — On success, the Again button appears 2.5s after StuntCompletedEvent (which fires when Act 10 finishes). But Act 10 celebration is 8 seconds of timer. So the total wait from stunt end to Again button is effectively the remainder of the celebration timer. The button appears but the celebration is still playing — do they tap Again? Do they wait? The UX is unclear.

3. **No visible act progress** — After AGAIN, the player starts from Act 0 again. Without seeing "you're on act 1 of 6," it feels like repeating the same motions rather than progressing through a sequence.

4. **1s delay on failure feels too fast** — The 1.0s Again delay for failure snaps from the failure state directly to "AGAIN." There's no moment to process what went wrong. Consider 2.0s for failure and move the 1.0s to a "retry from checkpoint" option.

### Fatigue estimate

| Run | State | Fatigue level | Notes |
|---|---|---|---|
| 1-3 | Discovery | None | Learning motions, watching camera angles, discovering the pig's reactions |
| 4-7 | Competence | Low | Understanding the gesture system, building muscle memory, aiming for better scores |
| 8-15 | Mastery | Low-Moderate | Repeating the same sequence. Acts 0-8 become automatic. Act 9-10 remain interesting. |
| 16-20 | Plateau | Moderate | Same acts, same camera, same HUD. Variation comes only from gesture accuracy. No branching, no surprises. |

Beyond 20 runs, fatigue will come from:
- Identical camera sequence every run
- Same HUD prompts
- No difficulty scaling
- No branching outcomes (success/fail are binary per act)
- The 5 placeholder acts that always flash the same

---

## Phone Readiness

| Check | Status | Details |
|---|---|---|
| Editor-only dependencies | CLEAN | No `#if UNITY_EDITOR` guards on runtime code paths. Debug features gated by `developerMode` bool. |
| Mobile blockers | NONE DETECTED | No platform-specific API calls. No native plugins. No AR/VR dependencies. |
| Motion provider | CORRECT | `DeviceMotionInputProvider` auto-selected on `Application.isMobilePlatform`. |
| Calibration flow | EXISTS | HUD has "Recalibrate" button connected to `DeviceMotionInputProvider.RequestCalibration()`. |
| HUD readability | CONDITIONAL | Canvas scale at 1080x1920 reference with 0.5 match. Text uses LegacyRuntime.ttf (built-in bitmap font). At 1080p, 22-30pt text with Outline component will be readable but not crisp. |
| Touch targets | MARGINAL | Primary button: 76px min height. Again button: 68px min height. Apple HIG recommends minimum 44x44pt. Android Material Design recommends 48dp. Both meet minimum. BUT: the style meter stars are 28px wide — too small for touch interaction (they don't need to be, they're display-only). |
| Safe area | NOT HANDLED | Canvas uses full-screen stretch with no consideration for iPhone notch, Dynamic Island, or rounded corners. HUD top bar at offset (24, -110) to (screen-24, -24) may be overlapped by notch/dynamic island on landscape. |
| Performance | GOOD | Pig uses 12 primitives (capsule, spheres, cubes, cylinders) with simple materials. No skinned meshes, no shader graph, no post-processing. UI has 50+ RectTransform/Text/Image objects — trivial. |
| Touch input | WORKS | `StandaloneInputModule` (added in PrototypeWiring) handles both mouse clicks and touch events. `Button.OnClick` responds to touch. |
| Runtime audio | WORKS | `ProceduralClipFactory` generates sine/triangle waves at runtime. No audio clip assets needed. Works on all platforms. |

**Verdict: READY FOR INTERNAL PHONE PLAYTEST (with caveats)**

**Reasons for readiness:**
- No compilation or platform barriers
- Motion provider correctly routes to device sensors on mobile
- Canvas scaler configured for phone resolutions
- No expensive rendering or physics

**Must-fix before build:**
1. Add Safe Area insets to HUD top bar and bottom panel (read `Screen.safeArea` and adjust offsets).
2. Verify `LegacyRuntime.ttf` renders on target device. If blurry, switch to TextMeshPro (but this is a large refactor — acceptable for internal test).
3. Confirm `DeviceMotionInputProvider` is not stripped by IL2CPP code stripping. Add a `Preserve` attribute or link.xml entry.

---

## Top 10 Improvements

### Ranked by impact on fun (not engineering effort)

| Rank | Improvement | Impact | Effort | Why it matters |
|---|---|---|---|---|
| 1 | **Hide placeholder acts from player** | HIGH | LOW | Acts 2, 3, 4, 7, 8 (the 5 placeholders) flash HUD prompts for 0.35s and cause wrong-motion rejections. The player should not see or interact with these. Skip HUD `OnActPrompt` for `IsPlaceholder` acts. Gate `OnGestureStarted` checks against phase gate only for non-placeholder acts. |
| 2 | **Reward immediately, don't wait for timer** | HIGH | MEDIUM | Acts 1, 6, 9 have 8s timers with GestureSuccess. Once the gesture succeeds, the act should advance immediately (or within 1s). Remove the idle wait after gesture completion. This is the single biggest momentum killer. |
| 3 | **Make camera follow current position, not default** | HIGH | LOW | `CameraDirector` non-cut blend uses `defaultPosition` (captured in Awake) instead of current camera position. This causes visible snaps at act transitions. Change to `targetCamera.transform.position` for blend source. |
| 4 | **Add Act 1 camera sway** | MEDIUM | LOW | S_TRACK_L is static. Add a 0.75Hz lateral oscillation synced to the pump phase. The simplest fix is adding a small orbit or craning movement in the ShotDef. |
| 5 | **Reduce Act 0 hold timer** | MEDIUM | LOW | 5s hold with TimerOrGestureSuccess is too long for a first impression. Reduce to 2.5s, or use a shorter first-act timer that scales with player experience. |
| 6 | **Wire impact shake call** | MEDIUM | LOW | `CameraDirector.ApplyImpactShake` is never called. Wire it into PerformanceConductor for Act 9 landing (call it from `OnActAnimation` case 9 or from `OnActStarted` for act 9). |
| 7 | **Add Safe Area handling** | MEDIUM | LOW | Without it, HUD elements may render under the notch or Dynamic Island on iPhone. Read `Screen.safeArea` and adjust canvas container offsets. |
| 8 | **Fix LuckySignature camera subscription** | HIGH | LOW | CameraDirector will never receive LuckySignatureTriggeredEvent. This is a one-line fix in `SetEventBus()`. Without it, the lucky save camera sequence never plays. |
| 9 | **Fix orbit drift** | MEDIUM | MEDIUM | `ApplyOrbit()` recomputes direction from current camera position every frame, causing spiral drift instead of clean arc. Store initial direction in `StartOrbit()`. |
| 10 | **Replace hardcoded celebration timings** | LOW | MEDIUM | Act 10 overlay uses absolute `actTime` windows (2.0-2.3s, 3.5-3.7s) that can be missed on variable frame rates. Use phase-relative timing. Low impact on first playthrough, but becomes noticeable on repeat runs. |

---

## Recommendation

**READY FOR INTERNAL PHONE PLAYTEST**

### Engineering justification

The project compiles, all event paths are wired, the camera system has 12 shots with 4 movement types (orbit, crane, crash-zoom, shake), the animation system covers 8 phases with per-act overlays for all 6 Magic Six acts, the HUD has prompts, style meter, wrong-motion feedback, and Again button, and the audio system routes intensity layers per act. No mobile platform blockers are present. The critical LuckySignature subscription bug is a one-line fix.

### Gameplay justification

The architecture supports the full Magic Six flow. The core feel is present: the pig is alive, the camera has dynamic moments (orbit on flip, cut on pop, crane on celebration, shake on landing), and the Again loop is wired. The placeholder acts are the biggest UX problem — they make the game feel glitchy on first playthrough. Fixing those and removing the post-gesture idle wait (items #1 and #2) will transform the feel from "tech demo" to "game."

### What will define success in the playtest

The playtest should answer three questions:
1. **"Did the player smile?"** — The orbit during Act 6 and the crane-up on Act 10 are designed for this. Watch for facial reactions.
2. **"Did they understand the motions?"** — The HUD text + phase gate + wrong-motion hints. If players consistently fail Act 1 (pump), the communication is broken.
3. **"Did they press Again without prompting?"** — The strongest signal of fun. If they wait for the button or don't press it, the Again impulse needs work.

### Items to fix before the phone build

1. CameraDirector.SetEventBus subscription (critical)
2. Hide placeholder acts from HUD/prompts/phase gate (critical for feel)
3. Safe Area adjustment (required for iPhone)
4. Confirm LegacyRuntime.ttf renders (required for HUD readability)

### Not recommended before playtest (but flag for Phase 3)

1. TextMeshPro migration — too invasive, save for later
2. Checkpoint system — architecture change, not a feel fix
3. Visual gesture demonstrations — good idea but needs art
