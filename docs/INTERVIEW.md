# Interview Notes

## 60-second overview

I turned a progression-rule prototype into a small Unity 3D adventure slice.
The player crosses a procedurally assembled causeway, collects three crystals,
reaches a checkpoint, avoids a moving obstacle, opens a gate, and finishes at a
beacon. I separated progression rules from Unity lifecycle code, added a
versioned local save/continue flow, generated a demo scene with an Editor
builder, and verified the Unity tests and a universal macOS build.

## Architecture discussion

### Why is progression state separate from the controller?

`ExpeditionState` represents game rules and invariants without `UnityEngine`.
That keeps duplicate collection, checkpoint bounds, gate requirements,
terminal completion, and restore validation deterministic and testable with
the same source in the standalone .NET project. The controller handles
Unity-specific movement and lifecycle.

### How does a run recover from a fall or restart?

A fall increments the counter and moves the character to the last reached
checkpoint; it does not clear collected crystal IDs. The save store serializes
the state and elapsed time with schema version 1. Restore validates the entire
snapshot before mutation. A malformed or incompatible snapshot is discarded
with a warning and the user can begin a fresh run.

### Why PlayerPrefs?

This is a local, single-player vertical slice. PlayerPrefs avoids building an
account or cloud backend that the game does not need. It is not encryption,
cloud sync, or a multi-profile production save system.

### How is the demo reproducible?

`DemoBuilder` creates a level asset if needed, writes
`Assets/Generated/Demo.unity`, registers it as the build scene, and exposes a
macOS build method. The tested Mac app is a local ad-hoc-signed universal
bundle; it is not notarized for release.

## Evidence and limits

- .NET checks: 9/9.
- Unity EditMode: 11/11.
- Unity PlayMode: 3/3, including the full collection → checkpoint/fall recovery
  → gate → completion flow.
- macOS build: success, 102 MB, `arm64` + `x86_64`.
- No interactive playthrough, device/touch test, FPS result, or Unity Profiler
  measurement is claimed.

## Follow-up questions to expect

- How would cloud saves reconcile concurrent updates? Define account identity,
  schema migrations, conflict policy, and server authority before adding sync.
- How would you profile this on low-end devices? Measure frame time, CPU/GPU
  bottlenecks, memory, and device-specific thermal behavior; do not infer FPS
  from the build result.
- What is required for release? Manual gameplay validation, platform signing
  and notarization, accessibility/input review, save migration tests, and
  device performance evidence.
