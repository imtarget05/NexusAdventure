# NexusAdventure — Requirements Traceability Matrix

| ID | Requirement | Implementation | Verification | Status |
|---|---|---|---|---|
| NA-01 | Original Crystal Causeway concept (no copied assets) | Procedural primitives | Source review | Verified |
| NA-02 | Distinct collectibles, gate unlock, terminal state | `ExpeditionState.cs` | `CoreChecks` (9/9) | Verified |
| NA-03 | Monotonic checkpoint bounds & respawn persistence | `ExpeditionState.cs` | `CoreChecks` | Verified |
| NA-04 | 3D controller, physics, camera, HUD, ScriptableObjects | `Assets/Runtime`, `Assets/Editor` | Requires Unity `6000.3.10f1` | Pending Unity |
| NA-05 | EditMode & PlayMode tests + standalone build | `Assets/Tests` | Requires Unity `6000.3.10f1` | Pending Unity |
