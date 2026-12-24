using AuraDock.UseCases.Computer.Accounts;

namespace AuraDock.Tests.Computer;

public sealed class AccountNameTests
{
    [Theory]
    [InlineData("Maria")]
    [InlineData("joao.silva")]
    [InlineData("Ana Paula")]
    public void AcceptsWhatWindowsAccepts(string name) => Assert.Null(AccountName.FindProblem(name));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("a\" /add & calc")]
    [InlineData("x|y")]
    [InlineData("a%PATH%")]
    [InlineData("nome.")]
    [InlineData("123456789012345678901")]
    [InlineData("a\nb")]
    public void RefusesWhatCouldChangeTheCommand(string name) => Assert.NotNull(AccountName.FindProblem(name));

    [Theory]
    [InlineData("x\" /add")]
    [InlineData(@"x\")]
    public void ChecksTheFullNameToo(string name) => Assert.NotNull(AccountName.FindFullNameProblem(name));
}
