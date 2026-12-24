using System.Globalization;

namespace AuraDock.UseCases.Icons.Processing;

public readonly record struct RgbColor(double Red, double Green, double Blue)
{
    public static RgbColor White { get; } = new(255, 255, 255);
    public static RgbColor Black { get; } = new(0, 0, 0);

    public double Luminance => (0.299 * Red) + (0.587 * Green) + (0.114 * Blue);

    public static RgbColor FromHex(string hex) => new(
        int.Parse(hex.AsSpan(1, 2), NumberStyles.HexNumber),
        int.Parse(hex.AsSpan(3, 2), NumberStyles.HexNumber),
        int.Parse(hex.AsSpan(5, 2), NumberStyles.HexNumber));

    public RgbColor MixWith(RgbColor other, double amount) => new(
        Red + ((other.Red - Red) * amount),
        Green + ((other.Green - Green) * amount),
        Blue + ((other.Blue - Blue) * amount));

    public string ToHex() => $"#{(int)Math.Round(Red):X2}{(int)Math.Round(Green):X2}{(int)Math.Round(Blue):X2}";
}
