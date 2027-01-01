# Verification Record

| Validation | Recorded result |
|---|---|
| .NET CoreChecks | 9/9 passed; stdout in [`corechecks.txt`](corechecks.txt) |
| Unity EditMode | 11 passed, 0 failed; full result in [`editmode.xml`](editmode.xml) |
| Unity PlayMode | 3 passed, 0 failed; full result in [`playmode.xml`](playmode.xml) |
| macOS player build | Successful universal `arm64` + `x86_64` app; see [`macos-build-summary.md`](macos-build-summary.md) |
| `Builds/NexusAdventure.app` | 102 MB local artifact, ad-hoc signed |
| Manual playthrough / touch-device test / Profiler | Not run |

The new full-run PlayMode case first failed because its test fixture set
`hazardSpeed` to zero, which `LevelConfig` correctly rejects. The fixture was
changed to a valid low speed; the rerun passed all 3 PlayMode tests. No
production-code change was needed for that setup failure.

Build and entitlement warnings are reported in the build summary. No FPS,
frame-time, or device performance number is inferred from the successful build.
