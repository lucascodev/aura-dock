using AuraDock.Domain.Files.Places;
using AuraDock.Domain.Files;
using Microsoft.Win32;

namespace AuraDock.Infrastructure.Files.Browsing;

public sealed class LinuxDistributionCatalog
{
    private const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Lxss";
    private const int InstalledState = 1;

    public IReadOnlyList<Place> GetPlaces() => GetNames().Select(name => new Place(name, GetPath(name), PlaceKind.Linux)).ToList();

    public IReadOnlyList<FileItem> GetItems() => GetNames().Select(name => FileItem.ForLocation(name, GetPath(name), ItemKind.Linux, "Linux (WSL)")).ToList();

    // Reading the registry does not start the distributions, unlike opening their folders.
    internal static List<string> GetNames()
    {
        using var root = Registry.CurrentUser.OpenSubKey(RegistryPath);
        if (root is null) return [];
        var names = new List<string>();
        foreach (var id in root.GetSubKeyNames())
        {
            using var key = root.OpenSubKey(id);
            if (key?.GetValue("DistributionName") is string name && key.GetValue("State") is InstalledState) names.Add(name);
        }
        names.Sort(StringComparer.CurrentCultureIgnoreCase);
        return names;
    }

    private static string GetPath(string name) => $@"{LocationPath.Linux}\{name}";
}
