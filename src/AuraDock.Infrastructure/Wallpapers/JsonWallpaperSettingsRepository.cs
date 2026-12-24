using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Infrastructure.Wallpapers;

public sealed class JsonWallpaperSettingsRepository(ConfigurationFolder folder) : IWallpaperSettingsRepository
{
    private readonly JsonStore store = new(folder, folder.WallpaperFile);

    public WallpaperSettings Load() => store.Read<WallpaperSettings>() ?? new WallpaperSettings();

    public void Save(WallpaperSettings settings) => store.Write(settings);
}
