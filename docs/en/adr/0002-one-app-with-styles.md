# 0002. One app, with styles

Date: 2026-12-23. Status: accepted.

## Context

Aura Dock began inspired by macOS. The version with the look of Linux could be another app or an option of the same one.

## Decision

One app. `ShellStyle` says which look is in use, and the rest are options of the theme (`BarMenu`, `WindowButtonStyle`, `PanelLayout`, `TileStyle`, `LauncherTarget`). Each style is a ready set of those options, in `ThemePresets`.

`StyleSwitcher` keeps how each style was in `style-*.json`, and preserves what belongs to the person: favorites, hidden apps, the shortcuts turned off and the desktop.

## Alternatives

- **One app per system**: each could be simpler, but every correction would be done twice.

## Consequences

- A correction serves every style, and changing does not require closing the app.
- Screens ask for the option, not for the style. The exceptions are the icons of Apps and Files in the dock, and options left on automatic, such as the keys of the shortcuts. So it is possible to mix, such as the GNOME buttons on macOS.
- A new style is a new set of options, and only needs code for what does not exist yet. KDE needed the bar joined to the dock, the menu with categories and the window buttons with arrows, which now also serve the others.
