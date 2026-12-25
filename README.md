# NexusAdventure — Crystal Causeway

**Status: Core gameplay rules (6/6 .NET 8 checks) and throughput benchmark VERIFIED. Unity 3D scene, Unity Test Runner (8 authored tests), and standalone build pending Unity `6000.3.10f1` license.**

An original 3D action-adventure obstacle expedition: collect three crystals, reach a checkpoint, avoid moving hazards, and unlock the exit gate. Built from procedural primitive geometry and an original course layout — no copied characters, levels, art, or soundtrack. Architecturally inspired by [Unity Open Project 1](https://github.com/UnityTechnologies/open-project-1) without legacy dependencies.

## Architecture
- **Core (`Assets/Core/ExpeditionState.cs`)**: Pure C# distinct collectible IDs, gate unlock, monotonic checkpoint bounds, fall counter, and terminal completion state.
- **Runtime (`Assets/Runtime/`)**: `CharacterController` movement/jumping, gravity, Input System keyboard, camera follow, rotating crystals, procedural obstacle level, restart, and runtime HUD.
- **Editor (`Assets/Editor/`)**: `ScriptableObject` level configuration, scene generator (`NexusAdventure > Generate Demo Scene`), and build entry point.
- **QA (`Assets/Tests/`, `Tools/CoreChecks/`)**: 7 authored EditMode tests, 1 PlayMode smoke test, and 6 license-free `.NET 8` core checks.

## Verified Results (2026-12-25)
- **`.NET 8 CoreChecks`**: **6/6 PASSED** (`dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release`).
- **Benchmark** (Ubuntu 24.04, 4 vCPUs, .NET 8.0.34 Release): `ExpeditionState` 100,000 full cycles (3 crystals + checkpoint + finish) in `49.76 ms` (`~0.50 µs/cycle`).
- **Pending**: Unity EditMode/PlayMode tests (8 authored), Profiler recordings, and standalone build require Unity `6000.3.10f1` with a valid license.

## Documentation
- [Architecture](ARCHITECTURE.md)
- [Technical Specification](docs/TECHNICAL_SPECIFICATION.md)
- [System Design Diagram](docs/SYSTEM_DESIGN_DIAGRAM.md)
- [Setup Guide](docs/SETUP_GUIDE.md)
- [Test Plan](docs/TEST_PLAN.md)
- [Test Results](docs/TEST_RESULTS.md)
- [Performance Report](docs/PERFORMANCE_REPORT.md)
- [Deployment Guide](docs/DEPLOYMENT_GUIDE.md)
- [Requirements Traceability Matrix](docs/RTM.md)
- [AGENTS.md](AGENTS.md)
- [LICENSE](LICENSE) · [NOTICE](NOTICE.md)

## Quick Verification
```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```
