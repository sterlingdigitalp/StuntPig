# StuntPig Unity Runtime Repair Report

Unity-authoritative repair pass for StuntPig v0.1 after opening in **Unity 6000.5.2f1**. No new features. No architecture refactor.

## Executive Summary

**Unity compile: PASS (0 errors)**  
**Edit Mode tests: PASS (15/15)**  
**Play Mode smoke test: PASS**  
**Recommendation: READY FOR PLAYTEST**

All Safe Mode compile blockers were eliminated. Edit Mode regression suite passes. Automated Play Mode smoke test confirms `Prototype.unity` boots, reaches Ready, completes a success stunt, updates score, and returns to Ready.

Device build was not executed in this pass.

---

## Unity Version

**6000.5.2f1** (`eb73d3b415a1`)

Project opened from Safe Mode with multiple compile errors; exited with **zero compile errors**.

---

## Compile Iterations

### Pass 1 — Initial Safe Mode errors (from `Logs/Editor.log`)

| Error | Root cause | Fix |
|-------|------------|-----|
| `CS0104 Random ambiguous` in `BalanceSimulationRunner.cs` | `UnityEngine.Random` vs `System.Random` | Already resolved in source: explicit `System.Random` |
| `CS0234 StuntPig.Debug.Log` in Integrations stubs + `GameRoot` | `StuntPig.Debug` namespace shadows `UnityEngine.Debug` | Qualify logging as `UnityEngine.Debug.Log/LogError` |
| `CS1501 Tick takes 2 arguments` in `GameStateMachineTests` | API is `Tick(float)` not `Tick(context, float)` | Fixed test call |
| `CS0246 LuckyEngine not found` in `GameStateMachineTests` | Missing `using StuntPig.Core` | Added import |

**Files:** Integrations stub controllers, `GameRoot.cs`, `GameStateMachineTests.cs`

### Pass 2 — Editor certification runner

| Error | Fix |
|-------|-----|
| `CS0535 TestRunSettings` missing `Apply()` / `Dispose()` | Removed custom `TestRunSettings`; simplified `TestRunnerApi.Execute` |
| `CS0234 StuntPig.Debug.Log` in Editor runner | `UnityEngine.Debug` qualification |

**Files:** `Assets/_Project/Editor/StuntPigCertificationRunner.cs`

### Pass 3 — `PrototypeWiring` Transform helper

| Error | Fix |
|-------|-----|
| `CS0411 GetOrAddComponent type inference` | Explicit `GetOrAddComponent<T>()` calls |

**Files:** `PrototypeWiring.cs`

### Pass 4 — Test asmdef duplicate references

| Error | Fix |
|-------|-----|
| Duplicate `UnityEngine.TestRunner` references | Use `optionalUnityReferences: ["TestAssemblies"]`; remove explicit test runner refs |

**Files:** `StuntPig.Tests.asmdef`, `StuntPig.PlayModeTests.asmdef`

### Pass 5 — Play Mode runtime crash (not compile)

| Runtime error | Fix |
|---------------|-----|
| `Can't add component Transform to GameRoot` + `NullReferenceException` | `GetComponent<Transform>()` returns null on Unity objects; use `.transform` via `GetOrAddComponent` helper |

**Files:** `PrototypeWiring.cs`

**Final Unity batch compile:** `COMPILE_EXIT: 0` (`Logs/batch-compile-final.log`)

---

## Test Results

### Edit Mode — **PASS (15/15)**

Command:

```bash
Unity -batchmode -nographics \
  -runTests -testPlatform editmode -assemblyNames StuntPig.Tests \
  -testResults Logs/editmode-results-final.xml
```

| Fixture | Tests | Result |
|---------|-------|--------|
| `GameStateMachineTests` | 2 | PASS |
| `GestureOrderingRegressionTests` | 4 | PASS |
| `SystemsBuilderTests` | 3 | PASS |
| `AudioCueMappingTests` | 3 | PASS |
| `PigAnimationControllerTests` | 3 | PASS |
| **Total** | **15** | **15 PASS** |

**Post-repair test fix:** `GestureFailure_ResolvesAsFail` was flaky (random lucky save on fail). Disabled lucky chance for that test (`BaseChance = 0`).

### Play Mode smoke test — **PASS**

Command:

```bash
Unity -batchmode -nographics \
  -executeMethod StuntPig.Editor.StuntPigPlayModeSmokeRunner.RunSmokeTest
```

Result (`Logs/smoke-test-status.txt`):

```
RESULT=Passed
Smoke test passed.
```

Verified flow:

Launch → Ready → StuntActive → Gesture → Success → Score > 0 → Recovery → Ready

**Infrastructure added:**

- `PlayModeSmokeDriver.cs` — runtime smoke driver (Editor-only)
- `StuntPigPlayModeSmokeRunner.cs` — batch/menu entry point
- `PrototypeSmokeTests.cs` — Play Mode test (separate asmdef; batch discovery pending)

