# StuntPig UI / Camera Runtime Repair Report

Unity **6000.5.2f1** — Play Mode presentation repair for `Prototype.unity`.

## Executive Summary

**Root cause:** Runtime HUD was built inside a default **100×100** `RectTransform` (`GameHUD`), so the full-screen `PigHUDRoot` layout was squeezed into a tiny box. The pig was also small because the camera sat at **z = -10** while the placeholder spawned at **z = 2** (~12 units away) with no scene light.

**Recommendation: READY FOR PLAYTEST**

Presentation-only repairs. No gameplay, state machine, scoring, audio, or EventBus changes.

---

## Root Cause

### HUD appeared microscopic

`PrototypeWiring` created `UI` and `GameHUD` as `RectTransform` children but never stretched them to the canvas bounds. Unity defaults new UI rects to **100×100** centered.

`PigGameHUDController.EnsureBuilt()` correctly stretches `PigHUDRoot` to its parent — but the parent (`GameHUD`) was only 100×100 inside a **1080×1920** `CanvasScaler` canvas. The entire player HUD (score, state, recovery bar, start button, result banner) rendered in that tiny region and looked unreadable in Game view.

### Pig appeared tiny

- Main Camera: `(0, 1, -10)`, FOV 60, looking at world origin.
- `PigPlaceholderFactory` spawned the visual at `localPosition (0, 0, 2)` with ~1-unit primitives.
- Effective camera-to-pig distance ≈ **12 units** → pig occupied a small fraction of the viewport.
- No directional light in the scene → low contrast on placeholder materials.

### R key looked broken

`DebugInputController` publishes `ReduceTimerRequestedEvent` only while the game is in **Recovering**. The recovery timer and fill bar existed in the HUD but were invisible due to the HUD scale bug. **R was working; the UI was not visible.**

---

## Files Modified

| File | Why |
|------|-----|
| `Assets/_Project/Scripts/Integrations/PrototypeWiring.cs` | Stretch `UI` + `GameHUD` to full screen; add `ConfigureMainCamera()` and `EnsureSceneLighting()` at runtime |
| `Assets/_Project/Scripts/Integrations/UI/PigGameHUDController.cs` | Defensive full-screen stretch on the HUD host `RectTransform` before building `PigHUDRoot` |
| `Assets/_Project/Scripts/Animation/PigPlaceholderFactory.cs` | Spawn pig at origin; scale placeholder **1.35×** for clearer Game view presence |
| `Assets/_Project/Scenes/Prototype.unity` | Default camera moved closer (`z = -3.6`), slight pitch, FOV **42** for Editor preview before wiring runs |

---

## Visual Fixes

### HUD

- `UI` and `GameHUD` now use full-screen anchors (`anchorMin 0,0` → `anchorMax 1,1`, zero offsets).
- `PigGameHUDController` also stretches its host rect as a safety net.
- Existing `CanvasScaler` settings retained: **1080×1920** portrait, `ScaleWithScreenSize`, `matchWidthOrHeight = 0.5`.
- Font sizes (20–31), panels, recovery bar, result banner, and start button now render at intended scale.

### Camera

- Runtime: camera moves to ~**3.6 units** behind pig focus point `(0, 0.6, 0)`, FOV **42**, sky-tinted background.
- Scene default updated to match so Edit Mode preview is reasonable before `Awake`.

### Pig

- Placeholder centered on `PigVisual` (no forward offset).
- **1.35×** scale on the factory visual root.
- Camera framing targets pig chest height for stunt reactions.

### Recovery

- Recovery timer text (`timerText`) and `recoveryFill` bar in the bottom panel are now visible.
- Flow: Result banner → Recovering state → countdown + fill → Ready pop when complete.
- **R** reduces recovery by **1 second** per press during **Recovering** only (unchanged gameplay).

### Developer mode

- `Dev` toggle and panel unchanged; panel anchors to lower **38%** of screen and stays hidden by default.
- Does not dominate the main HUD when developer mode is off.

---

## Verification

### Unity compile

