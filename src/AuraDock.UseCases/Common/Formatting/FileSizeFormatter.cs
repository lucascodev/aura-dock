namespace AuraDock.UseCases.Common.Formatting;

public static class FileSizeFormatter
{
    private static readonly string[] Units = ["bytes", "KB", "MB", "GB", "TB"];

    public static string FormatRate(double bytesPerSecond) => $"{Format((long)bytesPerSecond)}/s";

    public static string Format(long bytes)
    {
        double value = bytes;
        var unit = 0;
        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return $"{RegionalDisplay.Current.FormatNumber(value, unit == 0 ? "0" : "0.#")} {Units[unit]}";
    }
}
