using AuraDock.Domain.Files;

namespace AuraDock.Domain.DesktopArea.Grid;

public static class DesktopStacks
{
    private static string OtherFiles => T("Others");

    private static readonly (string Name, string[] Extensions)[] Kinds =
    [
        ("Apps", [".lnk", ".url", ".exe", ".msi", ".appref-ms"]),
        (T("Pictures"), [".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp", ".heic", ".tif", ".tiff", ".svg", ".ico", ".psd"]),
        ("PDFs", [".pdf"]),
        (T("Documents"), [".doc", ".docx", ".odt", ".rtf", ".txt", ".md"]),
        (T("Spreadsheets"), [".xls", ".xlsx", ".ods", ".csv"]),
        (T("Presentations"), [".ppt", ".pptx", ".odp"]),
        (T("Videos"), [".mp4", ".mkv", ".mov", ".avi", ".webm", ".wmv"]),
        (T("Music", "folder"), [".mp3", ".wav", ".flac", ".m4a", ".ogg", ".aac"]),
        (T("Archives"), [".zip", ".rar", ".7z", ".tar", ".gz", ".iso"]),
        (T("Code"), [".cs", ".js", ".ts", ".tsx", ".jsx", ".json", ".html", ".css", ".py", ".ps1", ".sh", ".sql", ".xml", ".yml", ".yaml", ".lua"])
    ];

    public static IReadOnlyList<DesktopGroup> Create(IReadOnlyList<FileItem> items)
    {
        var folders = items.Where(item => item.IsFolder).Select(ToSingle);
        var order = Kinds.Select(kind => kind.Name).Append(OtherFiles).ToList();
        var stacks = items.Where(item => !item.IsFolder)
            .GroupBy(item => GetKind(item.Name))
            .OrderBy(group => order.IndexOf(group.Key))
            .Select(group => group.Count() == 1 ? ToSingle(group.First()) : new DesktopGroup($"stack:{group.Key}", group.Key, [.. group], true));
        return [.. stacks, .. folders];
    }

    public static DesktopGroup ToSingle(FileItem item) => new(item.FullPath, item.Name, [item], false);

    private static string GetKind(string name)
    {
        var extension = Path.GetExtension(name).ToLowerInvariant();
        return Kinds.FirstOrDefault(kind => kind.Extensions.Contains(extension)).Name ?? OtherFiles;
    }
}
