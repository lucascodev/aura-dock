using System.Collections.Concurrent;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Domain.Theming.Icons;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Icons.Analysis;
using AuraDock.UseCases.Icons.Processing;
using AuraDock.UseCases.Icons;

namespace AuraDock.Desktop.Common.Icons;

internal sealed class IconArtworkSource(IIconSource source)
{
    private readonly ConcurrentDictionary<(string, IconStyle, string, int), IconArtwork> cache = new();

    public IconArtwork? LoadCached(string target, AppearanceTheme appearance, int size)
    {
        var key = (target, appearance.IconStyle, appearance.IconColor, size);
        if (cache.TryGetValue(key, out var known)) return known;
        var artwork = Load(target, appearance, size);
        if (artwork is not null) cache[key] = artwork;
        return artwork;
    }

    public IconArtwork? Load(string target, AppearanceTheme appearance, int size)
    {
        var icon = source.GetIcon(target, size);
        if (icon is null) return null;

        var analysis = IconAnalyzer.Analyze(icon);
        var recolored = IconRecolorer.Apply(icon, appearance.IconStyle, analysis, RgbColor.FromHex(appearance.IconColor));
        // The tile continues the edge of the icon, so it needs the color that is really drawn.
        if (recolored != icon) analysis = analysis with { EdgeColor = SilhouetteAnalyzer.Analyze(recolored).EdgeColor };
        var bitmap = BitmapSource.Create(size, size, 96, 96, PixelFormats.Pbgra32, null, recolored.PremultipliedBgra, size * 4);
        bitmap.Freeze();
        return new IconArtwork(new ScaledImage(bitmap), analysis);
    }
}
