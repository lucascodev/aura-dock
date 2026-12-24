using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Keys;

// The default value is an empty mouse event, which moves and presses nothing.
[StructLayout(LayoutKind.Explicit, Size = 40)]
internal struct InputEvent
{
    private const uint Keyboard = 1;
    private const uint ExtendedKey = 1;
    private const uint KeyUp = 2;

    [FieldOffset(0)] public uint Kind;
    [FieldOffset(8)] public ushort Key;
    [FieldOffset(12)] public uint Flags;

    public static InputEvent Press(ushort key) => new() { Kind = Keyboard, Key = key };

    public static InputEvent Release(ushort key, bool isExtended = false) => new() { Kind = Keyboard, Key = key, Flags = KeyUp | (isExtended ? ExtendedKey : 0) };
}
