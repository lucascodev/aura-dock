namespace AuraDock.Domain.Files;

// The size of the icons is a choice of the theme, and this multiplies it.
public static class FolderZoom
{
    public const double Normal = 1;
    public const double Smallest = 0.5;
    public const double Largest = 3;
    private const double SmallestIcon = 24;
    private const double LargestIcon = 256;
    private const double Tolerance = 0.001;
    private static readonly double[] Levels = [Smallest, 0.67, 0.8, Normal, 1.25, 1.5, 2, Largest];

    public static double GetNext(double zoom) => Levels.FirstOrDefault(level => level > zoom + Tolerance, Largest);

    public static double GetPrevious(double zoom) => Levels.LastOrDefault(level => level < zoom - Tolerance, Smallest);

    public static double GetIconSize(double normalSize, double zoom) => Math.Clamp(Math.Round(normalSize * zoom), Math.Min(SmallestIcon, normalSize), LargestIcon);
}
