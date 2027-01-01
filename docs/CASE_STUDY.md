# Case study: progression invariants in a 3D adventure

## Problem

Collectibles, checkpoints, death, and level completion can be triggered in
unexpected orders. A repeated collectible must not count twice, a fall must not
erase earned progress, and a completed run must not mutate again.

## Design

`Assets/Core/ExpeditionState.cs` is a Unity-independent state model. A
`HashSet<int>` tracks distinct collectible identities; checkpoint values are
bounded and monotonic; the gate opens only when the goal count is reached; a
fall increments a counter without clearing progression; and completion is
terminal.

The controller and generated Unity course consume that state, while the
standalone .NET project links the same source file for fast deterministic
checks. The model stays separate from `CharacterController`, scene objects, and
Unity lifecycle so core rules can be tested without an Editor.

## Trade-offs

- The core stores integer collectible IDs and a configured goal instead of
  Unity object references. This keeps tests deterministic, but the scene must
  assign unique IDs consistently.
- Progress is retained on fall, matching this prototype's checkpoint loop.
  Persistent save data across application restarts is not implemented here.
- A tiny pure-C# rules layer is preferred over introducing a game framework or
  adding a database to a local single-player prototype.

## Evidence and limits

- Local Session 6 checks: **6/6 passed** with the standalone .NET runner.
- The repository also contains 8 authored Unity tests; they were **not run**.
- Unity `6000.3.10f1` import, generated scene, gameplay, device behavior,
  standalone build, and profiler results remain unverified.

## Attribution

The project is independently authored and MIT-licensed. Its architecture
references Unity Open Project 1; no source code, characters, levels, art, or
audio from that project were copied for this case study.

## AI assistance

AI assistance was used to review the existing progression model, execute its
standalone checks, and prepare evidence and interview documentation. The model
and game project predate this session; no new gameplay implementation is
claimed here.
