using System.Windows;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Trash;
using AuraDock.Desktop.Features.Machine;
using AuraDock.Desktop.Features.Preferences.OwnSettings;
using AuraDock.Desktop.Features.Preferences.Terminal;
using AuraDock.Desktop.Features.Preferences.Wallpapers;
using AuraDock.Desktop.Features.Preferences;
using AuraDock.Desktop.Features.Tasks;
using AuraDock.Desktop.Features.ThemeEditing;
using AuraDock.Desktop.Features.Welcome;
using AuraDock.Desktop.Features.Windowing.Motion;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Computer.Machine;
using AuraDock.UseCases.Files.Trash;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Tasks;

namespace AuraDock.Desktop.Shell;

internal sealed class SystemWindows(
    IProcessCatalog processes,
    MachineLoadSources load,
    IMachineInformationSource machine,
    ISystemActions system,
    ITrash trash,
    IconLoader icons,
    PreferenceServices preferences,
    WelcomeServices welcome,
    WindowMotionController motion)
{
    private readonly Dictionary<Type, Window> windows = [];

    public event Action<SettingsPage>? SettingsRequested;
    public event Action<string>? FolderRequested;

    public ShellTheme Theme { get; set; } = new();

    public void ShowTaskManager() => Show(() => new TaskManagerWindow(new TaskMonitor(processes), load, icons, Theme));

    public void ShowTrash() => Show(() => new TrashWindow(trash, Theme));

    public void ShowAbout() => Show(() => new AboutWindow(machine.Read(), Theme, () => system.OpenSettings("about")));

    public void ShowPreferences() => Show(() => new PreferencesWindow(
        preferences,
        new PreferenceNavigation(ShowAbout, ShowTaskManager, ShowWelcome, page => SettingsRequested?.Invoke(page), path => FolderRequested?.Invoke(path)),
        Theme));

    public void ShowWelcome() => Show(() => new WelcomeWindow(welcome, Theme, page => SettingsRequested?.Invoke(page)));

    public void ShowWallpapers() => ShowPreferences(WallpaperPage.Title);

    public void ShowOwnSettings() => ShowPreferences(AuraDockPage.Title);

    public void ShowTerminalSettings() => ShowPreferences(TerminalPage.Title);

    private void ShowPreferences(string page)
    {
        ShowPreferences();
        ((PreferencesWindow)windows[typeof(PreferencesWindow)]).Open(page);
    }

    private void Show<T>(Func<T> create) where T : Window
    {
        if (!windows.TryGetValue(typeof(T), out var window))
        {
            window = create();
            windows[typeof(T)] = window;
            window.Closed += (_, _) => windows.Remove(typeof(T));
            window.Show();
        }
        motion.Bring(window);
    }
}
