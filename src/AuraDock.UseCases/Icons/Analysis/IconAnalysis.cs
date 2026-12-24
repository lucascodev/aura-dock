using AuraDock.UseCases.Icons.Processing;

namespace AuraDock.UseCases.Icons.Analysis;

public sealed record IconAnalysis(IconSilhouette Silhouette, IconBounds Content, RgbColor EdgeColor, RgbColor DominantColor)
{
    public bool FillsSquare => Silhouette == IconSilhouette.Square;
}
