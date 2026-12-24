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
        if (!services.Preferences.Settings.OpensFromFiles || FindShell(folder) is not { } shell) return false;
        AddTab(shell.Profile, shell.Folder);
        return true;
    }

    // Places that are not folders, such as the network, open the shell in the folder of the person.
    public TerminalPanel CreatePanel(string folder, Action<string> openFolder)
    {
        var (profile, start) = (LocationPath.AcceptsFiles(folder) ? FindShell(folder) : null) ?? (TerminalProfiles.GetDefault(services), TerminalProfiles.Home);
        return new TerminalPanel(profile, start, services, CreateActions(openFolder));
    }

    private (TerminalProfile Profile, string Folder)? FindShell(string folder)
    {
        if (LocationPath.IsLinux(folder))
        {
            var (distribution, path) = LocationPath.ToLinux(folder);
            return TerminalProfiles.GetAll(services).FirstOrDefault(candidate => candidate.Distribution == distribution) is { } linux ? (linux, path) : null;
        }
        // A folder of Windows needs a shell of Windows, even when the usual one is Linux.
        var profile = TerminalProfiles.GetDefault(services);
        return (profile.IsLinux ? services.Launcher.FindInstalled()[0] : profile, folder);
    }

    private TerminalActions CreateActions(Action<string> openFolder) => new(
        popups.ShowMenuAt,
        openFolder,
        system.OpenAddress,
        () => SettingsRequested?.Invoke(),
        (title, message) => ToastWindow.Show(title, message, Theme));

    private void AddTab(TerminalProfile profile, string folder)
    {
        if (open.Count == 0) CreateWindow();
        open[^1].AddTab(profile, folder);
        Bring(open[^1]);
    }

    private void CreateWindow()
    {
        var window = new TerminalWindow(services, CreateActions(path => FolderRequested?.Invoke(path)), Theme);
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
