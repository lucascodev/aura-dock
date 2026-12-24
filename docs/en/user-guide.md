# User guide

[Português](../pt-BR/user-guide.md)

## Install and remove

The installer puts Aura Dock in `%LOCALAPPDATA%\Programs\Aura Dock`, only for your account and without asking for administrator. It keeps your settings when it updates.

To update, open **Settings > Aura Dock** and choose **Check**. If there is a new version, **Update** downloads it, closes the dock, installs and opens it again. Turn on **Tell me when there is a new version** to be told once a day. If you use the zip, the button opens the page of the download. Running the newer installer yourself also works.

To remove it, use **Settings > Apps > Installed apps** in Windows. It asks if you also want to delete your settings, and keeps them if you say no. Pictures you added to `wallpapers` stay in the folder.

## Close it

Right-click the dock and choose **Close the dock**. The Windows taskbar comes back by itself. If it does not, run `Stop-Process -Name explorer -Force`.

## Language

Aura Dock is in English and in Brazilian Portuguese. It opens in the language of Windows, and in English when it does not have that one. To choose another, open **Settings** > **Aura Dock** > **Language**. It closes and opens again, and what is running in its terminal ends.

Dates, hours and numbers follow the region of Windows, which can be changed in **Settings** > **Date, time and language**.

## Styles

In **Customize theme** > **System style**, or in the menu of the dock, choose between **macOS** and **Linux (GNOME)**. The change is immediate, and each style remembers its own adjustments. Favorites, hidden apps, shortcuts and the desktop are shared.

GNOME has a black bar with the clock in the middle, window buttons on the right, a dock that does not magnify with the Apps button at the end, the calendar next to the notifications, and the **Activities** screen, with every open window and the search. It opens with the Windows key, in the top left corner or from the bar. On macOS, turn it on in **Shortcuts** > **What the Windows key opens**.

## Shortcuts

While the dock is open, these shortcuts open its windows instead of the ones of Windows. Each one can be turned off in **Customize theme** > **Shortcuts**.

| Shortcut | Opens |
|---|---|
| Windows | Apps |
| Win+E | Files |
| Win+I | Settings |
| Win+A | Quick settings |
| Win+N | Calendar and notifications |
| Win+S | Search |
| Ctrl+Shift+Esc | Task manager |

When a program running as administrator is in front, Windows does not let the dock see the keys and opens its own version.

## App with several windows

Clicking the icon of an app with two or more windows shows all of them, to choose or close. In **Customize theme** > **Dock** > **Click on an app with several windows**, it can go to the next one at each click instead.

## Customize

Right-click the dock and choose **Customize theme** or **Edit the apps of the dock**. Changes appear and are saved at once. **Undo** goes back one change at a time.

The same can be done in the files. They are in `config\`, or in `%APPDATA%\Aura Dock` when that folder does not exist next to the app, and take effect when saved.

| File | What it controls |
|---|---|
| `theme.json` | Colors, sizes, animations, bar, menus, panels and apps menu |
| `apps.json` | Apps of the dock and their order |

If a file has a mistake, the last valid one stays and the reason goes to `auradock.log`.

### Accepted values

| Field | Options |
|---|---|
| `dock.position` | `bottom`, `left`, `right` |
| `dock.iconShape` | `rounded`, `circle`, `none` |
| `dock.indicator` | `dot`, `line`, `none` |
| `appearance.iconStyle` | `vivid`, `original`, `singleColor`, `glass`, `gray` |
| `animation.launch` | `bounce`, `pulse`, `spin`, `none` |
| `animation.minimize` | `genie`, `scale`, `none` (uses the one of Windows) |
| `topBar.background` | `transparent`, `glass`, `solid` |
| `topBar.textColor` | `auto` or a color, such as `#FFFFFF` |
| `topBar.clock` | `right`, `center` |
| `header.enabled` | `true`, `false` (keeps the header of Windows in every app) |
| `header.replaceAppButtons` | `true`, `false` (keeps the original buttons in apps that draw their own header) |
| `header.excludedApps` | Processes that keep the header of Windows, such as `["regedit"]` |
| `desktop.order` | `free`, `name`, `type`, `modified`, `size` |
| `desktop.side` | `right`, `left` |
| `menu.entrance` | `grow`, `slide`, `fade`, `none` |
| `launcher.layout` | `fullScreen`, `panel`, `list` |
| `panels.today` | `circle`, `square` |
| `files.mode` | `dark`, `light` |
| `files.favorites` | Folders of the sidebar, such as `["D:\\Photos"]` |

