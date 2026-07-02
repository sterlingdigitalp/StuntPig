# StuntPig v0.1 Systems Layer

## What Was Built

The systems layer now acts as a lightweight gameplay control room for v0.1. It does not finalize balance. It exposes the core values and result logic so the team can tune quickly after real playtests.

Key additions:

- richer gesture metrics through existing gesture events
- weighted lucky-save and miracle-recovery rolls
- near-miss and streak-protection support
- modular score breakdowns
- independent chaos tracking
- expanded recovery tuning
- runtime tuning panel
- deterministic balance simulation report

The state machine and public gameplay loop remain unchanged.

## Architecture

The implementation keeps the existing boundaries:

- `Core` owns gameplay data, configs, scoring, lucky, chaos, recovery, and simulation.
- `Integrations` owns device motion, bridges, animation, UI, and runtime scene wiring.
- `MotionInputBridge` still converts `IMotionInputProvider` callbacks into gameplay events.
- `StuntResolver` remains the main outcome decision point.
- `ResolvingState` applies score and chaos, then publishes both legacy and detailed resolution events.

Existing consumers can keep using:

- `GestureStartedEvent`
- `GestureUpdatedEvent`
- `GestureCompletedEvent`
- `GestureFailedEvent`
- `StuntResolvedEvent`
- `ScoreChangedEvent`

New systems/debug consumers can use:

- `StuntResolutionDetailsEvent`
- `ChaosChangedEvent`

## Gesture Metrics

`GestureSampleData` and the gesture events now carry optional:

- confidence
- quality
- duration
- intensity

The old constructors still work. Debug keys and older providers remain valid.

The device motion provider now fills these values from normalized gesture progress/intensity. This is intentionally simple for v0.1; better classifiers can feed richer values later without changing the state machine.

## Lucky Engine

`LuckyEngineConfig` now supports designer-tunable rarity and modifier values:

- lucky chance
- epic chance
- disaster chance
- recovery chance
- chaos chance
- near-miss bonus
- excellent-gesture bonus
- fail-streak bonus
- max lucky chance
- streak-protection threshold/chance
- minimum accuracy for lucky save

`LuckyEngine` now returns a `LuckyRollResult` containing:

- triggered
- chance
- roll
- streak-protection flag
- forced flag

Lucky saves and miracle recoveries are separate rolls. A lucky save can convert a failed attempt into `LuckySave`. A miracle recovery affects score/recovery/chaos without requiring a new state.

## Scoring Pipeline

`ScoreCalculator.CalculateDetailed()` returns a `ScoreBreakdown`:

- base score
- gesture quality score
- lucky modifier score
- recovery bonus score
- chaos score component
- near-miss score
- combo multiplier used
- combo multiplier after result
- total score

The old `Calculate(outcome, accuracy)` method remains for compatibility.

Important fix: hard fails and timeouts now flow through score calculation, so combo reset behavior is consistent.

## Chaos Model

Chaos is separate from score.

`ChaosScoreCalculator` rewards:

- risky movement intensity
- lucky saves
- miracle recoveries
- near misses
- absurd failed outcomes

`ChaosService` tracks cumulative chaos independently from `ScoreService`, and `ChaosChangedEvent` publishes changes.

This enables future outcomes like:

- low score, high chaos
- high score, medium chaos
- lucky but messy recovery

## Recovery Model

The existing recovery timer remains.

`RecoveryConfig` now supports:

- base recovery duration
- minimum recovery duration
- maximum recovery duration
- exercise reduction amount
- success-streak reduction
- fail-streak penalty
- miracle-recovery reduction
- tick interval

`RecoveryTimerService` listens to `StuntResolutionDetailsEvent` and adjusts the next recovery duration from combo/fail/miracle context.

## Tuning Assets

Configurable assets now cover:

- `GameConfig`
- `StuntConfig`
- `ScoreConfig`
- `LuckyEngineConfig`
- `RecoveryConfig`
- `ChaosConfig`
- `CooldownConfig`
- `TuningProfile`

`GameConfig.EnsureRuntimeDefaults()` creates runtime sub-configs when the scene has no assigned assets, so the prototype remains playable without manual setup.

`TuningProfile` can reference score, lucky, recovery, chaos, and cooldown configs. `SystemsBuilder` copies profile values into the live runtime configs rather than replacing service instances.

## Runtime Debug Panel

`SystemsBuilder` now draws a lightweight runtime tuning panel with:

- force lucky toggle
- lucky percentage slider
- combo step slider
- gesture quality multiplier slider
- recovery duration slider
- chaos multiplier slider
- reset defaults button
- run simulation button
- score/chaos/state readout

The existing debug keyboard controls are unchanged:

- Space
- S
- F
- L
- R
- Backspace

## Simulation System

`BalanceSimulationRunner` runs deterministic simulated stunt attempts without entering gameplay.

It reports:

- average score
- average chaos
- lucky frequency
- success frequency
- fail frequency
- near-miss frequency
- max combo count
- average recovery
- recovery range

`SystemsBuilder.RunBalanceSimulation()` writes a readable report to:

`Application.persistentDataPath/stuntpig-systems-simulation.txt`

It also logs the report to the Unity console.

## Known Limitations

- Balance numbers are safe defaults, not final tuning.
- Simulation uses a simple triangular accuracy model, not real player telemetry.
- Epic and disaster rarity knobs are exposed but not yet fully represented as distinct result types.
- Debug tuning changes are runtime-only unless copied back into assets manually.
- No backend, persistence, leaderboards, upgrades, or economy systems were added.

## Handoff Notes

Gameplay:

- Use `StuntResolutionDetailsEvent` for richer outcome context.
- Keep `StuntOutcome` simple until the game needs more result categories.

Motion:

- Continue emitting confidence, quality, duration, and intensity through `GestureSampleData`.
- Later classifiers can improve those values without changing resolver flow.

UI:

- Use `ChaosChangedEvent` for chaos display.
- Use `StuntResolutionDetailsEvent.BreakdownSummary` for debug/result breakdowns.

Audio / Haptics:

- `LuckyTriggered`, `MiracleRecoveryTriggered`, `NearMiss`, and `StreakProtectionTriggered` are ready for special feedback.

QA:

- Validate existing debug loop first.
- Tune sliders on device.
- Run the simulation before and after large tuning changes.

Systems:

- Next useful step is creating actual asset instances under `Assets/_Project/ScriptableObjects/Config`.
- After real playtests, replace the simple simulation accuracy model with sampled telemetry distributions.
