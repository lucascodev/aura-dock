# Architecture

[Português](../pt-BR/architecture.md)

Clean Architecture in four layers. Inside each one, the folder is the context, with the same name in all of them.

## Layers

```mermaid
flowchart TD
    Desktop["<b>AuraDock.Desktop</b><br/>WPF screens and composition"] --> UseCases
    Desktop -. "only Composition and App.xaml.cs" .-> Infrastructure
    Infrastructure["<b>AuraDock.Infrastructure</b><br/>Windows, registry, files, JSON"] --> UseCases
    UseCases["<b>AuraDock.UseCases</b><br/>use cases and contracts"] --> Domain["<b>AuraDock.Domain</b><br/>pure rules: theme, layout, terminal screen"]
```

| Layer | Has | Cannot have |
|---|---|---|
| `Domain` | Values and calculations | Anything from Windows, files or screens |
| `UseCases` | What the app does, and the interfaces it needs | Windows, WPF |
| `Infrastructure` | The implementation of those interfaces | Screens |
| `Desktop` | Windows, controls and controllers | Direct use of `Infrastructure`, outside the composition |

`Domain` and `UseCases` run on any system, and that is why their tests do too.

## Contexts

| Context | Subject |
|---|---|
| `Docking`, `TopBar`, `Tray`, `Launcher` | Dock, top bar, tray icons, apps menu and search |
| `Windowing` | Windows of the apps: header, snapping, motion, previews, overview |
| `DesktopArea`, `Wallpapers` | Desktop, widgets and wallpaper |
| `Files`, `Storage` | File manager, trash, analysis and cleaning |
| `Terminal`, `Tasks` | Terminal and task manager |
| `Notifications`, `Media`, `Focus`, `Calendars` | Notifications, Do Not Disturb, music, timer and calendar |
| `Theming`, `Icons`, `Shortcuts` | Theme, styles, treatment of icons and keyboard |
| `Computer/*` | What can be adjusted in Windows: display, sound, network, power, accounts |
| `AppUpdates` | New versions of Aura Dock itself |
| `Languages` | Language of the interface: which ones exist, the choice and the dictionaries |
| `Common` | What serves more than one context |

`Infrastructure/Native` has the declarations of Windows functions, one file per library.

## How a click becomes an action

Changing the volume in the settings:

```mermaid
sequenceDiagram
    actor Person
    participant SoundPage as SoundPage (Desktop)
    participant Port as IVolumeControl (UseCases)
    participant Volume as VolumeControl (Infrastructure)
    participant Windows
    Person->>SoundPage: drags the slider
    SoundPage->>Port: SetLevel
    Port->>Volume: implemented by
    Volume->>Windows: Core Audio
```

The page knows only the interface. `PreferencesModule`, in `Desktop/Composition`, is who chooses the implementation.

## Where the shared code is

| To | Use |
|---|---|
| Read and write JSON in the settings folder | `JsonStore` |
| Show a text in the language in use | `T("…")`, of `Translator` |
| Read and write the registry | `UserRegistry`, `MachineRegistry` |
| Tell Windows that something changed | `SettingsBroadcast` |
| Run a program of Windows or ask for administrator | `SystemProgram`, `Elevation` |
| Confirm, choose a file or ask for a text | `Confirmation`, `FilePicker`, `PromptWindow` |
| Show waiting and errors in a line of the settings | `RowActions` |

## Add a page to the settings

1. Create `Features/Preferences/<Context>/XPage.cs` with `IPreferencePage`.
2. If it uses more than one service, group them in `XServices.cs`, in the same folder.
3. Add the service to `PreferenceServices` and create it in `PreferencesModule`.
4. Put the page in the list of `PreferenceCatalog`. The order there is the order on the screen.

## What still needs work

- `Translator` is a global access, like the current culture of .NET. See [ADR 0008](adr/0008-texts-in-english-with-dictionaries.md).
- `TerminalPane`, `ShellController` and `FilesViewModel` do too much and should be divided.
- `WindowPlatform` is a global access. It was accepted because windows are created in many places. See [ADR 0003](adr/0003-organized-by-context.md).
