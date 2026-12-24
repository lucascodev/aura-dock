# Changes

[Português](CHANGELOG.pt-BR.md)

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the versions follow [Semantic Versioning](https://semver.org).

## Unreleased

### Added

- Rename several files at once, in the file manager and on the desktop: replace a text, add a text, or give a name with a number. The window shows the names before and after.
- `Ctrl+Z` undoes the last renaming, of one item or of several.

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
