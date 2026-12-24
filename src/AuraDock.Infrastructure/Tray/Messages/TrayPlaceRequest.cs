using System.Buffers.Binary;
using AuraDock.Domain.Windowing;

namespace AuraDock.Infrastructure.Tray.Messages;

// What Shell_NotifyIconGetRect sends to the taskbar, once for the size and once for the corner of an icon.
public sealed record TrayPlaceRequest(bool AsksSize, uint Window, uint Id, Guid Identifier)
{
    public const int Length = 40;
    private const uint Signature = 0x34753423;
    private const uint Corner = 1;
    private const uint Size = 2;

    public static TrayPlaceRequest? TryParse(ReadOnlySpan<byte> data)
    {
        if (data.Length < Length || Read(data, 0) != Signature) return null;
        var question = Read(data, 4);
        return question is Corner or Size ? new TrayPlaceRequest(question == Size, Read(data, 16), Read(data, 20), new Guid(data.Slice(24, 16))) : null;
    }

    public nint Answer(ScreenRect place) => AsksSize ? Combine(place.Width, place.Height) : Combine(place.Left, place.Top);

    private static nint Combine(double low, double high) => ((int)low & 0xFFFF) | ((int)high << 16);

    private static uint Read(ReadOnlySpan<byte> data, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(data[offset..]);
}
