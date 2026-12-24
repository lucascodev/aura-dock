using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Browser;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Domain.DesktopArea.Grid;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.DesktopArea;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Desktop.Features.DesktopArea;

internal sealed class DesktopViewModel(ReadDesktop readDesktop, IFileSystem files, IDesktopLayoutRepository layouts, FileTags tags, IconLoader icons, FilesActions actions) : IFolderHost
{
    private const double LabelLines = 2;
    private const double LineHeight = 1.4;
    private const double CellPadding = 18;
    private const double MinimumLabelRoom = 40;

    private readonly AppearanceTheme fileIconAppearance = new() { IconStyle = IconStyle.Original };
    private readonly HashSet<string> expanded = [];
    private readonly Dictionary<string, GridCell> saved = new(layouts.Load(), StringComparer.OrdinalIgnoreCase);
    private ShellTheme theme = new();
    private DesktopGrid grid = new(1, 1, 1, 1, DesktopSide.Right);
    private IReadOnlyList<FileItem> items = [];
    private bool hasLoaded;

    public ObservableCollection<DesktopEntryViewModel> Entries { get; } = [];
    public DesktopTheme Settings => theme.Desktop;
    public string CurrentPath => readDesktop.Folders[0];
    public bool AcceptsFiles => true;
    public bool IsShowingSearch => false;
    public ImageSource FolderIcon { get; private set; } = FolderArtwork.Create(new FilesTheme().FolderColor);

    private double LabelHeight => Settings.FontSize * LineHeight * LabelLines;
    private bool IsFree => Settings is { Order: DesktopOrder.Free, UseStacks: false };

    public bool IsFavorite(string path) => theme.Files.Favorites.Any(favorite => LocationPath.Same(favorite, path));

    // Some of the items are from the desktop of every user, where only an administrator can write.
    public string GetFolder(IReadOnlyList<FileItemViewModel> items) => CurrentPath;

    public void Visit(string path) => actions.OpenWindow(path);

    public void ShowProgress(string? text)
    {
    }

    public void OpenItem(FileItemViewModel item)
    {
        if (item.Item.IsFolder) actions.OpenWindow(item.Item.FullPath);
        else files.Open(item.Item.FullPath);
    }

    public void Apply(ShellTheme newTheme, Size area)
    {
        if (theme.Files.FolderColor != newTheme.Files.FolderColor) FolderIcon = FolderArtwork.Create(newTheme.Files.FolderColor);
        theme = newTheme;
        var width = Settings.IconSize + MinimumLabelRoom + Settings.Spacing;
        var height = Settings.IconSize + LabelHeight + CellPadding + Settings.Spacing;
        grid = new DesktopGrid(area.Width, area.Height, width, height, Settings.Side);
        Render();
    }

    public async void Refresh()
    {
        var updated = await readDesktop.ExecuteAsync();
        if (hasLoaded && updated.SequenceEqual(items)) return;
        hasLoaded = true;
        items = updated;
        Render();
    }

    public void UpdateTags()
    {
        foreach (var file in Entries.SelectMany(entry => entry.Files)) file.Tags = tags.Get(file.Item.FullPath);
    }

    public void ToggleStack(DesktopEntryViewModel stack)
    {
        if (!expanded.Remove(stack.Key)) expanded.Add(stack.Key);
        Render();
    }

    public void Move(IReadOnlyList<DesktopEntryViewModel> moved, Vector distance)
    {
        if (!IsFree) return;
        var current = Entries.ToDictionary(entry => entry.Key, entry => entry.Cell);
        var targets = moved.ToDictionary(entry => entry.Key, entry => grid.FindCell(entry.Left + distance.X, entry.Top + distance.Y));
        var cells = DesktopLayout.Move(grid, current, targets);
        foreach (var entry in Entries) entry.Cell = cells[entry.Key];
        foreach (var (key, cell) in cells) saved[key] = cell;
        layouts.Save(saved);
    }

    private void Render()
    {
        var groups = CreateGroups();
        var keys = groups.Select(group => group.Key).ToList();
        var cells = IsFree ? DesktopLayout.Restore(grid, keys, saved) : DesktopLayout.Flow(grid, keys);
        if (IsFree) RememberNew(cells);

        Entries.Clear();
        foreach (var group in groups)
        {
            Entries.Add(new DesktopEntryViewModel(group, group.Items.Select(CreateFile).ToList(), grid, Settings.IconSize, LabelHeight, expanded.Contains(group.Key)) { Cell = cells[group.Key] });
        }
    }

    private List<DesktopGroup> CreateGroups()
    {
        var sorted = ReadDesktop.Sort(items, Settings.Order);
        if (!Settings.UseStacks) return sorted.Select(DesktopStacks.ToSingle).ToList();

        var groups = new List<DesktopGroup>();
        foreach (var group in DesktopStacks.Create(sorted))
        {
            groups.Add(group);
            if (group.IsStack && expanded.Contains(group.Key)) groups.AddRange(group.Items.Select(DesktopStacks.ToSingle));
        }
        return groups;
    }

    // Saved cells are never dropped here: a smaller screen or a file away for a while must not lose its place.
    private void RememberNew(IReadOnlyDictionary<string, GridCell> cells)
    {
        var added = cells.Where(entry => !saved.ContainsKey(entry.Key)).ToList();
        if (added.Count == 0) return;
        foreach (var (key, cell) in added) saved[key] = cell;
        layouts.Save(saved);
    }

    private FileItemViewModel CreateFile(FileItem item)
    {
        var viewModel = new FileItemViewModel(item, Settings.IconSize) { Icon = item.IsFolder ? FolderIcon : null, Tags = tags.Get(item.FullPath) };
        if (!item.IsFolder) icons.Load(item.FullPath, fileIconAppearance, artwork => viewModel.Icon = artwork.Image);
        return viewModel;
    }
}
