using AuraDock.UseCases.Shell;

namespace AuraDock.Tests.Shell;

public sealed class WebAddressTests
{
    [Theory]
    [InlineData("https://example.com/page")]
    [InlineData("http://localhost")]
    public void AcceptsPagesOfTheWeb(string address) => Assert.True(WebAddress.IsSafe(address));

    [Theory]
    [InlineData("httpx:calc")]
    [InlineData("file:///c:/windows/system32/calc.exe")]
    [InlineData("ms-settings:")]
    [InlineData(@"C:\tool.exe")]
    [InlineData("")]
    public void RefusesEverythingElse(string address) => Assert.False(WebAddress.IsSafe(address));
}
