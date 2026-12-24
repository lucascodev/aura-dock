using AuraDock.Domain.Files.Places;

namespace AuraDock.Desktop.Features.Files.Browser;

// The folder in use and the ones that lead to it, each one in its column.
internal sealed class FolderColumns(Func<string, FolderList> read, Action<FolderList> render)
{
    public IReadOnlyList<FolderList> Lists { get; private set; } = [];

    // Every one but the folder in use.
    public IReadOnlyList<FolderList> Parents => Lists.SkipLast(1).ToList();

    // Without a column above the folder, they begin again in the given one.
    public void Show(FolderList current, string start)
    {
        var known = Lists;
        var trail = known.Count > 0 ? LocationPath.GetTrail(known[0].Path, current.Path) : [current.Path];
        if (trail.Count == 1 && !LocationPath.Same(current.Path, known.FirstOrDefault()?.Path ?? "")) trail = LocationPath.GetTrail(start, current.Path);
        Lists = [.. trail.SkipLast(1).Select(path => known.FirstOrDefault(list => list != current && !list.IsSearch && LocationPath.Same(list.Path, path)) ?? read(path)), current];
        foreach (var list in known.Except(Lists)) list.Stop();
        foreach (var list in Parents.Where(list => list.IsFiltered)) render(list);
    }

    public void Clear()
    {
        foreach (var list in Parents) list.Stop();
        Lists = [];
    }
}
