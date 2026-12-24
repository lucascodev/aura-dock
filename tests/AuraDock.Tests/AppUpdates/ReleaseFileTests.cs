using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Tests.AppUpdates;

public sealed class ReleaseFileTests
{
    private const string Folder = "https://github.com/lucascodev/aura-dock/releases/download/";
    private static readonly string Hash = new('a', 64);

    [Fact]
    public void AcceptsAFileOfTheProject() => Assert.True(new ReleaseFile(Folder + "v0.2.0/setup.exe", Hash, 1).IsTrusted);

    [Theory]
    [InlineData("http://github.com/lucascodev/aura-dock/releases/download/v0.2.0/setup.exe")]
    [InlineData("https://github.com/other/aura-dock/releases/download/v0.2.0/setup.exe")]
    [InlineData("https://github.com.example.com/lucascodev/aura-dock/releases/download/v0.2.0/setup.exe")]
    [InlineData("https://github.com/lucascodev/aura-dock/releases/download/../../../../other/app/setup.exe")]
    [InlineData("file:///C:/setup.exe")]
    [InlineData("setup.exe")]
    public void RefusesAnyOtherAddress(string address) => Assert.False(new ReleaseFile(address, Hash, 1).IsTrusted);

    [Fact]
    public void RefusesAFileThatCannotBeChecked()
    {
        Assert.False(new ReleaseFile(Folder + "v0.2.0/setup.exe", "", 1).IsTrusted);
        Assert.False(new ReleaseFile(Folder + "v0.2.0/setup.exe", new string('z', 64), 1).IsTrusted);
        Assert.False(new ReleaseFile(Folder + "v0.2.0/setup.exe", Hash, 0).IsTrusted);
        Assert.False(new ReleaseFile(Folder + "v0.2.0/setup.exe", Hash, long.MaxValue).IsTrusted);
    }
}
