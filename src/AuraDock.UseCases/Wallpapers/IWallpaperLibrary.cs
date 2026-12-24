namespace AuraDock.UseCases.Wallpapers;

public interface IWallpaperLibrary
{
    IReadOnlyList<Wallpaper> GetAll();
    void Add(string file);
    void Remove(Wallpaper wallpaper);
}
