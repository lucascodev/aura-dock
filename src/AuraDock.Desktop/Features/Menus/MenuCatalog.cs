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
        new("Sobre este PC", systemWindows.ShowAbout),
        MenuEntry.Separator,
        new("Configurações…", systemWindows.ShowPreferences),
        new("Ajustes do Aura Dock", () => openSettings(SettingsPage.Theme)),
        new("Configurações do Windows", () => system.OpenSettings(), "Win+I"),
        new("Microsoft Store", system.OpenStore),
        new("Atualizações do Windows", () => system.OpenSettings("windowsupdate")),
        MenuEntry.Separator,
        .. GetRecentApps(),
        new("Gerenciador de Tarefas", systemWindows.ShowTaskManager),
        new("Executar…", system.OpenRunDialog, "Win+R"),
        MenuEntry.Separator,
        new("Suspender", system.Suspend),
        new("Reiniciar…", Restart),
        new("Desligar…", ShutDown),
        MenuEntry.Separator,
        new("Bloquear tela", system.Lock, "Win+L"),
        new($"Encerrar sessão de {Environment.UserName}…", SignOut)
    ];

    public IReadOnlyList<(string Text, Action Execute)> GetPowerActions() =>
        [("Suspender", system.Suspend), ("Reiniciar", Restart), ("Desligar", ShutDown)];

    public IReadOnlyList<MenuEntry> GetWindowMenu()
    {
        var active = windows.GetActiveWindow();
        var isAppWindow = active is not null && windows.GetOpenWindows().Any(window => window.Handle == active.Handle);
        if (!isAppWindow) return [new("Configurações", () => system.OpenSettings(), "Win+I")];

        return GetWindowActions(active!);
    }

    public IReadOnlyList<MenuEntry> GetHeaderMenu(AppWindow window, Action<SettingsPage> openSettings, Action exclude) =>
    [
        .. GetWindowActions(window),
        MenuEntry.Separator,
        new("Usar o header do Windows neste app", exclude),
        new("Personalizar header", () => openSettings(SettingsPage.Headers))
    ];

    private IReadOnlyList<MenuEntry> GetWindowActions(AppWindow window) =>
    [
        new("Minimizar", () => commands.Minimize(window)),
        new("Maximizar ou restaurar", () => commands.ToggleMaximize(window)),
        MenuEntry.Separator,
        new("Encaixar à esquerda", () => commands.SnapLeft(window), "Win+←"),
        new("Encaixar à direita", () => commands.SnapRight(window), "Win+→"),
        new(window.IsPinned ? "Parar de manter na frente" : "Manter na frente", () => pinning.Toggle(window)),
        MenuEntry.Separator,
        new("Fechar janela", () => commands.Close(window), "Alt+F4")
    ];

    public IReadOnlyList<MenuEntry> GetDockMenu(DockEntry? entry, ShellStyle style, Action<SettingsPage> openSettings, Action<ShellStyle> switchStyle, Action quit)
    {
        var (otherStyle, otherName) = style == ShellStyle.Mac ? (ShellStyle.Gnome, "GNOME") : (ShellStyle.Mac, "macOS");
        var entries = new List<MenuEntry>();
        if (entry?.Kind == DockEntryKind.App) entries.AddRange(GetAppEntries(entry));
        if (entry?.Kind == DockEntryKind.MinimizedWindow) entries.AddRange(GetMinimizedEntries(entry));
        entries.AddRange(
        [
            new("Personalizar tema", () => openSettings(SettingsPage.Theme)),
            new("Editar apps do dock", () => openSettings(SettingsPage.Apps)),
            new($"Trocar para o estilo {otherName}", () => switchStyle(otherStyle)),
            MenuEntry.Separator,
            new("Fechar o dock", quit)
        ]);
        return entries;
    }

    private IEnumerable<MenuEntry> GetMinimizedEntries(DockEntry entry)
    {
        if (windows.GetOpenWindows().FirstOrDefault(window => window.Handle == entry.Window) is not { } minimized) yield break;
        yield return new MenuEntry("Restaurar", () => windows.Activate(minimized));
        yield return new MenuEntry("Fechar janela", () => commands.Close(minimized));
        yield return MenuEntry.Separator;
    }

    private IEnumerable<MenuEntry> GetAppEntries(DockEntry entry)
    {
        yield return new MenuEntry("Nova janela", () => launcher.Launch(entry));

        var openWindows = windows.GetOpenWindows().Where(window => entry.BelongsTo(window.ProcessName)).ToList();
        if (openWindows.Count > 1)
        {
            yield return MenuEntry.Separator;
            foreach (var window in openWindows.OrderBy(window => window.Handle)) yield return new MenuEntry(Shorten(window.Title), () => windows.Activate(window));
            yield return MenuEntry.Separator;
        }
        if (openWindows.Count > 0)
        {
            yield return new MenuEntry(openWindows.Count == 1 ? "Fechar janela" : "Fechar todas as janelas", () => openWindows.ForEach(commands.Close));
        }
        if (pin.IsPinned(entry)) yield return new MenuEntry("Remover do dock", () => pin.Remove(entry));
        else if (entry.ProcessName.Length > 0) yield return new MenuEntry("Manter no dock", () => pin.Execute(entry));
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
        var recent = library.GetRecent(count + OwnApps.All.Count).Where(app => OwnApps.Find(app.Target) is null).Take(count).ToList();
        foreach (var app in recent) yield return new MenuEntry(app.Name, () => launcher.Launch(DockEntry.ForTarget(app.Name, app.Target)), "Recente");
        if (recent.Count > 0) yield return MenuEntry.Separator;
    }

    private void SignOut()
    {
        if (Confirm("Encerrar a sessão agora? Os apps abertos serão fechados.")) system.SignOut();
    }

    private void Restart()
    {
        if (Confirm("Reiniciar o computador agora?")) system.Restart();
    }

    private void ShutDown()
    {
        if (Confirm("Desligar o computador agora?")) system.ShutDown();
    }

    private static bool Confirm(string question) =>
        Confirmation.Ask(null, question, "Aura Dock");
}
