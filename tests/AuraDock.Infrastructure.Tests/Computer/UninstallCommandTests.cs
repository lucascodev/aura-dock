using AuraDock.Infrastructure.Computer.Programs;

namespace AuraDock.Infrastructure.Tests.Computer;

public sealed class UninstallCommandTests
{
    [Theory]
    [InlineData("\"C:\\Program Files\\A\\un.exe\" /S", @"C:\Program Files\A\un.exe", "/S")]
    [InlineData(@"C:\Program Files\A\un.exe --remove", @"C:\Program Files\A\un.exe", "--remove")]
    [InlineData("MsiExec.exe /I{AB}", "MsiExec.exe", "/X{AB}")]
    public void SeparatesTheProgramFromTheOptions(string command, string program, string arguments) =>
        Assert.Equal((program, arguments), UninstallCommand.Parse(command));
}
