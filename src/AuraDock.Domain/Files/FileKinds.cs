namespace AuraDock.Domain.Files;

// The types that people know, and not one for each extension.
public static class FileKinds
{
    private const string Apps = "Apps";

    private static string OtherFiles => T("Others");

    private static readonly (string Name, string[] Extensions)[] Kinds =
    [
        (Apps, [".lnk", ".url", ".exe", ".msi", ".appref-ms"]),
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

    public static bool IsApp(string fileName) => GetName(fileName) == Apps;

    public static string GetName(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return Kinds.FirstOrDefault(kind => kind.Extensions.Contains(extension)).Name ?? OtherFiles;
    }

    public static int GetOrder(string kindName)
    {
        var order = Array.FindIndex(Kinds, kind => kind.Name == kindName);
        return order < 0 ? Kinds.Length : order;
    }
}
