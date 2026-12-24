using System.Runtime.InteropServices;
using AuraDock.Infrastructure.Native.Audio;
using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Infrastructure.Computer.Sound;

public sealed class VolumeControl : IVolumeControl
{
    public double? GetLevel()
    {
        try
        {
            GetEndpoint().GetMasterVolumeLevelScalar(out var level);
            return level;
        }
        catch (COMException)
        {
            return null;
        }
    }

    public void SetLevel(double level)
    {
        try
        {
            var context = Guid.Empty;
            GetEndpoint().SetMasterVolumeLevelScalar((float)Math.Clamp(level, 0, 1), ref context);
        }
        catch (COMException)
        {
        }
    }

    public bool IsMuted()
    {
        try
        {
            GetEndpoint().GetMute(out var isMuted);
            return isMuted;
        }
        catch (COMException)
        {
            return false;
        }
    }

    public void SetMuted(bool isMuted)
    {
        try
        {
            var context = Guid.Empty;
            GetEndpoint().SetMute(isMuted, ref context);
        }
        catch (COMException)
        {
        }
    }

    private static IAudioEndpointVolume GetEndpoint() => AudioEndpoints.Activate<IAudioEndpointVolume>(AudioEndpoints.GetDefault(AudioEndpoints.OutputFlow));
}
