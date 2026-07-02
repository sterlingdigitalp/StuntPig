# StuntPig v0.1 RC-1 Recertification Report

Release Candidate 1 certification pass for the StuntPig v0.1 vertical slice. This is an independent verification audit — not development, not repair.

**Certification date:** 2026-07-02  
**Target Unity:** 6000.0.34f1 (`ProjectSettings/ProjectVersion.txt`)  
**Scene under test:** `Assets/_Project/Scenes/Prototype.unity`

---

## Executive Summary

**Overall status: NOT READY**

The three critical blockers from the original integration certification have **code-level repairs verified by static audit and independent subagents**. However, **no Unity Editor or CLI was available on the certification machine**, so compile, Edit Mode tests, Play Mode, gameplay loop, console audit, performance snapshot, and device build could not be executed.

**Recommendation: NOT READY**

**Final certification: NO** — I would not hand this build to a first-time tester with confidence until Unity verification completes on a machine with Unity 6000.x installed.

---

## Unity Compile

**NOT VERIFIED** (static likelihood: **PASS**)

| Check | Result |
|-------|--------|
| Unity Editor/CLI available | **No** — `unity` not in PATH; no `/Applications/Unity` installation found |
| Project opens | **Not executed** |
| Package restore | **Not executed** |
| Missing scripts (scene YAML) | **PASS** — no `{fileID: 0}` script refs in `Prototype.unity` |
| Compile errors | **Not executed** |
| Console exceptions on load | **Not executed** |

**Static compile evidence (PASS):**

- `PrototypeWiring` uses `bootstrap.SetAutoInitializeOnStart(false)` — no invalid `AssignPrivateField(..., false)`
- No conflict markers in `.cs` files
- No duplicate class names detected
- Five asmdefs form an acyclic dependency graph
- All cross-assembly `using` references align with asmdef boundaries

---

## Packages

**PASS** (static)

| Check | Result |
|-------|--------|
| `com.unity.test-framework` | **Present** — 1.4.5 |
| `com.unity.ugui` | **Present** — 2.0.0 |
| asmdefs resolve | **PASS** — acyclic, references valid |
| Package manifest valid | **PASS** |
| Missing package references | **None detected** |
| Assembly errors (static) | **None detected** |
| `packages-lock.json` | **Absent** — first Unity open must resolve packages |

---

## Edit Mode Tests

**NOT VERIFIED** (static expectation: **PASS** — 15/15)

Unity Test Runner was not executed. Test inventory and static analysis:

| Test fixture | Tests | Static expectation |
|--------------|-------|-------------------|
| `GameStateMachineTests` | 2 | PASS |
| `GestureOrderingRegressionTests` | 4 | PASS |
| `SystemsBuilderTests` | 3 | PASS |
| `AudioCueMappingTests` | 3 | PASS |
| `PigAnimationControllerTests` | 3 | PASS |
| **Total** | **15** | **15 PASS / 0 FAIL / 0 Skipped** |

**Required tests (mission list):** All five fixtures present. `GestureOrderingRegressionTests` covers success, fail, lucky, and wrong-order negative control.

**Regression guard:** Original gesture ordering bug is guarded by 4 dedicated regression tests plus `GameStateMachineTests.StuntLoopAdvancesThroughRecovery` asserting `StuntOutcome.Success`.

---

## Runtime

**NOT VERIFIED**

| Expected flow | Verified |
|---------------|----------|
| Launch → Ready | **Not executed** |
| Pig idle | **Not executed** |
| HUD visible | **Not executed** |
| Audio initialized | **Not executed** |
| Motion initialized | **Not executed** |
| Systems initialized | **Not executed** |
| No exceptions | **Not executed** |

**Static scene audit:** `Prototype.unity` contains `Main Camera` + `PrototypeBootstrap` (`PrototypeWiring`, `buildOnAwake: 1`). Scene is in build settings. Single `AudioListener`. Runtime hierarchy is built by `PrototypeWiring.BuildIfNeeded()`.

**Known startup risks (documented, not verified in Play Mode):**

- False `GameRoot` missing-reference `LogError` spam during `Awake` before reflection wiring completes
- No scene directional light — pig mesh may render dark; HUD overlay should still appear

---

## Gameplay

**NOT VERIFIED**

| Flow | Verified |
|------|----------|
| Space → Start stunt | **Not executed** |
| Gesture → resolve → Success | **Not executed** |
| Score / chaos updates | **Not executed** |
| Animation / audio feedback | **Not executed** |
| Recovery → Ready | **Not executed** |
| Fail / Lucky / Recovery timer / Reset | **Not executed** |

**Static evidence:** Gesture ordering repair is correct in `GameBootstrap` init order and regression tests. Full integrated gameplay through `PrototypeWiring` + bridges + HUD remains unproven without Play Mode.

---

