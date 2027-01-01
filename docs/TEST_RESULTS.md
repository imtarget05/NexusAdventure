# NexusAdventure — Verified Test Results

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux, .NET 8.0.34.

## .NET 8 CoreChecks (6/6 PASSED)
Command: `dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`
```text
PASS: collect distinct IDs
PASS: invalid item IDs
PASS: gate and finish
PASS: checkpoint bounds
PASS: respawn preserves progress
PASS: terminal state
All core checks passed.
```

## Pending
- Unity Test Runner (8 authored tests: 7 EditMode, 1 PlayMode), PlayMode smoke test, and Standalone build require Unity `6000.3.10f1` with a valid license.

## Session 6 local rerun

**Execution Date:** 2027-01-01

**Environment:** macOS arm64, .NET runtime 10.0.11 with major roll-forward.

Command: `DOTNET_ROLL_FORWARD=Major dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`

Result: **6/6 checks passed**: distinct collectible IDs, invalid IDs, gate/finish,
checkpoint bounds, progress retained after a fall, and terminal completion.
This confirms the standalone progression core; it does not verify the Unity
scene, controller integration, PlayMode behavior, build, or profiling.

Unity Test Runner, PlayMode smoke test, standalone build, and device gameplay
remain **NOT RUN** because a compatible licensed Unity Editor is unavailable.
