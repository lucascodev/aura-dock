namespace AuraDock.Desktop.Common.Tabs;

// Which tabs are open, in which order, and which one is in front.
internal sealed class TabGroup<T>(TabStrip strip) where T : TabHeader
{
    private readonly List<T> tabs = [];

    public event Action<T>? Selected;

    public IReadOnlyList<T> Tabs => tabs;
    public T? Current { get; private set; }

    public void Add(T tab) => Insert(tab, tabs.Count);

    public void Insert(T tab, int index)
    {
        tabs.Insert(Math.Min(index, tabs.Count), tab);
        tab.Pressed += () => Select(tab);
        tab.Dragged += position => Move(tab, strip.GetIndexAt(position));
        Refresh();
    }

    public int IndexOf(T tab) => tabs.IndexOf(tab);

    public void Select(T tab)
    {
        Current = tab;
        UpdateStates();
        Selected?.Invoke(tab);
    }

    public void SelectNext(int step)
    {
        if (Current is not null) Select(tabs[(tabs.IndexOf(Current) + step + tabs.Count) % tabs.Count]);
    }

    public void Remove(T tab)
    {
        var index = tabs.IndexOf(tab);
        if (index < 0) return;
        tabs.RemoveAt(index);
        Refresh();
        if (Current != tab) return;
        if (tabs.Count > 0) Select(tabs[Math.Min(index, tabs.Count - 1)]);
        else Current = null;
    }

    private void Move(T tab, int index)
    {
        if (tabs.IndexOf(tab) == index) return;
        tabs.Remove(tab);
        tabs.Insert(index, tab);
        Refresh();
    }

    private void Refresh()
    {
        strip.Show(tabs);
        UpdateStates();
    }

    private void UpdateStates()
    {
        for (var i = 0; i < tabs.Count; i++) tabs[i].SetState(tabs[i] == Current, tabs[i] != Current && (i + 1 == tabs.Count || tabs[i + 1] != Current));
    }
}