## PrototypeWiring

**CONDITIONAL PASS**

| Subsystem | Static result |
|-----------|---------------|
| Compile fix | **PASS** |
| Motion (Auto/Stub/Device) | **PASS** |
| Animation (Pig/Stub) | **PASS** |
| Audio/Feedback (Pig/Stub) | **PASS** |
| HUD (Pig/Legacy) | **FAIL** — cross-mode defect |

**54 mode combinations** compile and complete `BuildIfNeeded()` without compile errors.

**Invalid / problematic combination:**

| Combination | Severity | Issue |
|-------------|----------|-------|
| Pig HUD + Motion Stub (or Auto on Editor) | **Major** | `PigGameHUDController` uses `GetComponent<DeviceMotionInputProvider>()` which returns the **disabled** device provider; calibration UI shows device state instead of Stub |
| Legacy HUD + repeated `BuildIfNeeded()` | Minor | Duplicate legacy label GameObjects |
| Pig HUD + Stub animation | Informational | Dev animation debug may not bind — expected |

---

## EventBus

**PASS** (static + subagent verification)

- `EventBus.Publish` dispatches LIFO (reverse subscription order)
- `GameBootstrap.Initialize`: `stateMachine.Initialize` before `stuntController.Initialize`
- On `GestureCompletedEvent`: `StuntController` records gesture while session is still `IsActive`, then `GameStateMachine` transitions to `Resolving`
- Original bug **would not reproduce** with current production init order
- `WrongInitOrder_WouldFailRegression` negative control documents revert risk

---

## Regression Tests

**PASS** (static) / **NOT VERIFIED** (runtime)

| Repaired blocker | Regression status |
|------------------|-------------------|
| Compile (`SetAutoInitializeOnStart`) | Build-time only — no Edit Mode test; static grep confirms fix |
| Gesture ordering | **PASS** — 5 tests guard correct init order |
| Unity Test Framework | **PASS** — package in manifest; 15 NUnit tests in guarded assembly |

**Original bug reproduction attempt (static):** With production init order, gesture success path records `GestureCompleted` and resolves `StuntOutcome.Success`. With reversed init order, regression test confirms failure — bug does not reproduce when repair is intact.

---

## Device Build

**NOT VERIFIED**

| Check | Result |
|-------|--------|
| iOS build | **Not executed** — no Unity build tools |
| Android build | **Not executed** |
| Build errors / missing assets | **Not assessed** |
| On-device calibration → gesture → success | **Not executed** |

**Status: DEVICE BUILD NOT VERIFIED**

---

## Console

**NOT VERIFIED**

Play Mode console audit was not executed. Documented warnings/errors from static analysis:

| Message / pattern | Classification | Justification |
|-------------------|----------------|---------------|
| `GameRoot` missing-reference `LogError` on Awake | **Major** | Expected ordering noise; confuses first-time testers but wiring completes |
| Initial Ready cue missed (late bridge subscription) | **Minor** | Deferred; cosmetic/audio on first frame |
| Result audio double-fire | **Minor** | Deferred; does not block gameplay |
| Duplicate HUD labels on rebuild | **Minor** | Deferred; context-menu rebuild only |
| Missing `.meta` for 6 C# files | **Minor** | Unity regenerates on import; VCS/repro risk |

---

## Performance Snapshot

**NOT VERIFIED**

Startup time, FPS, memory, and GC spikes were not measured. No Play Mode session was run.

---

## Remaining Issues

Only unresolved issues at RC-1 gate:

### Critical

None newly identified. Original three critical blockers are **repaired in source** but **not runtime-verified**.

### Major

1. **No Unity verification executed** — compile, 15 Edit Mode tests, Play Mode, and device build unproven on certification machine.
2. **Pig HUD + Stub/Editor motion calibration mismatch** — default Editor workflow shows device calibration UI while gameplay uses stub motion (`PigGameHUDController.cs` line 401 `GetComponent` pattern).
3. **False `GameRoot` missing-reference errors** on runtime construction — console noise at startup.

### Minor

1. Six missing `.meta` files: `ChaosService.cs`, `BalanceSimulationRunner.cs`, `DeviceMotionInputProvider.cs`, `DeviceMotionInputSettings.cs`, `PigGameHUDController.cs`, `SystemsBuilderTests.cs`
2. Initial Ready visual/audio cue missed
3. Result audio double-fire (result + animation routes)
4. Pig HUD overlapping direct and bridged UI events
5. Legacy HUD duplicate labels on repeated `BuildIfNeeded()`
6. Animation files in Core asmdef with Integrations namespace
7. No `packages-lock.json`

---

## Recommendation

### **NOT READY**

Choose exactly one valid state. **NOT READY** is the only defensible choice at RC-1 on this machine.

