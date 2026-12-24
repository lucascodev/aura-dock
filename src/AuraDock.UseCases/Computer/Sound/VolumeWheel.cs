namespace AuraDock.UseCases.Computer.Sound;

public sealed class VolumeWheel(IVolumeControl volume)
{
    private const double Step = 0.05;

    // Returns the new level, or null without a sound device.
    public double? Turn(int steps)
    {
        if (volume.GetLevel() is not { } level) return null;
        var next = Math.Clamp(level + (steps * Step), 0, 1);
        volume.SetLevel(next);
        // Raising the volume of a silenced computer is asking to hear it.
        if (steps > 0 && volume.IsMuted()) volume.SetMuted(false);
        return volume.IsMuted() ? 0 : next;
    }

    public double? ToggleMute()
    {
        if (volume.GetLevel() is not { } level) return null;
        var isMuted = !volume.IsMuted();
        volume.SetMuted(isMuted);
        return isMuted ? 0 : level;
    }
}