To use the originals of Windows, put `"enabled": false` in `launcher` (Start menu) or `panels` (calendar and quick settings).

### Add an app

```json
{ "name": "Calculator", "process": "CalculatorApp", "startApp": "Calculator" }
{ "name": "My app", "process": "myapp", "path": "C:\\Apps\\myapp.exe" }
```

`startApp` is the name in the Start menu. `process` is the name of the process, used to mark the app as open. With `"fullIcon": true`, the icon appears without the background block.

The items `{ "kind": "files" }`, `{ "kind": "settings" }` and `{ "kind": "terminal" }` open the ones of Aura Dock.

## Files

Besides folders and disks, the sidebar shows the network, mapped drives and the WSL distributions. Right-click any place for its options.

| Shortcut | Action |
|---|---|
| `Space` | Quick look |
| `Ctrl+L` | Type a path, such as `\\server\folder` |
| `Ctrl+K` | Connect to a server |
| `Ctrl+N` | New window |
| `Ctrl+H` | Show hidden files |
| `Enter` in the search | Search the subfolders too |
| `Shift+Delete` | Delete without going through the trash |
| `F2` | Rename what is selected, one item or several |
| `Ctrl+Z` | Undo the last renaming |

To rename several items, select them and press `F2`. There are three ways: replace a text, add a text before or after the name, or give one name with a number, such as `Trip 01.jpg`. The window shows each name before and after, and nothing changes until you confirm. The numbers follow the order of the screen, and the extension of the files is kept.

No file is replaced: with a name that is repeated or already exists, the button to confirm stays off. If one of the items cannot be renamed, the others go back to their names. `Ctrl+Z` undoes up to 20 renamings, until the dock closes.

## Desktop

Aura Dock shows the files of your Desktop folder in a window of its own, behind the apps. The files do not move. The icons of Windows are only hidden, and come back when the dock closes or with `"enabled": false` in `desktop`.

Widgets (calendar, use of the computer, music and notes) are added by right-clicking the background. To arrange everything from the beginning, close the dock and delete `desktop.json` in the `state` folder.

## Settings

Buttons with **Windows ↗** open the original page, because Microsoft does not let other programs change that.

- **Administrator**: renaming the computer or an account, users, remote desktop, restore point, DNS, fixed address and pausing updates show the request of Windows.
- **Color filter and night light**: they belong to Aura Dock and end when it closes. If the screen becomes unreadable, close it.
- **Pointer color**: before removing Aura Dock, change it back to **White**, because the pointers are in its folder.
- **Cleaning**: only touches known cache folders, never follows links out of them and always asks first. Project folders such as `node_modules` appear only when the file that makes them again is next to them, and are deleted for good. Large and repeated files go to the trash.
- **Undocumented parts**: choosing the sound device, the power mode, the scale of the screen and the accent color use parts of Windows that Microsoft does not document. They may stop working in a future version.

## About and help

**Settings** > **Aura Dock** shows the version. **Copy information** copies the versions of Aura Dock and Windows, the screen, the processor and the graphics card, without anything that identifies you, to paste when reporting a problem. **Settings folder** opens the folder with the settings and `auradock.log`.

## Known limits

- Only the main screen has the dock and the bar.
- The whole header is replaced only in apps with the standard title bar. In apps that draw their own, such as browsers and VS Code, only the buttons change. Apps that run as administrator stay as they are.
- The minimize animation works on the main screen. When the window comes back by Alt+Tab, it appears directly.
- The blur of the dock and menus uses the wallpaper, not the windows behind.
- Notifications need the permission of Windows, in Privacy & security. The alerts that pop up are still the ones of Windows.
- Installing updates, passwords, PIN and encryption stay in Windows.
