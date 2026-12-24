using AuraDock.Domain.AppUpdates;

namespace AuraDock.Tests.AppUpdates;

public sealed class ReleaseVersionTests
{
    [Theory]
    [InlineData("0.2.0", "0.1.0")]
    [InlineData("0.10.0", "0.9.0")]
    [InlineData("1.0.0", "0.99.99")]
    [InlineData("v0.1.1", "0.1.0")]
    [InlineData("0.2.0", "0.2.0-beta")]
    public void KnowsWhichIsNewer(string newer, string older)
    {
        Assert.True(Parse(newer).IsNewerThan(Parse(older)));
        Assert.False(Parse(older).IsNewerThan(Parse(newer)));
    }

    [Fact]
    public void TheSameVersionIsNotNewer() => Assert.False(Parse("0.1.0").IsNewerThan(Parse("v0.1.0")));

    [Theory]
    [InlineData("")]
    [InlineData("0.1")]
    [InlineData("0.1.0.0")]
    [InlineData("0.-1.0")]
    [InlineData("0.1.x")]
    [InlineData("../0.1.0")]
    public void RefusesWhatIsNotAVersion(string text) => Assert.Null(ReleaseVersion.Parse(text));

    private static ReleaseVersion Parse(string text) => ReleaseVersion.Parse(text)!;
}
