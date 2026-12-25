namespace AuraDock.Desktop.Features.Files.Browser;

// The last tabs closed in a window, from the newest to the oldest.
internal sealed class ClosedTabs
{
    private const int Capacity = 20;

    private readonly LinkedList<ClosedTab> tabs = new();

    public bool HasAny => tabs.Count > 0;

    public void Add(int index, FolderPanes panes)
    {
        var sides = panes.Views.Select(view => new ClosedSide(view.ViewModel.CurrentPath, view.Layout)).ToList();
        tabs.AddFirst(new ClosedTab(index, sides, panes.Views.ToList().IndexOf(panes.Active)));
        if (tabs.Count > Capacity) tabs.RemoveLast();
    }

    public ClosedTab? Take()
    {
        if (tabs.First is not { } last) return null;
        tabs.RemoveFirst();
        return last.Value;
    }
}
