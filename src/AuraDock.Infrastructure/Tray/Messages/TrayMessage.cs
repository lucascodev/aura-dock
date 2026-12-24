using System.Buffers.Binary;
using System.Text;

namespace AuraDock.Infrastructure.Tray.Messages;

// The request that Shell_NotifyIcon sends to the taskbar. Handles are 32-bit there even for 64-bit apps.
public sealed record TrayMessage(TrayAction Action, uint Window, uint Id, uint Flags, uint Callback, uint Icon, string ToolTip, bool IsHidden, uint Version, Guid Identifier)
{
    public const int Length = 964;
    private const uint Signature = 0x34753423;
    private const uint CallbackFlag = 0x1;
    private const uint IconFlag = 0x2;
    private const uint ToolTipFlag = 0x4;
    private const uint StateFlag = 0x8;
    private const uint IdentifierFlag = 0x20;
    private const uint HiddenState = 0x1;

    public bool HasCallback => (Flags & CallbackFlag) != 0;
    public bool HasIcon => (Flags & IconFlag) != 0;
    public bool HasToolTip => (Flags & ToolTipFlag) != 0;
    public bool HasState { get; private init; }
    public bool HasIdentifier => (Flags & IdentifierFlag) != 0;

    public static TrayMessage? TryParse(ReadOnlySpan<byte> data)
    {
        if (data.Length < Length || Read(data, 0) != Signature) return null;
        var action = Read(data, 4);
        if (action > (uint)TrayAction.SetVersion) return null;
        var flags = Read(data, 20);
        var stateMask = Read(data, 292);
        return new TrayMessage(
            (TrayAction)action,
            Read(data, 12),
            Read(data, 16),
            flags,
            Read(data, 24),
            Read(data, 28),
            ReadText(data.Slice(32, 256)),
            (Read(data, 288) & stateMask & HiddenState) != 0,
            Read(data, 808),
            new Guid(data.Slice(944, 16)))
        {
            HasState = (flags & StateFlag) != 0 && (stateMask & HiddenState) != 0
        };
    }

    private static uint Read(ReadOnlySpan<byte> data, int offset) => BinaryPrimitives.ReadUInt32LittleEndian(data[offset..]);

    private static string ReadText(ReadOnlySpan<byte> data)
    {
        var text = Encoding.Unicode.GetString(data);
        var end = text.IndexOf('\0');
        return end < 0 ? text : text[..end];
    }
}
