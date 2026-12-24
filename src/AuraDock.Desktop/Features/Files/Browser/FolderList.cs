using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Threading;
using AuraDock.Domain.Files;
using AuraDock.UseCases.Files.Browsing;

namespace AuraDock.Desktop.Features.Files.Browser;

// The items of one folder, as they are on the screen.
internal sealed class FolderList
{
    private const int BatchSize = 60;

    private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
    private int version;

    public FolderList(string path)
    {
        Path = path;
        View = new ListCollectionView(Items);
    }

    public string Path { get; set; }
    public FolderContent Content { get; set; } = new([], null);
    public ObservableCollection<FileItemViewModel> Items { get; } = [];
    // The same items, with the titles of the groups.
    public ListCollectionView View { get; }
    // The ones to show, even before the last of them is ready.
    public int Count { get; private set; }
    public bool IsRead { get; set; }
    // What was found in the subfolders, and not what is in the folder.
    public bool IsSearch { get; init; }
    // Some of the items are hidden by what the person typed.
    public bool IsFiltered { get; set; }

    public void SetGrouping(FileGrouping grouping)
    {
        Clear();
        View.GroupDescriptions.Clear();
        if (grouping != FileGrouping.None) View.GroupDescriptions.Add(new PropertyGroupDescription(nameof(FileItemViewModel.Group)));
    }

    public void Fill(IReadOnlyList<(FileItem Item, string Group)> visible, Func<FileItem, string, FileItemViewModel> create)
    {
        Clear();
        Count = visible.Count;
        AddBatch(visible, 0, version, create);
    }

    // Only what changed in the folder, so that the selection and the scrolling stay.
    public void Update(IReadOnlyList<(FileItem Item, string Group)> visible, Func<FileItem, string, FileItemViewModel> create)
    {
        var known = KeepItems(visible);
        // With many new items, or the last ones still arriving, starting again is faster.
        if (Items.Count == 0 || visible.Count - known.Count > BatchSize)
        {
            Fill(visible, create);
            return;
        }
        Stop();
        Count = visible.Count;
        for (var index = 0; index < visible.Count; index++)
        {
            var (item, group) = visible[index];
            if (index < Items.Count && Items[index].Item.FullPath == item.FullPath) continue;
            if (known.TryGetValue(item.FullPath, out var moved)) Items.Move(Items.IndexOf(moved), index);
            else Items.Insert(index, create(item, group));
        }
    }

    public void Clear()
    {
        Stop();
        Count = 0;
        Items.Clear();
    }

    public void Stop() => version++;

    private Dictionary<string, FileItemViewModel> KeepItems(IReadOnlyList<(FileItem Item, string Group)> visible)
    {
        var updated = visible.ToDictionary(entry => entry.Item.FullPath);
        for (var index = Items.Count - 1; index >= 0; index--)
        {
            var shown = Items[index];
            if (!updated.TryGetValue(shown.Item.FullPath, out var entry) || !CanKeep(shown, entry.Item, entry.Group)) Items.RemoveAt(index);
            else if (shown.Item != entry.Item) shown.Update(entry.Item);
        }
        return Items.ToDictionary(shown => shown.Item.FullPath);
    }

    // A picture that changed is read again.
    private static bool CanKeep(FileItemViewModel shown, FileItem updated, string group) =>
        shown.Group == group && shown.Item.Kind == updated.Kind && (shown.Item == updated || shown.Thumbnail is null);

    // A folder with thousands of items appears at once, and the rest comes while the window answers.
    private void AddBatch(IReadOnlyList<(FileItem Item, string Group)> visible, int start, int startedVersion, Func<FileItem, string, FileItemViewModel> create)
    {
        if (startedVersion != version) return;
        foreach (var (item, group) in visible.Skip(start).Take(BatchSize)) Items.Add(create(item, group));
        var next = start + BatchSize;
        if (next < visible.Count) dispatcher.BeginInvoke(DispatcherPriority.Background, () => AddBatch(visible, next, startedVersion, create));
    }
}
