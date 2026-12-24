namespace AuraDock.UseCases.Wallpapers;

public static class WallpaperSchedule
{
    // Returns the image that should replace the current one, or null when nothing changes now.
    public static string? GetNext(WallpaperSettings settings, IReadOnlyList<Wallpaper> all, string current, DateTime now, Random random)
    {
        var next = settings.Mode switch
        {
            WallpaperMode.Slideshow when now - settings.LastChange >= TimeSpan.FromMinutes(settings.IntervalMinutes) || now < settings.LastChange => GetNextSlide(settings, all, current, random),
            WallpaperMode.DayAndNight => IsDay(settings, now) ? settings.DayPath : settings.NightPath,
            _ => null
        };
        return string.IsNullOrEmpty(next) || IsSame(next, current) || all.All(wallpaper => !IsSame(wallpaper.Path, next)) ? null : next;
    }

    public static string? GetNextSlide(WallpaperSettings settings, IReadOnlyList<Wallpaper> all, string current, Random random)
    {
        var slides = all.Where(wallpaper => settings.SlideshowCollection.Length == 0 || wallpaper.Collection == settings.SlideshowCollection).ToList();
        if (slides.Count == 0) return null;
        var index = slides.FindIndex(wallpaper => IsSame(wallpaper.Path, current));
        if (!settings.IsShuffled || slides.Count == 1) return slides[(index + 1) % slides.Count].Path;
        // Drawing among the others avoids repeating the image that is already there.
        return index < 0 ? slides[random.Next(slides.Count)].Path : slides[(index + 1 + random.Next(slides.Count - 1)) % slides.Count].Path;
    }

    // The day may also cross midnight, for whoever works at night.
    public static bool IsDay(WallpaperSettings settings, DateTime now) => settings.DayStartsAt <= settings.NightStartsAt
        ? now.Hour >= settings.DayStartsAt && now.Hour < settings.NightStartsAt
        : now.Hour >= settings.DayStartsAt || now.Hour < settings.NightStartsAt;

    public static bool IsSame(string first, string second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}
