# NexusAdventure Manual Playthrough Checklist

This is a blank checklist for a human tester. No manual result has been
recorded yet. Do not mark a row PASS without personally observing it in the
standalone app.

## Test session

- Tester:
- Date/time and time zone:
- macOS version / hardware:
- Display resolution and scaling:
- App path: `Builds/NexusAdventure.app`
- App identifier: `com.DefaultCompany.NexusAdventure`
- Executable SHA-256 expected:
  `9620a989686fefbd109723c9db022bdfd3fda4482eb311b6b8dd83a6d50045ee`
- Unity Editor entitlement/license: unchanged; no license action is part of
  this test.
- Screen recording or screenshots path (optional):
- Overall result: [ ] PASS  [ ] FAIL  [ ] BLOCKED

## Before starting

1. In Finder, navigate to the repository's local `Builds` folder and open
   `NexusAdventure.app` using the normal macOS app workflow. Do not use a
   terminal launch, focus workaround, or alternate launcher.
2. Verify the app opens. If macOS prevents opening it, stop and record the
   exact visible message; do not change security or signing settings for this
   checklist.
3. If an existing local save matters, do not choose **START A NEW RUN**. That
   action deletes the current `nexus-adventure.progress.v1` save. Choose
   **CONTINUE EXPEDITION** if offered, or obtain approval before replacing
   valuable local progress.
4. Record observations below while testing. The expected behavior is a
   criterion, not evidence that it occurred.

## Playthrough steps

| # | Action | Expected result | Actual observation (leave blank until tested) | Result |
|---|---|---|---|---|
| 1 | At the title menu, inspect the title, objective text, and available start/continue actions. | `CRYSTAL CAUSEWAY` and the objective to recover every crystal and reach the beacon are visible. Continue appears only when a valid saved run is available; otherwise the begin action is shown. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 2 | Begin a new run only if replacing local progress is acceptable. Observe the course and HUD. | Run starts on the first deck. HUD shows `CRYSTALS 0 / 3`, `CHECKPOINT 1`, `GATE SEALED`, and a fall count. The gate blocks the route to the beacon. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 3 | Use W/A/S/D to move, Space to jump, and move the camera view across the course. | Player moves in the expected directions, Space jumps while grounded, and the camera follows the player. Movement remains controllable across the stepping islands. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 4 | Reach and pass through the first crystal on the stepping islands. Approach it again after collection if safe. | First crystal disappears; HUD advances from 0/3 to 1/3 once. Re-approaching does not increment the count again. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 5 | Reach the green checkpoint marker on the middle deck (around the center of the course). | HUD advances to `CHECKPOINT 2`. The checkpoint indicator is visible and the run can be paused/saved. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 6 | Cause one controlled fall, either by missing a platform or contacting the moving obstacle. | Player returns to the latest checkpoint; fall count increases by one; already collected crystals and checkpoint progress remain unchanged. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 7 | Collect the remaining crystals on the route and middle/final deck. | Each remaining crystal disappears and increments the count once; HUD reaches 3/3. `GATE OPEN` is shown and the gate is removed from the route. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 8 | Walk through the open gate to the green exit/beacon. | The `CAUSEWAY CLEARED` completion overlay appears and displays the elapsed run time. The completed state remains visible until an offered action is chosen. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 9 | Select **PLAY AGAIN** (only if resetting this test run is acceptable), or start another run from the menu. | A fresh run begins with 0/3 crystals, the initial checkpoint, a sealed gate, and reset run progress. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 10 | During a disposable run, pause using the on-screen **PAUSE** button or Escape. Select **RESUME**. | Pause overlay appears without advancing gameplay; Resume returns to the active run with progress intact. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 11 | During a disposable run, collect at least one crystal and reach the checkpoint. Pause, choose **SAVE & RETURN TO MENU**, then choose **CONTINUE EXPEDITION**. | Menu offers Continue. Continuing restores collected crystal count and removes collected crystal(s), restores the latest checkpoint, and preserves the run's progress. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 12 | After saving a disposable run, quit normally with Command-Q. Reopen the app from Finder and choose **CONTINUE EXPEDITION**. | App returns to the menu. Continue is available; resuming restores the saved crystal/checkpoint progress and hides already collected crystals. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |
| 13 | Inspect the app after the run for a crash, stuck input, missing UI, or progression that cannot continue. | No crash or unrecoverable stuck state occurs during the tested route; any issue is recorded below with the step and reproduction details. |  | [ ] PASS [ ] FAIL [ ] BLOCKED |

## Notes and defects

- Step number / reproduction:
- Expected:
- Observed:
- Screenshot/video reference:

## Completion record

- Steps passed:
- Steps failed:
- Steps blocked:
- Did this test replace an existing save?:
- Was the app quit and relaunched?:
- Evidence files saved at:
- Tester conclusion:

Keep actual observations and evidence attached to the tester/session. This
checklist alone is not a playthrough result, video, device test, profiler
result, or proof of performance.
