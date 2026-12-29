# Tests

[Português](../pt-BR/testing.md)

```powershell
.\tools\test.ps1
```

| Project | What it tests | Where it runs |
|---|---|---|
| `AuraDock.Tests` | Rules of `Domain` and `UseCases` | Any system |
| `AuraDock.Infrastructure.Tests` | Files, JSON, cleaning and structures of Windows | Windows |
| `AuraDock.Testing` | The runner. See [ADR 0005](adr/0005-own-test-runner.md) | |
| `site/tests` | The page of the project. Runs with `npm test`, see [Development](development.md#page-of-the-project) | Any system with Node |

They run on every pull request.

## What needs a test

1. **What deletes files.** It must prove what is deleted and what is kept.
2. **What checks text from outside**, such as names that go to a command.
3. **Rules and calculations**, such as snapping, search and schedules.
4. **A corrected problem**, with a test that fails without the correction.

Screens have no automatic tests. That is why rules stay out of them.

## How to write one

- One class per type, with `Tests` at the end, in the folder of its context.
- The name says what must happen: `KeepsWhatIsRecent`.
- Time comes from `ManualClock`, never from the real one.
- Files go in `TemporaryFolder`, which is erased at the end.
- `[Fact]` for one case, and `[Theory]` with `[InlineData]` for several.

```csharp
[Theory]
[InlineData("node_modules", "readme.md")]
public void WithoutTheFileThatMakesItAgainItIsKept(string folder, string neighbor) =>
    Assert.False(LeftoverRules.IsLeftover(folder, [neighbor]));
```

## Check by eye

Before a release, or after changing one of these:

- [ ] Close it, and see the taskbar, the icons and the headers come back
- [ ] End the process by force, open and close it again, and see the same
- [ ] Minimize, restore, maximize and snap windows
- [ ] Two screens, and a scale other than 100%
- [ ] Change the scale of the screen with Aura Dock and a maximized window open: the bar, the dock and the letters stay sharp, and neither of them covers the window
- [ ] A game or video in full screen hides the dock
- [ ] Change to each style (macOS, GNOME and KDE) and back
- [ ] In KDE, the bar stays over the panel, and both hide and come back together with **Hide automatically**
- [ ] In KDE, the panel goes to the edge when a window is maximized, and floats again when the window is restored or minimized
- [ ] With a window maximized, change the style and the icon size: the window never stays under the dock
- [ ] In KDE, the tray, the sound and the clock stay visible after opening the app, the apps menu and Activities
- [ ] In KDE, a left and a right click on a tray app, such as OneDrive, open its panel and its menu beside the bar
- [ ] In KDE, touch the top left corner of the screen, and use the button that shows the desktop several times with many windows open
- [ ] In each style, try the list in **Customize theme** > **Shortcuts** > **Shortcuts in use**
- [ ] Open the Task Manager, About this PC and the preferences of Aura Dock: each one appears in the dock with its icon, a click brings it to the front, and it leaves the dock when it closes
- [ ] Turn the wheel and press the middle button over the sound of the bar and over an icon of the dock
- [ ] Open every page of the settings, in both languages
- [ ] Change the language, and see Aura Dock close and open again
- [ ] Delete `state\welcome.json` from the settings folder and open Aura Dock: the welcome opens once, in both languages, and **Do not show again** stops it
- [ ] Copy a large folder in the Explorer and another in Aura Dock: the progress appears in Aura Dock, and pause, continue and cancel work
- [ ] Copy a file over another with the same name: the question of Windows appears
- [ ] Close Aura Dock in the middle of a copy: the window of Windows comes back and the copy ends
- [ ] Extract a zip, delete, and restore from the trash
- [ ] Extract a `.7z`, a `.rar` and a `.rar` divided in parts, then try one with a password and one with a part missing: a message appears and no folder is left
- [ ] In the files, copy, move, create a folder and delete, and undo each one with `Ctrl+Z`
- [ ] Open folders in tabs with `Ctrl+T` and the middle button, and drag a file to another tab
- [ ] With the files, the terminal and the settings open, change among the three styles: the colors and the side of the buttons follow in each window, and what is selected stays
- [ ] Open the files in icons, without groups, then group and remove the groups: the items fill each line from the left
- [ ] Change the view with `Ctrl+1` to `Ctrl+4`, close the window and open it again: the view and the groups are the same
- [ ] In columns, go through folders with the mouse and with the arrows, drag a file from one column to another, and delete the folder that is open
- [ ] In the gallery, turn the wheel and select an image, a text and a file that is only in OneDrive
- [ ] Open a file, see it at the top of **Recent**, go to its folder from there, and turn the recent files off in Windows: the place leaves the sidebar
- [ ] Put tags on files and folders, here and on the desktop, open a tag in the sidebar, and move, rename, delete and undo what has tags
- [ ] Select with `Ctrl+S` and a pattern such as `*.jpg; *.png`, in icons and in columns, and invert with `Ctrl+Shift+I`
- [ ] Add a template from the menu of a folder, create a document from it there and on the desktop, and undo
- [ ] Show two folders with `F3`, drag a file from one to the other, and copy and move with `Shift+F5` and `Shift+F6`
- [ ] Select several folders and files, here and on the desktop, and see their size with `Alt+Enter`
- [ ] Open several items with `Enter`, and put them in a new folder with `Ctrl+Alt+N`, here and on the desktop, and undo
- [ ] Drag several files to a folder of the sidebar and to another drive, and see the free space change
- [ ] With a USB drive that can be erased, rename it, format it and eject it from the menu, in the sidebar and in **This PC**
- [ ] Calculate the size of the folders in a large folder, stop in the middle, and go in and out of a folder
- [ ] Take a screenshot and paste it in a folder and on the desktop, and undo
- [ ] Close two tabs, one of them with two folders, and open them again with `Ctrl+Shift+T`
- [ ] Sort by date, close the window, and see the same order in a new one
- [ ] Show the information with `F11` and select an image, a text, a folder and a file that is only in OneDrive
- [ ] Show the terminal with `F4`, change the folder on the screen and with `cd`, and close the window with a command running
- [ ] Change the size of the icons with `Ctrl` and the wheel, close the window and open it again: the size is the same
- [ ] Open PowerShell and WSL in the terminal
