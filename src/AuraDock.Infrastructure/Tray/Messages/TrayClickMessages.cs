using AuraDock.UseCases.Tray;

namespace AuraDock.Infrastructure.Tray.Messages;

// The same messages Explorer sends, in the format each app asked for when it created the icon.
public static class TrayClickMessages
{
    private const uint LeftDown = 0x0201;
    private const uint LeftUp = 0x0202;
    private const uint LeftDouble = 0x0203;
    private const uint RightDown = 0x0204;
    private const uint RightUp = 0x0205;
    private const uint ContextMenu = 0x007B;
    private const uint Select = 0x0400;
    private const uint ContextMenuVersion = 3;
    private const uint PositionVersion = 4;

    public static IReadOnlyList<(nint First, nint Second)> Create(TrayClick click, uint id, uint version, int x, int y)
    {
        uint[] events = click switch
        {
            TrayClick.Left => version >= PositionVersion ? [LeftDown, LeftUp, Select] : [LeftDown, LeftUp],
            TrayClick.Double => [LeftDouble, LeftUp],
            _ => version >= ContextMenuVersion ? [RightDown, RightUp, ContextMenu] : [RightDown, RightUp]
        };
        return events.Select(code => version >= PositionVersion
            ? ((nint)Combine(x, y), (nint)Combine((int)code, (int)id))
            : ((nint)id, (nint)code)).ToList();
    }

    private static int Combine(int low, int high) => (low & 0xFFFF) | (high << 16);
}
