using AuraDock.Domain.Files;

namespace AuraDock.Domain.DesktopArea.Grid;

public sealed record DesktopGroup(string Key, string Name, IReadOnlyList<FileItem> Items, bool IsStack);
