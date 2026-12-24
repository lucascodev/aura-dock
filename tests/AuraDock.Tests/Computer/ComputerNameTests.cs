using AuraDock.UseCases.Computer.Machine;

namespace AuraDock.Tests.Computer;

public sealed class ComputerNameTests
{
    [Theory]
    [InlineData("HOMEDESK")]
    [InlineData("PC-01")]
    public void AcceptsValidNames(string name) => Assert.Null(ComputerName.FindProblem(name));

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("-a")]
    [InlineData("a b")]
    [InlineData("joão")]
    [InlineData("x'; calc")]
    [InlineData("1234567890123456")]
    public void RefusesInvalidNames(string name) => Assert.NotNull(ComputerName.FindProblem(name));

    [Fact]
    public void WaitsForRestartOnlyWhenTheNameChanged()
    {
        Assert.True(new ComputerName("A", "B").WaitsForRestart);
        Assert.False(new ComputerName("Home", "HOME").WaitsForRestart);
    }
}
