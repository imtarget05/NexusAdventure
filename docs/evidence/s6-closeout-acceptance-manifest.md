# NexusAdventure S6 Closeout Acceptance Manifest

- Branch: `feature/case-study/progression-invariants`
- Source HEAD: `a065c3eb94a07535b9f473d85026b0bbc6db7117`
- Existing local app: `Builds/NexusAdventure.app`
- Verification type: read-only closeout; no rebuild or app launch

## Verifiable evidence

| Item | Result | Evidence |
|---|---|---|
| Source HEAD | PASS | `a065c3eb94a07535b9f473d85026b0bbc6db7117` |
| Existing executable SHA-256 | PASS | `9620a989686fefbd109723c9db022bdfd3fda4482eb311b6b8dd83a6d50045ee` |
| EditMode raw XML | PASS | `docs/evidence/editmode.xml`: 11 testcase, 11 passed, 0 failed |
| PlayMode raw XML | PASS | `docs/evidence/playmode.xml`: 3 testcase, 3 passed, 0 failed |
| Controls source | PASS / instructions only | WASD, Space, R, Escape; touch affordances exist |
| Checkpoint/finish source | PASS / instructions only | checkpoint 2; finish beacon at `(0,1,19.5)` |

## Source-backed instructions

- Move: W/A/S/D.
- Jump: Space.
- Restart: R.
- Pause/resume: Escape.
- Progression: checkpoint marker advances to `CHECKPOINT 2`; falls respawn at
  the latest checkpoint and retain crystals/checkpoint.
- Gate/finish: collect all three crystals to open the gate; entering the
  beacon/finish area sets the completed phase.
- Save/continue: normal in-game save operations use `nexus-adventure.progress.v1`
  through `PlayerPrefs`; save-and-return can restore saved crystals/checkpoint.

These instructions describe implemented source behavior and test criteria.
They are not a recording or personal observation of the standalone app.

## Missing gameplay proof

- Cold Finder launch and visible title/menu observation.
- Real WASD/Space/R/Escape input through the standalone app.
- Crystal collection count and duplicate prevention in the standalone app.
- Moving-hazard/fall recovery and checkpoint preservation.
- Gate opening after all crystals and entry to the finish overlay.
- Pause/resume behavior.
- Save-and-return/continue and quit/relaunch persistence.
- Screenshots/video, macOS version/hardware, resolution/scaling, touch-device
  test, profiler, FPS, and performance evidence.

## Gate

**BLOCKED** — the existing app was opened through Finder and registered as
running, but its sole window remained on another macOS Space and was reported
as not on screen. Computer Use could not place or interact with that window
without a focus/screen workaround. No gameplay step was observed.

Manual gameplay remains **UNVERIFIED**. No manual gameplay claim is made.

Observed during this closeout:

- Finder navigated to `Builds` and opened `NexusAdventure.app`.
- The app process appeared in Computer Use discovery as
  `com.DefaultCompany.NexusAdventure` with one window.
- No security dialog was visible in the observed Finder/Computer Use session,
  but the window could not be brought onto the current desktop/Space.
- AX reported: "this window isn't on screen, as on another Space."
- The current-space screenshot remained blank/black, and no game UI or controls
  were visible.
- Gameplay was not attempted; no WASD, jump, checkpoint, crystal, gate,
  finish, restart, save, continue, or relaunch observation was obtained.

The app is left running only as a normal local process. No rebuild, UI takeover,
focus workaround, permission change, save manipulation, or alternate launcher
was used.

## Exact evidence hashes

- `editmode.xml`: `091c759aa9349408e77ae683a7526215b6c0299999b8923a145e7fda418bc00a`
- `playmode.xml`: `29db77ccf6fa2fc9ba9f5b48dab5057f63c932356c75a938dfafb075265d4bd8`
- `KeyboardControls.cs`: `3b969a1eee40a88a751c2f26cffce8bd0dcd9c72567a4e0703dfd37197291272`
- `ExpeditionController.cs`: `7ca0530398931d8f7322ecd77135a9ce259521c5e9122c06d0b49e53d5bdf768`

No rebuild, app launch, license action, commit, push, merge, deploy, install,
secret access, paid service, or deletion was performed.
