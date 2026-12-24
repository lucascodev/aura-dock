# Aura Dock

![Aura Dock. Windows, your way.](brand/png/banner-en.png)

[Português](README.pt-BR.md)

A dock, top bar, menus, panels, file manager, terminal and settings for Windows 11, in the style of macOS or Linux (GNOME). Written in C# and WPF, with no third-party packages.

> The interface is in Brazilian Portuguese for now. The code and the documents are in English, and the documents are also in Portuguese.

## What it has

- **Dock and top bar** with app menus, tray icons, quick settings, calendar and notifications
- **Apps menu and search**, opened by the Windows key
- **Windows** with buttons of the chosen style, minimize animation, snapping and an overview of everything open
- **Files, terminal, task manager and trash** of its own
- **Settings** for screen, sound, network, Bluetooth, power, accounts, storage and more
- **Two styles**, macOS and GNOME, that can be mixed and changed on the spot

Everything goes back to normal when it closes. It does not replace or change files of Windows.

## Requirements

- Windows 11, 64-bit
- [.NET 10 SDK](https://dotnet.microsoft.com/download), only to build it

## Build and open

In the folder of the project:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -CreateShortcut
```

The script closes the open version, builds into `app\`, creates a shortcut on the desktop and opens the dock. Run it as an ordinary user: Aura Dock refuses to open as administrator.

To close it, right-click the dock and choose **Fechar o dock**, or run `.\app\AuraDock.exe --quit`.

## Documents

| Document | For whom |
|---|---|
| [User guide](docs/en/user-guide.md) | Who uses it: shortcuts, themes, files and limits |
| [Security and privacy](SECURITY.md) | Who wants to know what it reads and keeps |
| [Contributing](CONTRIBUTING.md) | Who wants to change something |
| [Technical documents](docs/en/README.md) | Architecture, requirements, tests, releases and decisions |
| [Brand](docs/en/brand.md) | Who will use the symbol, the name or the colors |
| [Changes](CHANGELOG.md) | What is new in each version |

## License

[MIT](LICENSE). Aura Dock is an independent project, with no connection to Apple, Microsoft or the GNOME Foundation. The names of their products belong to them.
