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
| `site` | Page of the project | Yes |
| `app`, `dist`, `site/dist` | What the scripts build | No |
| `config` | Your settings, history and log | No, it is personal |

Create an empty `config` folder to keep the settings of development apart from the ones in `%APPDATA%\Aura Dock`.

## Texts of the screen

Write them in English, and add the Portuguese to `src\AuraDock.Infrastructure\Languages\pt-BR.json`, with the English on the left. The tests fail if one is missing or left over.

| Where | How | In the dictionary |
|---|---|---|
| C# | `T("Close")` | `Close` |
| C#, with values | `T($"{count} items")` | `{0} items` |
| C#, when the same English has two translations | `T("On", "feminine")` | `On\|feminine` |
| XAML | `{languages:Text 'Close window'}` | `Close window` |

- The text is written right there, never in a variable, because the tests read it from the code.
- A `const` cannot have `T`. Use a property: `static string Title => T("Files")`.
- What goes to a file or to the log is not translated. Save a name that never changes, and translate it when showing.
- **New language.** Create its dictionary beside `pt-BR.json` and add it to `LanguageCatalog`.

The reasons are in [ADR 0008](adr/0008-texts-in-english-with-dictionaries.md).

## Page of the project

It needs [Node](https://nodejs.org) 22 or newer, and no package. Run these in the `site` folder:

| Command | What it does |
|---|---|
| `npm run dev` | Opens the page at `http://localhost:4173` and builds it again at each change |
| `npm test` | Builds the page and checks files, links, translations and rules |
| `npm run build` | Builds into `site\dist` |

Each part of the page is a folder in `site\src\components`:

| File | What it has |
|---|---|
| `*.view.js` | The HTML |
| `*.data.js` | Texts and lists that the HTML repeats |
| `*.css` | The style. A new file also goes in `src\styles\styles.js` |
| `*.client.js` | What runs in the browser, started by `src\main.client.js` |

- **Texts.** Write them in English with `t('…')`, and add the Portuguese to `src\languages\pt-BR.json`. The build fails if one is missing or left over. When the same word has two translations, use a context: `t('On', 'light')` is `light|On`.
- **Order of the sections.** It is in `src\page.js`.
- **New wallpaper.** Put `name.webp` and `name-small.webp` in `public\wallpapers`, and a line in `wallpapers.data.js`.

The page goes online when it reaches `main`. The reasons are in [ADR 0007](adr/0007-page-in-components.md).

## Find a problem

1. Look at the end of `auradock.log`, in the settings folder. Failures of the interface go there with the line of the code.
2. If the screen is stuck, run `.\app\AuraDock.exe --quit`. If that does not help, end `AuraDock.exe` and run `Stop-Process -Name explorer -Force`.
3. To debug, close the open version and start `AuraDock.Desktop` in the editor. Stopping the debugger skips the normal closing, so the taskbar may stay hidden until the next time the app closes.

## Traps

- **Structures of Windows.** A wrong size fails without a clear reason. Add new ones to `StructureSizeTests`.
- **Names of folders.** `System`, `Dock`, `Windows` and `Fonts` hide types of WPF with the same name.
- **`System.IO`.** The `Desktop` project does not include it by itself.
- **Focus.** The dock and the bar must never take it from the app in use.
