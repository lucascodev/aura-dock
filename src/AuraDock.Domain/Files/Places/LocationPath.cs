using AuraDock.Domain.Files.Tags;

namespace AuraDock.Domain.Files.Places;

public static class LocationPath
{
    public const string Computer = "auradock:computer";
    public const string Network = "auradock:network";
    public const string Recent = "auradock:recent";
    public const string TagPrefix = "auradock:tag:";
    public const string Linux = @"\\wsl.localhost";
    private const string OldLinux = @"\\wsl$";
    private const char Separator = '\\';

    public static bool IsVirtual(string path) => path is Computer or Network || IsCollection(path) || Same(path, Linux);

    // Its items come from many folders, and it is inside none.
    public static bool IsCollection(string path) => path == Recent || IsTag(path);

    public static bool IsTag(string path) => path.StartsWith(TagPrefix, StringComparison.OrdinalIgnoreCase);

    public static bool IsLinux(string path) => path.StartsWith(Linux + Separator, StringComparison.OrdinalIgnoreCase);

    public static bool IsRemote(string path) => path.StartsWith(@"\\", StringComparison.Ordinal) && !IsLinux(path) && !Same(path, Linux);

    public static bool IsServer(string path) => IsRemote(path) && Trim(path).IndexOf(Separator, 2) < 0;

    public static bool IsDrive(string path) => Trim(path) is [var letter, ':'] && char.IsAsciiLetter(letter);

    public static bool AcceptsFiles(string path) => !IsVirtual(path) && !IsServer(path);

    public static bool Same(string first, string second) => Trim(first).Equals(Trim(second), StringComparison.OrdinalIgnoreCase);

    public static bool IsInside(string path, string folder)
    {
        var parent = Trim(folder);
        return path.StartsWith(parent, StringComparison.OrdinalIgnoreCase) && (path.Length == parent.Length || path[parent.Length] == Separator);
    }

    public static string Normalize(string text)
    {
        var path = text.Trim().Trim('"');
        if (path.StartsWith("//", StringComparison.Ordinal)) path = path.Replace('/', Separator);
        if (path.StartsWith(OldLinux, StringComparison.OrdinalIgnoreCase)) path = Linux + path[OldLinux.Length..];
        return path is [_, ':'] ? path + Separator : path;
    }

    public static string? GetParent(string path)
    {
        if (path == Computer || IsCollection(path)) return null;
        if (IsVirtual(path)) return Computer;
        if (IsServer(path)) return Network;
        var trimmed = Trim(path);
        var end = trimmed.LastIndexOf(Separator);
        if (end < 0) return Computer;
        var parent = trimmed[..end];
        return parent.EndsWith(':') ? parent + Separator : parent;
    }

    public static string Combine(string folder, string name) => folder.EndsWith(Separator) ? folder + name : folder + Separator + name;

    public static string GetName(string path)
    {
        if (path == Computer) return T("This PC");
        if (path == Network) return T("Network");
        if (path == Recent) return T("Recent");
        if (Same(path, Linux)) return "Linux";
        if (IsTag(path)) return TagLocation.Find(path) is { } tag ? TagLocation.GetName(tag) : T("Tags");
        var trimmed = Trim(path);
        return trimmed[(trimmed.LastIndexOf(Separator) + 1)..];
    }

    public static IReadOnlyList<string> GetTrail(string path)
    {
        var trail = new List<string>();
        for (var current = path; current is not null; current = GetParent(current)) trail.Insert(0, current);
        return trail;
    }

    // The folders from one that is above to the path. Only the path, when it is somewhere else.
    public static IReadOnlyList<string> GetTrail(string from, string path)
    {
        var trail = GetTrail(path).SkipWhile(folder => !Same(folder, from)).ToList();
        return trail.Count > 0 ? trail : [path];
    }

    public static (string Distribution, string Path) ToLinux(string path)
    {
        var parts = Trim(path)[(Linux.Length + 1)..].Split(Separator, 2);
        return (parts[0], "/" + (parts.Length > 1 ? parts[1].Replace(Separator, '/') : ""));
    }

    private static string Trim(string path) => path.TrimEnd(Separator);
}
