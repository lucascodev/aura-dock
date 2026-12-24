# 0001. C# and WPF, with no third-party packages

Date: 2026-12-23. Status: accepted.

## Context

A prototype in PowerShell proved the look, but reached its limit with menus, panels and the apps menu.

## Decision

Use C# with WPF and .NET 10, in four projects separated by layer, with no third-party packages. Objects are created by hand, in `Desktop/Composition`.

## Alternatives

- **Tauri and React**: easier to style, but reaching Windows would require Rust and use more memory.
- **Injecting code into Explorer**: would change the original taskbar, but breaks with updates of Windows.

## Consequences

- Direct access to Windows and a simple installation.
- Less risk from the code of others, and more code of our own to maintain.
- Menus, panels and the apps menu are our own windows, because the original ones do not accept another look.
- Notifications, radios and media use the WinRT part of Windows. That is why the target is `net10.0-windows10.0.19041.0`, and NuGet downloads the reference of the Windows SDK, which belongs to Microsoft.
