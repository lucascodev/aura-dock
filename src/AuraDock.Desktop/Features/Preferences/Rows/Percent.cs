namespace AuraDock.Desktop.Features.Preferences.Rows;

internal static class Percent
{
    // Windows counts levels from 0 to 1.
    public static double? From(double? level) => level is { } value ? Math.Round(value * 100) : null;
}
