namespace AuraDock.UseCases.Wallpapers;

public interface IWallpaperSettingsRepository
{
    WallpaperSettings Load();
    void Save(WallpaperSettings settings);
}
