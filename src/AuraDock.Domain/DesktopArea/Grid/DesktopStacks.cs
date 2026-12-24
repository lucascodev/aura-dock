using AuraDock.Domain.Files;

namespace AuraDock.Domain.DesktopArea.Grid;

public static class DesktopStacks
{
    public static IReadOnlyList<DesktopGroup> Create(IReadOnlyList<FileItem> items)
    {
        var folders = items.Where(item => item.IsFolder).Select(ToSingle);
        var stacks = items.Where(item => !item.IsFolder)
            .GroupBy(item => FileKinds.GetName(item.Name))
            .OrderBy(group => FileKinds.GetOrder(group.Key))
            .Select(group => group.Count() == 1 ? ToSingle(group.First()) : new DesktopGroup($"stack:{group.Key}", group.Key, [.. group], true));
        return [.. stacks, .. folders];
    }

    public static DesktopGroup ToSingle(FileItem item) => new(item.FullPath, item.Name, [item], false);
}
