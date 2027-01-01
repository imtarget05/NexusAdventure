# NexusAdventure — Verification Results

## Session 6

**Editor:** Unity `6000.3.10f1`
**Project test platform:** macOS ARM64 workstation

### .NET progression checks — 9/9 passed

Command: `~/.local/bin/dotnet8 run --project Tools/CoreChecks/CoreChecks.csproj -c Release`

```text
PASS: collect distinct IDs
PASS: invalid item IDs
PASS: gate and finish
PASS: checkpoint bounds
PASS: respawn preserves progress
PASS: terminal state
PASS: save restore
PASS: invalid restore is atomic
PASS: completion restore requires goal
All core checks passed.
```

### Unity Test Runner

- EditMode: **11 passed, 0 failed** — [`evidence/editmode.xml`](evidence/editmode.xml)
- PlayMode: **3 passed, 0 failed** — [`evidence/playmode.xml`](evidence/playmode.xml)

The PlayMode cases verify course bootstrap, menu → new run → pause →
save/return → continue, and crystal collection → checkpoint/fall recovery →
gate unlock → completion. The tests do not substitute for a human gameplay
playthrough.

### macOS build

- Result: **Succeeded** using `NexusAdventure.Editor.DemoBuilder.BuildMac`.
- Bundle: local `Builds/NexusAdventure.app`, universal `arm64` + `x86_64`,
  102 MB, ad-hoc signed.
- Sanitized command/result summary: [`evidence/macos-build-summary.md`](evidence/macos-build-summary.md)

### Not run

- Manual visual playthrough, device touch input, gameplay profiling, FPS, and
  device performance measurements.
- The Unity log included an unavailable access-token message before successful
  Unity Personal entitlement resolution, and a non-blocking TLS certificate
  verification warning. The test runs and build still completed successfully.

Historical 6/6 CoreChecks and the older .NET microbenchmark are recorded in
repository history; they are not results for this Session 6 implementation.
