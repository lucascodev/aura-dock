namespace AuraDock.Infrastructure.Files.Transfer;

internal static class AvailablePath
{
    public static string Find(string folder, string baseName, string extension)
    {
        var path = Path.Combine(folder, baseName + extension);
        for (var number = 2; Path.Exists(path); number++) path = Path.Combine(folder, $"{baseName} {number}{extension}");
        return path;
    }
}
