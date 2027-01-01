# NexusAdventure — Crystal Causeway (3D Action-Adventure Prototype)

> **Recruiter Quick View:** Independently authored by **Mai Nguyen Binh Tan** (MIT License). Architecturally referenced [UnityTechnologies/open-project-1](https://github.com/UnityTechnologies/open-project-1); **no copyrighted characters, levels, art, or audio copied.**

## Personal Contributions
- **Pure C# Progression Core (`Assets/Core/ExpeditionState.cs`)**: distinct collectible tracking (`HashSet<int>`), monotonic checkpoint bounds, gate unlock logic, fall counter preserving progress, and terminal completion state.
- **Unity 3D Runtime (`Assets/Runtime/`)**: `CharacterController` movement/jumping, gravity, Input System keyboard, camera follow, rotating crystals, moving hazards, restart flow, and runtime HUD.
- **Editor & Data-Driven Config (`Assets/Editor/`)**: `ScriptableObject` `LevelConfig` and procedural scene generator (`NexusAdventure > Generate Demo Scene`).
- **Automated Tests & CI (`Tools/CoreChecks/`, `Assets/Tests/`, `.github/workflows/`)**: 6 license-free `.NET 8` core checks + 8 authored Unity tests (7 EditMode, 1 PlayMode).

## Verification Status
| Check | Status | Evidence |
|---|---|---|
| `.NET 8 CoreChecks` (6 checks) | **PASS (6/6)** | [Historical GitHub Actions run](https://github.com/imtarget05/NexusAdventure/actions/runs/51786756476); local Session 6 rerun is recorded in [Test Results](docs/TEST_RESULTS.md) |
| `.NET 8` Benchmark (4 vCPUs, Release) | **MEASURED** | `ExpeditionState`: 100,000 full cycles in `49.76ms` (`~0.50 µs/cycle`) — *.NET 8 benchmark, not Unity Profiler* |
| Unity EditMode/PlayMode (8 tests), PlayMode scene, Profiler, Build | **PENDING** | Requires local Unity `6000.3.10f1` Editor + valid license |

## Documentation
[Case Study](docs/CASE_STUDY.md) · [Interview Notes](docs/INTERVIEW.md) · [Handoff](docs/HANDOFF.md) · [Architecture](ARCHITECTURE.md) · [Technical Specification](docs/TECHNICAL_SPECIFICATION.md) · [System Design Diagram](docs/SYSTEM_DESIGN_DIAGRAM.md) · [Setup Guide](docs/SETUP_GUIDE.md) · [Test Plan](docs/TEST_PLAN.md) · [Test Results](docs/TEST_RESULTS.md) · [Performance Report](docs/PERFORMANCE_REPORT.md) · [Deployment Guide](docs/DEPLOYMENT_GUIDE.md) · [RTM](docs/RTM.md) · [AGENTS.md](AGENTS.md) · [LICENSE](LICENSE) · [NOTICE](NOTICE.md)

## Quick Run
```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```
