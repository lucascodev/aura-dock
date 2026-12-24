namespace AuraDock.UseCases.Files.Locations;

public static class FolderRelocation
{
    public static string? FindProblem(string current, string target, string home, IEnumerable<string> others)
    {
        var wanted = Normalize(target);
        if (wanted.Length <= 2) return T("Choose a folder, not the whole disk.");
        if (IsSame(wanted, current)) return T("This is already the folder in use.");
        if (IsSame(wanted, home) || IsInside(home, wanted)) return T("This folder holds everything of your user. Choose or create another one.");
        if (IsInside(wanted, current)) return T("The new folder cannot be inside the current one.");
        return others.Any(other => IsSame(wanted, other)) ? T("This folder is already used for another type of file.") : null;
    }

    private static string Normalize(string path) => path.Trim().TrimEnd('\\', '/');

    private static bool IsSame(string first, string second) => Normalize(first).Equals(Normalize(second), StringComparison.OrdinalIgnoreCase);

    private static bool IsInside(string path, string folder) => Normalize(path).StartsWith(Normalize(folder) + "\\", StringComparison.OrdinalIgnoreCase);
}
