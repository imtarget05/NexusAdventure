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
- Signature: ad-hoc; not notarized or intended as a release package
- Licensing: Unity Personal entitlement resolved as assigned with unlimited
  expiry. The Editor also logged that an access token was unavailable before
  resolving the entitlement.
- Environment warning: Unity logged a TLS certificate verification error
  (`Curl error 35`). It did not prevent the build.

The original raw Editor log is not part of this checkpoint because it contains
machine-specific identifiers and local environment paths. The verified build
summary is retained here; Unity's test-run XML is preserved separately.
