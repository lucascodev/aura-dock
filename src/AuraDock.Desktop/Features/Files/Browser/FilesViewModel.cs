using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Icons;
using AuraDock.Desktop.Features.Files.Selection;
using AuraDock.Domain.Files;
using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Common.Text;
using AuraDock.UseCases.Files.Browsing;
using AuraDock.UseCases.Files.Details;
using AuraDock.UseCases.Files.Tags;

namespace AuraDock.Desktop.Features.Files.Browser;

internal sealed class FilesViewModel : IFolderHost, INotifyPropertyChanged
{
    private const int LoadingNoticeMs = 150;

    private readonly IFileSystem files;
    private readonly BrowseFolder browse;
    private readonly SearchFolder search;
    private readonly FileTags tags;
    private readonly FolderHistory history;
    private readonly IconLoader icons;
    private readonly FolderColumns columns;
    private readonly FolderSizes sizes;
    private readonly FolderOrders orders = new();
    private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
    private IReadOnlyList<string> favorites;
    private FileItemFactory factory;
    private FolderList list;
    private CancellationTokenSource? searching;
    private string? progress;
    private string query = "";
    private FileGrouping grouping;
    private bool showsHidden;
    private bool isLoading;
    private bool usesColumns;
    private double zoom;
    private int folderVersion;

