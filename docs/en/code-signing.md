# Code signing policy

[Português](../pt-BR/code-signing.md)

**The releases are not signed yet.** The project will ask SignPath Foundation for a free certificate. If it is accepted, this will apply to the signed versions:

> Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

Windows will then show SignPath Foundation as the publisher, because the certificate belongs to it.

## Who does what

| Role | Who | What it does |
|---|---|---|
| Author | [lucascodev](https://github.com/lucascodev) | Changes the code |
| Reviewer | [lucascodev](https://github.com/lucascodev) | Reviews every pull request from someone else before it is merged |
| Approver | [lucascodev](https://github.com/lucascodev) | Approves by hand the signature of each release |

Whoever has one of these roles must use two-factor authentication on GitHub and on SignPath.

## What is signed

- Only the program and the installer of Aura Dock, made from the code of [this repository](https://github.com/lucascodev/aura-dock).
- Only files made by GitHub Actions, in the [Release workflow](../../.github/workflows/release.yml), from a `v*` tag that cannot be moved or deleted. Nothing made on the computer of a person is signed.
- The .NET files that come along are made by Microsoft and are not signed again. Their licenses are in the `licenses` folder of the download.

## Privacy

This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

The search for a new version asks GitHub, and only when you click or turn on the daily notice. What the app reads and keeps is in [Security](../../SECURITY.md), and what GitHub does with the request is in its [privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).

## What it changes in Windows

While it is open, Aura Dock hides the taskbar and the icons of the desktop, and draws its own header over the other apps. Closing it brings them back. What you change in Windows through **Configurações** stays as you left it. How to remove it is in the [User guide](user-guide.md#install-and-remove).

## Check a file

Every release has the SHA-256 of its files and a proof that GitHub made them from this code:

```powershell
gh attestation verify AuraDock-0.1.0-win-x64-setup.exe --repo lucascodev/aura-dock
```

## Report a problem

If a signed file seems wrong or harmful, use **Security > Report a vulnerability** in this repository, and tell SignPath at support@signpath.io.
