using System.Globalization;

namespace AuraDock.UseCases.Computer.Appearance;

// Windows derives lighter and darker shades from the accent color.
public sealed class AccentPalette
{
    public const int MainIndex = 3;
    private static readonly double[] Shades = [0.6, 0.4, 0.2, 0, -0.2, -0.4, -0.6];

    private readonly (byte Red, byte Green, byte Blue)[] colors;

    private AccentPalette((byte, byte, byte)[] colors) => this.colors = colors;

    public static AccentPalette? Create(string hex)
    {
        var digits = hex.Trim().TrimStart('#');
        if (digits.Length != 6 || !int.TryParse(digits, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value)) return null;
        var (red, green, blue) = ((byte)(value >> 16), (byte)(value >> 8), (byte)value);
        return new AccentPalette(Shades.Select(shade => (Mix(red, shade), Mix(green, shade), Mix(blue, shade))).ToArray());
    }

    public static string ToHex(uint alphaBlueGreenRed) => $"#{alphaBlueGreenRed & 0xFF:X2}{(alphaBlueGreenRed >> 8) & 0xFF:X2}{(alphaBlueGreenRed >> 16) & 0xFF:X2}";

    public uint GetBlueGreenRed(int index, byte alpha) => ((uint)alpha << 24) | ((uint)colors[index].Blue << 16) | ((uint)colors[index].Green << 8) | colors[index].Red;

    public uint GetRedGreenBlue(int index, byte alpha) => ((uint)alpha << 24) | ((uint)colors[index].Red << 16) | ((uint)colors[index].Green << 8) | colors[index].Blue;

    // The eighth color is the contrast one, and repeating the main color keeps it neutral.
    public byte[] ToBytes() => colors.Append(colors[MainIndex]).SelectMany(color => new byte[] { color.Red, color.Green, color.Blue, 0 }).ToArray();

    private static byte Mix(byte channel, double shade) => (byte)Math.Round(shade >= 0 ? channel + (255 - channel) * shade : channel * (1 + shade));
}
