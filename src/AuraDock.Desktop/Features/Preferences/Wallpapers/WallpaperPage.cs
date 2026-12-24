using AuraDock.Desktop.Features.Preferences.Appearance;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.Wallpapers;

namespace AuraDock.Desktop.Features.Preferences.Wallpapers;

internal sealed class WallpaperPage(WallpaperServices services, PageContext page) : IPreferencePage
{
    public const string Title = "Papel de parede";
    private static readonly (string Text, WallpaperFit Fit)[] Fits =
        [("Preencher", WallpaperFit.Fill), ("Ajustar", WallpaperFit.Fit), ("Ampliar", WallpaperFit.Stretch), ("Centralizar", WallpaperFit.Center), ("Lado a lado", WallpaperFit.Tile), ("Estender", WallpaperFit.Span)];
    private readonly LockScreenRows lockScreen = new(services.LockScreen, services.Current, page.Owner);

    public PreferencePage Create() => new(Title, "\uE91B", "#FF375F", CreateRows) { CreateView = () => new WallpaperView(services.Rotation, page.Owner) };

    private IReadOnlyList<PreferenceRow> CreateRows() =>
    [
        new HeadingRow("Mais opções"),
        new ChoiceRow("Ajuste da imagem na tela", () => Fits.Select(option => new ChoiceItem(option.Text, services.Current.Fit == option.Fit, () => SetFitAsync(option.Fit))).ToList(), "Para uma imagem que não tem o formato do monitor."),
        ..lockScreen.Create()
    ];

    private Task SetFitAsync(WallpaperFit fit)
    {
        var path = services.Current.CurrentPath;
        return path.Length == 0 ? Task.CompletedTask : Task.Run(() => services.Current.Set(path, fit));
    }
}
