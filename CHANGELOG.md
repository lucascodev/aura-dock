# Changes

[Português](CHANGELOG.pt-BR.md)

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the versions follow [Semantic Versioning](https://semver.org).

## [0.8.1] - 2026-12-28

Aura Dock follows the scale of the screen while it is open, and minimized windows land on their icon.

### Changed

- The windows of Aura Dock are animated when they come back, like the ones of the apps.
- Minimizing and bringing windows back uses about 100 MB less memory on a 1920 x 1200 screen.

### Fixed

- When the scale or the resolution of the screen changes with Aura Dock open, the bar and the dock no longer cover the windows. Everything follows the new scale and stays sharp, without opening the app again.
- With the scale above 100%, the menu of the bar opened away from the pointer.
- With the scale of the screen above 100%, the minimize animation was larger than the window and ended beside the icon.
- With the pointer over the dock, the animation did not follow the icon as it changed size.
- When a window came back, the end of the last animation appeared for a moment before the new one.

## [0.8.0] - 2026-12-28

Files renames, formats and ejects a drive from its own menu.

### Added

- The menu of a drive in **Files** has **Rename…** and **Format…**, in the sidebar and in **This PC**. Formatting opens the window of Windows, and the drive of Windows is never offered.

### Fixed

- **Eject** appears in the menu of a removable drive in **This PC**, and not only in the sidebar.

## [0.7.0] - 2026-12-27

Aura Dock welcomes who arrives, tells what each version brought, and shows its own windows in the dock.

### Added

- A welcome window opens after the install and after each update, with the first steps, the options that start turned off and what the version brought. **Do not show again** stops it, and it stays in **Settings** > **Aura Dock**.

### Changed

- With **Tell me when there is a new version** turned on, the page of Aura Dock in the settings looks for a new version when it opens, at most once an hour, and shows it without **Check**. Clicking the notice opens the page with the new version already there.

### Fixed

- The windows of Aura Dock appear in the dock while they are open, each one with its own icon and name: the Task Manager, About this PC, the preferences of Aura Dock and the welcome. **Terminal**, **Settings** and **Trash** also show when they are open.
- **Files** is no longer marked as open because of another window of Aura Dock.

## [0.6.1] - 2026-12-27

### Fixed

- Sites installed as apps by Chrome have their own icon in the dock, with their windows, instead of opening inside the icon of the browser. Removing one from the dock no longer removes the others.

## [0.6.0] - 2026-12-25

The file manager finds again what was just used, and opens the compressed files that people receive. Everything works in the three styles.

### Added

- **Recent** in the sidebar of the file manager shows the last files used, with the newest first. It follows the setting of Windows that turns off the recent files.
- What is opened in the file manager and on the desktop also goes to the recent files of Windows.
- **Extract here** opens `.7z`, `.rar` and `.tar` files, with what Windows 11 already has. A `.rar` divided in parts is extracted whole.

### Fixed

- An extraction that fails does not leave a folder with only some of the files.

## [0.5.0] - 2026-12-25

The file manager shows how much everything takes, and saves steps in what is done every day. Everything works in the three styles.

### Added

- **Information** for several items at once in the menu of the files and of the desktop, or with `Alt+Enter`: the total size, what is inside the folders and which items take the most.
- The bottom of the file manager shows how many items are selected, and the size when they are files.
- With several folders selected, the information panel also calculates their size.
- **Open** and `Enter` open everything that is selected. In the file manager, each folder opens in a new tab.
- **New folder with selection…** (`Ctrl+Alt+N`) creates a folder and moves the selected items to it. `Ctrl+Z` undoes both at once.
- Files can be dropped on the places of the sidebar: folders, drives and favorites.
- The bottom of the file manager shows the free space of the drive.
- **Calculate the size of the folders**, in the button **Sort** or in the menu of the folder: each folder shows how much it takes, from the largest to the smallest.
- `Ctrl+V` saves a copied image or a screenshot as a PNG file, in the file manager and on the desktop.
- `Ctrl+Shift+T` opens again the tabs that were closed, in the same place and with the same folders.
- The file manager remembers how the files were sorted.

### Fixed

- In the file manager, dragging one of several selected items takes all of them. Before, the others lost the selection and stayed behind.

## [0.4.2] - 2026-12-25

### Fixed

- When the style or the colors change, the windows of Aura Dock that are open follow at once: the files, the terminal, the settings, the Task Manager and the others. Before, they had to be closed and opened again.

## [0.4.1] - 2026-12-25

### Fixed

- In the file manager, the icons appear side by side again, instead of one on each line in the middle of the window.

## [0.4.0] - 2026-12-24

The file manager gets what people know from the ones of macOS, GNOME and KDE. Everything works in the three styles.

### Added

- Two folders side by side in the file manager with `F3`, and `Shift+F5` and `Shift+F6` to copy or move from one to the other.
- Information panel in the file manager with `F11`: preview, type, size and dates of what is selected.
- Terminal in the file manager with `F4`. The shell follows the folder on the screen, and the folder follows the shell.
- Columns and gallery in the file manager, besides icons and list, with `Ctrl+1` to `Ctrl+4`. In columns, each folder opens beside the previous one. In the gallery, a large preview stays above the other files.
- Groups by type, date or size in the file manager. The view and the groups are kept for the next time.
- Color tags for files and folders, with `Alt+1` to `Alt+7` or the menu, and a section for them in the sidebar.
- Select by pattern in the file manager with `Ctrl+S`, such as `*.jpg`, and invert the selection with `Ctrl+Shift+I`.
- New documents from the files of your templates folder, in the file manager and on the desktop.

### Fixed

- In the file manager, what is selected stays selected when something else changes in the folder.

## [0.3.0] - 2026-12-24

The KDE style arrives, and the file manager gets tabs, undo and its own window for transfers.

### Added

- Rename several files at once, in the file manager and on the desktop: replace a text, add a text, or give a name with a number. The window shows the names before and after.
- Tabs in the file manager, with `Ctrl+T`, `Ctrl+W` and `Ctrl+Tab`. The middle button opens a folder in a tab, and files can be dragged from one tab to another.
- `Ctrl+Z` undoes the last changes to the files: copying, moving, renaming, creating, compressing, extracting and moving to the trash.
- `Ctrl` with `+`, `-`, `0` or the wheel changes the size of the icons in the file manager.
- Copying, moving and deleting files, here or in the Explorer, show the progress in a window with the look of the style, with pause and cancel. It can be turned off in **Customize theme** > **Files**.
- KDE style, with a single panel at the bottom, the menu with categories, a button that shows the desktop, and light, dark and attached versions.
- Each style has the shortcuts of its system, such as `Win+Space` for the search on macOS, `Win+A` for the apps in GNOME and `Win+W` for the open windows in KDE. The keys of another system can be used without changing the look, and the settings list the ones in use.
- `Win+1` to `Win+9` open the apps of the dock.
- Mouse options: the wheel and the middle button over the icons of the dock, minimizing by clicking the icon of the window in use, and the volume with the wheel over the sound.
- New options in the theme: place of the bar, date format, corners of the panels, and quick settings in loose pieces.

### Changed

- The macOS and GNOME styles are closer to the current versions of those systems. To see it in a style you already use, choose one of its variations in **Customize theme**.
- On macOS, the apps open in a panel in the middle of the screen, and `Win+Space`, `Win+M`, `Win+H` and `Win+Q` now do what Command does on a Mac. In GNOME, `Win+A`, `Win+S` and `Win+H` also follow the system. To go back, choose **Windows** in **Customize theme** > **Shortcuts** > **Same keys as in**.

### Fixed

- After changing the style or the size of the dock, maximized windows no longer stay under it.
- Minimizing many windows at once no longer closes Aura Dock.
- The sound of Windows no longer appears in the tray beside the one of the bar.
- The panels and menus of the tray apps, such as OneDrive, open next to their icon in the bar.
- In GNOME, the buttons of the windows of Aura Dock follow the order of the system: minimize, maximize and close.

## [0.2.0] - 2026-12-24

The interface is now also in English.

### Added

- Interface in English. Aura Dock opens in the language of Windows, and the settings have an option to choose another.
- Four wallpapers: Aura Day, Aura Night, D20 and Keyboard.

### Changed

- Eight wallpapers were drawn again: Circuit, Code Rain, Servers, Monitor, Breeze, Dunes, Jade and Silk.

### Fixed

- With Windows in English, the apps menu puts apps of Windows such as Notepad and Control Panel in the right category.

## [0.1.0] - 2026-12-23

First public version.

### Added

- Dock, top bar, app menus, quick settings, calendar and notifications.
- Apps menu, search and the shortcuts of the Windows key.
- macOS and GNOME styles, with an editor for the theme and for the apps of the dock.
- Header and buttons of the chosen style on the windows of other apps.
- Minimize animation, snapping, joint resize and the overview of open windows.
- Desktop with widgets, wallpapers, file manager, trash, terminal and task manager.
- Settings for the computer, from screen and sound to storage and accounts.
- Installer for one account, without administrator, that closes the dock before updating or removing.
- Search for a new version in the settings, with an optional daily notice, and update in one click.
- About page, with the version and a button that copies what helps to report a problem.

### Security

- First security review. What it found is in [ADR 0004](docs/en/adr/0004-security-model.md).
