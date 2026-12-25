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
