namespace AuraDock.UseCases.Wallpapers;

public interface IWallpaperControl
{
    string CurrentPath { get; }
    WallpaperFit Fit { get; }
    void Set(string path, WallpaperFit fit);
}
