# Requirements

[Português](../pt-BR/requirements.md)

What Aura Dock must do. A pull request that changes one of these changes this page too.

## Who it is for

People who use Windows 11 and prefer the way macOS, GNOME or KDE works, without installing several separate tools or changing files of the system.

## What it does

| Code | Requirement |
|---|---|
| F01 | Show pinned and open apps in a dock, and open, switch and close them |
| F02 | Show a top bar with app menus, tray icons, clock and state of the computer |
| F03 | Find and open any installed app by typing part of the name, with or without accents |
| F04 | Answer the shortcuts of Windows, macOS, GNOME or KDE with its own windows, each one optional |
| F05 | Give the windows of other apps the buttons and header of the chosen style |
| F06 | Snap windows to the sides, and resize neighbors together |
| F07 | Show every open window at once, to choose one |
| F08 | Browse, copy, move, rename, compress, extract and delete files, on disks, network and WSL |
| F09 | Open PowerShell, Command Prompt, Git Bash and WSL in a terminal with tabs |
| F10 | Show and end the running programs |
| F11 | Change the settings of the computer that Windows lets other programs change |
| F12 | Show and clear the notifications of Windows, and turn Do Not Disturb on and off |
| F13 | Switch between the macOS, GNOME and KDE styles without closing, keeping the adjustments of each |
| F14 | Change the look and undo each change |
| F15 | Look for a new version, install it when confirmed and open again |
| F16 | Show the interface in the language of Windows, or in another that the person chooses |
| F17 | Show the progress of the file transfers of Windows, and pause or cancel them |

## How well it does it

| Code | Quality | How it is checked |
|---|---|---|
| Q01 | **Reversible.** Closing it, even because of an error, brings back the taskbar, the icons and the headers | By hand, before each release |
| Q02 | **No administrator.** It runs as an ordinary user, and Windows confirms each action that needs more | The app refuses to open as administrator |
| Q03 | **Private.** There is no telemetry, and the internet is used only to look for a new version, when the person asks | `UpdateNoticeTests` and review of the code |
| Q04 | **No third-party packages** in the app | `nuget.config` and review |
| Q05 | **Resilient.** A failure in one part does not close the app, except when they repeat | `FailureToleranceTests` |
| Q06 | **Safe files.** A broken file of settings never prevents it from opening | `JsonThemeRepositoryTests` |
| Q07 | **Light.** Long work happens away from the interface, which never waits for disk or network | Review and use |
| Q08 | **Local.** Dates, times and numbers follow the region chosen in Windows | `DisplayFormatsTests` |
| Q09 | **Divided.** Rules do not depend on Windows, and screens do not reach it directly | The build fails |
| Q10 | **Translated.** Every text of the screen exists in every language | `TranslationTests` |

## What it does not do

- Replace files, services or the Explorer of Windows.
- Handle passwords, PIN, encryption or activation.
- Work on Windows 10 or on Linux. The Linux part is only the look.
