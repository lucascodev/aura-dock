namespace AuraDock.UseCases.Wallpapers;

public sealed class WallpaperRotation(IWallpaperLibrary library, IWallpaperControl control, IWallpaperSettingsRepository repository, TimeProvider clock)
{
    private WallpaperSettings settings = repository.Load();

    public WallpaperSettings Settings => settings;
    public string CurrentPath => control.CurrentPath;

    public IReadOnlyList<Wallpaper> GetAll() => library.GetAll();

    public void Choose(Wallpaper wallpaper)
    {
        Save(settings with { Mode = settings.Mode == WallpaperMode.Slideshow ? WallpaperMode.Single : settings.Mode });
        control.Set(wallpaper.Path, control.Fit);
    }

    public void Edit(Func<WallpaperSettings, WallpaperSettings> change)
    {
        Save(change(settings));
        Update();
    }

    public void ShowNext() => Apply(WallpaperSchedule.GetNextSlide(settings, library.GetAll(), control.CurrentPath, Random.Shared));

    public void Update()
    {
        if (settings.Mode == WallpaperMode.Single) return;
        Apply(WallpaperSchedule.GetNext(settings, library.GetAll(), control.CurrentPath, Now, Random.Shared));
    }

    public void Add(string file) => library.Add(file);

    public void Remove(Wallpaper wallpaper) => library.Remove(wallpaper);

    private DateTime Now => clock.GetLocalNow().DateTime;

    private void Apply(string? path)
    {
        if (path is null) return;
        control.Set(path, control.Fit);
        Save(settings with { LastChange = Now });
    }

    private void Save(WallpaperSettings changed)
    {
        settings = changed;
        repository.Save(changed);
    }
}
