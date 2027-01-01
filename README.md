# NexusAdventure — Crystal Causeway

A compact Unity 3D adventure vertical slice built around one complete loop:
cross a broken causeway, collect three crystals, open the gate, and reach the
beacon. The course is assembled from original runtime geometry and materials;
the project adds no external art, audio, or paid assets.

## Engineering problem

The existing progression model had useful deterministic rules, but no
end-to-end playable loop, persistent continue flow, generated demo scene, or
verified desktop build. This case study connects the pure C# progression core
to a modular Unity runtime and records actual test/build evidence.

## Gameplay and controls

- **Move:** WASD; on-screen directional pad is also available.
- **Jump:** Space or the on-screen jump control.
- **Pause:** Escape or the Pause button.
- **Restart:** R or the in-game restart action.
- Collect all three crystals to unseal the gate. Reach the beacon to complete
  the run.
- A moving hazard and gaps trigger a fall. Collected crystals and the last
  checkpoint are retained.
- Main menu, continue, pause/resume, save-and-return, completion, and new-run
  flows are included.

## Architecture

```mermaid
flowchart LR
  Input["Keyboard and touch controls"]
  Controller["ExpeditionController<br/>phase and gameplay orchestration"]
  Course["ExpeditionCourse<br/>generated geometry and hazards"]
  Hud["ExpeditionHud<br/>menu, HUD, pause, touch"]
  Core["ExpeditionState<br/>pure C# progression invariants"]
  Save["ExpeditionSaveStore<br/>versioned PlayerPrefs snapshot"]

  Input --> Controller
  Controller --> Course
  Controller --> Core
  Controller --> Save
  Controller --> Hud
```

`ExpeditionState` remains independent of Unity so the same source is checked by
the .NET runner. Unity-specific movement, scene objects, input, and UI live in
separate runtime modules. `DemoBuilder` writes
`Assets/Generated/Demo.unity`, persists a validated `LevelConfig`, and sets the
scene as the build entry point.

### Decisions and trade-offs

- **Original geometry instead of asset packs:** primitives and runtime-created
  materials keep the demo reproducible and avoid unverified asset rights. The
  visual result is intentionally a prototype, not a finished art pass.
- **PlayerPrefs instead of a backend:** appropriate to a local single-player
  slice and easy to reset in tests. It is not cloud sync, encrypted storage, or
  a multi-profile save system.
- **Versioned snapshot and atomic restore:** reject invalid progress before
  mutating state; unsupported or corrupt snapshots are discarded with a
  warning and a new run is offered.
- **IMGUI for the vertical slice:** avoids adding a UI package; the interface
  is functional and responsive but should be replaced or polished for a
  shipped production game.
- **No performance claims:** no frame-rate, device, or Unity Profiler
  measurements were captured.

## Quick start

Requirements: Unity `6000.3.10f1` and the package versions in
`Packages/manifest.json`.

1. Open the repository in Unity Hub with that Editor version.
2. Open `Assets/Generated/Demo.unity` or use **NexusAdventure → Generate Demo
   Scene**.
3. Press Play in the Editor and start a run from the title panel.

The scene is also generated automatically by the macOS build method. To build
from the installed Editor in batch mode:

```bash
/Applications/Unity/Hub/Editor/6000.3.10f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -nographics -quit -projectPath "$PWD" \
  -executeMethod NexusAdventure.Editor.DemoBuilder.BuildMac
```

The verified local app bundle is `Builds/NexusAdventure.app` (gitignored; not
committed). It is a universal Mach-O build for `arm64` and `x86_64`, ad-hoc
signed for local testing, and not notarized for distribution.

Run the standalone progression checks with a .NET 8 SDK:

```bash
dotnet run --project Tools/CoreChecks/CoreChecks.csproj -c Release
```

## Verification

| Check | Result |
|---|---|
| .NET progression checks | 9/9 passed |
| Unity EditMode | 11/11 passed |
| Unity PlayMode | 3/3 passed; scene bootstrap, menu/save/continue, fall recovery, crystal collection, gate unlock, and completion |
| macOS build | Succeeded; universal `arm64` + `x86_64` app bundle |
| Build output size | 102 MB local app bundle |
| Manual visual playthrough | Not completed; see [`docs/HANDOFF.md`](docs/HANDOFF.md) |
| Device/touch testing and Unity Profiler | Not run |

Test XML and a sanitized build summary are in [`docs/evidence/`](docs/evidence/).
The Unity log reported an unavailable access token before resolving an assigned
Unity Personal entitlement; the Editor tests and build succeeded. It also
reported a non-blocking Unity TLS certificate-verification warning. Neither
warning is treated as performance or gameplay evidence.

## Attribution and licensing

The repository is MIT-licensed. The design is architecturally informed by
[Unity Technologies' Open Project 1](https://github.com/UnityTechnologies/open-project-1);
no code, characters, levels, art, or audio from that project were copied into
this vertical slice. No third-party game assets were added.

## Limits and next steps

- Manual play, touch input on a device, gameplay balance, and saved progress
  across a real application relaunch still need human verification.
- PlayerPrefs is a local prototype persistence mechanism, not a durable or
  secure account save.
- The Mac build has not been notarized and is not a release artifact.
- No Unity frame time, FPS, draw-call, or device-performance result is claimed.

See [`docs/CASE_STUDY.md`](docs/CASE_STUDY.md),
[`docs/INTERVIEW.md`](docs/INTERVIEW.md), and
[`docs/HANDOFF.md`](docs/HANDOFF.md) for design rationale and evidence details.
