using AuraDock.Domain.Files;

namespace AuraDock.Domain.DesktopArea.Grid;

public static class DesktopStacks
{
    private const string OtherFiles = "Outros";

    private static readonly (string Name, string[] Extensions)[] Kinds =
    [
        ("Apps", [".lnk", ".url", ".exe", ".msi", ".appref-ms"]),
        ("Imagens", [".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp", ".heic", ".tif", ".tiff", ".svg", ".ico", ".psd"]),
        ("PDFs", [".pdf"]),
        ("Documentos", [".doc", ".docx", ".odt", ".rtf", ".txt", ".md"]),
        ("Planilhas", [".xls", ".xlsx", ".ods", ".csv"]),
        ("Apresentações", [".ppt", ".pptx", ".odp"]),
        ("Vídeos", [".mp4", ".mkv", ".mov", ".avi", ".webm", ".wmv"]),
        ("Músicas", [".mp3", ".wav", ".flac", ".m4a", ".ogg", ".aac"]),
        ("Compactados", [".zip", ".rar", ".7z", ".tar", ".gz", ".iso"]),
        ("Código", [".cs", ".js", ".ts", ".tsx", ".jsx", ".json", ".html", ".css", ".py", ".ps1", ".sh", ".sql", ".xml", ".yml", ".yaml", ".lua"])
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
