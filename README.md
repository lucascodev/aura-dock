# Aura Dock

![Aura Dock. Windows, your way.](assets/brand/png/banner-en.png)

[![Version](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2Flucascodev%2Faura-dock%2Fmain%2FDirectory.Build.props&query=%2F%2FVersion&style=flat-square&color=2563EB&label=version)](CHANGELOG.md)
[![CI](https://img.shields.io/github/actions/workflow/status/lucascodev/aura-dock/ci.yml?branch=main&style=flat-square&label=CI)](https://github.com/lucascodev/aura-dock/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-2563EB?style=flat-square)](LICENSE)
![Windows 11](https://img.shields.io/badge/Windows-11-0078D4?style=flat-square)
[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download)
[![Stars](https://img.shields.io/github/stars/lucascodev/aura-dock?style=flat-square&logo=github&label=stars&color=F5C518)](https://github.com/lucascodev/aura-dock/stargazers)
[![Sponsor](https://img.shields.io/badge/sponsor-GitHub_Sponsors-EA4AAA?style=flat-square&logo=githubsponsors&logoColor=white)](https://github.com/sponsors/lucascodev)

[Português](README.pt-BR.md)

A dock, top bar, menus, panels, file manager, terminal and settings for Windows 11, in the style of macOS or Linux® (GNOME and KDE). Written in C# and WPF, with no third-party packages.

> The interface and the documents are in English and in Brazilian Portuguese. Aura Dock opens in the language of Windows, and you can choose the other in the settings.

![Aura Dock opening the terminal, searching apps, changing the wallpaper and switching from the macOS style to the GNOME style](assets/demo/aura-dock-en.gif)

The same tour in the GNOME style, also on Windows:

![Aura Dock in the GNOME style, opening the terminal, the apps, the quick settings and the wallpapers](assets/demo/aura-dock-gnome-en.gif)

And in the KDE style:

![Aura Dock in the KDE style, with a single panel at the bottom, opening the terminal, the apps, the quick settings and the wallpapers](assets/demo/aura-dock-kde-en.gif)

*Recorded in the [browser demo](https://lucascodev.github.io/aura-dock/), where you can try it before installing.*

## What it has

- **Dock and top bar** with app menus, tray icons, quick settings, calendar and notifications
- **Apps menu and search**, opened by the Windows key
- **Windows** with buttons of the chosen style, minimize animation, snapping and an overview of everything open
- **Files, terminal, task manager and trash** of its own
- **Settings** for screen, sound, network, Bluetooth, power, accounts, storage and more
- **Three styles**, macOS, GNOME and KDE, that can be mixed and changed on the spot

Everything goes back to normal when it closes. It does not replace or change files of Windows.

## Why Aura Dock

I tried many plugins and themes to make Windows look the way I wanted. There was always something broken, and little I could adjust. So I built my own.

- **One app instead of several.** The dock, the top bar, the file manager, the terminal and the settings share the same look and the same theme.
- **Three styles.** Switch between macOS, GNOME and KDE on the spot. Each one has the look, the shortcuts and the mouse of its system, and remembers its own adjustments.
- **Reversible.** Close it, and the Windows taskbar, icons and title bars come back. No system file is changed.
- **Private.** No telemetry. It only goes online to look for a new version, when you ask or turn on the daily notice.
- **Light.** About 0.3% of CPU and 270 MB of memory, measured for one minute of normal use on my desktop.

## Install

1. Download the file that ends in `setup.exe` from the [latest version](https://github.com/lucascodev/aura-dock/releases/latest). It needs Windows 11, 64-bit.
2. Open it and choose the language of the installer. It does not ask for administrator, and .NET comes with it.
3. If Windows shows a blue warning, choose **More info** > **Run anyway**. It appears because the program is not signed yet. [Releases](docs/en/releasing.md#signature) explains how to confirm that the file was built from this code.

To close it, right-click the dock and choose **Close the dock**. How to update and remove it is in the [User guide](docs/en/user-guide.md#install-and-remove), and what is new in each version is in [Changes](CHANGELOG.md).

## Build it yourself

It needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). In the folder of the project:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -CreateShortcut
```

The script closes the open version, builds into `app\`, creates a shortcut on the desktop and opens the dock. Run it as an ordinary user: Aura Dock refuses to open as administrator.

To close this version by command, run `.\app\AuraDock.exe --quit`.

## Documents

| Document | For whom |
|---|---|
| [User guide](docs/en/user-guide.md) | Who uses it: shortcuts, themes, files and limits |
| [Security and privacy](SECURITY.md) | Who wants to know what it reads and keeps |
| [Contributing](CONTRIBUTING.md) | Who wants to change something |
| [Technical documents](docs/en/README.md) | Architecture, requirements, tests, releases and decisions |
| [Brand](docs/en/brand.md) | Who will use the symbol, the name or the colors |
| [Notices](NOTICE.md) | Trademarks, inspiration and licenses |
| [Changes](CHANGELOG.md) | What is new in each version |

## Roadmap

What comes next, without dates. The order can change with what people ask for.

- [ ] Dock and top bar on every screen
- [ ] Signed installer
- [ ] Install and update with winget
- [ ] More languages
- [x] Rename several files at once

Missing something? [Send an idea](https://github.com/lucascodev/aura-dock/issues/new/choose).

## Support the project

- Leave a [star](https://github.com/lucascodev/aura-dock). It helps other people find Aura Dock.
- [Sponsor the development](https://github.com/sponsors/lucascodev) on GitHub Sponsors.
- [Report a problem or send an idea](https://github.com/lucascodev/aura-dock/issues/new/choose).

## Code signing policy

The releases are not signed yet. Who approves them, what will be signed and how to check a file are in the [Code signing policy](docs/en/code-signing.md).

## License

[MIT](LICENSE). Aura Dock is an independent project, inspired by macOS, GNOME and KDE, with no connection to Apple, Microsoft, the GNOME Foundation or KDE e.V.. The trademarks and the licenses of what comes in the download are in [Notices](NOTICE.md).
