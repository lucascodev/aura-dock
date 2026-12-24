using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Infrastructure.Wallpapers;

public sealed class WallpaperLibrary(ConfigurationFolder folder) : IWallpaperLibrary
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp" };

    private string OwnFolder => Path.Combine(folder.WallpapersFolder, Wallpaper.OwnCollection);

    public IReadOnlyList<Wallpaper> GetAll()
    {
        var own = GetFiles(OwnFolder).Select(path => new Wallpaper(path, Path.GetFileNameWithoutExtension(path), Wallpaper.OwnCollection));
        return [.. own, .. GetFiles(folder.WallpapersFolder).Select(Wallpaper.FromFile)];
    }

    // A copy keeps working after the original is moved or deleted.
    public void Add(string file)
    {
        Directory.CreateDirectory(OwnFolder);
        var name = Path.GetFileNameWithoutExtension(file);
        var target = Path.Combine(OwnFolder, Path.GetFileName(file));
        for (var number = 2; File.Exists(target); number++) target = Path.Combine(OwnFolder, $"{name} {number}{Path.GetExtension(file)}");
        File.Copy(file, target);
    }

    public void Remove(Wallpaper wallpaper)
    {
        if (wallpaper.IsOwn) File.Delete(wallpaper.Path);
    }

    private static IEnumerable<string> GetFiles(string path) => Directory.Exists(path)
        ? Directory.EnumerateFiles(path).Where(file => Extensions.Contains(Path.GetExtension(file))).Order(StringComparer.CurrentCultureIgnoreCase)
        : [];
}
