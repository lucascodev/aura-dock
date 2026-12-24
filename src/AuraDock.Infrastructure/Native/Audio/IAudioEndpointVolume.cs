using System.Runtime.InteropServices;

namespace AuraDock.Infrastructure.Native.Audio;

// The unused members keep the COM method order.
[ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioEndpointVolume
{
    void RegisterControlChangeNotify(nint callback);
    void UnregisterControlChangeNotify(nint callback);
    void GetChannelCount(out uint count);
    void SetMasterVolumeLevel(float decibels, ref Guid context);
    void SetMasterVolumeLevelScalar(float level, ref Guid context);
    void GetMasterVolumeLevel(out float decibels);
    void GetMasterVolumeLevelScalar(out float level);
    void SetChannelVolumeLevel(uint channel, float decibels, ref Guid context);
    void SetChannelVolumeLevelScalar(uint channel, float level, ref Guid context);
    void GetChannelVolumeLevel(uint channel, out float decibels);
    void GetChannelVolumeLevelScalar(uint channel, out float level);
    void SetMute([MarshalAs(UnmanagedType.Bool)] bool isMuted, ref Guid context);
    void GetMute([MarshalAs(UnmanagedType.Bool)] out bool isMuted);
}
