namespace AuraDock.UseCases.Wallpapers;

public interface IWallpaperSource
{
    DateTime? GetVersion();
    Stream? Open();
}
