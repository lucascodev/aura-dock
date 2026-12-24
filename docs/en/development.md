# Development

[Português](../pt-BR/development.md)

## Prepare the computer

- Windows 11, 64-bit
- [.NET 10 SDK](https://dotnet.microsoft.com/download). `global.json` accepts any 10.0 version
- Visual Studio 2026, Rider or VS Code, if you want an editor. Open `AuraDock.slnx`

The first build downloads the Windows SDK reference and needs internet.

## Commands

Run them in the folder of the project. If PowerShell blocks scripts, put `powershell -ExecutionPolicy Bypass -File` before the path.

| Command | What it does |
|---|---|
| `.\build.ps1` | Closes the open version, builds into `app\` and opens it |
| `.\tools\test.ps1` | Runs every test |
| `.\tools\test.ps1 -Filter Snap` | Runs the tests with that text in the name |
| `.\tools\check-docs.ps1` | Checks the links, and that every document exists in both languages |
| `.\tools\check-windows.ps1` | Writes the order of the open windows to `config\janelas.txt`, to investigate a window in the wrong place |
| `.\tools\package.ps1` | Creates the zip and the installer of a release in `dist\`. The installer needs [Inno Setup 6](https://jrsoftware.org/isdl.php), and `-SkipInstaller` leaves it out |
| `.\tools\test-installer.ps1` | Installs, updates and removes Aura Dock for real. It is for the CI |

## Folders

| Folder | What it has | In Git |
|---|---|---|
| `src` | The four layers | Yes |
| `tests` | Tests and their runner | Yes |
| `docs` | Documents in `en` and `pt-BR` | Yes |
| `tools` | Scripts | Yes |
| `installer` | Script of the installer | Yes |
| `assets/brand` | Symbol, logo, icon and banners | Yes |
| `wallpapers` | Wallpapers of the project | Yes |
| `app`, `dist` | What the scripts build | No |
| `config` | Your settings, history and log | No, it is personal |

Create an empty `config` folder to keep the settings of development apart from the ones in `%APPDATA%\Aura Dock`.

## Find a problem

1. Look at the end of `auradock.log`, in the settings folder. Failures of the interface go there with the line of the code.
2. If the screen is stuck, run `.\app\AuraDock.exe --quit`. If that does not help, end `AuraDock.exe` and run `Stop-Process -Name explorer -Force`.
3. To debug, close the open version and start `AuraDock.Desktop` in the editor. Stopping the debugger skips the normal closing, so the taskbar may stay hidden until the next time the app closes.

## Traps

- **Structures of Windows.** A wrong size fails without a clear reason. Add new ones to `StructureSizeTests`.
- **Names of folders.** `System`, `Dock`, `Windows` and `Fonts` hide types of WPF with the same name.
- **`System.IO`.** The `Desktop` project does not include it by itself.
- **Focus.** The dock and the bar must never take it from the app in use.
