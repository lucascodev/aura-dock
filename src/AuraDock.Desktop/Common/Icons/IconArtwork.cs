using System.Windows.Media.Imaging;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.UseCases.Icons.Analysis;

namespace AuraDock.Desktop.Common.Icons;

internal sealed record IconArtwork(ScaledImage Scaled, IconAnalysis Analysis)
{
    public BitmapSource Image => Scaled.Original;
}
