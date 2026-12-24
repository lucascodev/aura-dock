using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing;

namespace AuraDock.Infrastructure.Windowing.Pointing;

public sealed class Pointer : IPointer
{
    private const int LeftButton = 0x01;
    private const int RightButton = 0x02;

    public (int X, int Y) Position => User32.GetCursorPos(out var cursor) ? (cursor.X, cursor.Y) : (0, int.MaxValue);

    // Both are checked because Windows can swap them.
    public bool IsPressed => User32.GetAsyncKeyState(LeftButton) < 0 || User32.GetAsyncKeyState(RightButton) < 0;
}
