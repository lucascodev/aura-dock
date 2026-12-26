# Security

[Português](SECURITY.pt-BR.md)

## Report a problem

Do not open a public issue. Use **Security > Report a vulnerability** on GitHub, and tell how to repeat it, the version of Windows and what someone could do with it.

The fix goes into the newest version. Old versions are not fixed.

## What Aura Dock reaches

Aura Dock runs with the permissions of your account and refuses to open as administrator, because the apps it opens would inherit that access.

| What it does | Why | What it keeps |
|---|---|---|
| Watches the keyboard | To open its windows with shortcuts such as Win+E | Nothing. Only the key of the shortcut in progress stays in memory |
| Reads the image of the screen | To animate the minimize and copy the color of the header | Nothing on disk. The pictures of the windows stay in memory |
| Reads the notifications | To show them in the panel | The number and time of the ones you cleared, without the text |
| Reads the recent files of Windows, and adds what you open in it | To show them in **Recent** | Nothing of its own. The list is the one of Windows |
| Lists the sign-ins saved in Windows | To show and remove them in Accounts | Nothing. The password is not read |
| Keeps commands of the terminal | To suggest and search | The commands and folders, in `terminal-history.json` |
| Asks for administrator | Names, accounts, network, updates and options of the system | Nothing. Windows confirms each request |

It has no telemetry. The internet is used only to look for a new version on GitHub, when you ask for it or turn on the daily notice in **Settings > Aura Dock**. The request has nothing about you or your computer, but GitHub sees your IP address, as any site does. Nothing is installed without your confirmation, as [ADR 0006](docs/en/adr/0006-updates.md) explains. The Wi-Fi password goes straight to Windows. The ones for VPN and servers are typed in windows of Windows itself.

## Your data

Everything stays in the `config` folder, or in `%APPDATA%\Aura Dock` when there is no `config` folder next to the app. The files are not encrypted.

**Terminal history.** The first time, it copies the history of PowerShell and Git Bash. Commands that seem to have a password, token or key are left out, but the filter does not recognize every case. To erase it, use **Configurações > Terminal**.

**Error log.** `auradock.log` keeps names of apps and can mention folders. Read it before attaching it to an issue.

## Where to install

Use a folder that only your account can change, such as `%LOCALAPPDATA%\Programs`. Folders created directly in `C:\` usually accept changes from any account of the computer, which could replace the program.

## Out of scope

- A program that already runs in your account can change the files of Aura Dock, as it can with any app installed there.
- The header and the buttons are drawn over the other apps. This does not change those programs, but an antivirus may find it strange, as well as the watching of the keyboard.
- Pictures, thumbnails and compressed files such as `.7z` and `.rar` are opened by the components of Windows. Keep the system updated.
