using AuraDock.Domain.Files.Drives;

namespace AuraDock.Tests.Files.Drives;

public sealed class DriveOptionsTests
{
    [Fact]
    public void ARemovableDriveHasEveryOption() => Assert.Equal(new DriveOptions(true, true, true), DriveOptions.For(DriveKind.Removable, false));

    [Fact]
    public void AnInternalDriveIsNotEjected() => Assert.Equal(new DriveOptions(true, true, false), DriveOptions.For(DriveKind.Fixed, false));

    [Theory]
    [InlineData(DriveKind.Fixed)]
    [InlineData(DriveKind.Removable)]
    [InlineData(DriveKind.Disc)]
    [InlineData(DriveKind.Other)]
    public void TheDriveOfWindowsIsNeverFormatted(DriveKind kind) => Assert.False(DriveOptions.For(kind, true).CanFormat);

    [Fact]
    public void ADiscIsOnlyEjected() => Assert.Equal(new DriveOptions(false, false, true), DriveOptions.For(DriveKind.Disc, false));

    [Fact]
    public void ADriveOfTheNetworkHasNone() => Assert.False(DriveOptions.For(DriveKind.Other, false).HasAny);
}
