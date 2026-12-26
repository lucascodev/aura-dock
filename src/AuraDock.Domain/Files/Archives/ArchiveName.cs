using System.Globalization;
using System.Text.RegularExpressions;

namespace AuraDock.Domain.Files.Archives;

// What the name of a compressed file tells about it.
public static partial class ArchiveName
{
    private const string Zip = ".zip";

    // The longer ones come first, because "site.tar.gz" is not a "site.tar".
    private static readonly string[] Others = [".tar.gz", ".tar.bz2", ".tar.xz", ".tar.zst", ".tgz", ".tbz2", ".txz", ".tzst", ".tar", ".7z", ".rar"];

    public static bool IsZip(string name) => name.EndsWith(Zip, StringComparison.OrdinalIgnoreCase);

    // The ones that need the library of Windows.
    public static bool IsOther(string name) => FindOther(name) is not null;

    // Without the extension and the number of the part.
    public static string GetFolderName(string name)
    {
        if (PartPattern().Match(name) is { Success: true } part) return part.Groups["name"].Value;
        return FindOther(name) is { } extension ? name[..^extension.Length] : Path.GetFileNameWithoutExtension(name);
    }

    // Of a file that was divided, such as "trip.part2.rar".
    public static int? GetPart(string name) =>
        PartPattern().Match(name) is { Success: true } part && int.TryParse(part.Groups["number"].Value, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static string? FindOther(string name) => Others.FirstOrDefault(extension => name.Length > extension.Length && name.EndsWith(extension, StringComparison.OrdinalIgnoreCase));

    [GeneratedRegex(@"^(?<name>.+)\.part(?<number>[0-9]+)\.rar$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex PartPattern();
}
