using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.UseCases.Windowing.Motion;

namespace AuraDock.Infrastructure.Windowing.Motion;

// The change lasts only for the current session and is undone when the dock closes.
public sealed class NativeMinimizeAnimation : INativeMinimizeAnimation
{
    private const uint GetAnimation = 0x48;
    private const uint SetAnimation = 0x49;
    private bool isSuspended;

    public void SetSuspended(bool suspended)
    {
        if (suspended == isSuspended) return;
        if (suspended && !IsEnabled()) return;
        var info = Create(suspended ? 0 : 1);
        User32.SystemParametersInfoW(SetAnimation, info.Length, ref info, 0);
        isSuspended = suspended;
    }

    public void Dispose() => SetSuspended(false);

    private static bool IsEnabled()
    {
        var info = Create(0);
        return User32.SystemParametersInfoW(GetAnimation, info.Length, ref info, 0) && info.AnimatesMinimize != 0;
    }

    private static AnimationInfo Create(int animates) => new() { Length = (uint)Marshal.SizeOf<AnimationInfo>(), AnimatesMinimize = animates };
}
