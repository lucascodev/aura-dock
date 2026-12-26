namespace AuraDock.Domain.Files.Renaming;

public static class FileName
{
    private const int MaximumLength = 255;
    private const string Forbidden = "\\/:*?\"<>|";
    private const char Replacement = '_';

    // Old names of ports and printers, which some programs still open in place of the file, with any extension.
    private static readonly string[] Devices = ["CON", "PRN", "AUX", "NUL"];

    // Windows takes these from the end without telling, and the file would not have the name that was shown.
    public static string Clean(string name) => name.TrimEnd(' ', '.');

    public static bool IsValid(string name) => name.Length is > 0 and <= MaximumLength && name.All(IsAllowed);

    // For a name that did not come from the person, who could not choose another one.
    public static string Repair(string name)
    {
        var repaired = Clean(string.Concat(name.Select(character => IsAllowed(character) ? character : Replacement)));
        return repaired.Length == 0 || IsDevice(repaired) ? Replacement + repaired : repaired;
    }

    // A name that starts with its only dot, such as .gitignore, has no extension.
    public static (string Name, string Extension) Split(string name, bool isFolder)
    {
        var dot = isFolder ? -1 : name.LastIndexOf('.');
        return dot > 0 ? (name[..dot], name[dot..]) : (name, "");
    }

    private static bool IsAllowed(char character) => !char.IsControl(character) && !Forbidden.Contains(character);

    private static bool IsDevice(string name)
    {
        var start = name.Split('.')[0].TrimEnd().ToUpperInvariant();
        return Devices.Contains(start) || start is ['C', 'O', 'M', >= '1' and <= '9'] or ['L', 'P', 'T', >= '1' and <= '9'];
    }
}
