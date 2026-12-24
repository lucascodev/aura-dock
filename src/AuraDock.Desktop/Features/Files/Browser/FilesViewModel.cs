using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesViewModel : IFolderHost, INotifyPropertyChanged
{
    private const int BatchSize = 60;
    private const int LoadingNoticeMs = 150;

    private readonly IFileSystem files;
    private readonly BrowseFolder browse;
    private readonly SearchFolder search;
    private readonly IconLoader icons;
    private readonly FileTags tags;
    private readonly FolderHistory history;
    private readonly FilesTheme theme;
    private readonly AppearanceTheme fileIconAppearance = new() { IconStyle = IconStyle.Original };
    private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
    private readonly ImageSource serverIcon;
    private readonly ImageSource driveIcon;
    private readonly ImageSource linuxIcon;
    private IReadOnlyList<string> favorites;
    private FolderContent content = new([], null);
    private CancellationTokenSource? searching;
    private string? progress;
    private string query = "";
    private FileSort sort = FileSort.Name;
    private FileGrouping grouping;
    private bool isReversed;
    private bool showsHidden;
    private bool isLoading;
    private double zoom;
    private int renderVersion;
    private int folderVersion;

    public FilesViewModel(IFileSystem files, BrowseFolder browse, SearchFolder search, FileTags tags, IconLoader icons, FilesTheme theme, double zoom, string? start)
    {
        this.files = files;
        this.browse = browse;
        this.search = search;
        this.tags = tags;
        this.icons = icons;
        this.theme = theme;
        this.zoom = zoom;
        history = new FolderHistory(start ?? files.HomePath);
        View = new ListCollectionView(Items);
        favorites = theme.Favorites;
        showsHidden = theme.ShowHidden;
        FolderIcon = FolderArtwork.Create(theme.FolderColor);
        serverIcon = GlyphArtwork.Create("\uE977", theme.FolderColor);
        driveIcon = GlyphArtwork.Create("\uEDA2", theme.FolderColor);
        linuxIcon = GlyphArtwork.Create("\uE756", theme.FolderColor);
        tags.Changed += OnTagsChanged;
        RefreshPlaces();
        Load();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ImageSource FolderIcon { get; }
    public string Status => progress ?? Summary;
    public IReadOnlyList<PlaceViewModel> Places { get; private set; } = [];
    public ObservableCollection<FileItemViewModel> Items { get; } = [];
    // The same items, with the titles of the groups.
    public ListCollectionView View { get; }
    public string CurrentPath => history.Current;
    public string Title => IsShowingSearch ? T($"Search in {FolderName}") : FolderName;
    public PlaceViewModel? CurrentPlace => Places.FirstOrDefault(place => LocationPath.Same(place.Place.Path, CurrentPath));
    public IReadOnlyList<BreadcrumbViewModel> Trail { get; private set; } = [];
    public bool CanGoBack => history.CanGoBack;
    public bool CanGoForward => history.CanGoForward;
    public bool CanGoUp => LocationPath.GetParent(CurrentPath) is not null;
    public bool AcceptsFiles => LocationPath.AcceptsFiles(CurrentPath);
    public bool NeedsSignIn => content.NeedsSignIn && !isLoading;
    public string Message { get; private set; } = "";
    public string Summary { get; private set; } = "";
    public bool IsShowingSearch { get; private set; }

    private string FolderName => CurrentPlace?.Name ?? LocationPath.GetName(CurrentPath);

    public string Query
    {
        get => query;
        set
        {
            if (value == query) return;
            query = value;
            if (IsShowingSearch) LeaveSearch();
            else Render();
        }
    }

    public FileSort Sort
    {
        get => sort;
        set
        {
            sort = value;
            Render();
        }
    }

    public FileGrouping Grouping
    {
        get => grouping;
        set
        {
            if (value == grouping) return;
            grouping = value;
            Items.Clear();
            View.GroupDescriptions.Clear();
            if (value != FileGrouping.None) View.GroupDescriptions.Add(new PropertyGroupDescription(nameof(FileItemViewModel.Group)));
            Render();
        }
    }

    public bool IsReversed
    {
        get => isReversed;
        set
        {
            isReversed = value;
            Render();
        }
    }

    public bool ShowsHidden
    {
        get => showsHidden;
        set
        {
            showsHidden = value;
            Load();
        }
    }

    public void SortBy(FileSort selected)
    {
        isReversed = sort == selected && !isReversed;
        Sort = selected;
    }

    public void OpenItem(FileItemViewModel item)
    {
        if (item.Item.IsFolder) Visit(item.Item.FullPath);
        else files.Open(item.Item.FullPath);
    }

    public void Visit(string path)
    {
        history.Visit(path);
        ChangeFolder();
    }

    public async Task GoToAsync(string address)
    {
        if (address.Trim().Length == 0) return;
        Visit(await Task.Run(() => files.ResolveFolder(address)));
    }

    public void GoBack()
    {
        history.GoBack();
        ChangeFolder();
    }

    public void GoForward()
    {
        history.GoForward();
        ChangeFolder();
    }

    public void GoUp()
    {
        if (LocationPath.GetParent(CurrentPath) is { } parent) Visit(parent);
    }

    public bool IsFavorite(string path) => favorites.Any(favorite => LocationPath.Same(favorite, path));

    public void SetFavorites(IReadOnlyList<string> updated)
    {
        favorites = updated;
        RefreshPlaces();
    }

    public void SetZoom(double value)
    {
        zoom = value;
        foreach (var item in Items) item.SetZoom(value);
    }

    public void ShowProgress(string? text)
    {
        progress = text;
        Notify(nameof(Status));
    }

    // Finding computers is slow, so returning to the window does not repeat it. F5 does.
    public void RefreshIfFast()
    {
        RefreshPlaces();
        if (CurrentPath != LocationPath.Network) Refresh();
    }

    public void UpdateFormats()
    {
        foreach (var item in Items) item.UpdateFormats();
    }

    public async void Refresh()
    {
        if (IsShowingSearch || isLoading) return;
        var version = folderVersion;
        var updated = await browse.ExecuteAsync(CurrentPath, showsHidden);
        if (version != folderVersion || IsShowingSearch) return;
        if (updated.Error == content.Error && updated.Items.SequenceEqual(content.Items)) return;
        content = updated;
        Render();
    }

    public void Load()
    {
        CancelSearch();
        LoadFolder(++folderVersion);
    }

    // Nothing that is still being read or searched will be shown.
    public void Close()
    {
        tags.Changed -= OnTagsChanged;
        CancelSearch();
        folderVersion++;
        renderVersion++;
    }

    public async void SearchSubfolders()
    {
        var text = query.Trim();
        if (text.Length == 0) return;
        CancelSearch();
        var cancellation = searching = new CancellationTokenSource();
        var version = ++folderVersion;
        IsShowingSearch = true;
        ShowLoading(T("Searching the subfolders…"));
        var found = await FindAsync(text, cancellation.Token);
        if (version != folderVersion) return;
        isLoading = false;
        content = found;
        Render();
        if (found.Items.Count == SearchFolder.MaximumResults) ShowProgress(T($"Showing the first {SearchFolder.MaximumResults} items"));
    }

    private async Task<FolderContent> FindAsync(string text, CancellationToken cancellation)
    {
        try
        {
            return new FolderContent(await search.ExecuteAsync(CurrentPath, text, showsHidden, cancellation), null);
        }
        catch (OperationCanceledException)
        {
            return new FolderContent([], null);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new FolderContent([], T("This folder could not be searched."));
        }
    }

    private void OnTagsChanged() => dispatcher.BeginInvoke(() =>
    {
        foreach (var item in Items) item.Tags = tags.Get(item.Item.FullPath);
        RefreshPlaces();
        if (LocationPath.IsTag(CurrentPath)) Refresh();
    });

    private void LeaveSearch()
    {
        query = query.Trim();
        Load();
    }

    private void CancelSearch()
    {
        searching?.Cancel();
        searching = null;
        IsShowingSearch = false;
        progress = null;
    }

    private void ChangeFolder()
    {
        query = "";
        Trail = CreateTrail();
        Load();
    }

    private async void LoadFolder(int version)
    {
        if (Trail.Count == 0) Trail = CreateTrail();
        isLoading = true;
        var loading = browse.ExecuteAsync(CurrentPath, showsHidden);
        await Task.WhenAny(loading, Task.Delay(LoadingNoticeMs));
        if (version != folderVersion) return;
        if (!loading.IsCompleted) ShowLoading(T("Loading…"));

        var loaded = await loading;
        if (version != folderVersion) return;
        isLoading = false;
        content = loaded;
        Render();
    }

    private void ShowLoading(string message)
    {
        isLoading = true;
        renderVersion++;
        Items.Clear();
        Message = message;
        Summary = "";
        Notify(null);
    }

    private async void RefreshPlaces()
    {
        try
        {
            var pinned = favorites;
            var places = await Task.Run(() => files.GetPlaces(pinned));
            if (places.SequenceEqual(Places.Select(place => place.Place))) return;
            Places = places.Select(place => new PlaceViewModel(place)).ToList();
            Notify(null);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // A drive removed during the reading appears correctly in the next one.
        }
    }

    private List<BreadcrumbViewModel> CreateTrail()
    {
        var paths = LocationPath.GetTrail(CurrentPath);
        return paths.Select((path, index) => new BreadcrumbViewModel(LocationPath.GetName(path), path, index == paths.Count - 1)).ToList();
    }

    private void Render()
    {
        if (isLoading) return;
        var visible = FileGrouper.Arrange(FileSorter.Sort(content.Items.Where(Matches), sort, isReversed), grouping, DateTime.Now);
        Message = content.Error ?? (visible.Count > 0 ? "" : query.Length > 0 ? T("No items found") : T("Empty folder"));
        Summary = visible.Count == 1 ? T("1 item") : T($"{visible.Count} items");
        Items.Clear();
        renderVersion++;
        AddBatch(visible, 0, renderVersion);
        Notify(null);
    }

    private bool Matches(FileItem item) =>
        query.Trim().Length == 0 || TextMatch.Contains(item.Name, query.Trim());

    private void AddBatch(IReadOnlyList<(FileItem Item, string Group)> visible, int start, int version)
    {
        if (version != renderVersion) return;
        foreach (var (item, group) in visible.Skip(start).Take(BatchSize)) Items.Add(CreateItem(item, group));
        var next = start + BatchSize;
        if (next < visible.Count) dispatcher.BeginInvoke(DispatcherPriority.Background, () => AddBatch(visible, next, version));
    }

    private FileItemViewModel CreateItem(FileItem item, string group)
    {
        var viewModel = new FileItemViewModel(item, theme.IconSize, zoom)
        {
            Group = group,
            Tags = tags.Get(item.FullPath),
            Icon = item.Kind switch
            {
                ItemKind.Folder => FolderIcon,
                ItemKind.Server => serverIcon,
                ItemKind.Drive or ItemKind.NetworkDrive => driveIcon,
                ItemKind.Linux => linuxIcon,
                _ => null
            }
        };
        if (item.Kind is ItemKind.File or ItemKind.Drive) icons.Load(item.FullPath, fileIconAppearance, artwork => viewModel.Icon = artwork.Image);
        return viewModel;
    }

    private void Notify(string? property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
