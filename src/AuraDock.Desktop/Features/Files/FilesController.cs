using System.Windows;
using System.Windows.Interop;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Terminal;
using AuraDock.Desktop.Shell;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Theming;

namespace AuraDock.Desktop.Features.Files;

internal sealed class FilesController(FilesServices services, IThemeRepository themes, IconLoader icons, PopupCoordinator popups, TerminalController terminal)
{
    private readonly BrowseFolder browse = new(services.Files);
    private readonly SearchFolder search = new(services.Files);
    private readonly List<(FilesWindow Window, FilesViewModel ViewModel)> open = [];

    public FilesActions Actions => new(popups.ShowMenuAt, ToggleFavorite, folder => Show(themes.Load(), folder), terminal.TryOpenFolder);

    public void OpenFolder(string path) => Show(themes.Load(), path);

    public IReadOnlyList<nint> Handles => open.Select(entry => new WindowInteropHelper(entry.Window).Handle).ToList();

    public void OpenNew(ShellTheme theme) => Show(theme, null);

    public bool Open(ShellTheme theme)
    {
        if (open.Count == 0)
        {
            Show(theme, null);
            return true;
        }

        var window = open[^1].Window;
        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
        return false;
    }

    private void Show(ShellTheme theme, string? path)
    {
        var viewModel = new FilesViewModel(services.Files, browse, search, icons, theme.Files, path);
        var window = new FilesWindow(viewModel, services, theme, Actions);
        open.Add((window, viewModel));
        window.Activated += (_, _) => MoveToEnd(window);
        window.Closed += (_, _) => open.RemoveAll(entry => entry.Window == window);
        window.Show();
        window.Activate();
    }

    // The last one used is the one that comes back from the dock.
    private void MoveToEnd(FilesWindow window)
    {
        var index = open.FindIndex(entry => entry.Window == window);
        if (index < 0 || index == open.Count - 1) return;
        var entry = open[index];
        open.RemoveAt(index);
        open.Add(entry);
    }

    private void ToggleFavorite(string path)
    {
        var theme = themes.Load();
        var favorites = theme.Files.Favorites.Where(favorite => !LocationPath.Same(favorite, path)).ToList();
        if (favorites.Count == theme.Files.Favorites.Count) favorites.Add(path);
        themes.Save(theme with { Files = theme.Files with { Favorites = favorites } });
        foreach (var entry in open) entry.ViewModel.SetFavorites(favorites);
    }
}
