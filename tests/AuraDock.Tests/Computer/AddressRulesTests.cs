using AuraDock.UseCases.Computer.Connectivity.Adapters;

namespace AuraDock.Tests.Computer;

public sealed class AddressRulesTests
{
    [Fact]
    public void AcceptsAnAddressOfTheSameNetwork() => Assert.Null(FindProblem("192.168.0.50"));

    [Theory]
    [InlineData("192.168.1.50")]
    [InlineData("192.168.0.1")]
    [InlineData("192.168.0.0")]
    [InlineData("192.168.0.255")]
    [InlineData("10.1")]
    [InlineData("1.1.1.1'; calc")]
    public void RefusesTheOthers(string address) => Assert.NotNull(FindProblem(address));

    [Fact]
    public void SeparatesTheServers() => Assert.Equal(["1.1.1.1", "8.8.8.8"], AddressRules.ReadServers("1.1.1.1, 8.8.8.8"));

    private static string? FindProblem(string address) => AddressRules.FindProblem(address, "255.255.255.0", "192.168.0.1");
}
