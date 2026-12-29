# User guide

[Português](../pt-BR/user-guide.md)

## Install and remove

The installer puts Aura Dock in `%LOCALAPPDATA%\Programs\Aura Dock`, only for your account and without asking for administrator. It keeps your settings when it updates.

To update, open **Settings > Aura Dock** and choose **Check**. If there is a new version, **Update** downloads it, closes the dock, installs and opens it again. Turn on **Tell me when there is a new version** to be told once a day. With it turned on, this page also looks when it opens, at most once an hour, and shows the new version without **Check**. If you use the zip, the button opens the page of the download. Running the newer installer yourself also works.

To remove it, use **Settings > Apps > Installed apps** in Windows. It asks if you also want to delete your settings, and keeps them if you say no. Pictures you added to `wallpapers` stay in the folder.

## Welcome

After the install, and after each update, Aura Dock opens a window with the first steps, the options that start turned off and what the version brought. What is new comes from inside the program, without the internet.

**Do not show again** stops the window from opening by itself. It stays in **Settings** > **Aura Dock** > **Welcome and what is new**, and there the same button makes it open again after each update.

## Close it

Right-click the dock and choose **Close the dock**. The Windows taskbar comes back by itself. If it does not, run `Stop-Process -Name explorer -Force`.

## Language

Aura Dock is in English and in Brazilian Portuguese. It opens in the language of Windows, and in English when it does not have that one. To choose another, open **Settings** > **Aura Dock** > **Language**. It closes and opens again, and what is running in its terminal ends.

Dates, hours and numbers follow the region of Windows, which can be changed in **Settings** > **Date, time and language**.

## Styles

In **Customize theme** > **System style**, or in the menu of the dock, choose between **macOS**, **Linux (GNOME)** and **Linux (KDE)**. The change is immediate, and each style remembers its own adjustments. Favorites, hidden apps, the shortcuts you turned off and the desktop are shared.

- **macOS** has a clear bar, colored window buttons on the left, a dock that magnifies, the apps in a panel in the middle of the screen, and quick settings in loose pieces of glass.
- **GNOME** has a black bar with the clock in the middle, window buttons on the right, a dock that does not magnify with the Apps button at the end, and the calendar next to the notifications.
- **KDE** has a single panel at the bottom, with the menu, the apps, the tray, the clock and a button that shows the desktop. It floats, and goes to the edge of the screen while a window touches it. The menu has the categories beside the apps, and the window buttons are arrows.

GNOME and KDE also open the **Activities** screen, with every open window and the search, when the mouse touches the top left corner. On macOS, turn it on in **Customize theme** > **Top bar**.

Each style has ready versions in **Customize theme** > **Variations**. An update does not change the look you already use. To get the new look of a style, choose one of its variations.

## Shortcuts

While the dock is open, it answers the shortcuts of the chosen style. The Windows key stands for Command on a Mac, and for Super or Meta on Linux.

In every style:

| Shortcut | Action |
|---|---|
| Windows | Apps, or Activities in GNOME |
| Win+E | Files |
| Win+I | Settings |
| Win+1 to Win+9 | App of the dock in that position |
| Ctrl+Shift+Esc | Task manager |

By style:

| Action | macOS | GNOME | KDE |
|---|---|---|---|
| Search | Win+Space, Win+S | Alt+F2 | Alt+Space, Alt+F2, Win+S |
| Apps | Windows | Win+A | Windows |
| Activities | Win+Ctrl+↑ | Windows | Win+W |
| Quick settings | Win+A | Win+S | Win+A |
| Calendar and notifications | Win+N | Win+N, Win+M | Win+N |
| Terminal | | Ctrl+Alt+T | Ctrl+Alt+T |
| Minimize the window | Win+M | Win+H | Win+Page Down |
| Maximize or restore the window | Win+Ctrl+F | | Win+Page Up |
| Hide the app | Win+H | | |
| Close the windows of the app | Win+Q | | |
| Hide or show the dock | Win+Alt+D | | |
| Task manager | Win+Alt+Esc | | |
| Lock | Win+Ctrl+Q | | |
| Take a screenshot | Win+Shift+3, 4 or 5 | | |

In **Customize theme** > **Shortcuts**, **Same keys as in** uses the keys of another system, or only the ones of Windows, without changing the look. Each group can be turned off, and its keys go back to Windows. **Shortcuts in use** shows what is on now.

Win+D, Win+L, Win+V and Win with the arrows stay with Windows in every style.

When a program running as administrator is in front, Windows does not let the dock see the keys and opens its own version.

## Mouse

| Action | macOS | GNOME | KDE |
|---|---|---|---|
| Middle button on an icon of the dock | Does nothing | New window | New window |
| Click on the icon of the window in use | Does nothing | Does nothing | Minimizes |
| Wheel over the sound of the bar | Does nothing | Volume | Volume |
| Middle button on the sound of the bar | Does nothing | Mutes | Mutes |

