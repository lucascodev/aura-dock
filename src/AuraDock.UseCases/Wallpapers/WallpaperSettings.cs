namespace AuraDock.UseCases.Wallpapers;

public sealed record WallpaperSettings
{
    public WallpaperMode Mode { get; init; } = WallpaperMode.Single;
    // Empty means every collection.
    public string SlideshowCollection { get; init; } = "";
    public int IntervalMinutes { get; init; } = 30;
    public bool IsShuffled { get; init; } = true;
    public DateTime LastChange { get; init; }
    public string DayPath { get; init; } = "";
    public string NightPath { get; init; } = "";
    public int DayStartsAt { get; init; } = 6;
    public int NightStartsAt { get; init; } = 18;
}
