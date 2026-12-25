using System.Windows;
using System.Windows.Interop;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Details;
using AuraDock.UseCases.Theming;

namespace AuraDock.Desktop.Features.Files;

internal sealed class FilesController(FilesServices services, IThemeRepository themes, IconLoader icons, PopupCoordinator popups, TerminalController terminal)
{
    private readonly BrowseFolder browse = new(services.Files);
    private readonly SearchFolder search = new(services.Files);
    private readonly MeasureFolders measure = new(services.Tools);
    private readonly List<FilesWindow> open = [];

    public FilesActions Actions => new(popups.ShowMenuAt, ToggleFavorite, folder => Show(themes.Load(), folder), terminal.TryOpenFolder);

    public void OpenFolder(string path) => Show(themes.Load(), path);

    public IReadOnlyList<nint> Handles => open.Select(window => new WindowInteropHelper(window).Handle).ToList();

    public void OpenNew(ShellTheme theme) => Show(theme, null);

    public bool Open(ShellTheme theme)
    {
        if (open.Count == 0)
        {
            Show(theme, null);
            return true;
        }

        var window = open[^1];
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
        return false;
    }

    private void Show(ShellTheme theme, string? path)
    {
        var window = new FilesWindow(OpenFolder, services, theme, Actions, terminal.CreatePanel, path);
        open.Add(window);
        window.Activated += (_, _) => MoveToEnd(window);
        window.Closed += (_, _) => open.Remove(window);
        window.Show();
        window.Activate();
    }

    // A tab may be opened long after the window, and the pinned folders may be others by then.
    private FilesViewModel OpenFolder(FilesTheme look, string? path, double zoom) =>
        new(services.Files, browse, search, measure, services.Tags, icons, look with { Favorites = themes.Load().Files.Favorites }, zoom, path);

    // The last one used is the one that comes back from the dock.
    private void MoveToEnd(FilesWindow window)
    {
        if (!open.Remove(window)) return;
        open.Add(window);
    }

    private void ToggleFavorite(string path)
    {
        var theme = themes.Load();
        var favorites = theme.Files.Favorites.Where(favorite => !LocationPath.Same(favorite, path)).ToList();
        if (favorites.Count == theme.Files.Favorites.Count) favorites.Add(path);
        themes.Save(theme with { Files = theme.Files with { Favorites = favorites } });
        foreach (var window in open) window.SetFavorites(favorites);
    }
}