All of this can be changed in **Customize theme** > **Mouse**. There, the wheel over an icon of the dock can also switch between the windows of the app or change the volume.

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
| `dock.indicator` | `dot`, `line`, `highlight`, `none` |
| `appearance.iconStyle` | `vivid`, `original`, `singleColor`, `glass`, `gray` |
| `animation.launch` | `bounce`, `pulse`, `spin`, `none` |
| `animation.minimize` | `genie`, `scale`, `none` (uses the one of Windows) |
| `topBar.placement` | `top`, `withDock` (a single panel, with the dock at the bottom) |
| `topBar.background` | `transparent`, `glass`, `solid` |
| `topBar.textColor` | `auto` or a color, such as `#FFFFFF` |
| `topBar.clock` | `right`, `center` |
| `topBar.dateFormat` | `weekday`, `day`, `numbers` |
| `header.buttons` | `colors`, `symbols`, `arrows` |
| `header.enabled` | `true`, `false` (keeps the header of Windows in every app) |
| `header.replaceAppButtons` | `true`, `false` (keeps the original buttons in apps that draw their own header) |
| `header.excludedApps` | Processes that keep the header of Windows, such as `["regedit"]` |
| `desktop.order` | `free`, `name`, `type`, `modified`, `size` |
| `desktop.side` | `right`, `left` |
| `menu.entrance` | `grow`, `slide`, `fade`, `none` |
| `launcher.layout` | `fullScreen`, `panel`, `list`, `menu` |
| `panels.tiles` | `cards`, `pills`, `modules` |
| `panels.today` | `circle`, `square` |
| `shortcuts.keys` | `automatic` (the ones of the style), `mac`, `gnome`, `kde`, `windows` |
| `mouse.dockWheel` | `none`, `switchWindows`, `volume` |
| `mouse.middleClick` | `none`, `newWindow`, `minimize`, `close` |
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

The menu of a drive, in the sidebar or in **This PC**, has **Rename…**, **Format…** and **Eject**, according to its type. **Format…** opens the window of Windows, where you choose the file system and confirm, and it erases everything in the drive. It does not appear for the drive of Windows, nor with several drives selected.

| Shortcut | Action |
|---|---|
| `Space` | Quick look |
| `Ctrl+L` | Type a path, such as `\\server\folder` |
| `Ctrl+K` | Connect to a server |
| `Ctrl+N` | New window |
| `Ctrl+T` | New tab |
| `Ctrl+W` | Close the tab, or the window when it is the last one |
| `Ctrl+Shift+T` | Open the last closed tab again |
| `Ctrl+Shift+W` | Close the window with all of its tabs |
| `Ctrl+Tab`, `Ctrl+Shift+Tab` | Next and previous tab |
| Middle button on a folder | Open the folder in a new tab |
| `F3` | Show two folders side by side, or close the side in use |
| `Ctrl+F3` | Go to the other side |
| `Shift+F5`, `Shift+F6` | Copy or move what is selected to the other side |
| `F11` | Show or hide the information |
| `Enter` | Open what is selected, each folder in a new tab when there are several items |
| `Ctrl+Alt+N` | Create a folder and move what is selected to it |
| `Alt+Enter` | Information about what is selected, with the size of the folders |
| `F4` | Show or hide the terminal |
| `Ctrl+1` to `Ctrl+4` | Icons, list, columns or gallery |
| `Alt+1` to `Alt+7` | Put a color tag on what is selected, or take it off |
| `Ctrl` with `+`, `-` or the wheel | Larger or smaller icons |
| `Ctrl+0` | Normal size of the icons |
| `Ctrl+H` | Show hidden files |
| `Ctrl+S` | Select by pattern, such as `*.jpg` |
| `Ctrl+Shift+I` | Invert the selection |
| `Enter` in the search | Search the subfolders too |
| `Shift+Delete` | Delete without going through the trash |
| `F2` | Rename what is selected, one item or several |
| `Ctrl+V` | Paste what was copied. An image that is not in a file becomes a PNG file |
| `Ctrl+Z` | Undo the last change to the files |

To move files to the folder of another tab, drag them to the tab. Hold them over it for a moment to open the tab and choose a folder inside it.

Files can also be dropped on the places of the sidebar. In the same drive they are moved, and to another drive they are copied. Hold `Ctrl` to copy always.

To rename several items, select them and press `F2`. There are three ways: replace a text, add a text before or after the name, or give one name with a number, such as `Trip 01.jpg`. The window shows each name before and after, and nothing changes until you confirm. The numbers follow the order of the screen, and the extension of the files is kept.

No file is replaced: with a name that is repeated or already exists, the button to confirm stays off. If one of the items cannot be renamed, the others go back to their names.

### Views and groups

The button **Choose the view** changes how the items appear, and the button **Sort** also puts them in groups by type, date or size. These choices, and the order, are kept for the next time.

- **Icons** and **List.**
- **Columns.** Each folder opens beside the one it is in, and a file shows its preview. `→` enters the folder, and `←` goes back to the previous column. A click on the empty space of a column goes to its folder. The results of a search appear as a list.
- **Gallery.** A large preview, with the other files in a line below it. The groups only change the order here, without titles. Files that are only online have no preview, so that they are not downloaded.

