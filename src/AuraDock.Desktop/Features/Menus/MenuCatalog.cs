using System.Windows;
using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Windowing.Placement;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Desktop.Features.Menus;

internal sealed class MenuCatalog(
    ISystemActions system,
    IWindowCatalog windows,
    IWindowCommands commands,
    WindowPinning pinning,
    PinToDock pin,
    IAppLauncher launcher,
    LauncherLibrary library,
    SystemWindows systemWindows)
{
    public IReadOnlyList<MenuEntry> GetSystemMenu(Action<SettingsPage> openSettings) =>
    [
        new(T("About this PC"), systemWindows.ShowAbout),
        MenuEntry.Separator,
        new(T("Settings…"), systemWindows.ShowPreferences),
        new(T("Aura Dock Preferences"), () => openSettings(SettingsPage.Theme)),
        new(T("Windows Settings"), () => system.OpenSettings(), "Win+I"),
        new("Microsoft Store", system.OpenStore),
        new(T("Windows updates"), () => system.OpenSettings("windowsupdate")),
        MenuEntry.Separator,
        .. GetRecentApps(),
        new(T("Task Manager"), systemWindows.ShowTaskManager),
        new(T("Run…"), system.OpenRunDialog, "Win+R"),
        MenuEntry.Separator,
        new(T("Sleep"), system.Suspend),
        new(T("Restart…"), Restart),
        new(T("Shut down…"), ShutDown),
        MenuEntry.Separator,
        new(T("Lock screen", "action"), system.Lock, "Win+L"),
        new(T($"Sign out {Environment.UserName}…"), SignOut)
    ];

    public IReadOnlyList<(string Text, Action Execute)> GetPowerActions() =>
        [(T("Sleep"), system.Suspend), (T("Restart"), Restart), (T("Shut down"), ShutDown)];

    public IReadOnlyList<MenuEntry> GetWindowMenu()
    {
        var active = windows.GetActiveWindow();
        var isAppWindow = active is not null && windows.GetOpenWindows().Any(window => window.Handle == active.Handle);
        if (!isAppWindow) return [new(T("Settings"), () => system.OpenSettings(), "Win+I")];

        return GetWindowActions(active!);
    }

    public IReadOnlyList<MenuEntry> GetHeaderMenu(AppWindow window, Action<SettingsPage> openSettings, Action exclude) =>
    [
        .. GetWindowActions(window),
        MenuEntry.Separator,
        new(T("Use the Windows header in this app"), exclude),
        new(T("Customize header"), () => openSettings(SettingsPage.Headers))
    ];

    private IReadOnlyList<MenuEntry> GetWindowActions(AppWindow window) =>
    [
        new(T("Minimize"), () => commands.Minimize(window)),
        new(T("Maximize or restore"), () => commands.ToggleMaximize(window)),
        MenuEntry.Separator,
        new(T("Snap to the left"), () => commands.SnapLeft(window), "Win+←"),
        new(T("Snap to the right"), () => commands.SnapRight(window), "Win+→"),
        new(window.IsPinned ? T("Stop keeping on top") : T("Keep on top"), () => pinning.Toggle(window)),
        MenuEntry.Separator,
        new(T("Close window"), () => commands.Close(window), "Alt+F4")
    ];

    public IReadOnlyList<MenuEntry> GetDockMenu(DockEntry? entry, ShellStyle style, Action<SettingsPage> openSettings, Action<ShellStyle> switchStyle, Action quit)
    {
        var entries = new List<MenuEntry>();
        if (entry?.Kind == DockEntryKind.App) entries.AddRange(GetAppEntries(entry));
        if (entry?.Kind == DockEntryKind.MinimizedWindow) entries.AddRange(GetMinimizedEntries(entry));
        entries.AddRange(
        [
            new(T("Customize theme"), () => openSettings(SettingsPage.Theme)),
            new(T("Edit the apps of the dock"), () => openSettings(SettingsPage.Apps)),
            .. StyleNames.All.Where(other => other.Style != style).Select(other => new MenuEntry(T($"Switch to the {other.Name} style"), () => switchStyle(other.Style))),
            MenuEntry.Separator,
            new(T("Close the dock"), quit)
        ]);
        return entries;
    }

    private IEnumerable<MenuEntry> GetMinimizedEntries(DockEntry entry)
    {
        if (windows.GetOpenWindows().FirstOrDefault(window => window.Handle == entry.Window) is not { } minimized) yield break;
        yield return new MenuEntry(T("Restore"), () => commands.Bring(minimized));
        yield return new MenuEntry(T("Close window"), () => commands.Close(minimized));
        yield return MenuEntry.Separator;
    }

    private IEnumerable<MenuEntry> GetAppEntries(DockEntry entry)
    {
        // The ones of Aura Dock have a single window.
        if (entry.Own is null) yield return new MenuEntry(T("New window"), () => launcher.Launch(entry));

        var openWindows = windows.GetOpenWindows().Where(window => entry.BelongsTo(window)).ToList();
        if (openWindows.Count > 1)
        {
            yield return MenuEntry.Separator;
            foreach (var window in openWindows.OrderBy(window => window.Handle)) yield return new MenuEntry(Shorten(window.Title), () => commands.Bring(window));
            yield return MenuEntry.Separator;
        }
        if (openWindows.Count > 0)
        {
            yield return new MenuEntry(openWindows.Count == 1 ? T("Close window") : T("Close all windows"), () => openWindows.ForEach(commands.Close));
        }
        if (pin.IsPinned(entry)) yield return new MenuEntry(T("Remove from dock"), () => pin.Remove(entry));
        else if (entry.ProcessName.Length > 0) yield return new MenuEntry(T("Keep in dock"), () => pin.Execute(entry));
        yield return MenuEntry.Separator;
    }

    private static string Shorten(string title)
    {
        const int longest = 48;
        return title.Length <= longest ? title : $"{title[..longest].TrimEnd()}…";
    }

    private IEnumerable<MenuEntry> GetRecentApps()
    {
        const int count = 4;
        var recent = library.GetRecent(count + OwnApps.All.Count).Where(app => OwnAppTarget.Find(app.Target) is null).Take(count).ToList();
        foreach (var app in recent) yield return new MenuEntry(app.Name, () => launcher.Launch(DockEntry.ForTarget(app.Name, app.Target)), T("Recent", "one"));
        if (recent.Count > 0) yield return MenuEntry.Separator;
    }

    private void SignOut()
    {
        if (Confirm(T("Sign out now? The open apps will be closed."))) system.SignOut();
    }

    private void Restart()
    {
        if (Confirm(T("Restart the computer now?"))) system.Restart();
    }

    private void ShutDown()
    {
        if (Confirm(T("Shut down the computer now?"))) system.ShutDown();
    }

    private static bool Confirm(string question) =>
        Confirmation.Ask(null, question, "Aura Dock");
}
