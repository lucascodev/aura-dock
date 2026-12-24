using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Snapping;

public static class SnapLayoutCatalog
{
    private const double UltrawideRatio = 2;
    private const double Third = 1.0 / 3;

    private static readonly SnapLayout Quarters = new([new(0, 0, 0.5, 0.5), new(0.5, 0, 0.5, 0.5), new(0, 0.5, 0.5, 0.5), new(0.5, 0.5, 0.5, 0.5)]);
    private static readonly SnapLayout MainAndStack = new([new(0, 0, 0.5, 1), new(0.5, 0, 0.5, 0.5), new(0.5, 0.5, 0.5, 0.5)]);

    public static IReadOnlyList<SnapLayout> Get(ScreenRect area)
    {
        var isUltrawide = area.Height > 0 && area.Width / area.Height >= UltrawideRatio;
        SnapLayout[] common = [SnapLayout.FromColumns(1), SnapLayout.FromColumns(0.5, 0.5), SnapLayout.FromColumns(2 * Third, Third)];
        SnapLayout[] specific = isUltrawide
            ? [SnapLayout.FromColumns(Third, Third, Third), SnapLayout.FromColumns(0.25, 0.5, 0.25), Quarters]
            : [MainAndStack, Quarters];
        return [.. common, .. specific];
    }
}