### Size of the folders

In the button **Sort**, or in the menu of the empty space, choose **Calculate the size of the folders**. The sizes appear as they are ready, and in the end the folders go from the largest to the smallest.

Large folders take a while, because everything inside them is read. That is why it only happens when you ask. The same menu stops it, and so does going to another folder. When something changes inside a folder, its size may disappear or be out of date: calculate again, or press `F5` to clear the sizes.

### Recent files

**Recent**, at the top of the sidebar, shows the last files that were used, in Aura Dock or in other programs, with the newest first. To see where one of them is, right-click it and choose **Go to the folder of the item**. In the button **Sort**, another order is only for this list, and lasts while the tab is open.

These are the files themselves: one that is deleted there goes to the trash. Folders, files that no longer exist and files of the WSL do not appear.

The list belongs to Windows, and it is the same one of the Explorer. To turn it off, go to **Settings > Personalization > Start** in Windows, or to the options of the Explorer, in **Privacy**. **Recent** then leaves the sidebar, and what you open in Aura Dock is no longer added to the list.

### Color tags

Right-click one or more items and choose the colors. An item can have several. The tags in use appear in the sidebar, and a click on one shows everything that has it, wherever it is.

The tags stay in a list of Aura Dock, and the files are not changed. They follow what is copied, moved, renamed, deleted or undone in Aura Dock. An item that is moved or renamed in the Explorer loses its tags.

### Select by pattern

`Ctrl+S` selects the items whose names follow a pattern. The window shows how many there are while you type.

- `*` replaces any text, and `?` a single letter: `*.jpg` finds the JPG pictures, and `trip?.png` finds `trip1.png`.
- Use `;` between several patterns, such as `*.jpg; *.png`.
- Without `*` or `?`, a piece of the name is enough. Capital letters and accents make no difference.

### Documents from templates

Right-click the empty space of a folder, or the desktop, and choose **New from template…**. The list shows the files of the templates folder of Windows, and the chosen one is copied to the folder with its name and the date of today.

To add templates, choose **Add templates…**, or **Open the templates folder** when there are some already, and put there the files that you use as a start: a letter, a spreadsheet, a page.

### Compressed files

Right-click a compressed file and choose **Extract here**. The files go to a new folder with its name, and `Ctrl+Z` undoes it.

- It opens `.zip`, `.7z`, `.rar` and `.tar`, and also `.tar.gz`, `.tgz`, `.tar.bz2`, `.tar.xz` and `.tar.zst`. All but `.zip` need a Windows 11 updated since the end of 2023. Without it, the option does not appear for them.
- For a `.rar` divided in parts, such as `trip.part1.rar`, put all of the parts in the same folder and extract any of them.
- `.7z` and `.rar` files with a password are not extracted.
- When something fails, nothing is left behind. Links inside `.7z`, `.rar` and `.tar` files are left out.

To compress, **Compress to ZIP** creates a `.zip`.

### Two folders and panels

These options are also in the button **More tools**. The lines between the folders and the panels can be dragged to change the size.

- **Two folders.** The toolbar, the sidebar and the shortcuts act on the side whose name is highlighted.
- **Information.** Shows a preview, the type, the size and the dates of what is selected, or of the folder when nothing is. The size of a folder is only calculated when you ask. Files that are only online, such as the ones of OneDrive, have no preview, so that they are not downloaded.
- **Terminal.** Opens the shell of the terminal settings in the folder on the screen. When you change the folder, the shell goes along, and a `cd` in the shell changes the folder. While a command runs, or with something typed, the shell waits. While the terminal has the focus, only `F4` belongs to the file manager. Command Prompt does not follow to network folders or to names with `%`.

### Undo

`Ctrl+Z` undoes copying, moving, renaming, creating, gathering items in a new folder, compressing, extracting and moving to the trash. The menu of the folder shows what will be undone. It goes back up to 20 changes, until the dock closes.

- What was copied or created goes to the trash, and is not erased.
- No file is replaced when an item goes back to its place.
- What was deleted without the trash, or replaced by another file, cannot be brought back.

### File transfers

When a copy, a move or a deletion takes more than a moment, its progress appears in a window of Aura Dock, beside the bar, with the buttons to pause and cancel. This also applies to what is copied in the Explorer. Closing the window does not stop the transfers.

Windows still does the work, at the same speed. When it needs to ask something, such as replacing a file, its own window appears. To always use the window of Windows, turn off **Customize theme** > **Files** > **Show the file transfers in Aura Dock**.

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
- A minimized window goes to its own thumbnail in the dock. With **Show minimized windows** turned off in **Customize theme**, it goes to the icon of its app.
- The blur of the dock and menus uses the wallpaper, not the windows behind.
- Notifications need the permission of Windows, in Privacy & security. The alerts that pop up are still the ones of Windows.
- Installing updates, passwords, PIN and encryption stay in Windows.
