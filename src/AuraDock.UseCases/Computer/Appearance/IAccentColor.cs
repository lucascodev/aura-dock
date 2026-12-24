namespace AuraDock.UseCases.Computer.Appearance;

public interface IAccentColor
{
    // In the format #RRGGBB.
    string Current { get; }
    bool FollowsWallpaper { get; set; }
    void Set(string color);
}