**READY FOR PLAYTEST** requires executed Unity verification (compile + 15 passing Edit Mode tests + Play Mode success-path confirmation). That gate is documented in `STUNTPIG_V01_REPAIR_REPORT.md` and has not been cleared.

**READY FOR BETA** is not appropriate — no playtest data, no device validation, prototype debug coupling, runtime config mutation.

---

## Final Certification

**Would you hand this build to a first-time tester with confidence?**

### **NO**

**Engineering justification:**

The repair pass correctly addresses the defects that made the first certification a **NO**: the project should compile, the Test Framework package is declared, and gesture results should record before resolution under LIFO EventBus dispatch. Regression tests permanently guard the ordering fix.

However, release engineering cannot certify what was not executed. Without Unity:

- We cannot confirm zero compile errors after package resolve
- We cannot confirm 15/15 Edit Mode tests pass
- We cannot confirm `Space` → `S` resolves Success with score increase in `Prototype.unity`
- We cannot confirm no Play Mode exceptions beyond known noise
- We cannot produce or run a device build for the primary playtest target

Additionally, the default Editor workflow (Pig HUD + Auto/Stub motion) still presents misleading calibration UI — a first-time tester would draw wrong conclusions about motion integration even if the core loop works.

**Protect the playtest:** Run verification on a Unity 6000.x machine before external testers touch the build.

---

## Verification Methodology

### Documents read

- `STUNTPIG_V01_INTEGRATION_CERTIFICATION.md`
- `STUNTPIG_V01_REPAIR_REPORT.md`
- `STUNTPIG_V01_FOUNDATION.md`
- `STUNTPIG_V01_MOTION_SENSOR.md`
- `STUNTPIG_V01_CHARACTER_ANIMATION.md`
- `STUNTPIG_V01_SYSTEMS.md`
- `STUNTPIG_V01_AUDIO_HAPTICS.md`
- `STUNTPIG_V01_UI_UX.md`

### Agent Reach / subagents used

| Subagent | Role | Result |
|----------|------|--------|
| Unity Build Verification Agent | Packages, asmdefs, missing metas, static compile | PASS (static) |
| EventBus Verification Agent | LIFO ordering, init order, gesture flow | PASS |
| Regression Test Auditor | 15 Edit Mode tests, blocker coverage | PASS (static) |
| PrototypeWiring Auditor | Mode matrix, compile fix, cross-mode bugs | CONDITIONAL PASS |
| Scene Integrity Auditor | `Prototype.unity`, build settings, AudioListener | CONDITIONAL PASS |
| Release Certification Reviewer | Skeptical final gate decision | NOT READY |

### Commands / checks executed

```bash
which unity                                    # not found
find /Applications -name "Unity.app"         # not found
cat ProjectSettings/ProjectVersion.txt         # 6000.0.34f1
rg AssignPrivateField.*false                   # 0 code matches (docs only)
rg -c '\[Test\]' Assets/_Project/Tests/EditMode/*.cs
find Assets -name "*.cs" -exec meta check      # 6 missing .meta
rg conflict markers, duplicate classes         # clean
agent-reach doctor --json                      # attempted (environment limited)
```

### Unity version used

**6000.0.34f1** (project target) — **Editor not available on certification machine**

### Tests executed

| Suite | Executed | Result |
|-------|----------|--------|
| Edit Mode (15 tests) | **No** | NOT VERIFIED |
| Play Mode | **No** | NOT VERIFIED |
| Device | **No** | NOT VERIFIED |

---

## PASS / FAIL Summary

| Phase | Result |
|-------|--------|
| Unity Compile | **NOT VERIFIED** (static: PASS) |
| Packages | **PASS** |
| Edit Mode Tests | **NOT VERIFIED** (static: PASS) |
| Runtime | **NOT VERIFIED** |
| Gameplay | **NOT VERIFIED** |
| PrototypeWiring | **CONDITIONAL PASS** |
| EventBus | **PASS** |
| Regression Tests | **PASS** (static) / **NOT VERIFIED** (runtime) |
| Device Build | **NOT VERIFIED** |
| Console | **NOT VERIFIED** |
| Performance | **NOT VERIFIED** |
| **Overall** | **NOT READY** |

---

## Path to READY FOR PLAYTEST

On a machine with Unity 6000.0.34f1:

1. Open `/Users/sterlingdigital/StuntPig` — confirm **zero compile errors**
2. Test Runner → Edit Mode → run all **15** tests
3. Play `Prototype.unity` → `Space` → `S` → confirm HUD **Success** and score increase
4. Repeat fail (`F`), lucky (`L`), recovery timer, reset (`Backspace`) — no deadlocks
5. Build iOS or Android — confirm build succeeds
6. If hardware available: device playtest calibration → gesture → success → recovery

If steps 1–3 pass, upgrade recommendation to **READY FOR PLAYTEST** with Major/Minor issues tracked for post-playtest work.