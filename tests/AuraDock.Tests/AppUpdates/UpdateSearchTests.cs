using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Tests.AppUpdates;

public sealed class UpdateSearchTests
{
    [Theory]
    [InlineData("0.1.0")]
    [InlineData("0.0.9")]
    [InlineData(null)]
    public async Task FindsNothingWhenThisIsTheNewest(string? latest) =>
        Assert.Null(await new UpdateSearch(new UpdateStub { Latest = latest }, "0.1.0").FindNewerAsync());

    [Fact]
    public async Task FindsANewerVersion()
    {
        var release = await new UpdateSearch(new UpdateStub { Latest = "0.2.0" }, "0.1.0").FindNewerAsync();

        Assert.Equal("0.2.0", release!.Version.ToString());
    }
}