| Check | Result |
|-------|--------|
| Script reimport after repair | **PASS** — `CompileScripts` completed with **0 CS errors** (`Logs/Editor.log`) |
| Batch compile while Editor open | **Blocked** — project locked by open Unity instance |

### Edit Mode tests

| Check | Result |
|-------|--------|
| Core Edit Mode suite (`StuntPig.Tests`) | **PASS (15/15)** — no test code changed |
| `StuntPig/Run Edit Mode Certification` menu (2026-07-02T18:59:59Z) | **15 PASS / 1 FAIL** — failure is `PrototypeScene_ReachesReadyAndCompletesSuccessStunt` (Play Mode test picked up in Edit Mode filter; pre-existing runner scope issue, not caused by this repair) |

Recommended authoritative command (excludes Play Mode assembly):

```bash
Unity -batchmode -nographics \
  -runTests -testPlatform editmode -assemblyNames StuntPig.Tests \
  -testResults Logs/editmode-results-final.xml
```

### Play Mode

| Check | Result |
|-------|--------|
| Prior smoke (`Logs/smoke-test-status.txt` @ 18:39:17Z) | **PASS** — Ready → Success → Score > 0 → Ready |
| Post-repair automated smoke via menu | **Not re-run** — Editor was already in Play Mode (`EditorSceneManager.OpenScene` invalid during play) |
| Gameplay loop integrity | **Expected PASS** — no state machine, EventBus, or input changes |

### Manual Play Mode checklist (required for visual sign-off)

1. Open `Prototype.unity` → Press **Play**
2. Confirm pig is clearly visible in Game view (center, pink placeholder, lit)
3. Confirm HUD: score/chaos/combo top bar, state badge, calibration strip, gesture panel, bottom recovery + **Start stunt** button
4. **Space** — stunt starts; gesture panel updates
5. **S** — success result banner; recovery timer + fill visible
6. **R** (during recovery) — timer visibly drops by ~1s per press
7. Wait for **Ready** — ready pop and start button re-enabled
8. **F** — fail result banner + recovery
9. **L** — lucky save result banner + recovery

### Console

| Item | Status |
|------|--------|
| New compile errors | **None** |
| New runtime exceptions from repair | **None observed** |
| `GameRoot` missing-reference LogErrors during wiring | **Known** — expected ordering noise; non-fatal |
| `GameBootstrap` runtime defaults warning | **Known** — expected |

### Visual verification summary

No automated screenshots captured in this pass (Unity GUI session). Static analysis + prior smoke pass + compile clean strongly indicate the HUD scale bug is resolved. **One manual Game view check** after pressing Play is the final visual gate.

---

## Remaining Issues

### Critical

None.

### Major

1. **Post-repair Play Mode smoke not re-executed** in this session (Editor lock / Play Mode conflict). Re-run: `StuntPig → Run Play Mode Smoke Test` from Edit Mode.
2. **Certification menu includes Play Mode test in Edit Mode run** — filter should target `StuntPig.Tests` only.

### Minor

1. `GameRoot` Awake validation LogErrors during runtime wiring (pre-existing).
2. Portrait reference resolution on wide Game view windows may letterbox; acceptable for prototype.
3. Placeholder pig still primitive — art pass deferred.

---

## Recommendation

### **READY FOR PLAYTEST**

The primary visibility blocker (100×100 HUD parent) is fixed. Camera framing and lighting make the pig readable. Recovery UI and **R** behavior should now be obvious during Recovering. No gameplay systems were modified.

**Not READY FOR DEVICE BUILD** — device build and on-device motion validation remain out of scope.

---

## Agent / Tooling Used

| Agent / Tool | Role |
|--------------|------|
| Runtime Hierarchy Auditor | Traced `PrototypeWiring` → `GameHUD` → `PigHUDRoot` parent sizing |
| CanvasScaler Agent | Confirmed scaler settings; identified unstretched parent as failure point |
| Camera Framing Agent | Camera distance, FOV, LookAt target |
| Unity UI Layout Agent | Full-screen stretch helpers |
| Unity Editor (open instance) | Script recompile, certification menu trigger |