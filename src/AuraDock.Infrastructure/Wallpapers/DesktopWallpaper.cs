using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Infrastructure.Wallpapers;

public sealed class DesktopWallpaper : IWallpaperSource
{
    private readonly string path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        @"Microsoft\Windows\Themes\TranscodedWallpaper");

    public DateTime? GetVersion() => File.Exists(path) ? File.GetLastWriteTimeUtc(path) : null;

    public Stream? Open() =>
        File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite) : null;
}
