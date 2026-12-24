using System.Windows;
using AuraDock.Desktop.Features.Panels.Focus;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Terminal.Shells;

namespace AuraDock.Desktop.Features.Terminal;

internal sealed class TerminalController(TerminalServices services, PopupCoordinator popups, ISystemActions system)
{
    private readonly List<TerminalWindow> open = [];

    public ShellTheme Theme { get; set; } = new();

    public event Action<string>? FolderRequested;
    public event Action? SettingsRequested;

    // Returns true when a new window was opened.
    public bool Open()
    {
        if (open.Count == 0)
        {
            AddTab(TerminalProfiles.GetDefault(services), TerminalProfiles.Home);
            return true;
        }
        Bring(open[^1]);
        return false;
    }

    public void OpenNew()
    {
        CreateWindow();
        AddTab(TerminalProfiles.GetDefault(services), TerminalProfiles.Home);
    }

    // Returns false when the user prefers the terminal of Windows for this.
    public bool TryOpenFolder(string folder)
    {
        if (!services.Preferences.Settings.OpensFromFiles) return false;
        var profile = TerminalProfiles.GetDefault(services);
        if (LocationPath.IsLinux(folder))
        {
            var (distribution, path) = LocationPath.ToLinux(folder);
            if (TerminalProfiles.GetAll(services).FirstOrDefault(candidate => candidate.Distribution == distribution) is not { } linux) return false;
            AddTab(linux, path);
            return true;
        }
        // A folder of Windows needs a shell of Windows, even when the usual one is Linux.
        if (profile.IsLinux) profile = services.Launcher.FindInstalled()[0];
        AddTab(profile, folder);
        return true;
    }

    private void AddTab(TerminalProfile profile, string folder)
    {
        if (open.Count == 0) CreateWindow();
        open[^1].AddTab(profile, folder);
        Bring(open[^1]);
    }

    private void CreateWindow()
    {
        var actions = new TerminalActions(
            popups.ShowMenuAt,
            path => FolderRequested?.Invoke(path),
            system.OpenAddress,
            () => SettingsRequested?.Invoke(),
            (title, message) => ToastWindow.Show(title, message, Theme));
        var window = new TerminalWindow(services, actions, Theme);
        open.Add(window);
        window.Activated += (_, _) =>
        {
            open.Remove(window);
            open.Add(window);
        };
        window.Closed += (_, _) => open.Remove(window);
        window.Show();
    }

    private static void Bring(TerminalWindow window)
    {
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
    }
}
