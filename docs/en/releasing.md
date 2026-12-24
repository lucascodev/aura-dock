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
4. With all of it in `develop`, open a pull request from `develop` to `main`, wait for the CI and merge it. Neither accepts direct pushes.
5. In the updated `main`, create and send the tag. A tag that was sent cannot be moved or deleted:

   ```powershell
   git tag v0.1.0
   git push origin v0.1.0
   ```

6. The `Release` workflow tests, packages and creates a **draft** on GitHub, with the installer, the zip and the SHA-256 of each.
7. Download the installer on another computer, install it, open the dock, and publish the draft. After that, its files cannot change.
8. Send the new version to [winget](#winget).

## winget

Windows installs from [microsoft/winget-pkgs](https://github.com/microsoft/winget-pkgs), and each version is a pull request there. With the release published:

```powershell
winget install Microsoft.WingetCreate
wingetcreate new https://github.com/lucascodev/aura-dock/releases/download/v0.1.0/AuraDock-0.1.0-win-x64-setup.exe
```

Use `lucascodev.AuraDock` as the identifier, and accept sending it at the end. For the next versions:

```powershell
wingetcreate update lucascodev.AuraDock --version 0.2.0 --urls <address of the installer> --submit
```

The files go through antivirus programs and a person may review them. Never change the `AppId` of `installer/AuraDock.iss`, because it is how an installed version is recognized.

## Signature

The program is not signed yet, so SmartScreen warns whoever downloads it. Until then, anyone can confirm that a file was built from this code by GitHub:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64-setup.exe --repo lucascodev/aura-dock
```

[SignPath Foundation](https://signpath.org) signs open source projects for free, but only the ones that already have a release. The request comes after the first version, and needs a page with the signing policy. The publisher that Windows shows will be SignPath Foundation. The warning of SmartScreen goes away as the signed files gain reputation, not right after signing.

The rules are in the [Code signing policy](code-signing.md). SignPath asks for a link to it in the notes of each release.

## Take a version back

Mark the release as a pre-release, say why in the notes, and publish a correction with a new number. Never replace the file of a published version.