    public FilesViewModel(IFileSystem files, BrowseFolder browse, SearchFolder search, MeasureFolders measure, FileTags tags, IconLoader icons, FilesTheme theme, double zoom, string? start)
    {
        this.files = files;
        this.browse = browse;
        this.search = search;
        sizes = new FolderSizes(measure);
        this.tags = tags;
        this.icons = icons;
        this.zoom = zoom;
        history = new FolderHistory(start ?? files.HomePath);
        list = new FolderList(history.Current);
        columns = new FolderColumns(ReadParent, Fill);
        favorites = theme.Favorites;
        showsHidden = theme.ShowHidden;
        factory = new FileItemFactory(icons, tags, theme);
        tags.Changed += OnTagsChanged;
        RefreshPlaces();
        Load();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ImageSource FolderIcon => factory.FolderIcon;
    public string Status => progress ?? Summary;
    public IReadOnlyList<PlaceViewModel> Places { get; private set; } = [];
    public ObservableCollection<FileItemViewModel> Items => list.Items;
    public ListCollectionView View => list.View;
    // Empty when the person chose another view.
    public IReadOnlyList<FolderList> Columns => columns.Lists;
    public string CurrentPath => history.Current;
    public string Title => IsShowingSearch ? T($"Search in {FolderName}") : FolderName;
    public PlaceViewModel? CurrentPlace => Places.FirstOrDefault(place => LocationPath.Same(place.Place.Path, CurrentPath));
    public IReadOnlyList<BreadcrumbViewModel> Trail { get; private set; } = [];
    public bool CanGoBack => history.CanGoBack;
    public bool CanGoForward => history.CanGoForward;
    public bool CanGoUp => LocationPath.GetParent(CurrentPath) is not null;
    public bool AcceptsFiles => LocationPath.AcceptsFiles(CurrentPath);
    public bool NeedsSignIn => list.Content.NeedsSignIn && !isLoading;
    public string Message { get; private set; } = "";
    public string Summary { get; private set; } = "";
    public bool IsShowingSearch { get; private set; }
    public bool HasFolders => list.Content.Items.Any(IsMeasurable);
    public bool IsMeasuringFolders => sizes.IsMeasuring;

    private IEnumerable<FileItemViewModel> ShownItems => columns.Lists.Append(list).Distinct().SelectMany(shown => shown.Items);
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

    public FolderOrder Order => orders.Get(CurrentPath);

    public FileGrouping Grouping
    {
        get => grouping;
        set
        {
            if (value == grouping) return;
            grouping = value;
            foreach (var shown in columns.Lists.Append(list).Distinct()) shown.SetGrouping(value);
            RenderAll();
        }
    }

    public bool ShowsHidden
    {
        get => showsHidden;
        set
        {
            showsHidden = value;
            columns.Clear();
            Load();
        }
    }

    // The folders that lead to this one stay on the screen.
    public bool UsesColumns
    {
        get => usesColumns;
        set
        {
            if (value == usesColumns) return;
            usesColumns = value;
            columns.Clear();
            ShowColumns();
            Notify(null);
        }
    }

    public void SetOrder(FolderOrder order)
    {
        orders.Set(CurrentPath, order);
        RenderAll();
    }

    // The one that was kept, wherever this begins.
    public void SetOrderOfFolders(FolderOrder order)
    {
        orders.SetFolders(order);
        RenderAll();
    }

    // From the largest to the smallest. Only when the person asks, because it reads everything inside the folders.
    public async void MeasureFolders()
    {
        var version = folderVersion;
        var folders = Arrange(list).Select(entry => entry.Item).Where(IsMeasurable).ToList();
        await sizes.MeasureAsync(folders, ShowFolderSize, ShowProgress);
        // The person went to another folder.
        if (version != folderVersion) return;
        progress = null;
        orders.SetFolders(new FolderOrder(FileSort.Size, false));
        foreach (var parent in columns.Parents) Update(parent);
        Update(list);
        Announce();
    }

    // What was already calculated stays.
    public void StopMeasuringFolders() => sizes.Stop();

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

    // Goes to a folder that is already on the screen, without reading it again.
    public void ReturnTo(FolderList parent)
    {
        if (parent == list) return;
        if (!parent.IsRead)
        {
            Visit(parent.Path);
            return;
        }
        history.Visit(parent.Path);
        query = "";
        Trail = CreateTrail();
        CancelWork();
        folderVersion++;
        isLoading = false;
        list = parent;
        Announce();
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
        foreach (var item in ShownItems) item.SetZoom(value);
    }

    // The items stay, with what is selected.
    public void SetTheme(FilesTheme theme)
    {
        factory = new FileItemFactory(icons, tags, theme);
        foreach (var item in ShownItems) factory.Redraw(item, zoom);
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
        foreach (var item in ShownItems) item.UpdateFormats();
    }

    public async void Refresh()
    {
        if (IsShowingSearch || isLoading) return;
        var version = folderVersion;
        if (await RefreshParentsAsync(version)) return;
        var updated = await browse.ExecuteAsync(CurrentPath, showsHidden);
        if (version != folderVersion || IsShowingSearch || IsSame(updated, list.Content)) return;
        sizes.Forget(CurrentPath);
        list.Content = updated;
        Update(list);
        ShowKnownSizes();
        Announce();
    }

    // The person wants everything read again.
    public void Reload()
    {
        sizes.Clear();
        ShowKnownSizes();
        Load();
    }

    public void Load()
    {
        CancelWork();
        LoadFolder(++folderVersion);
    }

    // Nothing that is still being read or searched will be shown.
    public void Close()
    {
        tags.Changed -= OnTagsChanged;
        CancelWork();
        folderVersion++;
        list.Stop();
        columns.Clear();
    }

    // Where a new item made from these ones goes.
    public string GetFolder(IReadOnlyList<FileItemViewModel> items) =>
        items.Count > 0 && LocationPath.GetParent(items[0].Item.FullPath) is { } parent ? parent : CurrentPath;

    public async void SearchSubfolders()
    {
        var text = query.Trim();
        if (text.Length == 0) return;
        CancelWork();
        var cancellation = searching = new CancellationTokenSource();
        var version = ++folderVersion;
        IsShowingSearch = true;
        ShowLoading(T("Searching the subfolders…"));
        var found = await FindAsync(text, cancellation.Token);
        if (version != folderVersion) return;
        isLoading = false;
        list.Content = found;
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

    private static bool IsMeasurable(FileItem item) => item is { IsFolder: true, IsLocation: false };

    private void ShowFolderSize(FileItem folder, long bytes) => list.Items.FirstOrDefault(shown => LocationPath.Same(shown.Item.FullPath, folder.FullPath))?.SetFolderBytes(bytes);

    private void ShowKnownSizes()
    {
        foreach (var item in ShownItems.Where(item => item.Item.IsFolder)) item.SetFolderBytes(sizes.Get(item.Item));
    }

    private void OnTagsChanged() => dispatcher.BeginInvoke(() =>
    {
        foreach (var item in ShownItems) item.Tags = tags.Get(item.Item.FullPath);
        RefreshPlaces();
        if (LocationPath.IsTag(CurrentPath)) Refresh();
    });

    private void LeaveSearch()
    {
        query = query.Trim();
        Load();
    }

    private void CancelWork()
    {
        searching?.Cancel();
        searching = null;
        IsShowingSearch = false;
        sizes.Stop();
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
        OpenList();
        list.Content = loaded;
        list.IsRead = true;
        Render();
    }

    private void ShowLoading(string message)
    {
        isLoading = true;
        OpenList();
        list.Clear();
        ShowColumns();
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

    private static bool IsSame(FolderContent first, FolderContent second) => first.Error == second.Error && first.Items.SequenceEqual(second.Items);

    // In columns, the list of the folder that was in use stays on the screen, and this one needs its own.
    private void OpenList()
    {
        if (usesColumns && (!LocationPath.Same(list.Path, CurrentPath) || list.IsSearch != IsShowingSearch)) list = CreateList(CurrentPath, IsShowingSearch);
        else list.Path = CurrentPath;
    }

    private FolderList CreateList(string path, bool isSearch = false)
    {
        var created = new FolderList(path) { IsSearch = isSearch };
        created.SetGrouping(grouping);
        return created;
    }

    private void ShowColumns()
    {
        if (usesColumns && !IsShowingSearch) columns.Show(list, FindFirstColumn());
    }

    // The nearest place of the sidebar, so that the way to the folder is on the screen.
    private string FindFirstColumn() =>
        Places.Select(place => place.Place.Path).Append(files.HomePath).Where(path => LocationPath.IsInside(CurrentPath, path)).MaxBy(path => path.Length) ?? CurrentPath;

    private FolderList ReadParent(string path)
    {
        var parent = CreateList(path);
        ReadParent(parent);
        return parent;
    }

    private async void ReadParent(FolderList parent)
    {
        parent.Content = await browse.ExecuteAsync(parent.Path, showsHidden);
        parent.IsRead = true;
        if (columns.Lists.Contains(parent)) Fill(parent);
    }

    // When the folder in use is no longer there, the one that had it takes its place.
    private async Task<bool> RefreshParentsAsync(int version)
    {
        var shown = columns.Lists;
        for (var index = 0; index < shown.Count - 1; index++)
        {
            var parent = shown[index];
            // Finding computers is slow.
            if (parent.Path == LocationPath.Network || !parent.IsRead) continue;
            var updated = await browse.ExecuteAsync(parent.Path, showsHidden);
            if (version != folderVersion) return true;
            if (IsSame(updated, parent.Content)) continue;
            var next = shown[index + 1].Path;
            var isLost = Contains(parent.Content, next) && !Contains(updated, next);
            parent.Content = updated;
            Update(parent);
            if (!isLost) continue;
            ReturnTo(parent);
            return true;
        }
        return false;
    }

    private static bool Contains(FolderContent content, string path) => content.Items.Any(item => LocationPath.Same(item.FullPath, path));

    private void RenderAll()
    {
        foreach (var parent in columns.Parents) Fill(parent);
        Render();
    }

    private void Render()
    {
        if (isLoading) return;
        Fill(list);
        Announce();
    }

    private void Announce()
    {
        Message = list.Content.Error ?? (list.Count > 0 ? "" : query.Length > 0 ? T("No items found") : T("Empty folder"));
        Summary = list.Count == 1 ? T("1 item") : T($"{list.Count} items");
        ShowColumns();
        Notify(null);
    }

    private void Fill(FolderList target) => target.Fill(Arrange(target), CreateItem);

    private void Update(FolderList target) => target.Update(Arrange(target), CreateItem);

    private FileItemViewModel CreateItem(FileItem item, string group)
    {
        var created = factory.Create(item, group, zoom);
        if (item.IsFolder) created.SetFolderBytes(sizes.Get(item));
        return created;
    }

    private IReadOnlyList<(FileItem Item, string Group)> Arrange(FolderList target)
    {
        var text = target == list ? query.Trim() : "";
        target.IsFiltered = text.Length > 0;
        var matching = target.Content.Items.Where(item => text.Length == 0 || TextMatch.Contains(item.Name, text));
        var order = orders.Get(target.Path);
        return FileGrouper.Arrange(FileSorter.Sort(matching, order.Sort, order.IsReversed, sizes.Get), grouping, DateTime.Now);
    }

    private void Notify(string? property) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
