# Engineering Handoff

## Checkpoint

- Repository: <https://github.com/imtarget05/NexusAdventure>
- Base SHA: `9e81707e99a6160c6df8f188ba4f025837349611`
- Feature branch: `feature/case-study/progression-invariants`
- Implementation commit: `380c524e4881bb857d41ebf71d1e12a6daf4ca0f`
- Handoff/evidence commit: `b7d38e9c15e1639a9b6520376c3db4ce0d1ba64c`
- Checksum and standalone-UI limitation commit: `93c5b40`
- Unity: `6000.3.10f1` (Editor version in `ProjectSettings/ProjectVersion.txt`).
- No push, merge, or paid service/deployment.

## Delivered changes

- Modular runtime controller, procedural course builder, phase model, IMGUI
  menu/HUD, keyboard and touch affordances, and `PlayerPrefs` save store.
- Progression snapshot export/restore with input validation and atomic failure.
- `DemoBuilder` to generate `Assets/Generated/Demo.unity` and build macOS.
- Expanded Unity EditMode/PlayMode tests and standalone .NET CoreChecks.
- Generated scene/config assets, package lock, Unity metadata, and updated
  README, case study, interview notes, performance caveat, and test results.

## Commands and results

| Check | Result |
|---|---|
| `~/.local/bin/dotnet8 run --project Tools/CoreChecks/CoreChecks.csproj -c Release` | 9/9 passed |
| Unity EditMode result XML | 11/11 passed |
| Unity PlayMode result XML | 3/3 passed; full run, fall recovery, gate unlock, and completion included |
| Unity `DemoBuilder.BuildMac` | Exit 0; `Build Finished, Result: Success` |
| Built app inspection | 102 MB; Mach-O universal `arm64` + `x86_64`; ad-hoc signature |
| Executable SHA-256 | `9620a989686fefbd109723c9db022bdfd3fda4482eb311b6b8dd83a6d50045ee` |
| Manual visual/playthrough | Not completed |
| Device touch test / Profiler / FPS | Not run |

See [`evidence/verification.md`](evidence/verification.md), `editmode.xml`,
`playmode.xml`, and `macos-build-summary.md` for the persisted evidence.

## Blockers and caveats

- Unity resolved an assigned Unity Personal entitlement (unlimited expiry) and
  completed both test runs and the build. The log also contained an unavailable
  access-token message, followed by successful entitlement resolution.
- The Editor log contained a TLS certificate verification warning. It did not
  prevent the local build; no external service was added or paid for.
- A local visual playthrough could not be completed: Unity Hub had no
  registered projects and the Computer Use app bridge reported the locally
  built bundle identifier as not installed. No shell/AppleScript launcher or
  focus workaround was used. The built app is available at the local,
  gitignored path `Builds/NexusAdventure.app`; no gameplay video was captured.
- The app is ad-hoc signed and not notarized. Do not describe it as a
  distributable production release.
- No profiler, gameplay FPS, touch-device, or device performance evidence is
  available.

## Next actions

1. Open `Builds/NexusAdventure.app` in a normal desktop session and manually
   verify title/menu, movement/jump, collecting all crystals, gate/exit,
   pause/resume, and save/continue after relaunch.
2. Capture a real gameplay demo and record tested device/resolution only after
   manual validation.
3. Test touch controls on a device and profile representative hardware before
   making performance claims.
4. If adding cloud persistence, first define account identity, migration, and
   conflict/recovery semantics; the current local save is single-profile.

## Portfolio summary

Delivered a modular Unity adventure vertical slice with a complete
collect-to-unlock gameplay loop, local save/continue, deterministic progression
invariants, Unity integration tests, scene generation, and a successful
universal macOS build. AI assistance implemented the runtime/save/build/test
changes and documentation; test/build results are recorded separately from
manual playthrough and profiling, which remain unverified.
