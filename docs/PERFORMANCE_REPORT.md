# NexusAdventure — Performance Report

**Execution Date:** 2026-12-25  
**Environment:** Ubuntu 24.04 Linux (`Unix 6.18.65.0`), 4 vCPUs, .NET 8.0.34 (Release build).

| Workload | Runs | Elapsed (ms) | Result |
|---|---:|---:|---|
| `ExpeditionState` full cycle (3 crystals + checkpoint + finish) | 100,000 | 49.76 | 100,000 completed (~0.50 µs/cycle) |

## Pending
- Unity 3D scene frame times, draw calls, physics step timings, and GPU profiling require Unity `6000.3.10f1`.
