using AuraDock.UseCases.Computer.Sound;

namespace AuraDock.Tests.Computer;

public sealed class VolumeWheelTests
{
    private readonly FakeVolume volume = new();

    [Theory]
    [InlineData(0.5, 1, 0.55)]
    [InlineData(0.5, -2, 0.4)]
    [InlineData(0.98, 1, 1)]
    [InlineData(0.02, -1, 0)]
    public void ChangesFivePercentPerNotch(double level, int steps, double expected)
    {
        volume.Level = level;

        Assert.Equal(expected, Math.Round(new VolumeWheel(volume).Turn(steps)!.Value, 2));
    }

    [Fact]
    public void RaisingTheVolumeBringsTheSoundBack()
    {
        volume.Muted = true;
        new VolumeWheel(volume).Turn(1);

        Assert.False(volume.Muted);
    }

    [Fact]
    public void LoweringItKeepsTheSilence()
    {
        volume.Muted = true;

        Assert.Equal(0d, new VolumeWheel(volume).Turn(-1));
        Assert.True(volume.Muted);
    }

    [Fact]
    public void DoesNothingWithoutASoundDevice()
    {
        volume.Level = null;

        Assert.Null(new VolumeWheel(volume).Turn(1));
        Assert.Null(new VolumeWheel(volume).ToggleMute());
    }

    private sealed class FakeVolume : IVolumeControl
    {
        public double? Level { get; set; } = 0.5;
        public bool Muted { get; set; }

        public double? GetLevel() => Level;

        public void SetLevel(double level) => Level = level;

        public bool IsMuted() => Muted;

        public void SetMuted(bool isMuted) => Muted = isMuted;
    }
}
