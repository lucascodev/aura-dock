namespace AuraDock.Domain.Files;

public sealed record FileItem(string Name, string FullPath, bool IsFolder, long Size, DateTime ModifiedAt)
{
    public ItemKind Kind { get; init; } = IsFolder ? ItemKind.Folder : ItemKind.File;
    public string Detail { get; init; } = "";
    // The content is in the cloud, and reading it would download the file.
    public bool IsOnlineOnly { get; init; }

    // Drives, computers and distributions cannot be renamed, moved or deleted like a folder.
    public bool IsLocation => Kind is not (ItemKind.File or ItemKind.Folder);

    public static FileItem ForLocation(string name, string path, ItemKind kind, string detail = "") =>
        new(name, path, true, 0, default) { Kind = kind, Detail = detail };
}
