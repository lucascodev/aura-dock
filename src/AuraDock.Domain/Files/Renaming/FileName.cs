namespace AuraDock.Domain.Files.Renaming;

public static class FileName
{
    private const int MaximumLength = 255;
    private const string Forbidden = "\\/:*?\"<>|";

    // Windows takes these from the end without telling, and the file would not have the name that was shown.
    public static string Clean(string name) => name.TrimEnd(' ', '.');

    public static bool IsValid(string name) =>
        name.Length is > 0 and <= MaximumLength && !name.Any(character => char.IsControl(character) || Forbidden.Contains(character));

    // A name that starts with its only dot, such as .gitignore, has no extension.
    public static (string Name, string Extension) Split(string name, bool isFolder)
    {
        var dot = isFolder ? -1 : name.LastIndexOf('.');
        return dot > 0 ? (name[..dot], name[dot..]) : (name, "");
    }
}
