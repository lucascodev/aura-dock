using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Libraries;

internal static class PowrProf
{
    [DllImport("powrprof.dll")]
    public static extern bool SetSuspendState(
        [MarshalAs(UnmanagedType.U1)] bool hibernate,
        [MarshalAs(UnmanagedType.U1)] bool force,
        [MarshalAs(UnmanagedType.U1)] bool disableWakeEvents);

    [DllImport("powrprof.dll")] public static extern uint PowerGetActiveScheme(nint root, out nint scheme);
    [DllImport("powrprof.dll")] public static extern uint PowerSetActiveScheme(nint root, ref Guid scheme);
    [DllImport("powrprof.dll")] public static extern uint PowerGetEffectiveOverlayScheme(out Guid scheme);
    [DllImport("powrprof.dll")] public static extern uint PowerSetActiveOverlayScheme(Guid scheme);
    [DllImport("powrprof.dll")] public static extern uint PowerEnumerate(nint root, nint scheme, nint group, uint access, uint index, out Guid value, ref uint size);
    [DllImport("powrprof.dll")] public static extern uint PowerReadFriendlyName(nint root, ref Guid scheme, nint group, nint setting, [Out] byte[] name, ref uint size);
    [DllImport("powrprof.dll")] public static extern uint PowerReadACValueIndex(nint root, ref Guid scheme, ref Guid group, ref Guid setting, out uint value);
    [DllImport("powrprof.dll")] public static extern uint PowerWriteACValueIndex(nint root, ref Guid scheme, ref Guid group, ref Guid setting, uint value);
}
