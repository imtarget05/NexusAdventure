# NexusAdventure — Technical Specification

- **Core Rules (`Assets/Core/ExpeditionState.cs`)**:
  - Distinct collectible tracking (`HashSet<int>`). Rejects out-of-range IDs (`< 0` or `>= Goal`) and duplicate pickups.
  - Monotonic checkpoint advancement (`id > Checkpoint && id <= LastCheckpoint`).
  - Gate unlock (`GateOpen => Collected >= Goal`).
  - Fall counter (`Fall()`) preserves crystal and checkpoint progress.
  - Terminal completion (`Finish()`): succeeds once `GateOpen` is true and locks subsequent state transitions.
- **Runtime**: `CharacterController` movement, jumping, gravity, camera follow, rotating crystals, hazard detection, restart, HUD.
- **Editor**: `ScriptableObject` level configuration and procedural scene generator (`NexusAdventure > Generate Demo Scene`).
