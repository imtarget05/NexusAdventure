# macOS Build Evidence

- Editor: Unity `6000.3.10f1`
- Entry method: `NexusAdventure.Editor.DemoBuilder.BuildMac`
- Command:

  ```bash
  /Applications/Unity/Hub/Editor/6000.3.10f1/Unity.app/Contents/MacOS/Unity \
    -batchmode -nographics -quit -projectPath "$PWD" \
    -executeMethod NexusAdventure.Editor.DemoBuilder.BuildMac
  ```

- Process exit: `0`
- Unity log result: `Build Finished, Result: Success.`
- Output: `Builds/NexusAdventure.app` (local and gitignored)
- Binary: Mach-O universal `x86_64` and `arm64`
- Bundle size: `102 MB`
- Executable SHA-256 (`Contents/MacOS/NexusAdventure`):
  `9620a989686fefbd109723c9db022bdfd3fda4482eb311b6b8dd83a6d50045ee`
- Signature: ad-hoc; not notarized or intended as a release package
- Licensing: Unity Personal entitlement resolved as assigned with unlimited
  expiry. The Editor also logged that an access token was unavailable before
  resolving the entitlement.
- Environment warning: Unity logged a TLS certificate verification error
  (`Curl error 35`). It did not prevent the build.

The raw Unity test-run XML reports are preserved separately with workstation
paths replaced by `PROJECT_ROOT`. The Editor build log is not retained because
it contains machine-specific identifiers and local environment paths.

## Standalone demo check

The app bundle was built and inspected, but a manual standalone playthrough and
screen recording were **not captured**. Unity Hub listed no projects, and the
Computer Use app bridge did not recognize the locally generated app bundle as
an installed application. No alternate launch/focus mechanism was used.
