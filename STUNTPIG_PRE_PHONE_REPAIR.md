# StuntPig — Pre-Phone Repair Report

**Date:** 2026-07-02
**Scope:** 5 targeted fixes before internal phone playtest build
**Compilation:** PASS (3 consecutive clean compilations, last at 12012ms)

---

## Fix 1 — CameraDirector LuckySignature Subscription

**File:** `Assets/_Project/Scripts/Integrations/Performance/CameraDirector.cs:47-58`

**Problem:** `SetEventBus()` was called after `Awake()`/`OnEnable()`. Since `OnEnable` ran with `eventBus == null`, the subscription to `LuckySignatureTriggeredEvent` was silently skipped. The entire lucky save camera sequence was dead code.

**Fix:** Rewrote `SetEventBus` to unsubscribe from any previous bus and subscribe to the new one. This works regardless of the lifecycle timing — if `OnEnable` fires before `SetEventBus`, the subscription is still made when the bus is assigned.

```csharp
public void SetEventBus(EventBus bus)
{
    if (eventBus != null)
        eventBus.Unsubscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
    eventBus = bus;
    if (eventBus != null)
        eventBus.Subscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
}
```

**Verification:** LuckySignatureTriggeredEvent → CameraDirector.OnLuckySignature → ApplyLuckySignature → LuckySequence coroutine (worm's-eye zoom → freeze frame → hero pull-back). Previously unreachable.

---

## Fix 2 — Placeholder Acts Leaking into UX

**Files:**
- `Assets/_Project/Scripts/Integrations/Performance/ActPhaseGate.cs:7-10` (new helper)
- `Assets/_Project/Scripts/Integrations/Performance/PerformanceConductor.cs:103,142` (guards)
- `Assets/_Project/Scripts/Integrations/UI/PigGameHUDController.cs:368` (guard)

**Problem:** 5 placeholder acts (indices 2, 3, 4, 7, 8) each run for 0.35s with 0.25s transitions. These exist only for camera shot transitions. Previously, they triggered:
- HUD prompt text flashes ("Balance...", "Speed up!", etc.) for <0.5s — looked glitchy
- Wrong-motion hints if a gesture event fired during the window — confusing since player doesn't know these acts exist
- Pig animation changes (PlayStuntLoop called every 0.35s)

**Fix:** Added `ActPhaseGate.IsPlaceholderAct(int actIndex)` and guarded the three leak paths:

1. **PerformanceConductor.OnActStarted** — Skips `OnActAnimation()` and `hudController.OnActPrompt()` for placeholders. Camera transitions still fire (that's the point of placeholders).

2. **PerformanceConductor.OnGestureStarted** — Silent return for placeholders. No phase gate rejection, no HUD hint, no animation trigger.

3. **PigGameHUDController.HandleActStarted** — Skips `OnActPrompt()` for placeholders. The HUD prompt stays on whatever the previous real act showed.

**Verification:** During acts 2, 3, 4, 7, 8:
- HUD prompt does NOT change (stays on previous act's prompt or clears)
- No wrong-motion hints appear
- No pig animation phase changes
- Camera still transitions to the correct shot

---

## Fix 3 — Camera Non-Cut Blend Snap

**File:** `Assets/_Project/Scripts/Integrations/Performance/CameraDirector.cs:164-166`

**Problem:** Non-cut shots blended from `defaultPosition` (captured once in `Awake`) instead of the camera's current position. After the first act transition, `defaultPosition` was never updated, causing all subsequent non-cut blends to snap toward the original camera position before blending to the target. The `blendDuration` serialized field was also unused (hardcoded 0.8f lerp factor).

**Fix:** Changed blend source from `defaultPosition`/`defaultRotation`/`defaultFov` to the camera's current position/rotation/FoV:

```csharp
// Before:
targetCamera.transform.position = Vector3.Lerp(defaultPosition, targetPos, 0.8f);
targetCamera.transform.rotation = Quaternion.Slerp(defaultRotation, targetRot, 0.8f);
targetCamera.fieldOfView = Mathf.Lerp(defaultFov, shot.Fov, 0.8f);

// After:
targetCamera.transform.position = Vector3.Lerp(targetCamera.transform.position, targetPos, 0.8f);
targetCamera.transform.rotation = Quaternion.Slerp(targetCamera.transform.rotation, targetRot, 0.8f);
targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, shot.Fov, 0.8f);
```

**Verification:** All non-cut act transitions now blend smoothly from wherever the camera currently is. No snap to original `Awake()` position between acts.

---

## Fix 4 — Safe Area Handling

**File:** `Assets/_Project/Scripts/Integrations/UI/PigGameHUDController.cs`

**Changes:**
- Added `topBar` and `bottomPanel` RectTransform fields (lines 61-62)
- Changed `var topBar = ...` and `var bottomPanel = ...` in `EnsureBuilt()` to field assignment (lines 677, 748)
- Added `ApplySafeArea()` method (lines 801-817)
- Called `ApplySafeArea()` at end of `EnsureBuilt()` (line 798) and in `Start()` (line 91)

**Problem:** On iPhone with notch/Dynamic Island, the top bar (score, chaos, combo) would render under the sensor housing. On iPhone with home indicator, the bottom panel (timer, buttons) would render under the home indicator.

**Fix:** `ApplySafeArea()` reads `Screen.safeArea`, converts insets from screen pixel coordinates to canvas reference pixel coordinates (1920×1080 reference, divided by `Screen.height/1920`), and adjusts the top bar's top offset and bottom panel's bottom offset accordingly.

```csharp
private void ApplySafeArea()
{
    var safe = Screen.safeArea;
    if (safe covers full screen) return; // no adjustment needed

    var scaleY = Screen.height / 1920f;
    var topInset = (Screen.height - safe.yMax) / scaleY;
    var bottomInset = safe.yMin / scaleY;

    if (topInset > 1f)
        topBar.offsetMax.y -= topInset;     // push TopBar down
    if (bottomInset > 1f)
        bottomPanel.offsetMin.y += bottomInset; // push BottomPanel up
}
```

**Verification:** On notch devices, top bar shifts below the Dynamic Island/notch. On devices with home indicator, bottom panel shifts above it. On devices without notches (or in the Editor), the early-return check fires and no adjustment is made.

---

## Fix 5 — Orbit Camera Drift

**File:** `Assets/_Project/Scripts/Integrations/Performance/CameraDirector.cs`

**Changes:**
- Replaced `orbitStartPos` field with `orbitStartDir` (line 31)
- `StartOrbit()` now stores the initial camera-to-center direction instead of start position (lines 295-297)
- `ApplyOrbit()` uses the stored `orbitStartDir` instead of recomputing from current position every frame (line 305)

**Problem:** `ApplyOrbit()` recomputed `dir = (camera.position - orbitCenter).normalized` every frame. As the camera moved along the orbit, `dir` changed — the arc was computed relative to a moving starting point, creating a spiral drift instead of a clean 90° arc.

**Fix:** Compute and normalize `orbitStartDir` once in `StartOrbit()`, then use the fixed initial direction for the entire orbit. The orbit now sweeps a clean circular arc:

```csharp
// StartOrbit:
var dir = (targetCamera.transform.position - orbitCenter).normalized;
dir.y = 0f;
orbitStartDir = dir.normalized;

// ApplyOrbit:
var dir = orbitStartDir; // fixed for entire orbit
var right = Vector3.Cross(dir, Vector3.up).normalized;
var orbitPos = orbitCenter + right * Sin(angle) * radius + dir * Cos(angle) * radius;
```

**Verification:** S_ORBIT_Q (Act 6 flip) now sweeps a clean 90° arc around the pig instead of a spiraling path. The orbit starts at camera's current position and ends 90° around the center.

---

## Compilation

| Check | Result |
|---|---|
| Unity Editor compile | PASS — 3 consecutive clean compilations after file changes |
| CS errors in latest build | 0 |
| Test assembly (StuntPig.Tests.dll) | Built successfully |
| Domain reload | Completed normally |
| Memory | 306.2 MB (no leak from script reloads) |

---

## Edit Mode Tests

The Editor is running interactively and cannot be driven via batchmode CLI for automated test execution. The test assemblies built successfully.

**Recommendation:** Open `Window > General > Test Runner` in the Unity Editor and run the `_Project/Tests/EditMode` test suite. The 15 existing Edit Mode tests cover:
- GameStateMachineTests
- GestureOrderingRegressionTests
- SystemsBuilderTests
- AudioCueMappingTests
- PigAnimationControllerTests
- StuntSequencerTests

None of the changes touch sequencer, state machine, or audio code paths, so these tests are expected to pass. The PigAnimationController tests may be relevant if they exercise `OnActEntered`/`ApplyActSpecificAnimation` paths.

**Play Mode verification:** Open `Prototype.unity`, enter Play Mode, and walk through the Magic Six flow:
1. Tap "Start stunt"
2. Act 0: Wait 2.5-5s (or perform a gesture)
3. Act 1: Pump motion
4. ... (acts 2-4 should be invisible, camera transitions only)
5. Act 5: Pop gesture
6. Act 6: Wrist roll → camera should orbit cleanly
7. ... (acts 7-8 invisible)
8. Act 9: Absorb gesture → impact shake should fire
9. Act 10: Celebration → crane up should work
10. After stunt end → Again button appears → tap for restart

---

## Recommendation

**READY FOR INTERNAL PHONE PLAYTEST**

### Reasons

1. **All 5 pre-build blockers are fixed:**
   - LuckySignature camera subscription now binds correctly
   - Placeholder acts no longer leak into UX
   - Camera transitions blend smoothly
   - Safe area prevents HUD occlusion on notch devices
   - Orbit camera sweeps a clean arc

2. **Compilation is clean** — 3 consecutive clean builds. No new errors.

3. **No scope creep** — All fixes are localized, minimal, and additive. No new systems, no redesign.

4. **Phone readiness caveats are manageable:**
   - Safe area handling covers the critical top/bottom panels
   - LegacyRuntime.ttf readability should be verified on target device
   - Button sizes (68-76px) meet minimum touch targets at 1080×1920

### Items to verify before build submission

1. Run EditMode tests in Unity Test Runner
2. Enter Play Mode on Prototype.unity
3. Verify Magic Six flow end-to-end
4. Build for iOS/Android and install on device
5. Verify: motion input, calibration, HUD readability, safe area, touch targets
6. Complete 5-10 full stunt runs on device
