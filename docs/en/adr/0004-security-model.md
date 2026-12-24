# 0004. Security model

Date: 2026-12-23. Status: accepted.

## Context

Aura Dock will be open and installed on the computers of other people. It watches the keyboard, reads the screen, opens programs and asks for administrator, so a mistake in it is worth more to an attacker than one in an ordinary app.

## Decision

Every text that comes from outside is treated as suspicious: names of files and folders, output of the terminal, settings of a repository, content of a zip, names of networks, printers and accounts.

1. A program of Windows is called by its full path, with `SystemProgram`. By name alone, another file could open in its place.
2. Arguments go in `ArgumentList`. When that is not possible, the value is checked first.
3. What runs as administrator goes through `Elevation`, with fixed values or values checked in `UseCases`. The elevated PowerShell looks for commands only in the folder of Windows.
4. What runs by itself, without a click, does not run anything chosen by others and does not reach the network. The daily notice of a new version is the exception, and it starts turned off. See [ADR 0006](0006-updates.md).
5. Only `http` and `https` addresses are opened from a text (`WebAddress`).
6. Passwords stay in the windows of Windows. When they go through the app, they are not kept or logged.
7. Deleting files asks first, does not follow links and checks again before deleting.
8. Libraries are loaded only from the folder of the system (`AssemblyInfo.cs`).
9. No third-party packages in the app. `nuget.config` accepts only the official source.
10. The actions of the CI are fixed by commit.

## What the first review found

| Problem | How it could be used | Correction |
|---|---|---|
| `;` in the name of a folder | "Open in Terminal" of Windows ran the rest of the name as a command | Separate arguments, with `;` escaped |
| Automatic `git status` | A repository received in a zip could define a program, which ran just by entering the folder | `fsmonitor` turned off. With its own filter, only the branch is read |
| Folder told by the terminal | An SSH server could point to `\\server`, and Windows would send the sign-in of the person there | Network folders that come from text are ignored |
| Zip from the internet | Extracted files lost the warning of Windows | The mark of origin goes to each file |
| Invisible keys when pasting | A copied text could end the protection and run commands | All of them are removed |
| Elevated PowerShell | A false module in the folder of the person could run as administrator | Only the modules of Windows |
| Programs called by name | A file with the same name could open in its place | Full path |
| App opened as administrator | Everything it opened became administrator too | It warns and closes |
| Personal data in the repository | `.gitignore` let history, notes and settings through | The whole `config` folder is ignored |

## Consequences

- In a network folder, the terminal bar keeps showing the last local folder.
- Repositories with a filter of their own show the branch, but not the number of changes.
- Pending: digital signature of the program.
- Pending: review by someone from outside.
