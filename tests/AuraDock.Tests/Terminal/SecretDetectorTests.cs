using AuraDock.UseCases.Terminal.Commands;

namespace AuraDock.Tests.Terminal;

public sealed class SecretDetectorTests
{
    [Theory]
    [InlineData("mysql -u root -pabc123")]
    [InlineData("sshpass -p abc ssh server")]
    [InlineData("docker login -u me -p abc")]
    [InlineData("curl -u me:abc https://example.com")]
    [InlineData("curl -H \"Authorization: Bearer abcdefgh123\"")]
    [InlineData("net user maria Abc123")]
    [InlineData("export TOKEN=abcdef")]
    [InlineData("git clone https://me:abc@example.com/repo")]
    [InlineData("redis-cli -a abc")]
    public void FindsCommandsWithPasswords(string command) => Assert.True(SecretDetector.HasSecret(command));

    [Theory]
    [InlineData("mkdir -p src/app")]
    [InlineData("docker run -p 80:80 nginx")]
    [InlineData("docker compose -p app up")]
    [InlineData("ssh -p 2222 me@server")]
    [InlineData("net user maria /active:yes")]
    [InlineData("git push -u origin main")]
    public void KeepsOrdinaryCommands(string command) => Assert.False(SecretDetector.HasSecret(command));
}
