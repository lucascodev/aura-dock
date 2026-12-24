namespace AuraDock.Domain.Terminal.Cells;

// A color of the scheme, one of the 256 classic colors, or an exact one chosen by the app.
public readonly record struct TerminalColor(int Value)
{
    private const int ExactFlag = 0x1000000;

    public static TerminalColor Default { get; } = new(-1);

    public bool IsDefault => Value < 0;
    public bool IsExact => Value >= ExactFlag;
    public byte Red => (byte)(Value >> 16);
    public byte Green => (byte)(Value >> 8);
    public byte Blue => (byte)Value;

    public static TerminalColor FromIndex(int index) => new(index & 0xFF);

    public static TerminalColor FromRgb(int red, int green, int blue) => new(ExactFlag | ((red & 0xFF) << 16) | ((green & 0xFF) << 8) | (blue & 0xFF));
}
