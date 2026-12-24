using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Audio;

[ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface ISimpleAudioVolume
{
    void SetMasterVolume(float level, ref Guid context);
    void GetMasterVolume(out float level);
    void SetMute([MarshalAs(UnmanagedType.Bool)] bool isMuted, ref Guid context);
    void GetMute([MarshalAs(UnmanagedType.Bool)] out bool isMuted);
}
