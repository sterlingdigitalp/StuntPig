# StuntPig Fun Sprint B

## Summary

Fun Sprint B focused only on the pig's procedural acting. No gameplay rules, scoring, sequencer logic, systems tuning, motion detection, camera, HUD, audio routing, or new art were changed.

Recommendation: **NOT READY**

Reason: the character-feel pass is implemented, but Unity batch mode did not reach compile/test output and the required 15 Play Mode runs could not be completed from this environment. The work should be opened in Unity and verified before declaring it ready for internal phone playtest.

## Files Changed

| File | Why |
|---|---|
| `Assets/_Project/Scripts/Animation/PigAnimationController.cs` | Tuned act-specific procedural pose overlays for Acts 0, 1, 5, 6, 9, and 10. Added visual-only helper functions for beat envelopes, ear posing, leg compression, leg scramble, and easing. |
| `STUNTPIG_FUN_SPRINT_B.md` | Sprint handoff and verification record. |

## Emotional Improvements

### Act 0 - Commit

Before: one early hoof tap, then mostly calm waiting.

After: repeated uneven hoof taps, a player-facing glance around 2 seconds, slower calmer breathing, tiny ear twitches, tail-tip curiosity, and a final impatient-but-committed body jitter before Act 1.

Predicted reaction: "It knows I'm there."

### Act 1 - Approach

Before: clean sine-wave leaning that could read like oscillation.

After: asymmetrical carving with small center-crossing catch wobble, head following lean direction, delayed tail follow-through, inside/outside ear behavior, and leg compression tied to lean.

Predicted reaction: "The pig is trying to balance."

### Act 5 - Pop

Before: good launch, but somewhat soft squash/stretch and a brief tail spike.

After: explicit preload, sharp stretch impulse, stronger silhouette hold, clearer ears/legs/tail shapes, and a more explosive vertical pop.

Predicted reaction: "Whoa, it launched."

### Act 6 - Flip

Before: high visual energy, but head/tail motion risked becoming noisy.

After: lower-noise fear read with ramped tail spin, head tracking the rotation, pinned/flared ears, scrambling legs, and damped generic gesture shake during this act.

Predicted reaction: "That pig is scared but hanging on."

### Act 9 - Landing

Before: impact squash recovered too evenly.

After: short pre-impact alert, fast compression, held shock, slower recovery, ears perking late, legs absorbing, and a small relief beat after the hit.

Predicted reaction: "It survived that."

### Act 10 - Celebrate

Before: celebration was front-loaded and could feel finished before the act ended.

After: earlier delight, chest-out pride, shorter spin, readable held bow, late glance toward the player, softer tail wag, and a final alive idle that implies "Again?"

Predicted reaction: "I like that pig."

## Before / After Timing

| Beat | Before | After |
|---|---|---|
| Act 0 hoof/personality | Mostly first 0.5s | Taps at ~0.3s, 0.8s, 1.6s, 2.8s, 4.1s plus player glance |
| Act 1 balance | Continuous sine | Delayed tail, asymmetric ears, center catch wobble each pump |
| Act 5 pop | ~0.26s launch with mild stretch | 0.08s preload, 0.16s snap, 0.14s air silhouette hold |
| Act 6 flip | Binary tail jump and fast head shake | Tail ramps to readable panic, head tracks rotation, gesture shake damped |
| Act 9 impact | 0.10s anticipation, 0.08s hit, 0.09s hold, 0.42s recovery | Same structure, but with ears/legs/head relief layered into the phases |
| Act 10 bow/player beat | Bow ~2.6-3.0s, late twitch ~5.4s | Bow held ~2.6-3.35s, player glance ~4.75-5.65s, alive tail after |

## Agent Reach / Subagents

Agent Reach:

- `agent-reach doctor --json` was run after granting local Agent Reach state-folder access.
- Exa web search via `mcporter` was used for a lightweight inspiration pass on procedural character acting, secondary action, anticipation, and head tracking.
- `agent-reach check-update` reported Agent Reach is current at v1.5.0.

Subagents:

- Pixar Acting Specialist
- Character Animation Director
- Gameplay Feel Reviewer

## Verification

Static checks run:

- Conflict marker scan on `PigAnimationController.cs`: clean.
- Duplicate C# filename scan: clean.
- asmdef/package scan: `com.unity.test-framework` is present and test assemblies reference the expected project assemblies.

Unity:

- Unity CLI launched from `/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/MacOS/Unity`.
- Licensing eventually resolved to Unity Personal.
- Batch mode then hung before project import, compile output, test output, or a test results XML file.
- The process was stopped manually after no further log progress.

Play Mode:

- Not completed. The required 15 complete runs were blocked because Unity batch mode never reached Play Mode or Edit Mode execution.

## Manual Play Mode Checklist

Run at least 15 complete Magic Six attempts and judge only whether the pig feels more alive:

1. Five success-path runs.
2. Five fail-path runs.
3. Five messy/near-miss runs, including Lucky Save if available.
4. Watch Act 0 for player awareness and no dead air.
5. Watch Act 1 for balancing rather than mechanical oscillation.
6. Watch Act 5 for one clean explosive read.
7. Watch Act 6 for fear without visual noise.
8. Watch Act 9 for shock, pause, then relief.
9. Watch Act 10 for shared celebration and a final "Again?" feeling.

## Known Risks

- This pass changes only transform choreography, but `PigAnimationController` also publishes animation cue events elsewhere. I avoided changing cue emission.
- Act 5 polish is act-specific; `PlayStuntStart()` was not retimed to avoid affecting generic stunt start.
- Act 6 still receives the generic gesture overlay, but its effect is damped during the flip.
- No phone, Play Mode, or compiled Unity verification was completed in this environment.
