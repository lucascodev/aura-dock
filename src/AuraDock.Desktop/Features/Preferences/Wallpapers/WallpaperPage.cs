using AuraDock.Desktop.Features.Preferences.Appearance;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Wallpapers;

internal sealed class WallpaperPage(WallpaperServices services, PageContext page) : IPreferencePage
{
    public static string Title => T("Wallpaper");
    private static readonly (string Text, WallpaperFit Fit)[] Fits =
        [(T("Fill"), WallpaperFit.Fill), (T("Fit"), WallpaperFit.Fit), (T("Stretch"), WallpaperFit.Stretch), (T("Center"), WallpaperFit.Center), (T("Tile"), WallpaperFit.Tile), (T("Span"), WallpaperFit.Span)];
    private readonly LockScreenRows lockScreen = new(services.LockScreen, services.Current, page.Owner);

    public PreferencePage Create() => new(Title, "\uE91B", "#FF375F", CreateRows) { CreateView = () => new WallpaperView(services.Rotation, page.Owner) };

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow(T("More options")),
        new ChoiceRow(T("How the picture fits the screen"), () => Fits.Select(option => new ChoiceItem(option.Text, services.Current.Fit == option.Fit, () => SetFitAsync(option.Fit))).ToList(), T("For a picture that does not have the shape of the monitor.")),
        ..lockScreen.Create()
    ];

    private Task SetFitAsync(WallpaperFit fit)
    {
        var path = services.Current.CurrentPath;
        return path.Length == 0 ? Task.CompletedTask : Task.Run(() => services.Current.Set(path, fit));
    }
}