---

## Runtime Verification

### Console during Play Mode smoke test

| Item | Status |
|------|--------|
| Compile errors | **None** |
| Exceptions | **None** (after `EnsureChild<Transform>` fix) |
| `GameRoot` missing-reference LogErrors | **Present** (expected during wiring; non-fatal) |
| `GameBootstrap` runtime defaults warning | **Present** (expected) |
| Unity QuickSearch `ArgumentOutOfRangeException` | **Present** (Editor indexing noise; non-fatal) |

### PrototypeWiring cross-mode fix

| Item | Fix |
|------|-----|
| Pig HUD + Stub motion calibration mismatch | **Fixed** — `PigGameHUDController` uses `gameRoot.MotionInputProvider` instead of disabled `GetComponent<DeviceMotionInputProvider>()` |

---

## UI / Camera Presentation Repair (2026-07-02)

Play Mode was functionally correct but visually unusable: HUD and pig appeared microscopic in Game view.

| Issue | Fix |
|-------|-----|
| `GameHUD` default 100×100 rect | Full-screen stretch on `UI` + `GameHUD` in `PrototypeWiring` |
| Pig far from camera | Runtime `ConfigureMainCamera()` + closer scene default + 1.35× placeholder scale |
| Dark pig | Runtime directional light when scene has none |
| R looked broken | Recovery UI was invisible; timer bar now readable (R still Recovering-only) |

Full report: `STUNTPIG_UI_CAMERA_RUNTIME_REPAIR.md`

---

## Files Modified (Runtime Repair)

| File | Change |
|------|--------|
| `GameStateMachineTests.cs` | `using StuntPig.Core`; `Tick(2f)` |
| `GestureOrderingRegressionTests.cs` | Deterministic fail test (lucky chance 0) |
| `StubAnimationController.cs` | `UnityEngine.Debug` |
| `StubFeedbackController.cs` | `UnityEngine.Debug` |
| `StubMotionInputProvider.cs` | `UnityEngine.Debug` |
| `GameRoot.cs` | `UnityEngine.Debug.LogError` |
| `PrototypeWiring.cs` | Transform helper fix; `FindAnyObjectByType` |
| `PigGameHUDController.cs` | Motion provider selection fix |
| `StuntPig.Tests.asmdef` | TestAssemblies reference cleanup |
| `StuntPig.PlayModeTests.asmdef` | **Created** |
| `PrototypeSmokeTests.cs` | **Created** |
| `StuntPigCertificationRunner.cs` | **Created** (Edit Mode menu runner) |
| `StuntPigPlayModeSmokeRunner.cs` | **Created** |
| `PlayModeSmokeDriver.cs` | **Created** |

---

## Remaining Issues

### Critical

None blocking playtest.

### Major

1. **Device build not verified** — iOS/Android build and on-device motion loop not executed.
2. **Play Mode UnityTest batch discovery** — `StuntPig.PlayModeTests` not auto-discovered by `-testPlatform playmode` CLI; smoke test uses `executeMethod` workaround instead.

### Minor

1. Expected `GameRoot` Awake validation LogErrors during runtime wiring
2. Initial Ready cue may still be missed by late bridge subscription (deferred)
3. Result audio double-fire (deferred)
4. `PigAnimationController.resultHoldTimer` unused field warning
5. Missing `.meta` files for some newer C# assets (Unity regenerates on import)

---

## Final Recommendation

### **READY FOR PLAYTEST**

**Engineering justification:**

Unity 6000.5.2f1 reports **zero compile errors**. All **15 Edit Mode tests pass**, including gesture ordering regression tests. Automated Play Mode smoke test confirms the integrated `Prototype.unity` stack completes a full success stunt with score increase and recovery to Ready. The critical Play Mode crash (`EnsureChild<Transform>`) and Pig HUD Stub calibration defect are repaired.

**Not yet READY FOR DEVICE BUILD** — requires platform build + real motion validation.

---

## Agent / Tooling Used

| Agent / Tool | Role |
|--------------|------|
| Unity 6000.5.2f1 batchmode | Compile + test authority |
| Unity Build Verification (Roslyn rsp) | Pre-flight assembly compile |
| Regression Test Agent | Flaky lucky-fail test diagnosis |
| Play Mode Verification | Smoke driver + executeMethod harness |

## Commands Executed

```bash
Unity -batchmode -nographics -quit -projectPath StuntPig
Unity -batchmode -nographics -runTests -testPlatform editmode -assemblyNames StuntPig.Tests
Unity -batchmode -nographics -executeMethod StuntPig.Editor.StuntPigPlayModeSmokeRunner.RunSmokeTest
dotnet exec csc.dll @Library/Bee/artifacts/200b0aE.dag/*.rsp  # all assemblies OK
```