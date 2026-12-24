# Releases

[Português](../pt-BR/releasing.md)

## Number

[Semantic Versioning](https://semver.org), in `Directory.Build.props`:

| Part | Goes up when |
|---|---|
| Major | Settings of the previous version stop working |
| Minor | There is something new |
| Patch | There are only corrections |

While the major is 0, a minor version can change settings.

## Publish

1. Do the list in [Check by eye](testing.md#check-by-eye).
2. Change `<Version>` in `Directory.Build.props`.
3. In both changelogs, turn "Unreleased" into the version and the date.
4. Open a pull request to `main`, wait for the CI and merge it. `main` does not accept direct pushes.
5. Create and send the tag. A tag that was sent cannot be moved or deleted:

   ```powershell
   git tag v0.1.0
   git push origin v0.1.0
   ```

6. The `Release` workflow tests, packages and creates a **draft** on GitHub, with the zip and its SHA-256.
7. Download the zip on another computer, open it, and publish the draft.

## Signature

The program is not signed yet, so SmartScreen warns whoever downloads it. Until then, anyone can confirm that a zip was built from this code by GitHub:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64.zip --repo lucascodev/aura-dock
```

## Take a version back

Mark the release as a pre-release, say why in the notes, and publish a correction with a new number. Never replace the file of a published version.
